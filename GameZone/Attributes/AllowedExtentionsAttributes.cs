namespace GameZone.Attributes
{
    public class AllowedExtentionsAttributes:ValidationAttribute

    {
        private readonly string _allowedExtentions;

        public AllowedExtentionsAttributes(string allowedExtentions)
        {
            _allowedExtentions = allowedExtentions;

        }



        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file != null) { 
            
            var extention = Path.GetExtension(file.FileName);
                var isAllowed = _allowedExtentions.Split(',').Contains(extention, StringComparer.OrdinalIgnoreCase); //to check extention was captialor small latters
                if (!isAllowed)
                {
                    return new ValidationResult($"Only {_allowedExtentions} Are Allowed!");
                }
            }
            return ValidationResult.Success;
        }
    }
}
