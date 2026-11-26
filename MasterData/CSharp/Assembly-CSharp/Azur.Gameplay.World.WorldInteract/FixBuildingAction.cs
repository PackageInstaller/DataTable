using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class FixBuildingAction : WorldInteractActionBase
{
	private int m_Guid;

	private int m_EntityId;

	private int m_WorldMapId;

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
		m_WorldMapId = worldEntity.worldData.worldMapId;
		if (int.TryParse(Data.overrideParam.Split(',')[1], out m_Guid))
		{
			TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_Guid);
			if (data.id != 0)
			{
				m_BtnName = data.name;
				if (StoreManager.GetStore<HomeStore>().WorldCollectModule.OnIsHadCollectBuild(m_Guid))
				{
					Data.SetLangString(m_BtnName);
				}
				else
				{
					TDWords data2 = TDWordsTable.GetData("notice_interact_fixBuilding_02");
					if (!string.IsNullOrEmpty(data2.title))
					{
						Data.SetLangString(data2.words, m_BtnName);
					}
				}
			}
		}
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.RefreshInteract, OnRefreshInteract);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCollectBuildSync, OnRefreshInteract);
	}

	public override void OnUIBtnShow(bool canTrigger, WorldInteractData data)
	{
		if (StoreManager.GetStore<HomeStore>().WorldCollectModule.OnIsHadCollectBuild(m_Guid))
		{
			Data.SetLangString(m_BtnName);
			return;
		}
		TDWords data2 = TDWordsTable.GetData("notice_interact_fixBuilding_02");
		if (!string.IsNullOrEmpty(data2.title))
		{
			Data.SetLangString(data2.words, m_BtnName);
		}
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
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCollectBuildSync, OnRefreshInteract);
	}

	private void OnRefreshInteract(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (num == m_EntityId || num == m_WorldMapId)
		{
			Data.SetLangString(m_BtnName);
			AzurWorld.InteractMgr.SetWorldInteractUI(Data, bForceRefreshUI: true);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick && Host.GetWorldEntity() != null)
		{
			WildCollectionBuildingInfoOptions wildCollectionBuildingInfoOptions = ClassManager.Get<WildCollectionBuildingInfoOptions>();
			wildCollectionBuildingInfoOptions.wildCollectionGuid = m_Guid;
			UIManager.Open("pageWildCollectionBuildingInfo", wildCollectionBuildingInfoOptions);
		}
	}
}
