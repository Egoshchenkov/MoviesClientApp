using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MoviesClientApp
{
    public partial class Form1 : Form
    {
        HttpClient MoviesClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadMovies();
        }

        private async Task LoadMovies()
        {
            var movies = await MoviesClient.GetAsync(MoviesClient.BaseAddress);

            if (movies.IsSuccessStatusCode)
            {
                var movieList = await movies.Content.ReadFromJsonAsync<List<Movie>>();
                moviesGrid.DataSource = movieList;
            }
            else
            {
                MessageBox.Show("Error " + movies.StatusCode);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MoviesClient.BaseAddress = new Uri("https://localhost:7031/api/Movie");
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using StringContent content = new StringContent(JsonSerializer.Serialize(
                new Movie
                {
                    Id = int.Parse(textId.Text),
                    Title = textTitle.Text,
                    Director = textDirector.Text,
                    ReleaseYear = int.Parse(textReleaseYear.Text),
                    Genre = textGenre.Text
                }), System.Text.Encoding.UTF8, "application/json"
            );

            var response = MoviesClient.PostAsync(MoviesClient.BaseAddress, content).Result;

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Movie added");
                ClearForm();
                await LoadMovies();
            }
            else
            {
                MessageBox.Show("Error" + response.StatusCode);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (moviesGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a movie to delete.");
                return;
            }

            var selectedRow = moviesGrid.SelectedRows[0];
            int id = Convert.ToInt32(selectedRow.Cells["Id"].Value);

            var response = MoviesClient.DeleteAsync($"https://localhost:7031/api/Movie/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Movie Deleted");
                await LoadMovies();
            }
            else
            {
                MessageBox.Show("Error" + response.StatusCode);
            }
        }

        private async void btnPut_Click(object sender, EventArgs e)
        {
            if (moviesGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a movie to update.");
                return;
            }

            var selectedRow = moviesGrid.SelectedRows[0];
            int id = Convert.ToInt32(selectedRow.Cells["Id"].Value);

            using StringContent content = new StringContent(JsonSerializer.Serialize(
                new Movie
                {
                    Id = id,
                    Title = textTitle.Text,
                    Director = textDirector.Text,
                    ReleaseYear = int.Parse(textReleaseYear.Text),
                    Genre = textGenre.Text
                }), System.Text.Encoding.UTF8, "application/json"
            );

            var response = MoviesClient.PutAsync($"https://localhost:7031/api/Movie/{id}", content).Result;

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Movie Updated");
                ClearForm();
                await LoadMovies();
            }
            else
            {
                MessageBox.Show("Error" + response.StatusCode);
            }
        }

        private void ClearForm()
        {
            textId.Clear();
            textTitle.Clear();
            textDirector.Clear();
            textReleaseYear.Clear();
            textGenre.Clear();
        }
    }
}
