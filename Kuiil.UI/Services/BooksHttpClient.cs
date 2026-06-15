namespace Kuiil.UI.Services;

public record Book
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public List<string> Author { get; set; } = [];

    public int Year { get; set; }

    public string ToXmlString() => $"""
        <book id=\"{Id}\" title=\"{Title}\" authors=\"{string.Join(", ", Author)}\" year=\"{Year}\"></book>
    """;
}

public class BooksHttpClient(HttpClient httpClient)
{
    public async Task<List<Book>> GetAllBooksAsync() => await httpClient.GetFromJsonAsync<List<Book>>("/books") ?? [];

    public async Task<Book?> GetBookAsync(Guid id) => await httpClient.GetFromJsonAsync<Book>($"/books/{id}") ?? null;

    public Task CreateBookAsync(Book book) => httpClient.PostAsJsonAsync("/books", book);

    public Task UpdateBookAsync(Book book) => httpClient.PutAsJsonAsync($"/books/{book.Id}", book);

    public Task DeleteBookAsync(Guid id) => httpClient.DeleteAsync($"/books/{id}");
}
