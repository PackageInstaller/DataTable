using System.Collections.Generic;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public abstract class MapNodeBase : IClass
{
	public int type;

	public int id;

	public int bossPosId;

	public uint entityId;

	public Vector3 configPos;

	public string iconPath;

	public string iconBg;

	public int filterMarkId;

	public int bossType;

	public bool isShow;

	public bool isUnlock = true;

	private bool _hasInitMapNodeId;

	private int _mapNodeID;

	public bool showLocation;

	public int locationIndex = 1;

	public int birthPosId;

	public int sceneId;

	public int param;

	public int cityId;

	public int worldMapId;

	public string desc;

	public string name;

	public string mapAreaName;

	public bool iconBgResize;

	public float probabilityVal;

	public GameObject go;

	public RectTransform trans;

	public List<List<int>> rewardShow = new List<List<int>>();

	public bool hideNode;

	public bool overlapIconSuppressed;

	protected GOLoader m_Loader;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int MapNodeID
	{
		get
		{
			if (!_hasInitMapNodeId)
			{
				_mapNodeID = CalculatingMapNodeId(id, type);
				_hasInitMapNodeId = true;
			}
			return _mapNodeID;
		}
	}

	public virtual bool isUnLock
	{
		get
		{
			return isUnlock;
		}
		set
		{
			isUnlock = value;
		}
	}

	protected bool isBigMap { get; set; }

	public abstract void OnReset();

	public static int CalculatingMapNodeId(int id, int type)
	{
		return id * 1000 + type;
	}

	protected void ResetMapNodeId()
	{
		_hasInitMapNodeId = false;
		_mapNodeID = 0;
	}

	public virtual void ApplyQueryData(MapNodeBase source)
	{
		birthPosId = source.birthPosId;
		isUnlock = source.isUnlock;
		configPos = source.configPos;
		iconPath = source.iconPath;
		iconBg = source.iconBg;
		filterMarkId = source.filterMarkId;
		bossPosId = source.bossPosId;
		bossType = source.bossType;
		sceneId = source.sceneId;
		param = source.param;
		worldMapId = source.worldMapId;
		name = source.name;
		desc = source.desc;
		rewardShow = source.rewardShow;
		SetName(source.name);
		SetDesc(source.desc);
		SetRewardShow(source.rewardShow);
	}

	public MapNodeBase()
	{
	}

	public MapNodeBase(int type)
	{
		this.type = type;
	}

	public virtual void SetName(string name)
	{
	}

	public virtual void ClearRedDot()
	{
	}

	public virtual void LoadMaterial(bool needShow)
	{
	}

	public virtual void UnLoadMaterial()
	{
	}

	public virtual string GetName()
	{
		return null;
	}

	public virtual void SetDesc(string desc)
	{
	}

	public virtual string GetDesc()
	{
		return null;
	}

	public virtual void SetRewardShow(List<List<int>> rewardShow)
	{
	}

	public virtual List<List<int>> GetRewardShow()
	{
		return null;
	}

	public virtual void SetWorldMapId(int worldMapId)
	{
	}

	public virtual int GetWorldMapId()
	{
		return int.MinValue;
	}

	public new abstract int GetType();

	public abstract void SetShow(bool isShow);

	public abstract void SetIsUnlock(bool isUnlock);

	public abstract void Generate(Transform parent, bool bIsMiniMap = false);

	public virtual void GenerateWithoutIcons(Transform parent, bool bIsMiniMap = false)
	{
		Generate(parent, bIsMiniMap);
	}

	public virtual void GenerateWithAsyncIcon(Transform parent, bool bIsMiniMap = false)
	{
		Generate(parent, bIsMiniMap);
	}

	public virtual void AddClick(UnityAction callback)
	{
	}

	public abstract void RefreshPosByMapData(MapBuilderData mapdata);

	public abstract bool CheckShow(MapBuilderData mapdata);

	public void SetIsBigMap(bool isBigMap)
	{
		this.isBigMap = isBigMap;
	}

	public abstract void RefreshState(MapBuilderData mapdata);

	public virtual void RefreshNodeTraceState()
	{
	}

	public virtual float GetAoiScale()
	{
		return 1f;
	}

	public abstract void RefreshLockState();

	public abstract void RefreshRelativeHeightPos(bool canShow, int index);

	public abstract void SetSize(Vector2 size);

	public abstract Vector2 GetNodeScreenPos(RectTransform parentRect);

	public abstract Vector3 GetNodePos();

	public virtual object GetPosition()
	{
		return GetNodePos();
	}

	public abstract void OnDestroy();

	public virtual void RefreshProbabilityVal(float value)
	{
	}

	public virtual void SetAniRootScale(float scale)
	{
	}

	public abstract void HideBtn();

	public virtual void SetChoose(RectTransform sharedChooseTrans)
	{
	}

	public virtual void ResetBigMip()
	{
	}

	public virtual bool TryGetFilterMarkAssociateGroupKey(out int worldId, out int associateObjectId)
	{
		worldId = 0;
		associateObjectId = 0;
		if (filterMarkId <= 0)
		{
			return false;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
		if (data.id == 0)
		{
			return false;
		}
		worldId = data.worldId;
		associateObjectId = data.worldmapId;
		return associateObjectId != 0;
	}

	public virtual void RefreshOverlapMarkIconVisual()
	{
	}

	public virtual RectTransform GetTraceEffectParent()
	{
		return trans;
	}
}
