using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public interface IDataStreamReader
{
	bool hasIdList { get; }

	void BuildHead();

	int GetRowCount();

	string[] GetSchemeName();

	string GetFingerprint();

	FieldType[] GetFieldTypes();

	int[] GetFieldIndex(Dictionary<string, int> fieldSourceMap);

	void CheckFieldMatch(Dictionary<string, int> fieldSourceMap, string tableName);

	int MoreFieldOnRow();

	void MarkCurPos();

	int GetCurPos();

	void SetCurPos(int pos);

	bool CheckCurPosChanged();

	FieldType NextFiledType();

	void SkipField();

	void ParseDataRowHead();

	void SkipToNextDataRow();

	int GetCurRowDataOffset();

	void BeginDataRow(int cursor);

	int ReadInt();

	long ReadInt64();

	int ReadCurRowInt(string schemeName);

	bool ReadBool();

	bool ReadCurRowBool(string schemeName);

	Vector3 ReadVector3();

	Vector3 ReadCurRowVector3(string schemeName);

	Vector2 ReadVector2();

	Vector2 ReadCurRowVector2(string schemeName);

	float ReadFloat();

	float ReadCurRowFloat(string schemeName);

	VString ReadVString();

	string ReadString();

	LangString ReadLangString(string group);

	List<LangString> ReadLangStringList(string group);

	string[] ReadStringArray();

	List<List<string>> ReadStringListList();

	string ReadCurRowString(string schemeName);

	ReadOnlySpan<byte> GetVersion();

	void Dispose();
}
