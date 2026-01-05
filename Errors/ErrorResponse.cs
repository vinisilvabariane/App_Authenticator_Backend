using FluentValidation.Results;

namespace backend.Errors
{
    public class ErrorResponse
    {
        public required string Error { get; set; }
        public required string Details { get; set; }

        public static ErrorResponse From(string error, string details)
        {
            return new ErrorResponse { Error = error, Details = details };
        }

        public static ErrorResponse From(string error, List<ValidationFailure> errors)
        {
            var details = string.Join(", ", errors.Select(e => e.ErrorMessage));
            return new ErrorResponse { Error = error, Details = details };
        }
    }
}