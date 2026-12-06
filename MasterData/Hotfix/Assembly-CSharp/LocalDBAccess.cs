using System;
using Mono.Data.Sqlite;

public class LocalDBAccess
{
	private SqliteConnection _connection;

	private SqliteCommand _command;

	private SqliteDataReader _reader;

	private string _connectionString;

	public void CreateConnection(string db)
	{
		_connectionString = "URI=file:" + db;
		Connect();
	}

	public void CloseConnection()
	{
		_command?.Dispose();
		_command = null;
		_reader?.Dispose();
		_reader = null;
		_connection?.Close();
		_connection = null;
	}

	public SqliteDataReader CreateTable(string name, string[] col, string[] colType)
	{
		string text = "CREATE TABLE " + name + " (" + col[0] + " " + colType[0];
		for (int i = 1; i < col.Length; i++)
		{
			text = text + ", " + col[i] + " " + colType[i];
		}
		text += ")";
		return ExecuteReader(text);
	}

	public SqliteDataReader DropTable(string tableName)
	{
		string sqlQuery = "DROP TABLE IF EXISTS " + tableName;
		return ExecuteReader(sqlQuery);
	}

	public SqliteDataReader Select(string tableName, string[] items, string[] col, string[] operation, string[] values)
	{
		string text = "SELECT " + items[0];
		for (int i = 1; i < items.Length; i++)
		{
			text = text + ", " + items[i];
		}
		text = text + " FROM " + tableName + " WHERE " + col[0] + operation[0] + "'" + values[0] + "' ";
		for (int j = 1; j < col.Length; j++)
		{
			text = text + " AND " + col[j] + operation[j] + "'" + values[0] + "' ";
		}
		return ExecuteReader(text);
	}

	public SqliteDataReader ReadAll(string tableName)
	{
		string sqlQuery = "SELECT * FROM " + tableName;
		return ExecuteReader(sqlQuery);
	}

	public SqliteDataReader Insert(string tableName, string[] values)
	{
		string text = "INSERT INTO " + tableName + " VALUES (" + values[0];
		for (int i = 1; i < values.Length; i++)
		{
			text = text + ", " + values[i];
		}
		text += ")";
		return ExecuteReader(text);
	}

	public SqliteDataReader Insert(string tableName, string[] cols, string[] values)
	{
		string text = "INSERT INTO " + tableName + "(" + cols[0];
		for (int i = 1; i < cols.Length; i++)
		{
			text = text + ", " + cols[i];
		}
		text = text + ") VALUES (" + values[0];
		for (int j = 1; j < values.Length; j++)
		{
			text = text + ", " + values[j];
		}
		text += ")";
		return ExecuteReader(text);
	}

	public SqliteDataReader Update(string tableName, string[] cols, string[] colsvalues, string selectkey, string selectvalue)
	{
		string text = "UPDATE " + tableName + " SET " + cols[0] + " = " + colsvalues[0];
		for (int i = 1; i < colsvalues.Length; i++)
		{
			text = text + ", " + cols[i] + " =" + colsvalues[i];
		}
		text = text + " WHERE " + selectkey + " = " + selectvalue + " ";
		return ExecuteReader(text);
	}

	public SqliteDataReader Delete(string tableName, string[] cols, string[] colsvalues)
	{
		string text = "DELETE FROM " + tableName + " WHERE " + cols[0] + " = " + colsvalues[0];
		for (int i = 1; i < colsvalues.Length; i++)
		{
			text = text + " or " + cols[i] + " = " + colsvalues[i];
		}
		return ExecuteReader(text);
	}

	public SqliteDataReader DeleteAll(string tableName)
	{
		string sqlQuery = "DELETE FROM " + tableName;
		return ExecuteReader(sqlQuery);
	}

	public SqliteDataReader ExecuteReader(string sqlQuery)
	{
		if (_connection == null)
		{
			Connect();
		}
		if (_connection != null)
		{
			_command?.Dispose();
			_command = _connection.CreateCommand();
			_command.CommandText = sqlQuery;
			_reader?.Dispose();
			_reader = _command.ExecuteReader();
			return _reader;
		}
		return null;
	}

	public int ExecuteScalar(string sqlQuery)
	{
		if (_connection == null)
		{
			Connect();
		}
		if (_connection != null)
		{
			_command?.Dispose();
			_command = _connection.CreateCommand();
			_command.CommandText = sqlQuery;
			return Convert.ToInt32(_command.ExecuteScalar());
		}
		return 0;
	}

	private void Connect()
	{
		try
		{
			if (!string.IsNullOrEmpty(_connectionString))
			{
				_connection = new SqliteConnection(_connectionString);
				_connection.Open();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}
}
