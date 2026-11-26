using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.World.WorldInteract;

public class WildBuffBuildingAction : WorldInteractActionBase
{
	private int m_Guid;

	private int m_EntityId;

	private LangString m_BtnName;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_BtnName = null;
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		m_EntityId = worldEntity.worldData.entityId;
		if (int.TryParse(Data.overrideParam.Split(',')[1], out m_Guid))
		{
			m_BtnName = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_Guid).name;
			int worldMapId = worldEntity.worldData.worldMapId;
			if (!(AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) is WildBuffBuilding wildBuffBuilding))
			{
				return;
			}
			if (wildBuffBuilding.OnIsHadBuild())
			{
				Data.SetLangString(m_BtnName);
			}
			else
			{
				TDWords data = TDWordsTable.GetData("notice_interact_fixBuilding_02");
				Data.SetLangString(data.words);
			}
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.RefreshInteract, OnRefreshInteract);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_BtnName = null;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.RefreshInteract, OnRefreshInteract);
	}

	private void OnRefreshInteract(EWorldEvent id, VarList args)
	{
		if (args.GetInt(0) == m_EntityId)
		{
			Data.SetLangString(m_BtnName);
			AzurWorld.InteractMgr.SetWorldInteractUI(Data, bForceRefreshUI: true);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		WildBuffBuilding wildBuffBuilding = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) as WildBuffBuilding;
		if (wildBuffBuilding == null)
		{
			return;
		}
		if (wildBuffBuilding.OnIsHadBuild())
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("worldMapId", worldMapId);
			UIManager.Open("pageWildBuffBuildUp", luaOptions);
			return;
		}
		TDHomeBuildingBuffWorld data = TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(wildBuffBuilding.OnGetBuffBuildId());
		if (data.id == 0)
		{
			return;
		}
		List<CellIconBag.CellIconBagParams> list = new List<CellIconBag.CellIconBagParams>();
		string[] array = data.material.Split('|');
		bool isEnoughItem = true;
		string[] array2 = array;
		foreach (string obj in array2)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams();
			string[] array3 = obj.Split('#');
			int itemType = int.Parse(array3[0]);
			int itemId = int.Parse(array3[1]);
			int num = int.Parse(array3[2]);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemId);
			bool flag = itemNumByItemId >= num;
			isEnoughItem &= flag;
			string arg = (flag ? "#ffffff" : "#ff7e6d");
			string itemNumTxt = $"<color={arg}>{itemNumByItemId}</color>/{num}";
			cellIconBagParams.itemType = itemType;
			cellIconBagParams.itemId = itemId;
			cellIconBagParams.itemNumTxt = itemNumTxt;
			list.Add(cellIconBagParams);
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_interact_fixBuilding_02");
		pageCommonTipParams.txtContent = string.Format(TDWordsTable.GetValue("notice_interact_fixBuilding_01"), data.name.value);
		pageCommonTipParams.itemList = list;
		pageCommonTipParams.confirmCallback = () =>
		{
			if (isEnoughItem)
			{
				wildBuffBuilding.OnReqCreatBuffBuild();
			}
			else
			{
				WorldAdapter.ShowFlyMsg("notice_common_notEnoughMaterial", isWordsKey: true);
			}
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}
}
