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

	void SetBoolean(bool p1);

	void SetDouble(double p1);

	void SetInt(int p1);

	void SetJsonType(JsonType p1);

	void SetLong(long p1);

	void SetString(string p1);

	string ToJson();

	void ToJson(JsonWriter p1);
}
