using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class BattlePvpbrawlPlayerInfoPanelController : APanelController
{
	protected struct PlayerSortInfo
	{
		public uint playerEntityId;

		public int index;

		public uint groupId;
	}

	private struct ARAMTeamData
	{
		public uint turret;

		public uint smallDragon;

		public uint bigDragon;
	}

	private MonoBattlePvpbrawlPlayerInfoPanelController monoData;

	private List<PVPDataStatKDAItem> list_leftPlayerItem = new List<PVPDataStatKDAItem>();

	private List<PVPDataStatKDAItem> list_rightPlayerItem = new List<PVPDataStatKDAItem>();

	private bool showAram;

	private bool showPayload;

	private bool showRoundScore;

	private int _leftKillNum = -1;

	private int _rightKillNum = -1;

	private int _leftGoldNum;

	private int _rightGoldNum;

	private int _leftMoveDis_Head;

	private int _leftMoveDis_Tail;

	private int _rightMoveDis_Head;

	private int _rightMoveDis_Tail;

	private GameStateComponent _gameStateComp;

	private PayloadGameModeComponent _payloadGameModeComp;

	private ARAMGameModeComponent _aramGameModeComp;

	private int playerIdx;

	[DontSerialize]
	public List<PVPDataStatKDAItem> _listPlayerInfo = new List<PVPDataStatKDAItem>(10);

	private uint m_playerGroup;

	private ARAMTeamData _leftTeamARAMdata;

	private ARAMTeamData _rightTeamARAMdata;

	private Callback<uint> _OnPlayerCreate;

	private Callback<uint> _OnPlayerRemove;

	private Callback _OnDisConnect;

	private uint m_PlayerGroup
	{
		get
		{
			if (m_playerGroup == 0)
			{
				World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
				if (world != null)
				{
					if (world.IsOBMode)
					{
						return 0u;
					}
					Entity? entity = PawnUtil.LocalPlayerEntity(world);
					m_playerGroup = ((entity != null) ? new uint?(entity.GetComponent<PlayerPropertyAvartarComponent>().GroupId) : ((uint?)null)).Value;
				}
			}
			return m_playerGroup;
		}
	}

	private uint m_enemyGroup
	{
		get
		{
			if (m_PlayerGroup != 1)
			{
				return 1u;
			}
			return 2u;
		}
	}

	protected override void OnOpen()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<RoleStatisticDataC2SReliableMsg>.Index) is RoleStatisticDataC2SReliableMsg eventObj)
		{
			ReliableEventUtil.ClientSendReliableEvent(world, eventObj);
		}
		_listPlayerInfo.Clear();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			IMessageSystem messageService = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetMessageService();
			messageService.AddListenerCB(7000u, _OnPlayerCreate);
			messageService.AddListenerCB(7001u, _OnPlayerRemove);
			messageService?.AddListenerCB(9990u, _OnDisConnect);
			Entity[] allPlayerEntity = GetAllPlayerEntity(world);
			InGameCreatePlayerData(allPlayerEntity);
			AddUpdate(2);
		}
		else if (Data is BattlePvpbrawlParamData battlePvpbrawlParamData)
		{
			LobbyRefresh(battlePvpbrawlParamData.roomSet);
		}
	}

	private void OnDisConnect()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("BattlePvpbrawlPlayerInfoPanelController");
	}

	protected override void OnClose()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			IMessageSystem messageService = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetMessageService();
			messageService.RemoveListenerCB(7000u, _OnPlayerCreate);
			messageService.RemoveListenerCB(7001u, _OnPlayerRemove);
			messageService.RemoveListenerCB(9990u, _OnDisConnect);
			RemoveUpdate();
		}
		_listPlayerInfo.Clear();
	}

	protected override void OnShow()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		_gameStateComp = world.GetSingletonComponent<GameStateComponent>();
		showAram = GameModeUtils.IsARAMorARAMRankMode(world);
		showPayload = GameModeUtils.IsPayloadMode(world);
		showRoundScore = _gameStateComp.NumVictoryRounds > 1;
		UIUtils.SetActive(monoData.goAramLayoutL, showAram);
		UIUtils.SetActive(monoData.goAramLayoutR, showAram);
		UIUtils.SetActive(monoData.layoutTotalL.gameObject, !showAram);
		UIUtils.SetActive(monoData.layoutTotalR.gameObject, !showAram);
		UIUtils.SetActive(monoData.goLeftMove, showPayload);
		UIUtils.SetActive(monoData.goRightMove, showPayload);
		UIUtils.SetActive(monoData.goScore1, showRoundScore);
		UIUtils.SetActive(monoData.goScore2, showRoundScore);
		if (!showAram)
		{
			monoData.layoutTotalL.RefreshLayout();
			monoData.layoutTotalR.RefreshLayout();
		}
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (_listPlayerInfo != null)
		{
			foreach (PVPDataStatKDAItem item in _listPlayerInfo)
			{
				item.InGameRefresh();
				if (item.groupId == m_PlayerGroup)
				{
					num += item.Kill;
					num3 += item.Gold;
				}
				else if (item.groupId == m_enemyGroup)
				{
					num2 += item.Kill;
					num4 += item.Gold;
				}
			}
		}
		if (num != _leftKillNum)
		{
			_leftKillNum = num;
			monoData.txtLeftNum.SetText(LongToStringCache.ToStringCached(num));
		}
		if (_rightKillNum != num2)
		{
			_rightKillNum = num2;
			monoData.txtRightNum.SetText(LongToStringCache.ToStringCached(num2));
		}
		if (showAram)
		{
			RefreshAramData(m_PlayerGroup);
		}
		if (showPayload)
		{
			RefreshPayloadData(m_PlayerGroup);
		}
		if (showRoundScore)
		{
			RefreshRoundScoreData(m_PlayerGroup);
		}
	}

	private void OnPlayerCreate(uint playerEntityId)
	{
		CreatePlayerData(playerEntityId);
	}

	private void OnPlayerRemove(uint playerEntityId)
	{
		uint num = 0u;
		PVPDataStatKDAItem pVPDataStatKDAItem = null;
		for (int i = 0; i < _listPlayerInfo.Count; i++)
		{
			if (num != 0 && num == _listPlayerInfo.get_Item(i).groupId)
			{
				pVPDataStatKDAItem.InGameCreate(_listPlayerInfo.get_Item(i).playerEntityID, num);
				pVPDataStatKDAItem = _listPlayerInfo.get_Item(i);
			}
			else if (_listPlayerInfo.get_Item(i).playerEntityID == playerEntityId)
			{
				pVPDataStatKDAItem = _listPlayerInfo.get_Item(i);
				num = _listPlayerInfo.get_Item(i).groupId;
			}
		}
		pVPDataStatKDAItem.InGameRemove();
	}

	private void CreatePlayerData(uint playerEntityId)
	{
		Entity entity = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(playerEntityId);
		CreatePlayerItem(entity);
	}

	private void InGameCreatePlayerData(Entity[] allPlayerEntity)
	{
		_listPlayerInfo.Clear();
		List<PlayerSortInfo> list = CollectionPool<List<PlayerSortInfo>, PlayerSortInfo>.Get();
		foreach (Entity entity in allPlayerEntity)
		{
			PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
			if (component == null)
			{
				return;
			}
			list.Add(new PlayerSortInfo
			{
				playerEntityId = entity.ID,
				index = (int)component.PlayerIndex,
				groupId = ((component.GroupId != m_PlayerGroup) ? component.GroupId : 0u)
			});
		}
		list.Sort(SortByIndex);
		int num = 0;
		int num2 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			PVPDataStatKDAItem pVPDataStatKDAItem = null;
			if (list.get_Item(j).groupId == 0)
			{
				pVPDataStatKDAItem = list_leftPlayerItem.get_Item(num++);
				pVPDataStatKDAItem.InGameCreate(list.get_Item(j).playerEntityId, m_PlayerGroup);
			}
			else
			{
				pVPDataStatKDAItem = list_rightPlayerItem.get_Item(num2++);
				pVPDataStatKDAItem.InGameCreate(list.get_Item(j).playerEntityId, list.get_Item(j).groupId);
			}
			UIUtils.SetActive(pVPDataStatKDAItem.gameObject, flag: true);
			_listPlayerInfo.Add(pVPDataStatKDAItem);
		}
		if (list_leftPlayerItem.Count > num)
		{
			for (int k = num; k < list_leftPlayerItem.Count; k++)
			{
				UIUtils.SetActive(list_leftPlayerItem.get_Item(k).gameObject, flag: false);
				list_leftPlayerItem.get_Item(k).InGameRemove();
			}
		}
		if (list_rightPlayerItem.Count > num2)
		{
			for (int l = num2; l < list_rightPlayerItem.Count; l++)
			{
				UIUtils.SetActive(list_rightPlayerItem.get_Item(l).gameObject, flag: false);
				list_rightPlayerItem.get_Item(l).InGameRemove();
			}
		}
	}

	private void CreatePlayerItem(Entity playerEntity)
	{
		PlayerPropertyAvartarComponent component = playerEntity.GetComponent<PlayerPropertyAvartarComponent, Game>();
		if (component == null)
		{
			return;
		}
		PVPDataStatKDAItem pVPDataStatKDAItem = null;
		if (component.GroupId == m_playerGroup)
		{
			for (int i = 0; i < list_leftPlayerItem.Count; i++)
			{
				if (list_leftPlayerItem.get_Item(i).playerEntityID == 0)
				{
					pVPDataStatKDAItem = list_leftPlayerItem.get_Item(i);
					break;
				}
			}
		}
		else
		{
			for (int j = 0; j < list_rightPlayerItem.Count; j++)
			{
				if (list_rightPlayerItem.get_Item(j).playerEntityID == 0)
				{
					pVPDataStatKDAItem = list_rightPlayerItem.get_Item(j);
					break;
				}
			}
		}
		if (pVPDataStatKDAItem != null)
		{
			UIUtils.SetActive(pVPDataStatKDAItem.gameObject, flag: true);
			pVPDataStatKDAItem.InGameCreate(playerEntity.ID, component.GroupId);
		}
	}

	private int SortByIndex(PlayerSortInfo x, PlayerSortInfo y)
	{
		if (x.groupId != y.groupId)
		{
			if (x.groupId != 0)
			{
				return 1;
			}
			return -1;
		}
		return x.index - y.index;
	}

	private Entity[] GetAllPlayerEntity(World world)
	{
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		return world?.GetContexts()?.GetContext<Game>()?.GetEntities(allPawnNotOBMatcher);
	}

	private void LobbyRefresh(RoomSettlement roomSet)
	{
		if (roomSet == null)
		{
			return;
		}
		long num = 0L;
		long num2 = 0L;
		foreach (UserSettleShowInfo settleShowUser in roomSet.SettleShowUsers)
		{
			PVPDataStatKDAItem pVPDataStatKDAItem = null;
			if ((long)settleShowUser.Camp == 1)
			{
				pVPDataStatKDAItem = monoData.listPlayerLeft.AddListItem().GetComponent<PVPDataStatKDAItem>();
				if (settleShowUser.UserSettlement.UserStatistic.TryGetValue(0, out var value))
				{
					num += value;
				}
			}
			else if ((long)settleShowUser.Camp == 2)
			{
				pVPDataStatKDAItem = monoData.listPlayerRight.AddListItem().GetComponent<PVPDataStatKDAItem>();
				if (settleShowUser.UserSettlement.UserStatistic.TryGetValue(0, out var value2))
				{
					num2 += value2;
				}
			}
			if (pVPDataStatKDAItem != null)
			{
				pVPDataStatKDAItem.LobbyCreate(settleShowUser);
				_listPlayerInfo.Add(pVPDataStatKDAItem);
			}
		}
		monoData.txtLeftNum.SetText(LongToStringCache.ToStringCached(num));
		monoData.txtRightNum.SetText(LongToStringCache.ToStringCached(num2));
	}

	public void RefreshAramData(uint localGroupId)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		_aramGameModeComp = world.GetSingletonComponent<ARAMGameModeComponent>(createNew: false);
		if (_aramGameModeComp != null)
		{
			ARAMTeamData leftTeamARAMdata;
			ARAMTeamData rightTeamARAMdata;
			if (localGroupId == 1)
			{
				leftTeamARAMdata = new ARAMTeamData
				{
					turret = _aramGameModeComp.TeamStatisDatas.get_Item(0).KillTurret,
					smallDragon = _aramGameModeComp.LineLvUpCount_1,
					bigDragon = _aramGameModeComp.LineBuffAddCount_1
				};
				rightTeamARAMdata = new ARAMTeamData
				{
					turret = _aramGameModeComp.TeamStatisDatas.get_Item(1).KillTurret,
					smallDragon = _aramGameModeComp.LineLvUpCount_2,
					bigDragon = _aramGameModeComp.LineBuffAddCount_2
				};
			}
			else
			{
				rightTeamARAMdata = new ARAMTeamData
				{
					turret = _aramGameModeComp.TeamStatisDatas.get_Item(0).KillTurret,
					smallDragon = _aramGameModeComp.LineLvUpCount_1,
					bigDragon = _aramGameModeComp.LineBuffAddCount_1
				};
				leftTeamARAMdata = new ARAMTeamData
				{
					turret = _aramGameModeComp.TeamStatisDatas.get_Item(1).KillTurret,
					smallDragon = _aramGameModeComp.LineLvUpCount_2,
					bigDragon = _aramGameModeComp.LineBuffAddCount_2
				};
			}
			if (leftTeamARAMdata.turret != _leftTeamARAMdata.turret)
			{
				monoData.txtTurretL.SetText(IntToStringCache.ToStringCached((int)leftTeamARAMdata.turret));
			}
			if (leftTeamARAMdata.smallDragon != _leftTeamARAMdata.smallDragon)
			{
				monoData.txtDragonLittleL.SetText(IntToStringCache.ToStringCached((int)leftTeamARAMdata.smallDragon));
			}
			if (leftTeamARAMdata.bigDragon != _leftTeamARAMdata.bigDragon)
			{
				monoData.txtDragonBigL.SetText(IntToStringCache.ToStringCached((int)leftTeamARAMdata.bigDragon));
			}
			if (rightTeamARAMdata.turret != _rightTeamARAMdata.turret)
			{
				monoData.txtTurretR.SetText(IntToStringCache.ToStringCached((int)rightTeamARAMdata.turret));
			}
			if (rightTeamARAMdata.smallDragon != _rightTeamARAMdata.smallDragon)
			{
				monoData.txtDragonLittleR.SetText(IntToStringCache.ToStringCached((int)rightTeamARAMdata.smallDragon));
			}
			if (rightTeamARAMdata.bigDragon != _rightTeamARAMdata.bigDragon)
			{
				monoData.txtDragonBigR.SetText(IntToStringCache.ToStringCached((int)rightTeamARAMdata.bigDragon));
			}
			_leftTeamARAMdata = leftTeamARAMdata;
			_rightTeamARAMdata = rightTeamARAMdata;
		}
	}

	public void RefreshPayloadData(uint localGroupId)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (_payloadGameModeComp == null)
		{
			_payloadGameModeComp = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
			if (_payloadGameModeComp == null)
			{
				return;
			}
		}
		float moveDis = _payloadGameModeComp.GetMoveDis(world, localGroupId);
		if (moveDis > 0f)
		{
			int num = (int)(moveDis * 100f);
			int num2 = num / 100;
			int num3 = num % 100;
			if (_leftMoveDis_Head != num2)
			{
				_leftMoveDis_Head = num2;
				monoData.txtLeftDisHead.SetText(IntToStringCache.ToStringCached(_leftMoveDis_Head));
			}
			if (_leftMoveDis_Tail != num3)
			{
				_leftMoveDis_Tail = num3;
				if (_leftMoveDis_Tail > 0)
				{
					monoData.txtLeftDisTail.SetText(IntToStringCache.ToD2StringCached(_leftMoveDis_Tail));
				}
				else
				{
					monoData.txtLeftDisTail.SetText(IntToStringCache.ToD2StringCached(0));
				}
			}
		}
		uint teamGroupId = 1u;
		if (localGroupId == 1)
		{
			teamGroupId = 2u;
		}
		float moveDis2 = _payloadGameModeComp.GetMoveDis(world, teamGroupId);
		if (!(moveDis2 > 0f))
		{
			return;
		}
		int num4 = (int)(moveDis2 * 100f);
		int num5 = num4 / 100;
		int num6 = num4 % 100;
		if (_rightMoveDis_Head != num5)
		{
			_rightMoveDis_Head = num5;
			monoData.txtRightDisHead.SetText(IntToStringCache.ToStringCached(_rightMoveDis_Head));
		}
		if (_rightMoveDis_Tail != num6)
		{
			_rightMoveDis_Tail = num6;
			if (_rightMoveDis_Tail > 0)
			{
				monoData.txtRightDisTail.SetText(IntToStringCache.ToD2StringCached(_rightMoveDis_Tail));
			}
			else
			{
				monoData.txtRightDisTail.SetText(IntToStringCache.ToD2StringCached(0));
			}
		}
	}

	public void RefreshRoundScoreData(uint localGroupId)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (_gameStateComp == null)
		{
			_gameStateComp = world.GetSingletonComponent<GameStateComponent>(createNew: false);
			if (_gameStateComp == null)
			{
				return;
			}
		}
		int num = (int)(localGroupId - 1);
		if (_gameStateComp.VictoryRoundsCountList.Count > num)
		{
			string text = IntToStringCache.ToStringCached(_gameStateComp.VictoryRoundsCountList.get_Item(num));
			monoData.txtScore1.SetText(text);
		}
		else
		{
			monoData.txtScore1.SetText(IntToStringCache.ToStringCached(0));
		}
		int num2 = ((num == 0) ? 1 : 0);
		if (_gameStateComp.VictoryRoundsCountList.Count > num2)
		{
			string text2 = IntToStringCache.ToStringCached(_gameStateComp.VictoryRoundsCountList.get_Item(num2));
			monoData.txtScore2.SetText(text2);
		}
		else
		{
			monoData.txtScore2.SetText(IntToStringCache.ToStringCached(0));
		}
	}

	private void OnBtnCloseClick()
	{
		CloseRequest(this);
	}

	private void OnBtnReportClick()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattlePvpbrawlPlayerInfoPanelController>();
		}
		_OnPlayerCreate = OnPlayerCreate;
		_OnPlayerRemove = OnPlayerRemove;
		_OnDisConnect = OnDisConnect;
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}

	protected override void OnInit()
	{
		list_leftPlayerItem.Clear();
		list_rightPlayerItem.Clear();
		GameObject[] allPreloadedItems = monoData.listPlayerLeft.GetAllPreloadedItems();
		GameObject[] allPreloadedItems2 = monoData.listPlayerRight.GetAllPreloadedItems();
		for (int i = 0; i < allPreloadedItems.Length; i++)
		{
			list_leftPlayerItem.Add(allPreloadedItems[i].GetComponent<PVPDataStatKDAItem>());
		}
		for (int j = 0; j < allPreloadedItems2.Length; j++)
		{
			list_rightPlayerItem.Add(allPreloadedItems2[j].GetComponent<PVPDataStatKDAItem>());
		}
	}
}
