namespace ApiDbSqlite.Pagination
{
    public class QueryStringParameters
    {
        private const int MaxPageSize = 50;

        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (value <= 0) value = 10;
                _pageSize = value > MaxPageSize ? MaxPageSize : value;
            }
        }

        public QueryStringParameters() { } // construtor padrão
    }
}
