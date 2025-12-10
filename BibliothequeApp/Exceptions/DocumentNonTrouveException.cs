using System;

namespace BibliothequeApp.Exceptions
{
    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException(string message)
            : base(message)
        {
        }
    }
}
