using System.Collections;
using System.Collections.Specialized;

public interface IJsonWrapper : IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary
{
	bool IsArray { get; }

	bool IsBoolean { get; }

	bool IsDouble { get; }

	bool IsInt { get; }

	bool IsLong { get; }

	bool IsObject { get; }

	bool IsString { get; }

	bool GetBoolean();

	double GetDouble();

	int GetInt();

	JsonType GetJsonType();

	long GetLong();

	string GetString();

	void SetBoolean(bool _1);

	void SetDouble(double _1);

	void SetInt(int _1);

	void SetJsonType(JsonType _1);

	void SetLong(long _1);

	void SetString(string _1);

	string ToJson();

	void ToJson(JsonWriter _1);
}
