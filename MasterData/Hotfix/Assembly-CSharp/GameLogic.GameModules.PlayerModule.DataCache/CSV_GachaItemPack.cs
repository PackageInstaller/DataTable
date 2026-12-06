using System.Collections.Generic;
using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_GachaItemPack : TableDesc
{
	private int index;

	[DBTypeDesc("TEXT")]
	public string pack0;

	[DBTypeDesc("TEXT")]
	public string pack1;

	[DBTypeDesc("TEXT")]
	public string pack2;

	[DBTypeDesc("TEXT")]
	public string pack3;

	[DBTypeDesc("TEXT")]
	public string pack4;

	[DBTypeDesc("TEXT")]
	public string pack5;

	[DBTypeDesc("TEXT")]
	public string pack6;

	[DBTypeDesc("TEXT")]
	public string pack7;

	[DBTypeDesc("TEXT")]
	public string pack8;

	[DBTypeDesc("TEXT")]
	public string pack9;

	[DBTypeDesc("TEXT")]
	public string pack10;

	[DBTypeDesc("TEXT")]
	public string pack11;

	[DBTypeDesc("TEXT")]
	public string pack12;

	[DBTypeDesc("TEXT")]
	public string pack13;

	[DBTypeDesc("TEXT")]
	public string pack14;

	[DBTypeDesc("TEXT")]
	public string pack15;

	public string ToSql(string tableName)
	{
		return "INSERT INTO " + tableName + " VALUES ('" + pack0 + "', '" + pack1 + "', '" + pack2 + "', '" + pack3 + "', '" + pack4 + "', '" + pack5 + "', '" + pack6 + "', '" + pack7 + "', '" + pack8 + "', '" + pack9 + "', '" + pack10 + "', '" + pack11 + "', '" + pack12 + "', '" + pack13 + "', '" + pack14 + "', '" + pack15 + "');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		pack0 = reader.GetString(0);
		pack1 = reader.GetString(1);
		pack2 = reader.GetString(2);
		pack3 = reader.GetString(3);
		pack4 = reader.GetString(4);
		pack5 = reader.GetString(5);
		pack6 = reader.GetString(6);
		pack7 = reader.GetString(7);
		pack8 = reader.GetString(8);
		pack9 = reader.GetString(9);
		pack10 = reader.GetString(10);
		pack11 = reader.GetString(11);
		pack12 = reader.GetString(12);
		pack13 = reader.GetString(13);
		pack14 = reader.GetString(14);
		pack15 = reader.GetString(15);
	}

	public bool Add(string pack)
	{
		bool result = true;
		switch (index)
		{
		case 0:
			pack0 = pack;
			index++;
			break;
		case 1:
			pack1 = pack;
			index++;
			break;
		case 2:
			pack2 = pack;
			index++;
			break;
		case 3:
			pack3 = pack;
			index++;
			break;
		case 4:
			pack4 = pack;
			index++;
			break;
		case 5:
			pack5 = pack;
			index++;
			break;
		case 6:
			pack6 = pack;
			index++;
			break;
		case 7:
			pack7 = pack;
			index++;
			break;
		case 8:
			pack8 = pack;
			index++;
			break;
		case 9:
			pack9 = pack;
			index++;
			break;
		case 10:
			pack10 = pack;
			index++;
			break;
		case 11:
			pack11 = pack;
			index++;
			break;
		case 12:
			pack12 = pack;
			index++;
			break;
		case 13:
			pack13 = pack;
			index++;
			break;
		case 14:
			pack14 = pack;
			index++;
			break;
		case 15:
			pack15 = pack;
			index++;
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	public IEnumerator<string> GetEnumerator()
	{
		yield return pack0;
		yield return pack1;
		yield return pack2;
		yield return pack3;
		yield return pack4;
		yield return pack5;
		yield return pack6;
		yield return pack7;
		yield return pack8;
		yield return pack9;
		yield return pack10;
		yield return pack11;
		yield return pack12;
		yield return pack13;
		yield return pack14;
		yield return pack15;
	}
}
