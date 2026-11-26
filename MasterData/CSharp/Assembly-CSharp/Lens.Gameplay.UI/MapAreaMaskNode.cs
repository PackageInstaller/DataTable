using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapAreaMaskNode : MapNode
{
	public int order;

	public new string name;

	public int areaId;

	public bool controlByUnlockEffect;

	public const string PATH_AREABLOCKNODE = "UI/MapMask/MaskPrefab/pre_AreaMask.prefab";

	public const string PATH_AREABLOCKNODE_MINI = "UI/MapMask/MaskPrefab/pre_AreaMask_mini.prefab";

	private LImage imgNode_outline_1;

	private LImage imgNode_outline_2;

	private LImage imgNode_outline_3;

	private LMaskImage imgNode_mask;

	private LuaTable m_SceneStore = LuaShitManager.GetTable("L_SceneStore");

	public MapAreaMaskNode()
	{
	}

	public MapAreaMaskNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override void SetName(string name)
	{
	}

	public override string GetName()
	{
		return null;
	}

	public override int GetType()
	{
		return type;
	}

	public override void SetShow(bool canShow)
	{
		if (!controlByUnlockEffect && go != null)
		{
			go.transform.ActiveTrans(canShow);
		}
	}

	public bool IsAreaUnlocked()
	{
		isUnlock = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", id);
		return isUnlock;
	}

	public override void SetIsUnlock(bool isUnlock)
	{
		base.isUnlock = isUnlock;
	}

	public override void Generate(Transform parent, bool isMiniMap)
	{
		GenerateNode(parent, isMiniMap);
	}

	private void GenerateNode(Transform parent, bool isMiniMap = false)
	{
		controlByUnlockEffect = false;
		if (TryReuseExistingNode(parent, isMiniMap))
		{
			return;
		}
		string text = (isMiniMap ? "UI/MapMask/MaskPrefab/pre_AreaMask_mini.prefab" : "UI/MapMask/MaskPrefab/pre_AreaMask.prefab");
		go = loader.Spawn(text);
		if (go == null)
		{
			MJLog.LogError("[MapAreaMaskNode] GenerateNode failed! path={0}, type={1}, id={2}", text, type, id);
			return;
		}
		trans = go.GetComponent<RectTransform>();
		if (isMiniMap)
		{
			imgNode = go.GetComponent<LImage>();
		}
		else
		{
			imgNode_mask = go.GetComponent<LMaskImage>();
		}
		imgNode_outline_1 = trans.transform.Find("outline1").GetComponent<LImage>();
		imgNode_outline_2 = trans.transform.Find("outline2").GetComponent<LImage>();
		imgNode_outline_3 = trans.transform.Find("outline3").GetComponent<LImage>();
		trans.Reset(parent);
		trans.offsetMax = Vector2.zero;
		trans.offsetMin = Vector2.zero;
		trans.SetScale(1f, 1f, 1f);
		trans.localPosition = Vector3.zero;
		ApplyMaskVisual(isMiniMap);
	}

	private bool TryReuseExistingNode(Transform parent, bool isMiniMap)
	{
		if (go == null)
		{
			return false;
		}
		if (trans == null)
		{
			trans = go.GetComponent<RectTransform>();
		}
		if (trans == null)
		{
			go = null;
			return false;
		}
		if (isMiniMap)
		{
			if ((object)imgNode == null)
			{
				imgNode = go.GetComponent<LImage>();
			}
		}
		else if ((object)imgNode_mask == null)
		{
			imgNode_mask = go.GetComponent<LMaskImage>();
		}
		if ((object)imgNode_outline_1 == null)
		{
			imgNode_outline_1 = trans.transform.Find("outline1").GetComponent<LImage>();
		}
		if ((object)imgNode_outline_2 == null)
		{
			imgNode_outline_2 = trans.transform.Find("outline2").GetComponent<LImage>();
		}
		if ((object)imgNode_outline_3 == null)
		{
			imgNode_outline_3 = trans.transform.Find("outline3").GetComponent<LImage>();
		}
		trans.Reset(parent);
		trans.offsetMax = Vector2.zero;
		trans.offsetMin = Vector2.zero;
		trans.SetScale(1f, 1f, 1f);
		trans.localPosition = Vector3.zero;
		ApplyMaskVisual(isMiniMap);
		return true;
	}

	private void ApplyMaskVisual(bool isMiniMap)
	{
		if (!string.IsNullOrEmpty(iconPath))
		{
			if (isMiniMap)
			{
				imgNode?.LoadSprite(iconPath, isAtlas: false);
				LoadMaterial(needShow: false);
			}
			else
			{
				imgNode_mask?.LoadSprite(iconPath, isSpriteAtlas: false);
			}
			imgNode_outline_1?.LoadSprite(iconPath, isAtlas: false);
			imgNode_outline_2?.LoadSprite(iconPath, isAtlas: false);
			imgNode_outline_3?.LoadSprite(iconPath, isAtlas: false);
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		bool result = true;
		if (filterMarkId > 0 && !WorldAdapter.CheckConditionIsComplete(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId).unlockCondition, isGroup: true))
		{
			return false;
		}
		if (mapData.isBigMap)
		{
			TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(type);
			if (data != null)
			{
				IReadOnlyList<int> resizingShowList = data.ResizingShowList;
				int num = resizingShowList.get_Item(0) / 100;
				int num2 = resizingShowList.get_Item(1) / 100;
				float percent = mapData.GetPercent();
				result = (float)num <= percent && percent <= (float)num2;
			}
		}
		return result;
	}

	public override void RefreshLockState()
	{
		if (id != 0 && !(go == null))
		{
			bool flag = (isUnlock = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", id));
			if (!controlByUnlockEffect)
			{
				SetShow(!flag);
			}
		}
	}

	public void SetEffectStatus(bool show)
	{
		controlByUnlockEffect = show;
		if (!(go == null))
		{
			if (show)
			{
				go.transform.ActiveTrans(isActive: true);
			}
			else
			{
				RefreshLockState();
			}
		}
	}

	private void SetOutlineActive(bool active)
	{
		if (imgNode_outline_1 != null)
		{
			imgNode_outline_1.gameObject.SetActive(active);
		}
		if (imgNode_outline_2 != null)
		{
			imgNode_outline_2.gameObject.SetActive(active);
		}
		if (imgNode_outline_3 != null)
		{
			imgNode_outline_3.gameObject.SetActive(active);
		}
	}

	public override void RefreshState(MapBuilderData mapData)
	{
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
	}

	public override void SetSize(Vector2 size)
	{
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
	}

	public override void OnReset()
	{
		areaId = 0;
		imgNode_outline_1 = null;
		imgNode_outline_2 = null;
		imgNode_outline_3 = null;
		imgNode_mask = null;
		base.OnReset();
		go = null;
	}

	public override void UnLoadMaterial()
	{
		if (trans == null || go == null)
		{
			return;
		}
		try
		{
			if (imgNode_mask != null)
			{
				imgNode_mask.LoadSprite(string.Empty, isSpriteAtlas: false);
				imgNode_mask.assetOperation.Dispose();
			}
			LImage[] componentsInChildren = trans.GetComponentsInChildren<LImage>(includeInactive: true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!(componentsInChildren[i] == null))
				{
					if (componentsInChildren[i].sprite != null)
					{
						componentsInChildren[i].SetSprite(null);
					}
					MapNode.ReleaseMiniMapMaskMaterial(componentsInChildren[i]);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public override void OnDestroy()
	{
		UnLoadMaterial();
		m_Loader?.Recycle(go);
		go = null;
		trans = null;
		imgNode_outline_1 = null;
		imgNode_outline_2 = null;
		imgNode_outline_3 = null;
		imgNode_mask = null;
		base.OnDestroy();
	}
}
