namespace GoTogether.Application.Common.Exceptions;

public sealed class GoTogetherNotFoundException : Exception
{
    public GoTogetherNotFoundException(string message) : base(message) { }
}
