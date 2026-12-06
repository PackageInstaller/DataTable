using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapPointBlockData
{
	public int cardId;

	public GridVector pos;

	public Vector3 position;

	public string yRotateOffset = "0";

	public int yRotate;

	public bool isMirror;

	public int heightLevel;

	public float baseHeight;

	public bool canBeDestroy;

	public int entryIndex;

	public int focusIndex;

	public int corpsIndex;

	public int winPoint;

	public int markId;

	public float heightOffset
	{
		[CompilerGenerated]
		get
		{
			return (float)heightLevel * Define.HeightLevelVal;
		}
	}

	public string path
	{
		get
		{
			BattleEdit_ElementData byId = MapGridElementsData.inst.GetById(cardId.ToString());
			if (byId == null)
			{
				return string.Empty;
			}
			return byId.originModel;
		}
	}

	public bool is2D => MapGridElementsData.inst.GetById(cardId.ToString())?.isRotateByCamera ?? false;

	public bool isRandomRotation => MapGridElementsData.inst.GetById(cardId.ToString())?.isRandomRotation ?? false;

	public string Serialize()
	{
		if (MapGridData.SERIALIZE_VER == 1000)
		{
			string str = string.Empty;
			Connect(ref str, pos.ToInt());
			Connect(ref str, cardId);
			Connect(ref str, WMUtils.Vector3ToString(position));
			Connect(ref str, yRotateOffset);
			Connect(ref str, yRotate);
			Connect(ref str, (!isMirror) ? "0" : "1");
			Connect(ref str, heightLevel);
			Connect(ref str, baseHeight.ToString("0.00"));
			Connect(ref str, entryIndex);
			Connect(ref str, winPoint);
			Connect(ref str, corpsIndex);
			Connect(ref str, focusIndex);
			Connect(ref str, markId);
			return TrimEndConnect(str);
		}
		throw new Exception("ERROR SERIALIZE VERSION");
	}

	public static MapPointBlockData DeSerialize(int serializeVer, object obj)
	{
		MapPointBlockData mapPointBlockData = new MapPointBlockData();
		if (serializeVer == 1000)
		{
			string[] array = obj.ToString().Split('*');
			int num = 0;
			mapPointBlockData.pos = GridVector.FromInt(int.Parse(array[num++]));
			mapPointBlockData.cardId = int.Parse(array[num++]);
			mapPointBlockData.position = WMUtils.StringToVector3(array[num++]);
			mapPointBlockData.yRotateOffset = array[num++];
			mapPointBlockData.yRotate = int.Parse(array[num++]);
			mapPointBlockData.isMirror = array[num++] == "1";
			mapPointBlockData.heightLevel = int.Parse(array[num++]);
			mapPointBlockData.baseHeight = float.Parse(array[num++]);
			if (MapGridElementsData.inst.IsEnable(mapPointBlockData.cardId.ToString()))
			{
				mapPointBlockData.canBeDestroy = MapGridElementsData.inst.GetById(mapPointBlockData.cardId.ToString()).canBeDestroy;
			}
			mapPointBlockData.entryIndex = int.Parse(array[num++]);
			mapPointBlockData.winPoint = int.Parse(array[num++]);
			int num2 = int.Parse(array[num++]);
			if (num2 == -1)
			{
				num2 = 1;
			}
			mapPointBlockData.corpsIndex = num2;
			mapPointBlockData.focusIndex = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			mapPointBlockData.markId = ((array.Length > num) ? int.Parse(array[num++]) : 0);
			return mapPointBlockData;
		}
		throw new Exception("ERROR SERIALIZE VERSION:" + serializeVer);
	}

	private void Connect(ref string str, object connectStr)
	{
		str = str + connectStr.ToString() + '*';
	}

	private string TrimEndConnect(string str)
	{
		return str.TrimEnd('*');
	}
}
