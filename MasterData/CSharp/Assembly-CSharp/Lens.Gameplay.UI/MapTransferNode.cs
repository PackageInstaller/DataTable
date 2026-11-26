using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapTransferNode : MapNode
{
	private new int worldMapId;

	private new GameObject fx1;

	private new GameObject fx2;

	private LuaTable m_SceneStore = LuaShitManager.GetTable("L_SceneStore");

	public MapTransferNode()
	{
	}

	public MapTransferNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		base.RefreshState(mapData);
	}

	public override void SetWorldMapId(int worldMapId)
	{
		this.worldMapId = worldMapId;
	}

	public override int GetWorldMapId()
	{
		return worldMapId;
	}

	public override void RefreshLockState()
	{
		if (birthPosId == 0)
		{
			return;
		}
		bool active = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", birthPosId);
		SetIsUnlock(active);
		if (!IsMiniMap)
		{
			fx1 = trans.Find("aniRoot/fx_csd_root").gameObject;
			fx2 = trans.Find("aniRoot/nodeIcon/fx_csd_root").gameObject;
			if (fx1 != null)
			{
				fx1.SetActive(active);
			}
			if (fx2 != null)
			{
				fx2.SetActive(active);
			}
		}
	}
}
