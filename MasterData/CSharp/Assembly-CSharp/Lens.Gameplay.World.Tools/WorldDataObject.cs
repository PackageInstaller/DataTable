using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.World.Tools;

[ExecuteInEditMode]
public class WorldDataObject : MonoBehaviour
{
	public class EditorData
	{
		public List<Vector2> scrollPositions = new List<Vector2>();
	}

	[HideInInspector]
	public int id;

	[HideInInspector]
	public int worldId;

	private string m_showName;

	[HideInInspector]
	public string designer;

	[HideInInspector]
	public EWorldDataType objType;

	[HideInInspector]
	public EWorldObjectType newObjectType;

	[HideInInspector]
	public int expandId;

	[HideInInspector]
	public string expandParam;

	[HideInInspector]
	public SerializedDictionary<string, string> expandParamDict = new SerializedDictionary<string, string>();

	public bool isImportant;

	[HideInInspector]
	public string describe;

	[HideInInspector]
	public bool showRange = true;

	[HideInInspector]
	public int csvType = -1;

	[HideInInspector]
	public bool isNewObject;

	[HideInInspector]
	public EPosStatus posStatus = EPosStatus.Valid;

	[HideInInspector]
	public SimpleBlackBoard worldDataProperties = new SimpleBlackBoard();

	[HideInInspector]
	public int worldAlignNavMesh;

	[HideInInspector]
	public int northAngle;

	public static Action<WorldDataObject> onWorldDataObjectCreate;

	public static Action<WorldDataObject> onWorldDataObjectDestroy;

	public static Action<WorldDataObject> onWorldDataObjectParentChange;

	private bool isStart;

	private bool isInvoke = true;

	public string showName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_showName))
			{
				return m_showName;
			}
			return gameObject.name;
		}
		set
		{
			m_showName = value;
		}
	}

	public void Start()
	{
	}

	public void DontInvoke()
	{
		isInvoke = false;
	}

	public void OnDestroy()
	{
	}

	public void OnTransformParentChanged()
	{
	}

	public virtual void Init()
	{
	}

	public virtual string GetExpandParam()
	{
		if (expandParamDict == null)
		{
			expandParamDict = new SerializedDictionary<string, string>();
		}
		if (isImportant)
		{
			((Dictionary<string, string>)expandParamDict).set_Item("isImportant", "1");
		}
		return expandParam;
	}

	public virtual void ParseExpandParam(string expandParamStr)
	{
		expandParam = expandParamStr;
		isImportant = false;
		if (expandParamDict.TryGetValue("isImportant", out var value) && int.TryParse(value, out var result))
		{
			isImportant = result > 0;
		}
	}
}
