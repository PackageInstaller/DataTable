using Lens.Framework.Extension;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapSubTransferNode : MapNode
{
	private new int worldMapId;

	private new GameObject fx1;

	private new GameObject fx2;

	private bool _hasInitLockState;

	private LuaTable m_SceneStore = LuaShitManager.GetTable("L_SceneStore");

	private bool IsHasShowTips;

	private const string UnlockTipsPopupShownKey = "SubTransferUnlockTipsPopupShown";

	public MapSubTransferNode()
	{
	}

	public MapSubTransferNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override void SetWorldMapId(int worldMapId)
	{
		this.worldMapId = worldMapId;
	}

	public override int GetWorldMapId()
	{
		return worldMapId;
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		base.RefreshState(mapData);
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		bool flag = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", birthPosId);
		if (IsMiniMap && !flag)
		{
			return false;
		}
		if (!IsMiniMap && !flag && !AzurWorld.MapMgr.GetIsAreaTransferUnlock(sceneId, this))
		{
			return false;
		}
		return base.CheckShow(mapData);
	}

	public override void RefreshLockState()
	{
		if (birthPosId == 0)
		{
			return;
		}
		bool flag = isUnlock;
		bool flag2 = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", birthPosId);
		SetIsUnlock(flag2);
		if ((!flag & flag2) && !IsHasShowTips && !HasShownUnlockTipsPopup())
		{
			IsHasShowTips = true;
			MarkUnlockTipsPopupShown();
		}
		if (!IsMiniMap)
		{
			fx1 = trans?.Find("aniRoot/fx_csd_root")?.gameObject;
			fx2 = trans?.Find("aniRoot/nodeIcon/fx_csd_root")?.gameObject;
			if (fx1 != null)
			{
				fx1.SetActive(flag2);
			}
			if (fx2 != null)
			{
				fx2.SetActive(flag2);
			}
		}
	}

	public bool CheckShowWithFog(bool isFogUnlocked)
	{
		if (!isFogUnlocked)
		{
			return isUnlock;
		}
		return true;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (!(trans == null))
		{
			Vector3 vector = mapData.WorldToLocal(configPos);
			if (trans != null)
			{
				trans.SetAnchoredPosition(vector.x, vector.y);
				trans.SetScale(1f / mapData.imgScale, 1f / mapData.imgScale, 1f / mapData.imgScale);
			}
			RefreshState(mapData);
		}
	}

	private bool HasShownUnlockTipsPopup()
	{
		return PlayerPrefsUtility.GetInt(GetUnlockTipsPopupShownKey()) == 1;
	}

	private void MarkUnlockTipsPopupShown()
	{
		PlayerPrefsUtility.SetInt(GetUnlockTipsPopupShownKey(), 1);
		PlayerPrefsUtility.Save();
	}

	private string GetUnlockTipsPopupShownKey()
	{
		uint num = ((AzurWorld.playerMgr != null) ? AzurWorld.playerMgr.myPlayerId : 0u);
		return string.Format("{0}_{1}_{2}", num, id, "SubTransferUnlockTipsPopupShown");
	}

	public override void OnReset()
	{
		base.OnReset();
		IsHasShowTips = false;
	}
}
