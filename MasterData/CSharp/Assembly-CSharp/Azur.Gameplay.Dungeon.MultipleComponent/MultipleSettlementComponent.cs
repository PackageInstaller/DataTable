using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleSettlementComponent : IDungeonComponent, IClass
{
	private struct ServerStaminaBox
	{
		public int boxId;

		public int finishTime;
	}

	private List<ServerStaminaBox> m_WaitBoxList = new List<ServerStaminaBox>();

	private Dictionary<int, int> m_finishTimeDict = new Dictionary<int, int>();

	private List<ServerStaminaBox> m_BoxList = new List<ServerStaminaBox>();

	private DungeonRewardStore dungeonRewardStore;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int GetBoxId
	{
		get
		{
			if (m_BoxList.Count > 0)
			{
				return m_BoxList.get_Item(0).boxId;
			}
			return 0;
		}
	}

	public void OnReset()
	{
		Stop();
		dungeonRewardStore.Clear();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleSettlementComponent;
	}

	public void Init(IDungeonComponentData data)
	{
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChange);
		NetManager.AddListener(CSProtoIDType.CSProtoStaminaBoxSync, OnStaminaBoxSync);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestSettle);
		dungeonRewardStore = StoreManager.GetStore<DungeonRewardStore>();
		AzurWorld.DungeonMgr.ListenNetMsg(CSProtoIDType.CSProtoEntrustOverStarRewardSync, OnDungeonStarRewardsSync);
		StoreManager.GetStore<EntrustTaskNewStore>().MultiSettlement.Init();
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
		if (m_finishTimeDict.Count <= 0)
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, int> item in m_finishTimeDict)
		{
			if ((double)item.Value <= TimeUtility.NowServer)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			m_finishTimeDict.Remove(list.get_Item(i));
			DisappearStaminaBox(list.get_Item(i));
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	public void Stop()
	{
		foreach (KeyValuePair<int, int> item in m_finishTimeDict)
		{
			DisappearStaminaBox(item.Value);
		}
		m_finishTimeDict.Clear();
		m_WaitBoxList.Clear();
		m_BoxList.Clear();
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.BattleStateChange, OnBattleStateChange);
		NetManager.RemoveListener(CSProtoIDType.CSProtoStaminaBoxSync, OnStaminaBoxSync);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestSettle);
		AzurWorld.DungeonMgr.CancelNetMsg(CSProtoIDType.CSProtoEntrustOverStarRewardSync, OnDungeonStarRewardsSync);
		StoreManager.GetStore<EntrustTaskNewStore>().MultiSettlement.Release();
	}

	private void OnBattleStateChange(EBattleEvents battleEvent, VarList args)
	{
		if (args.GetInt(1) == 5)
		{
			CreateTreasureBox();
		}
	}

	private void CreateTreasureBox()
	{
		if (m_WaitBoxList.Count > 0)
		{
			for (int i = 0; i < m_WaitBoxList.Count; i++)
			{
				CreateStaminaBox(m_WaitBoxList.get_Item(i));
			}
			m_WaitBoxList.Clear();
		}
	}

	private bool CheckIsBattle()
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			return true;
		}
		return false;
	}

	private void OnStaminaBoxSync(int errorCode, object msgData)
	{
		m_WaitBoxList.Clear();
		if (!(msgData is SCStaminaBoxSync sCStaminaBoxSync))
		{
			return;
		}
		for (int i = 0; i < sCStaminaBoxSync.boxes.Count; i++)
		{
			ServerStaminaBox serverStaminaBox = new ServerStaminaBox
			{
				boxId = (int)sCStaminaBoxSync.boxes.get_Item(i).boxId,
				finishTime = (int)sCStaminaBoxSync.boxes.get_Item(i).finishTime
			};
			if (CheckIsBattle())
			{
				m_WaitBoxList.Add(serverStaminaBox);
			}
			else
			{
				CreateStaminaBox(serverStaminaBox);
			}
		}
	}

	private bool CreateStaminaBox(ServerStaminaBox box)
	{
		return false;
	}

	private void DisappearStaminaBox(int boxId)
	{
		m_finishTimeDict.Remove(boxId);
		for (int num = m_BoxList.Count - 1; num >= 0; num--)
		{
			if (m_BoxList.get_Item(num).boxId == boxId)
			{
				m_BoxList.RemoveAt(num);
			}
		}
		TDStaminaChestDrop data = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(boxId);
		if (data != null)
		{
			int worldmapid = data.worldmapid;
			AzurWorld.service.map.MarkObjectActiveState(worldmapid, isActive: false);
		}
	}

	private bool CheckIsInStaminaBox(TDStaminaChestDrop boxConfig, int finishTime, int durationTime)
	{
		if (boxConfig.worldmapcityid != AzurWorld.Instance.CurWorldId)
		{
			MJLog.LogError("创建的宝箱的场景：{0}和当前场景{1}不一致", boxConfig.worldmapcityid, AzurWorld.Instance.CurWorldId, ELogModule.Dungeon);
			return false;
		}
		if (finishTime <= 0)
		{
			MJLog.LogError("宝箱的结束时间小于0", ELogModule.Dungeon);
			return false;
		}
		if ((double)(finishTime + durationTime) > TimeUtility.NowServer)
		{
			return true;
		}
		MJLog.LogError("宝箱已过期", ELogModule.Dungeon);
		return false;
	}

	private void OnDungeonEntrustChestSettle(EWorldEvent id, VarList args)
	{
		if (AzurWorld.MultipleDungeonMgr.CheckIsMaterialDungeon())
		{
			return;
		}
		int num = 0;
		for (object obj = args.GetObject(num); obj != null; obj = args.GetObject(num))
		{
			if (obj is Rewards rewards)
			{
				dungeonRewardStore.HandleReceiveReward(rewards, isExtra: false);
			}
			else if (obj is LuaTable luaRewards)
			{
				dungeonRewardStore.HandleReceiveLuaReward(luaRewards, isExtra: false);
			}
			else if (obj is List<Protocal.Cs.CommonItem> commonItems)
			{
				dungeonRewardStore.HandleReceiveRewards(commonItems, isExtra: false);
			}
			num++;
		}
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.OpenChest, EInputMapType.MainInputMap);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		ShowSettlement();
	}

	public void ShowSettlement()
	{
		if (UIManager.IsPageOpeningOrOpened("PageMultiSettlement"))
		{
			return;
		}
		EUIStatus pageStatus = UIManager.GetPageStatus("PageMultiSettlement");
		if (pageStatus != EUIStatus.Hide && pageStatus != EUIStatus.ReqClose)
		{
			PageEntrustDungeonSettlementParams pageEntrustDungeonSettlementParams = ClassManager.Get<PageEntrustDungeonSettlementParams>();
			pageEntrustDungeonSettlementParams.OnReset();
			if (dungeonRewardStore != null)
			{
				pageEntrustDungeonSettlementParams.Populate(dungeonRewardStore);
			}
			UIManager.Open("PageMultiSettlement", pageEntrustDungeonSettlementParams);
		}
	}

	private void OnDungeonStarRewardsSync(int errorCode, object msgData)
	{
		if (msgData is OverStarRewardSync overStarRewardSync)
		{
			dungeonRewardStore.HandleReceiveEntrustRewards(overStarRewardSync);
		}
	}
}
