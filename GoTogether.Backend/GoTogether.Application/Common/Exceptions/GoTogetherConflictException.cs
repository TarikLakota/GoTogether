namespace GoTogether.Application.Common.Exceptions;

public sealed class GoTogetherConflictException : Exception
{
    public GoTogetherConflictException(string message) : base(message) { }
}
