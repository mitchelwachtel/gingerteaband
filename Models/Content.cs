namespace GingerTea.Models;

// Text for the page sections. Edit the matching files in wwwroot/data/ to change the words.
public record Review(string Quote, string Author);
public record Faq(string Question, string Answer);
public record MerchBlurb(string Main, string Second);
public record SuggestBlurb(string Main, string Contact, string Second);
