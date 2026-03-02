using System.Data;

namespace EmployeeMarkEntry.Repository.Factory
{
     public interface IUMConnectionFactory
    {
        /// <summary>
        /// Gets the get connection.
        /// </summary>
        /// <value>The get connection.</value>
        IDbConnection GetConnection { get; }
    }
}
