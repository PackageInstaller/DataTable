using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class GSET2 : TableDesc
{
	[DBTypeDesc("FLOAT")]
	public float float_field1;

	[DBTypeDesc("FLOAT")]
	public float float_field2;

	[DBTypeDesc("FLOAT")]
	public float float_field3;

	[DBTypeDesc("FLOAT")]
	public float float_field4;

	[DBTypeDesc("FLOAT")]
	public float float_field5;

	[DBTypeDesc("INT")]
	public int int_field1;

	[DBTypeDesc("INT")]
	public int int_field2;

	[DBTypeDesc("INT")]
	public int int_field3;

	[DBTypeDesc("INT")]
	public int int_field4;

	[DBTypeDesc("INT")]
	public int int_field5;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({float_field1}, {float_field2}, {float_field3}, {float_field4}, {float_field5}, {int_field1}, {int_field2}, {int_field3}, {int_field4}, {int_field5});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		float_field1 = reader.GetFloat(0);
		float_field2 = reader.GetFloat(1);
		float_field3 = reader.GetFloat(2);
		float_field4 = reader.GetFloat(3);
		float_field5 = reader.GetFloat(4);
		int_field1 = reader.GetInt32(5);
		int_field2 = reader.GetInt32(6);
		int_field3 = reader.GetInt32(7);
		int_field4 = reader.GetInt32(8);
		int_field4 = reader.GetInt32(9);
	}
}
