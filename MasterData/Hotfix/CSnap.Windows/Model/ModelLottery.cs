#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelLottery : ModelBase
{
	private HashSet<int> _openLottery = new HashSet<int>();

	private HashSet<int> _closeLottery = new HashSet<int>();

	private Dictionary<int, HashSet<int>> _userLotteryData = new Dictionary<int, HashSet<int>>();

	private HashSet<int> _firstDrawLottery = new HashSet<int>();

	private HashSet<int> _firstGiftLotteryGrp = new HashSet<int>();

	private HashSet<int> _showedNewDotList = new HashSet<int>();

	private HashSet<int> _mainRewardGetList = new HashSet<int>();

	private HashSet<int> _collectRewartGetList = new HashSet<int>();

	private HashSet<int> _showedCollectNewDotList = new HashSet<int>();

	private Dictionary<int, UserLotteryTable> _allDataDic = new Dictionary<int, UserLotteryTable>();

	private Dictionary<int, List<int>> _allGetStagetDic = new Dictionary<int, List<int>>();

	private Dictionary<int, int> _lotteryCostDic = new Dictionary<int, int>();

	private bool isPlayShow;

	private Dictionary<int, List<List<int>>> reciveDic = new Dictionary<int, List<List<int>>>();

	private char separator = ',';

	private const int funcId = 2200;

	private int showLotteryID;

	private List<int> lotteryRewardList;

	private Dictionary<uint, long> convertDic = new Dictionary<uint, long>();

	protected override void Ctor()
	{
		base.Ctor();
		BindServerMessage(typeof(SC_NotifyAllLotteryTable), On_SC_NotifyAllLotteryTable);
		BindServerMessage(typeof(SC_DrawLotteryTable), On_SC_DrawLotteryTable);
		BindServerMessage(typeof(SC_CloseLotteryTable), On_SC_CloseLotteryTable);
		BindServerMessage(typeof(SC_ResetLotteryTable), On_SC_ResetLotteryTable);
		BindServerMessage(typeof(SC_CollectLotteryTableReward), On_SC_CollectLotteryTableReward);
		BindServerMessage(typeof(SC_ProgressLotteryTableReward), On_SC_ProgressLotteryTableReward);
	}

	protected override void Dtor()
	{
		base.Dtor();
		_allGetStagetDic.Clear();
		_lotteryCostDic.Clear();
		isPlayShow = false;
	}

	protected override void OnReset()
	{
		isPlayShow = false;
		ClearInfo();
	}

	private void SetUserLotteryData(int id, int index)
	{
		if (!_userLotteryData.ContainsKey(id))
		{
			_userLotteryData.Add(id, new HashSet<int>());
		}
		if (!_userLotteryData.get_Item(id).Contains(index))
		{
			_userLotteryData.get_Item(id).Add(index);
		}
	}

	public int GetRedDot()
	{
		RrefashNewDotList();
		foreach (int item in _openLottery)
		{
			if (!_showedNewDotList.Contains(item))
			{
				return 1;
			}
			if (IsFirstFreeDraw(item))
			{
				return 1;
			}
		}
		return 0;
	}

	public int GetRedDot(int id)
	{
		RrefashNewDotList();
		if (_showedNewDotList.Contains(id))
		{
			return 0;
		}
		return 1;
	}

	public void RefreshCollectRewardRedDot()
	{
		if (string.IsNullOrEmpty(ModelFacade4All.GetModel<ModelPlayer>().RoleName))
		{
			PlayerPrefsManager.SetString("LotteryNewLookCollcet", string.Empty);
		}
		string[] source = PlayerPrefsManager.GetString("LotteryNewLookCollcet", string.Empty).Split(separator);
		source.ToHashSet();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			int id = data.Id;
			if (_showedCollectNewDotList.Contains(id) || source.Contains(id.ToString()))
			{
				hashSet2.Add(id);
			}
			else if (_openLottery.Contains(id))
			{
				hashSet.Add(id);
			}
		}
		string value = string.Join(separator, hashSet2.Select((int i) => i.ToString()));
		PlayerPrefsManager.SetString("LotteryNewLookCollcet", value);
		_showedCollectNewDotList = hashSet2;
	}

	public int GetCollcectRewardDotCount(int id)
	{
		RefreshCollectRewardRedDot();
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(id);
		if (lotteryCollectReward == null)
		{
			return 0;
		}
		foreach (int targetId in lotteryCollectReward.TargetIdList)
		{
			if (!CheckLotteryIsOpen(targetId))
			{
				return 0;
			}
		}
		if (_showedCollectNewDotList.Contains(id))
		{
			return 0;
		}
		return 1;
	}

	public void SetCollectRewardDotCount(int id)
	{
		if (!_showedCollectNewDotList.Contains(id))
		{
			_showedCollectNewDotList.Add(id);
			RefreshCollectRewardRedDot();
		}
	}

	public void SetNewDot(int id)
	{
		if (!_showedNewDotList.Contains(id))
		{
			_showedNewDotList.Add(id);
			RrefashNewDotList();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.Lottery);
		}
	}

	private void RrefashNewDotList()
	{
		string[] source = PlayerPrefsManager.GetString("LotteryNewLook", string.Empty).Split(separator);
		source.ToHashSet();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (LotteryTable data in PbConfigManager.GetTables().TbLotteryTable.DataList)
		{
			int iD = data.ID;
			if (_showedNewDotList.Contains(iD) || source.Contains(iD.ToString()))
			{
				hashSet2.Add(iD);
			}
			else if (_openLottery.Contains(iD))
			{
				hashSet.Add(iD);
			}
		}
		string value = string.Join(separator, hashSet2.Select((int i) => i.ToString()));
		PlayerPrefsManager.SetString("LotteryNewLook", value);
		_showedNewDotList = hashSet2;
	}

	public void CheckLotteryOpen()
	{
		HashSet<int> openLottery = _openLottery;
		_openLottery = new HashSet<int>();
		if (!ModelFacade4Lobby.GetModel<ModelFunction>().IsfunctionOpen(2200))
		{
			return;
		}
		List<LotteryTable> dataList = PbConfigManager.GetTables().TbLotteryTable.DataList;
		long num = 0L;
		for (int i = 0; i < dataList.Count; i++)
		{
			LotteryTable lotteryTable = dataList.get_Item(i);
			if (!lotteryTable.IsOpen || _closeLottery.Contains(lotteryTable.ID))
			{
				continue;
			}
			if (num == 0L)
			{
				num = Util.GetServerTimeStampMs();
			}
			long num2 = Util.TBConvertToUnixTimestampMs(lotteryTable.StartTime, lotteryTable.IsLocalTime);
			if (num < num2)
			{
				continue;
			}
			long num3 = Util.TBConvertToUnixTimestampMs(lotteryTable.EndTime, lotteryTable.IsLocalTime);
			if (num <= num3)
			{
				_openLottery.Add(lotteryTable.ID);
				if (!openLottery.Contains(lotteryTable.ID))
				{
					ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.Lottery);
				}
			}
		}
	}

	public bool CheckLotteryIsOpen(int lotteryid)
	{
		CheckLotteryOpen();
		if (_openLottery.Contains(lotteryid))
		{
			return true;
		}
		return false;
	}

	public int GetLastLotteryOpen()
	{
		List<LotteryTable> dataList = PbConfigManager.GetTables().TbLotteryTable.DataList;
		long num = 0L;
		int num2 = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			LotteryTable lotteryTable = dataList.get_Item(i);
			if (!lotteryTable.IsOpen || _closeLottery.Contains(lotteryTable.ID))
			{
				continue;
			}
			if (num == 0L)
			{
				num = Util.GetServerTimeStampMs();
			}
			long num3 = Util.TBConvertToUnixTimestampMs(lotteryTable.StartTime, isLocalTime: false);
			if (num >= num3)
			{
				long num4 = Util.TBConvertToUnixTimestampMs(lotteryTable.EndTime, isLocalTime: false);
				if (num <= num4)
				{
					CSnapLogInstance.Error("!!!! 绝对不可能的情况");
					return lotteryTable.ID;
				}
				long num5 = 0L;
				if (num2 != 0)
				{
					num5 = Util.TBConvertToUnixTimestampMs(PbConfigManager.GetTables().TbLotteryTable.Get(num2).EndTime, isLocalTime: false);
				}
				if (num4 > num5)
				{
					num2 = lotteryTable.ID;
				}
			}
		}
		return num2;
	}

	public void SetCloseLottery(int id, bool isClose)
	{
		if (isClose)
		{
			_closeLottery.Remove(id);
		}
		else
		{
			_closeLottery.Add(id);
		}
	}

	public List<int> GetOpenLotteryList()
	{
		return _openLottery.ToList();
	}

	public int GetOpenLotteryCount()
	{
		return _openLottery.Count;
	}

	public long GetOpenLotteryRemainTimeMs(int id)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(id);
		if (lotteryTable == null)
		{
			CSnapLogInstance.Error("传入的参数查询不到：" + id);
			return -1L;
		}
		if (!lotteryTable.IsOpen)
		{
			return -1L;
		}
		if (_closeLottery.Contains(lotteryTable.ID))
		{
			return -1L;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		return Util.TBConvertToUnixTimestampMs(lotteryTable.EndTime, isLocalTime: false) - serverTimeStampMs;
	}

	public int GetLotteryDataNum(int id)
	{
		if (_userLotteryData.ContainsKey(id) && _userLotteryData.get_Item(id) != null)
		{
			return _userLotteryData.get_Item(id).Count;
		}
		return 0;
	}

	public bool IsReceived(int id, int index)
	{
		if (_userLotteryData.ContainsKey(id) && _userLotteryData.get_Item(id) != null && _userLotteryData.get_Item(id).Contains(index))
		{
			return true;
		}
		return false;
	}

	public bool IsFirstFreeGet(int grpId)
	{
		if (_firstGiftLotteryGrp.Contains(grpId))
		{
			return true;
		}
		return false;
	}

	public bool IsReceivedCollectRewardItem(int lotteryid)
	{
		if (PbConfigManager.GetTables().TbLotteryTable.Get(lotteryid) != null && _mainRewardGetList.Contains(lotteryid))
		{
			return true;
		}
		return false;
	}

	public bool IsCollectReward(int collectRewardId)
	{
		if (!_collectRewartGetList.Contains(collectRewardId))
		{
			return ModelFacade4All.GetModel<ModelDecoration>().IsOnwed(collectRewardId);
		}
		return true;
	}

	public void ShowLotteryView(int id = -1, bool isShowAnim = false)
	{
		if (id > 0)
		{
			LotteryMainParameterData param = new LotteryMainParameterData(id, isAnim: true);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryWindowController", param);
			if (id == 4)
			{
				AudioManager.Instance.PostVFXEvent("play_ui_outside_luckycapsule_PKP_open");
			}
		}
		else
		{
			LotteryMainParameterData param2 = new LotteryMainParameterData(id);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryMainWindowController", param2);
		}
	}

	public void ClearInfo()
	{
		_openLottery.Clear();
		_closeLottery.Clear();
		_userLotteryData.Clear();
		_firstDrawLottery.Clear();
		_showedNewDotList.Clear();
		_firstGiftLotteryGrp.Clear();
		_mainRewardGetList.Clear();
		_collectRewartGetList.Clear();
		_allDataDic.Clear();
		_allGetStagetDic.Clear();
		_lotteryCostDic.Clear();
	}

	public int GetDiscount(int original, int Discounted)
	{
		return (int)math.ceil((float)Discounted / (float)original * 100f);
	}

	public int Sort(int a, int b)
	{
		return b - a;
	}

	public bool IsFirstFreeDraw(int id)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(id);
		if (lotteryTable == null)
		{
			CSnapLogInstance.Error("传入的参数查询不到：" + id);
			return false;
		}
		if (!lotteryTable.FirstDrawFree)
		{
			return false;
		}
		if (_firstDrawLottery.Contains(id))
		{
			return false;
		}
		return true;
	}

	public List<int> GetNeedGetProgressRewardList(int lotteryId)
	{
		List<int> list = new List<int>();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(lotteryId);
		if (lotteryTable != null && lotteryTable.StageReward.Length != 0)
		{
			int curStageCost = GetCurStageCost(lotteryId);
			for (int i = 0; i < lotteryTable.StageReward.Length; i++)
			{
				if (curStageCost >= lotteryTable.StageReward[i][0])
				{
					list.Add(i);
				}
			}
			if (_allGetStagetDic.ContainsKey(lotteryId))
			{
				foreach (int item in _allGetStagetDic.get_Item(lotteryId))
				{
					list.Remove(item);
				}
			}
		}
		return list;
	}

	public int IsProgressRewardGet(int lotteryId, int index)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(lotteryId);
		if (lotteryTable == null || lotteryTable.StageReward.Length == 0)
		{
			return 0;
		}
		if (_allGetStagetDic.ContainsKey(lotteryId) && _allGetStagetDic.get_Item(lotteryId).Contains(index))
		{
			return 2;
		}
		int curStageCost = GetCurStageCost(lotteryId);
		int num = lotteryTable.StageReward[index][0];
		if (curStageCost >= num)
		{
			return 1;
		}
		return 0;
	}

	public int GetCurStageCost(int lotteryId)
	{
		if (_lotteryCostDic.ContainsKey(lotteryId))
		{
			return _lotteryCostDic.get_Item(lotteryId);
		}
		return 0;
	}

	public void ReqDrawLotteryTable(int id, bool isTen = false)
	{
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.Lottery);
		CS_DrawLotteryTable cS_DrawLotteryTable = GenericPool<CS_DrawLotteryTable>.Get();
		cS_DrawLotteryTable.TableId = id;
		cS_DrawLotteryTable.IsTenDraw = isTen;
		NetManager.Instance.Send(cS_DrawLotteryTable);
		GenericPool<CS_DrawLotteryTable>.Release(cS_DrawLotteryTable, collectionCheck: false);
	}

	public void ReqResetLotteryTable(int id)
	{
		CS_ResetLotteryTable cS_ResetLotteryTable = GenericPool<CS_ResetLotteryTable>.Get();
		cS_ResetLotteryTable.TableId = id;
		NetManager.Instance.Send(cS_ResetLotteryTable);
		GenericPool<CS_ResetLotteryTable>.Release(cS_ResetLotteryTable, collectionCheck: false);
	}

	public void ReqOpenFreeGift(int groupId)
	{
		CS_OpenLotteryTable cS_OpenLotteryTable = GenericPool<CS_OpenLotteryTable>.Get();
		cS_OpenLotteryTable.GroupId = groupId;
		NetManager.Instance.Send(cS_OpenLotteryTable);
		GenericPool<CS_OpenLotteryTable>.Release(cS_OpenLotteryTable, collectionCheck: false);
		_firstGiftLotteryGrp.Add(groupId);
	}

	public void ReqGetCollectReward(int lotteryid)
	{
		CS_CollectLotteryTableReward cS_CollectLotteryTableReward = GenericPool<CS_CollectLotteryTableReward>.Get();
		cS_CollectLotteryTableReward.TableId = lotteryid;
		NetManager.Instance.Send(cS_CollectLotteryTableReward);
		GenericPool<CS_CollectLotteryTableReward>.Release(cS_CollectLotteryTableReward, collectionCheck: false);
	}

	public void ReqGetLotteryStageReward(int lotteryId, List<int> stagelist)
	{
		CS_ProgressLotteryTableReward cS_ProgressLotteryTableReward = GenericPool<CS_ProgressLotteryTableReward>.Get();
		cS_ProgressLotteryTableReward.TableId = lotteryId;
		cS_ProgressLotteryTableReward.ProgressIdList.Clear();
		foreach (int item in stagelist)
		{
			cS_ProgressLotteryTableReward.ProgressIdList.Add(item);
		}
		NetManager.Instance.Send(cS_ProgressLotteryTableReward);
		GenericPool<CS_ProgressLotteryTableReward>.Release(cS_ProgressLotteryTableReward, collectionCheck: false);
	}

	private void On_SC_NotifyAllLotteryTable(IMessage message)
	{
		SC_NotifyAllLotteryTable sC_NotifyAllLotteryTable = (SC_NotifyAllLotteryTable)message;
		ClearInfo();
		for (int i = 0; i < sC_NotifyAllLotteryTable.CloseTableIdList.Count; i++)
		{
			int id = sC_NotifyAllLotteryTable.CloseTableIdList.get_Item(i);
			SetCloseLottery(id, isClose: true);
		}
		foreach (KeyValuePair<int, UserLotteryTable> item in sC_NotifyAllLotteryTable.IndexListMap)
		{
			_allDataDic.set_Item(item.Key, item.Value);
			_lotteryCostDic.set_Item(item.Key, (int)item.Value.TotalCostCount);
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, bool> item2 in item.Value.RewardRecord)
			{
				if (item2.Value)
				{
					list.Add(item2.Key);
				}
			}
			_allGetStagetDic.set_Item(item.Key, list);
			for (int j = 0; j < item.Value.IndexList.Count; j++)
			{
				int index = item.Value.IndexList.get_Item(j);
				SetUserLotteryData(item.Key, index);
			}
			if (item.Value.FirstDraw)
			{
				_firstDrawLottery.Add(item.Key);
			}
			if (item.Value.IsMainReward)
			{
				_mainRewardGetList.Add(item.Key);
			}
		}
		foreach (KeyValuePair<int, UserLotteryTableGroup> item3 in sC_NotifyAllLotteryTable.GroupMap)
		{
			if (item3.Value.IsCollectReward)
			{
				_collectRewartGetList.Add(item3.Key);
			}
			if (item3.Value.FirstGift)
			{
				_firstGiftLotteryGrp.Add(item3.Key);
			}
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.Lottery);
	}

	private void On_SC_DrawLotteryTable(IMessage message)
	{
		SC_DrawLotteryTable sC_DrawLotteryTable = (SC_DrawLotteryTable)message;
		if (sC_DrawLotteryTable.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_DrawLotteryTable.ErrorCode);
			return;
		}
		ModelFacade4All.GetModel<ModelItem>();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(sC_DrawLotteryTable.TableId);
		List<int> list = new List<int>();
		if (lotteryTable.Typ != 3)
		{
			int lotteryDataNum = GetLotteryDataNum(sC_DrawLotteryTable.TableId);
			int num = lotteryTable.TicketCost[lotteryDataNum][1];
			if (_lotteryCostDic.ContainsKey(sC_DrawLotteryTable.TableId))
			{
				_lotteryCostDic.get_Item(sC_DrawLotteryTable.TableId) += num;
			}
			else
			{
				_lotteryCostDic.set_Item(sC_DrawLotteryTable.TableId, num);
			}
			bool flag = false;
			foreach (int item in lotteryTable.MainRewardID)
			{
				if (item == sC_DrawLotteryTable.IndexList.get_Item(0))
				{
					flag = true;
				}
			}
			bool num2 = lotteryTable.GetAll & flag;
			if (lotteryTable.MainRewardID.get_Item(0) == sC_DrawLotteryTable.IndexList.get_Item(0))
			{
				_mainRewardGetList.Add(sC_DrawLotteryTable.TableId);
			}
			if (num2)
			{
				for (int i = 0; i < lotteryTable.RewardPool.Length; i++)
				{
					if (!IsReceived(sC_DrawLotteryTable.TableId, i))
					{
						SetUserLotteryData(sC_DrawLotteryTable.TableId, i);
						list.Add(i);
					}
				}
			}
			else
			{
				SetUserLotteryData(sC_DrawLotteryTable.TableId, sC_DrawLotteryTable.IndexList.get_Item(0));
				list.Add(sC_DrawLotteryTable.IndexList.get_Item(0));
			}
		}
		else
		{
			if (_lotteryCostDic.ContainsKey(sC_DrawLotteryTable.TableId))
			{
				_lotteryCostDic.get_Item(sC_DrawLotteryTable.TableId) += lotteryTable.TicketCost[0][1] * sC_DrawLotteryTable.IndexList.Count;
			}
			else
			{
				_lotteryCostDic.set_Item(sC_DrawLotteryTable.TableId, lotteryTable.TicketCost[0][1] * sC_DrawLotteryTable.IndexList.Count);
			}
			foreach (int index in sC_DrawLotteryTable.IndexList)
			{
				list.Add(index);
			}
		}
		_firstDrawLottery.Add(sC_DrawLotteryTable.TableId);
		if (reciveDic.ContainsKey(sC_DrawLotteryTable.TableId))
		{
			reciveDic.get_Item(sC_DrawLotteryTable.TableId).Add(list);
		}
		else
		{
			reciveDic.set_Item(sC_DrawLotteryTable.TableId, new List<List<int>> { list });
		}
		CheckHasRewardShow(sC_DrawLotteryTable.TableId);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.Lottery);
	}

	private void On_SC_CloseLotteryTable(IMessage message)
	{
		SC_CloseLotteryTable sC_CloseLotteryTable = (SC_CloseLotteryTable)message;
		SetCloseLottery(sC_CloseLotteryTable.TableId, sC_CloseLotteryTable.IsClose);
		CheckLotteryOpen();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.Lottery);
	}

	private void On_SC_ResetLotteryTable(IMessage message)
	{
		SC_ResetLotteryTable sC_ResetLotteryTable = (SC_ResetLotteryTable)message;
		if (sC_ResetLotteryTable.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ResetLotteryTable.ErrorCode);
			return;
		}
		if (_userLotteryData.ContainsKey(sC_ResetLotteryTable.TableId))
		{
			_userLotteryData.get_Item(sC_ResetLotteryTable.TableId).Clear();
		}
		Signals.Get<UpdateLotterySignal>().Dispatch(sC_ResetLotteryTable.TableId);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.Lottery);
	}

	private void On_SC_CollectLotteryTableReward(IMessage message)
	{
		SC_CollectLotteryTableReward sC_CollectLotteryTableReward = (SC_CollectLotteryTableReward)message;
		_collectRewartGetList.Add(sC_CollectLotteryTableReward.TableId);
		_ = sC_CollectLotteryTableReward.ErrorCode;
	}

	private void On_SC_ProgressLotteryTableReward(IMessage message)
	{
		SC_ProgressLotteryTableReward sC_ProgressLotteryTableReward = (SC_ProgressLotteryTableReward)message;
		if (sC_ProgressLotteryTableReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ProgressLotteryTableReward.ErrorCode);
			return;
		}
		if (_allGetStagetDic.ContainsKey(sC_ProgressLotteryTableReward.TableId))
		{
			foreach (int progressId in sC_ProgressLotteryTableReward.ProgressIdList)
			{
				_allGetStagetDic.get_Item(sC_ProgressLotteryTableReward.TableId).Add(progressId);
			}
		}
		else
		{
			_allGetStagetDic.set_Item(sC_ProgressLotteryTableReward.TableId, new List<int>());
			foreach (int progressId2 in sC_ProgressLotteryTableReward.ProgressIdList)
			{
				_allGetStagetDic.get_Item(sC_ProgressLotteryTableReward.TableId).Add(progressId2);
			}
		}
		Signals.Get<UpdateLotterySignal>().Dispatch(sC_ProgressLotteryTableReward.TableId);
		Signals.Get<LotteryRefreshResources>().Dispatch();
	}

	public void DrawCardShowQueue()
	{
		ModelFacade4All.GetModel<ModelItem>().ClearShowCacheItemList();
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.Lottery);
	}

	public void SetDrawCardShowData(int lotteryId, List<int> rewards)
	{
		showLotteryID = lotteryId;
		lotteryRewardList = rewards;
	}

	public void SetConvertDictionary()
	{
		convertDic.Clear();
		foreach (KeyValuePair<uint, long> item in ModelFacade4All.GetModel<ModelItem>().GetConvertDic())
		{
			convertDic.Add(item.Key, item.Value);
		}
	}

	public int GetItemIsConvert(int itemID)
	{
		if (convertDic.ContainsKey((uint)itemID))
		{
			return (int)convertDic.get_Item((uint)itemID);
		}
		return 0;
	}

	public void DrawCardShowResult()
	{
		if (showLotteryID != 0 && lotteryRewardList.Count != 0)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryObtainPanelController", new LotteryRewardDrawParamData(showLotteryID, lotteryRewardList));
			showLotteryID = 0;
			lotteryRewardList.Clear();
		}
	}

	public void SetPlayShow(bool show)
	{
		isPlayShow = show;
	}

	public bool CheckHasRewardShow(int lotteryId, bool isSkipanim = false)
	{
		if (isPlayShow)
		{
			return true;
		}
		if (reciveDic.ContainsKey(lotteryId) && reciveDic.get_Item(lotteryId).Count != 0)
		{
			isPlayShow = true;
			if (!isSkipanim)
			{
				Signals.Get<UpdateLotteryDrawSignal>().Dispatch(lotteryId, reciveDic.get_Item(lotteryId).get_Item(0).get_Item(0), reciveDic.get_Item(lotteryId).get_Item(0));
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryObtainPanelController", new LotteryRewardDrawParamData(lotteryId, reciveDic.get_Item(lotteryId).get_Item(0)));
			}
			reciveDic.get_Item(lotteryId).RemoveAt(0);
			return true;
		}
		return false;
	}
}
