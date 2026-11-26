using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeBuildingCropAction : WorldInteractActionBase
{
	private int m_buildingGuid;

	private BaseHomeBuild m_baseHomeBuild;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		List<int> list = new List<int>();
		interact.Data.overrideParam.ToListInt(list);
		m_buildingGuid = list.get_Item(0);
		if (m_buildingGuid <= 0)
		{
			MJLog.LogError("{0} InitAction m_buildingGuid <= 0", GetType(), ELogModule.Home);
			return;
		}
		m_baseHomeBuild = AzurWorld.HomeMgr.GetHomeBuild((uint)m_buildingGuid);
		if (m_baseHomeBuild == null)
		{
			MJLog.LogError("{0} InitAction m_buildingGuid:{1} m_baseHomeBuild == null", GetType(), m_buildingGuid, ELogModule.Home);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			OnClickBtn();
		}
	}

	private void OnClickBtn()
	{
		if (m_buildingGuid <= 0 || m_baseHomeBuild == null)
		{
			MJLog.LogError("{0} OnClickBtn, m_buildingGuid <= 0 || m_baseHomeBuild == null", GetType(), ELogModule.Home);
			return;
		}
		int selectSeedItemId = (int)AzurWorld.HomeMgr.InteractModule.selectSeedItemId;
		int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", 3, selectSeedItemId);
		if (selectSeedItemId == 0 || num == 0)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_interactiveManager_05"));
			return;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(selectSeedItemId);
		if (data == null)
		{
			MJLog.LogError("{0} OnClickBtn, selectSeedItemId没有common_item配置", GetType(), ELogModule.Home);
			return;
		}
		TDHomeSeeds data2 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(data.subId);
		if (data2 == null)
		{
			MJLog.LogError("{0} OnClickBtn, selectSeedItemId对应的homeSeedsId没有home_seeds配置", GetType(), ELogModule.Home);
			return;
		}
		string cropUnlockCondition = data2.cropUnlockCondition;
		if (!WorldAdapter.CheckConditionIsComplete(cropUnlockCondition, isGroup: true))
		{
			WorldAdapter.ShowFlyMsg(WorldAdapter.GetConditionTipDesc(cropUnlockCondition, isGroup: true));
		}
		else if (!(m_baseHomeBuild is HomeCropBuild homeCropBuild))
		{
			MJLog.LogError("{0} OnClickBtn, m_baseHomeBuild is not HomeCropBuild", GetType(), ELogModule.Home);
		}
		else if (!AzurWorld.HomeMgr.InteractModule.isNxNFarmLandConditionMet)
		{
			ShowCanNotPlantTip(data2);
		}
		else
		{
			homeCropBuild.InvokePlant((uint)selectSeedItemId);
		}
	}

	private void ShowCanNotPlantTip(TDHomeSeeds tdHomeSeeds)
	{
		if (AzurWorld.HomeMgr.InteractModule.nxnFarmLandConditionNotMetReason == HomeModule_Interact.ENxNFarmLandConditionNotMetReason.NxNFarmlandInvalid)
		{
			ShowNxNFarmlandNotInvalidTip(tdHomeSeeds);
		}
		else
		{
			ShowHasPlantTip();
		}
	}

	private void ShowNxNFarmlandNotInvalidTip(TDHomeSeeds tdHomeSeeds)
	{
		List<int> fieldType = tdHomeSeeds.fieldType;
		string text = "";
		for (int i = 0; i < fieldType.Count; i++)
		{
			int homeBuildingId = TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetData(fieldType.get_Item(i)).homeBuildingId;
			if (!string.IsNullOrEmpty(text))
			{
				text += ", ";
			}
			text += TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(homeBuildingId).name;
		}
		List<int> homeItemSize = tdHomeSeeds.homeItemSize;
		int arg = homeItemSize.get_Item(0) / 2;
		int arg2 = homeItemSize.get_Item(1) / 2;
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_home_farmland_nxncondition_notmet", arg, arg2, text));
	}

	private void ShowHasPlantTip()
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_crop_2"));
	}
}
