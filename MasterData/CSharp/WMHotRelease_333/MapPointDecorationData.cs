using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapPointDecorationData
{
	public string pointId;

	public GridVector pos;

	public float rotate;

	public List<GridVector> gridsPos = new List<GridVector>();

	public float worldPosY;

	public float height;

	public string path;

	public Vector3 offset;

	public int yRotate;

	public float yRotateOffset;

	public bool isMirror;

	public UnitForces unitForces;

	private const char splitChar = ';';

	public float realWorldPosY
	{
		[CompilerGenerated]
		get
		{
			return worldPosY + offset.y;
		}
	}

	public object Serialize()
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("pointId", (object)pointId);
			dictionary.set_Item("pos", (object)pos.ToString());
			dictionary.set_Item("rotate", (object)rotate.ToString("#0.000"));
			dictionary.set_Item("gridsPos", (object)GridVector.ListToString(gridsPos, allowEmpty: false));
			dictionary.set_Item("wposy", (object)worldPosY.ToString("#0.000"));
			dictionary.set_Item("height", (object)height.ToString("#0.000"));
			dictionary.set_Item("path", (object)path);
			dictionary.set_Item("offset", (object)(offset.x.ToString("#.00") + "," + offset.y.ToString("#.00") + "," + offset.z.ToString("#.00")));
			dictionary.set_Item("rt", (object)yRotate.ToString());
			dictionary.set_Item("rt_offset", (object)yRotateOffset.ToString("#.00"));
			dictionary.set_Item("mirror", (object)((!isMirror) ? "0" : "1"));
			int num = (int)unitForces;
			dictionary.set_Item("forces", (object)num.ToString());
			return dictionary;
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	public static MapPointDecorationData DeSerialize(int serializeVer, object obj)
	{
		MapPointDecorationData mapPointDecorationData = new MapPointDecorationData();
		if (serializeVer == 1000)
		{
			Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
			mapPointDecorationData.pointId = (dictionary.ContainsKey("pointId") ? dictionary.get_Item("pointId").ToString() : WMUtils.UUID());
			mapPointDecorationData.pos = GridVector.FromString(dictionary.get_Item("pos").ToString());
			mapPointDecorationData.rotate = float.Parse(dictionary.get_Item("rotate").ToString());
			mapPointDecorationData.gridsPos = GridVector.ListFromString(dictionary.get_Item("gridsPos").ToString());
			mapPointDecorationData.worldPosY = float.Parse(dictionary.get_Item("wposy").ToString());
			mapPointDecorationData.height = float.Parse(dictionary.get_Item("height").ToString());
			mapPointDecorationData.path = dictionary.get_Item("path").ToString();
			mapPointDecorationData.yRotate = (dictionary.ContainsKey("rt") ? int.Parse(dictionary.get_Item("rt").ToString()) : 0);
			mapPointDecorationData.yRotateOffset = (dictionary.ContainsKey("rt_offset") ? float.Parse(dictionary.get_Item("rt_offset").ToString()) : 0f);
			mapPointDecorationData.isMirror = dictionary.ContainsKey("mirror") && dictionary.get_Item("mirror").ToString() == "1";
			mapPointDecorationData.unitForces = (dictionary.ContainsKey("forces") ? ((UnitForces)int.Parse(dictionary.get_Item("forces").ToString())) : UnitForces.None);
			if (dictionary.ContainsKey("offset"))
			{
				string[] array = dictionary.get_Item("offset").ToString().Split(',');
				mapPointDecorationData.offset = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
			else
			{
				mapPointDecorationData.offset = Vector3.zero;
			}
			return mapPointDecorationData;
		}
		throw new Exception("ERROR SERIALIZE VERSION:" + serializeVer);
	}
}
