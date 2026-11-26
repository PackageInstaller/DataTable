using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.World.Tools;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeBuildBlock : BaseHomeBlock
{
	private const string PreEditGridPath = "Program/Home/pre_edit_grid.prefab";

	private GOPool m_LightGridPool;

	private bool currShowLight;

	public HomeBuildBlock(int configID)
		: base(configID)
	{
	}

	public bool GetPetCanUse(uint gridId)
	{
		return AzurWorld.HomeMgr.BuildModule.OnCheckIsCanEditGrid(gridId);
	}

	public void SetEditBuild(BaseHomeBuild build, bool resetLastBuild = true)
	{
		AzurWorld.HomeMgr.BlockModule.SetEditBuild(build);
	}

	protected override void RefreshUsedGrid()
	{
		base.RefreshUsedGrid();
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.BuildGridUseChange);
	}

	public override int Init()
	{
		base.Init();
		AzurWorld.HomeMgr.BlockModule.InitDefaultEditBuild((uint)groupType, (uint)blockId);
		_InitGridUI();
		return RefreshBuildObjects(init: true);
	}

	public override void OnUpdate()
	{
		bool flag;
		bool isActive;
		if (AzurWorld.HomeMgr.focusBlock != 0)
		{
			flag = AzurWorld.HomeMgr.focusBlock == blockId;
			isActive = AzurWorld.HomeMgr.focusBlock == blockId;
		}
		else
		{
			bool flag2 = AzurWorld.HomeMgr.InteractModule.GetCurrentInteractBlockId() == blockId;
			bool showBlockLight = AzurWorld.HomeMgr.InteractModule.ShowBlockLight;
			flag = flag2 & showBlockLight;
			isActive = false;
		}
		if (currShowLight != flag && lightNodeAni != null)
		{
			currShowLight = flag;
			if (flag)
			{
				lightNodeAni.gameObject.SetActive(value: true);
			}
			lightNodeAni.Play(flag ? "anim_home_block_show" : "anim_home_block_hide");
		}
		if (editNode != null)
		{
			editNode.gameObject.ActiveTrans(isActive);
		}
		_DrawUseGrid();
	}

	private void _DrawUseGrid()
	{
	}

	public override void Dispose()
	{
		m_LightGridPool = null;
		base.Dispose();
	}

	public int RefreshBuildObjects(bool init = false)
	{
		RefreshUsedGrid();
		return 0;
	}

	public override int GetLoadCount()
	{
		return 0;
	}

	public bool IsBuildTypeExist(WorldMapBuildType type, int exceptGUID)
	{
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			if ((exceptGUID == 0 || buildData.Value.guid != exceptGUID) && buildData.Value.blockId == blockId && buildData.Value.GetBuildType() == type)
			{
				return true;
			}
		}
		return false;
	}

	private void _InitGridUI()
	{
		editNode.ClearChildren(isImmediate: false);
		RectTransform component = PrefabManager.Instance.Instantiate("Program/Home/pre_edit_grid.prefab", EAssetOperationModule.Home, editNode).GetComponent<RectTransform>();
		component.Reset();
		LInstancingImage component2 = component.GetComponent<LInstancingImage>();
		List<LUIInstanceData> list = ListPool2<LUIInstanceData>.Get();
		list.Clear();
		int num = Mathf.Min(BuildBlockLayer.StartPos.x, BuildBlockLayer.EndPos.x);
		int num2 = Mathf.Max(BuildBlockLayer.StartPos.x, BuildBlockLayer.EndPos.x);
		int num3 = Mathf.Min(BuildBlockLayer.StartPos.y, BuildBlockLayer.EndPos.y);
		int num4 = Mathf.Max(BuildBlockLayer.StartPos.y, BuildBlockLayer.EndPos.y);
		List<uint> list2 = ListPool2<uint>.Get();
		foreach (HomeBuildBlockConfig.GridInfo gridInfo in BuildBlockLayer.GridInfos)
		{
			uint item = HomeUtil.Pos2GridId(gridInfo.GridX, gridInfo.GridY);
			if (!list2.Contains(item))
			{
				list2.Add(item);
			}
		}
		for (int i = num; i <= num2 - 1; i++)
		{
			for (int j = num3; j <= num4 - 1; j++)
			{
				uint item2 = HomeUtil.Pos2GridId(i, j);
				if (!list2.Contains(item2))
				{
					Vector2 vector = new Vector2(i - num, j - num3);
					list.Add(new LUIInstanceData(vector));
				}
			}
		}
		ListPool2<uint>.Release(list2);
		component2.SetInstances(list);
		ListPool2<LUIInstanceData>.Release(list);
		lightNodeAni.GetComponent<RectTransform>().sizeDelta = new Vector2(num2 - num, num4 - num3);
	}

	public void FocusBuild(uint guid, out float dis, out Transform focusTrans, out Transform centerTrans, out Transform mainUIFocusTrans)
	{
		AzurWorld.HomeMgr.BuildModule.FocusBuild(guid, out dis, out focusTrans, out centerTrans, out mainUIFocusTrans);
	}

	public override void GetInteractGridIdWithPlayerInHomeBlockByOffset(float offset, out uint gridId)
	{
		GetPlayerRelativeGridPos(out var playerRelativeGridPos);
		if (playerRelativeGridPos.Equals(Vector2.negativeInfinity))
		{
			gridId = 0u;
			return;
		}
		uint num = 0u;
		if (offset != 0f)
		{
			uint rotId = (uint)((EntityManager.ControllingEntity.entity.transform.localEulerAngles.y - root.localEulerAngles.y + 45f) % 360f / 90f);
			num = HomeUtil.Pos2GridId(playerRelativeGridPos + HomeUtil.RotId2Vector2(rotId) * offset);
		}
		else
		{
			num = HomeUtil.Pos2GridId(playerRelativeGridPos);
		}
		if (HomeUtil.OnCheckGridPosIsInBlockArea(num, BuildBlockLayer.StartPos, BuildBlockLayer.EndPos))
		{
			gridId = HomeUtil.Pos2GridId(playerRelativeGridPos);
		}
		else
		{
			gridId = 0u;
		}
	}
}
