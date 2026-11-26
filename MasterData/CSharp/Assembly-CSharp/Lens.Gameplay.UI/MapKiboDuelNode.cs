using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class MapKiboDuelNode : MapNode
{
	private KiBoDuelStore PetDuelStore;

	private Transform reddotNormal;

	private bool levelClear;

	private bool isUnlockArea;

	public MapKiboDuelNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelNode.prefab";
	}

	public MapKiboDuelNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapKiboDuelNode.prefab";
	}

	public override void OnReset()
	{
		base.OnReset();
		PetDuelStore = null;
		levelClear = false;
		isUnlockArea = false;
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		Vector3 pos;
		if (base.CheckShow(mapData) && !CheckConditionAllFinished() && CheckAreaLevel())
		{
			return AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(sceneId, id, out pos);
		}
		return false;
	}

	private bool CheckAreaLevel()
	{
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		if (!isUnlockArea)
		{
			isUnlockArea = PetDuelStore.IsUnlockAreaLevel(param);
		}
		return isUnlockArea;
	}

	public override void AddClick(UnityAction callback)
	{
		if (btnNode == null)
		{
			return;
		}
		btnNode.onClick.RemoveAllListeners();
		btnNode.onClick.AddListener(() =>
		{
			if (callback != null)
			{
				callback();
			}
			ClearRedDot();
		});
	}

	public override void ClearRedDot()
	{
		LuaShitManager.L_ReddotManager.DoAction("clearNew", "KiboDuel_NPC_New_%s", param);
	}

	protected override void GenerateNode(Transform parent)
	{
		base.GenerateNode(parent);
		reddotNormal = trans.Find("aniRoot/reddotNormal");
		if (IsMiniMap)
		{
			reddotNormal.gameObject.SetActive(value: false);
		}
		else
		{
			LuaShitManager.L_ReddotManager.DoAction("registerReddot", reddotNormal, "KiboDuel_NPC_New_" + param);
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (!IsMiniMap)
		{
			LuaShitManager.L_ReddotManager.DoAction("clearNew", "KiboDuel_NPC_New_%s", param);
			LuaShitManager.L_ReddotManager.DoAction("unregisterReddotByKey", "KiboDuel_NPC_New_" + param);
		}
	}

	private bool CheckConditionAllFinished()
	{
		if (!StoreManager.GetStore<UnlockCSCacheStore>().GetIsUnlock(1010))
		{
			return true;
		}
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		if (!levelClear)
		{
			levelClear = PetDuelStore.GetIsSuccess(param);
		}
		return levelClear;
	}

	private bool CheckPosIsValid(Vector3 pos)
	{
		if (pos.x == 0f && pos.y == 0f && pos.z == 0f)
		{
			return false;
		}
		if (pos == Vector3.negativeInfinity)
		{
			return false;
		}
		return true;
	}

	private Vector3 GetNpcRealPosition()
	{
		AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(sceneId, id, out var pos);
		if (pos == Vector3.negativeInfinity)
		{
			return WorldHelper.GetWorldNpcBornPos(id, sceneId);
		}
		return pos;
	}

	public override Vector3 GetNodePos()
	{
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!CheckPosIsValid(npcRealPosition))
		{
			return configPos;
		}
		return npcRealPosition;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (trans == null || !trans.gameObject.activeSelf)
		{
			return;
		}
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (CheckPosIsValid(npcRealPosition))
		{
			configPos = npcRealPosition;
			if (!isShow)
			{
				SetShow(true);
			}
			Vector3 vector = mapData.WorldToLocal(npcRealPosition);
			trans.SetAnchoredPosition(vector.x, vector.y);
			float num = 1f / mapData.imgScale;
			trans.SetScale(num, num, num);
		}
	}

	public override void RefreshLockState()
	{
		SetIsUnlock(isUnlock: true);
	}
}
