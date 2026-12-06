using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public interface TableDesc
{
	string ToSql(string tableName);

	void FromReader(SqliteDataReader reader);
}
