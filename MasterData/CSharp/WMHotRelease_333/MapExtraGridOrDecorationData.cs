using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapExtraGridOrDecorationData
{
	public GridVector gridPos;

	public int index;

	public bool isLogicDecoration;

	public string path;

	public Vector3 position;

	public float yRotateOffset;

	public int yRotate;

	public bool isMirror;

	public int heightLevel;

	public float baseHeight;

	public UnitForces unitForces;

	public bool openHp;

	public int hp;

	public bool openAttack;

	public int attack;

	public float scale;

	public string hotPath
	{
		[CompilerGenerated]
		get
		{
			return "UIPrefabsInMap/Scene/Grid/" + path;
		}
	}

	public float heightOffset
	{
		[CompilerGenerated]
		get
		{
			return (float)heightLevel * Define.HeightLevelVal;
		}
	}

	public object SerializeArt()
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			string str = string.Empty;
			Connect(ref str, path);
			Connect(ref str, gridPos.ToInt());
			Connect(ref str, position.x.ToString("#.00") + "," + position.y.ToString("#.00") + "," + position.z.ToString("#.00"));
			Connect(ref str, yRotateOffset.ToString("#.00"));
			Connect(ref str, yRotate);
			Connect(ref str, (!isMirror) ? "0" : "1");
			Connect(ref str, scale);
			Connect(ref str, index);
			Connect(ref str, heightLevel);
			Connect(ref str, baseHeight);
			return TrimEndConnect(str);
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	private void Connect(ref string str, object connectStr)
	{
		str = str + connectStr.ToString() + '*';
	}

	private string TrimEndConnect(string str)
	{
		return str.TrimEnd('*');
	}

	public object SerializeLogic()
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			if (!isLogicDecoration)
			{
				return null;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("pos", (object)gridPos.ToInt());
			dictionary.set_Item("path", (object)path);
			dictionary.set_Item("unitForces", (object)(int)unitForces);
			dictionary.set_Item("openHp", (object)((!openHp) ? "0" : "1"));
			dictionary.set_Item("hp", (object)hp);
			dictionary.set_Item("openAttack", (object)openAttack);
			dictionary.set_Item("attack", (object)attack);
			return dictionary;
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	public static MapExtraGridOrDecorationData DeSerializeArt(int serializeVer, object obj)
	{
		MapExtraGridOrDecorationData mapExtraGridOrDecorationData = new MapExtraGridOrDecorationData();
		if (serializeVer == 1000)
		{
			string[] array = obj.ToString().Split('*');
			int num = 0;
			mapExtraGridOrDecorationData.path = array[num++];
			mapExtraGridOrDecorationData.gridPos = GridVector.FromInt(int.Parse(array[num++]));
			mapExtraGridOrDecorationData.position = ParseVector3(array[num++]);
			mapExtraGridOrDecorationData.yRotateOffset = float.Parse(array[num++]);
			mapExtraGridOrDecorationData.yRotate = int.Parse(array[num++]);
			mapExtraGridOrDecorationData.isMirror = array[num++] == "1";
			mapExtraGridOrDecorationData.scale = float.Parse(array[num++]);
			mapExtraGridOrDecorationData.index = int.Parse(array[num++]);
			mapExtraGridOrDecorationData.heightLevel = int.Parse(array[num++]);
			mapExtraGridOrDecorationData.baseHeight = float.Parse(array[num++]);
			return mapExtraGridOrDecorationData;
		}
		throw new Exception("ERROR SERIALIZE VERSION:" + serializeVer);
	}

	private static Vector3 ParseVector3(string vec)
	{
		string[] array = vec.Split(',');
		return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
	}
}
