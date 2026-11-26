using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Manager.Reward;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI.Manager.Reward;

[LuaCallCSharp(GenFlag.No)]
public class RewardManager : BasePlay
{
	private sealed class PetPageClaim
	{
		public PetPageState pageState;

		public bool rewardReceiptClaimed;

		public RewardPageParam pageParam;
	}

	private enum PetPageState
	{
		None,
		Pending,
		WillOpen,
		NoPage
	}

	private sealed class RewardCacheList
	{
		public readonly List<CellBasicItemParams> listfull = new List<CellBasicItemParams>();

		public readonly List<CellBasicItemParams> listhalf = new List<CellBasicItemParams>();

		public readonly List<RewardCommonItem> listfly = new List<RewardCommonItem>();

		public readonly List<RewardCommonItem> listleftMiddle = new List<RewardCommonItem>();

		public readonly List<object> listTitle = new List<object>();

		public readonly List<(int itemId, ulong guid)> petEggList = new List<(int, ulong)>();

		public readonly List<(ulong petId, int grade)> petList = new List<(ulong, int)>();

		public readonly List<RewardItemInfo> gachaShowList = new List<RewardItemInfo>();

		public readonly List<(int itemType, int itemId)> fashionList = new List<(int, int)>();

		public readonly List<CellBasicItemParams> mountSaddleList = new List<CellBasicItemParams>();

		public InteractType interactType;
	}

	private readonly RewardQueue m_queue = new RewardQueue();

	private readonly Dictionary<ulong, PetPageClaim> m_petPageClaims = new Dictionary<ulong, PetPageClaim>();

	private float m_rewardDelayTimer;

	private Action m_rewardDelayCallback;

	private bool m_skipAllPetEgg;

	public static bool UseCsImplementation = true;

	public bool IsGetPetRewardJumping
	{
		get
		{
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager == null)
			{
				return false;
			}
			return petManager.SafeGet<int>("rewardPageJumpCount") > 0;
		}
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_queue.Clean();
		m_petPageClaims.Clear();
		m_rewardDelayTimer = 0f;
		m_rewardDelayCallback = null;
		m_skipAllPetEgg = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!(m_rewardDelayTimer <= 0f))
		{
			m_rewardDelayTimer -= deltaTime;
			if (!(m_rewardDelayTimer > 0f))
			{
				Action rewardDelayCallback = m_rewardDelayCallback;
				m_rewardDelayCallback = null;
				rewardDelayCallback?.Invoke();
			}
		}
	}

	public void ShowPage(object sData, int srcId = 0, int pageRewardType = 0)
	{
		ReadLegacyPageData(sData, out var items, out var ignoreQueueCheck, out var useStaticBackground, out var forceShow, out var title);
		ShowNormalReward(items, srcId, ignoreQueueCheck, useStaticBackground, forceShow, title);
	}

	public void ShowTplReward(object rewards, int srcId = 0, int pageRewardType = 0)
	{
		LuaTable table = LuaShitManager.GetTable("L_DataUtil");
		List<RewardCommonItem> sData = RewardCommonItem.FromLuaTable((table != null) ? table.DoFunc<object, LuaTable>("parseRewardConfig", rewards) : null);
		ShowPage(sData, srcId, pageRewardType);
	}

	public void ShowBattlePage(object sData, object sType)
	{
		if (RewardManagerLuaBridge.CheckBattleRewardShown())
		{
			return;
		}
		LuaTable parseBattleReward = RewardManagerLuaBridge.GetParseBattleReward(sType);
		if (parseBattleReward == null)
		{
			return;
		}
		List<RewardCommonItem> list = new List<RewardCommonItem>();
		AppendBattleRewardItems(parseBattleReward.Get<LuaTable>(3), list);
		LuaTable luaTable = parseBattleReward.Get<LuaTable>(10)?.Get<LuaTable>(2);
		if (luaTable != null)
		{
			RewardCommonItem rewardCommonItem = RewardCommonItem.FromLuaRow(luaTable);
			if (rewardCommonItem != null)
			{
				list.Add(rewardCommonItem);
			}
		}
		if (list.Count != 0)
		{
			RewardManagerLuaBridge.SetBattleRewardShowMark();
			ShowBattleRewardsBySrc(list, GetSrcFromLegacyParam(sData));
		}
	}

	private static int GetSrcFromLegacyParam(object sData)
	{
		if (sData is int)
		{
			return (int)sData;
		}
		if (!(sData is long num))
		{
			if (sData is double num2)
			{
				return (int)num2;
			}
			return 0;
		}
		return (int)num;
	}

	private void ShowBattleRewardsBySrc(List<RewardCommonItem> data, int src)
	{
		List<RewardCommonItem> list = new List<RewardCommonItem>();
		List<RewardCommonItem> list2 = new List<RewardCommonItem>();
		foreach (RewardCommonItem datum in data)
		{
			if (GetItemTotalNum(datum) > 0)
			{
				if (RewardTableHelper.GetShowTypeByTpl(datum, src) == 5)
				{
					list2.Add(datum);
				}
				else
				{
					list.Add(datum);
				}
			}
		}
		if (list.Count > 0)
		{
			RewardManagerLuaBridge.ShowItemServerRewards(ToCommonItemList(list));
		}
		if (list2.Count > 0)
		{
			RewardManagerLuaBridge.ShowPageLeftMiddleReward(ParseSortedRewardList(list2, needCombine: false));
		}
	}

	public void ShowFullPageReward(List<Protocal.Cs.CommonItem> rewardsList, Action closeCallback, string title)
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		if (rewardsList == null)
		{
			return;
		}
		for (int i = 0; i < rewardsList.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem = rewardsList.get_Item(i);
			int itemTotalNum = GetItemTotalNum(commonItem);
			if ((itemTotalNum != 0 || commonItem.itemnum != 0) && itemTotalNum > 0)
			{
				list.Add(new CellBasicItemParams
				{
					itemNum = itemTotalNum,
					itemType = (int)commonItem.itemtype,
					itemId = (int)commonItem.itemid,
					guid = commonItem.guid
				});
			}
		}
		RewardPageParam param = new RewardPageParam
		{
			itemList = list,
			title = title,
			closeCallback = closeCallback
		};
		RewardManagerLuaBridge.OpenPage("pageReward", param, ignoreQueueCheck: false);
	}

	public int GetItemTotalNum(RewardCommonItem itemData)
	{
		return (itemData?.itemnum ?? 0) + (itemData?.more_itemnum ?? 0);
	}

	public int GetItemTotalNum(Protocal.Cs.CommonItem itemData)
	{
		if (itemData == null)
		{
			return 0;
		}
		return (int)(itemData.itemnum + itemData.moreItemnum);
	}

	public bool RequestTaskPetPage(ulong petGuid)
	{
		return RequestPetPage(petGuid, forceShow: true, skipPetCatalogCount: true, ignoreQueueCheck: false, isTaskPetPage: true);
	}

	public bool HasTaskPetPageOpened(ulong petGuid)
	{
		if (petGuid != 0 && m_petPageClaims.TryGetValue(petGuid, out var value))
		{
			return value.pageState == PetPageState.WillOpen;
		}
		return false;
	}

	private bool RequestRewardPetPage(ulong petGuid, bool forceShow, bool ignoreQueueCheck)
	{
		return RequestPetPage(petGuid, forceShow, skipPetCatalogCount: false, ignoreQueueCheck, isTaskPetPage: false);
	}

	private bool RequestPetPage(ulong petGuid, bool forceShow, bool skipPetCatalogCount, bool ignoreQueueCheck, bool isTaskPetPage)
	{
		if (petGuid == 0L)
		{
			return false;
		}
		if (!m_petPageClaims.TryGetValue(petGuid, out var value))
		{
			value = new PetPageClaim();
			m_petPageClaims.Add(petGuid, value);
		}
		if (isTaskPetPage)
		{
			return RequestTaskPetPage(value, petGuid);
		}
		if (value.pageState != PetPageState.None)
		{
			if (!value.rewardReceiptClaimed && RewardManagerLuaBridge.TryCompletePetRewardWithoutPage(petGuid, forceShow))
			{
				value.rewardReceiptClaimed = true;
			}
			return true;
		}
		return AddPetPage(value, petGuid, forceShow, skipPetCatalogCount, ignoreQueueCheck);
	}

	private bool RequestTaskPetPage(PetPageClaim claim, ulong petGuid)
	{
		if (claim.pageState == PetPageState.WillOpen)
		{
			return true;
		}
		if (claim.pageState == PetPageState.Pending && claim.pageParam != null)
		{
			claim.pageParam.forceShow = true;
			return true;
		}
		return AddPetPage(claim, petGuid, forceShow: true, skipPetCatalogCount: true, ignoreQueueCheck: false);
	}

	private bool AddPetPage(PetPageClaim claim, ulong petGuid, bool forceShow, bool skipPetCatalogCount, bool ignoreQueueCheck)
	{
		object petItem = RewardManagerLuaBridge.GetPetItem(petGuid);
		if (petItem == null)
		{
			return false;
		}
		RewardPageParam rewardPageParam = new RewardPageParam
		{
			pet = petItem,
			petGuid = petGuid,
			forceShow = forceShow,
			ignoreQueueCheck = ignoreQueueCheck,
			skipPetCatalogCount = skipPetCatalogCount
		};
		claim.pageState = PetPageState.Pending;
		claim.pageParam = rewardPageParam;
		if (!skipPetCatalogCount)
		{
			claim.rewardReceiptClaimed = true;
		}
		AddQueuePage("pageGetPet", rewardPageParam, delay: false);
		return true;
	}

	private void UpdatePetPageState(RewardPageParam param, bool willOpenPage)
	{
		if (param != null && param.petGuid != 0L && m_petPageClaims.TryGetValue(param.petGuid, out var value) && value.pageParam == param)
		{
			value.pageState = (willOpenPage ? PetPageState.WillOpen : PetPageState.NoPage);
			if (!willOpenPage)
			{
				value.pageParam = null;
			}
		}
	}

	private void DoReward(RewardQueueEntry directReward = null)
	{
		AzurWorld instance = AzurWorld.Instance;
		if (instance == null || !instance.inGame)
		{
			return;
		}
		RewardQueueEntry rewardQueueEntry = directReward ?? m_queue.GetFirst();
		if (rewardQueueEntry == null)
		{
			m_skipAllPetEgg = false;
			TryInvokeShowRewardsEndCallback();
			return;
		}
		string pageName = rewardQueueEntry.pageName;
		RewardPageParam param = rewardQueueEntry.param;
		Action action = (param.closeCallback = ((directReward == null) ? new Action(DoNextReward) : ((Action)(() =>
		{
		}))));
		switch (pageName)
		{
		case "pageGetPet":
			try
			{
				bool willOpenPage = RewardManagerLuaBridge.CommonGetPet(param, param.forceShow, param.ignoreQueueCheck);
				UpdatePetPageState(param, willOpenPage);
				break;
			}
			catch
			{
				UpdatePetPageState(param, willOpenPage: false);
				action();
				throw;
			}
		case "pageFlyReward":
			try
			{
				RewardManagerLuaBridge.ShowItemServerRewardsNotSort(param.flyItemList, param.ignoreQueueCheck, param.interactType, "rewardMsg_flyMsg");
				break;
			}
			finally
			{
				action();
			}
		case "pageLeftMiddleReward":
			try
			{
				RewardManagerLuaBridge.ShowPageLeftMiddleReward(param.flyItemList);
				break;
			}
			finally
			{
				action();
			}
		case "pageSoulEssenceInfo":
			try
			{
				RewardManagerLuaBridge.OpenPage(pageName, param, param.ignoreQueueCheck);
				break;
			}
			catch
			{
				action();
				throw;
			}
		case "PageDressUpObtain":
			try
			{
				if (!RewardManagerLuaBridge.ShowFashionObtainPage(param.itemType, param.itemId, param.closeCallback))
				{
					action();
				}
				break;
			}
			catch
			{
				action();
				throw;
			}
		case "pageGetPetEgg":
			if (m_skipAllPetEgg && directReward == null)
			{
				action();
				break;
			}
			try
			{
				if (RewardManagerLuaBridge.GetPetEggItem(param.guid) is LuaTable luaTable && luaTable.ContainsKey("configId"))
				{
					param.configId = luaTable.Get<int>("configId");
				}
				param.onSkipAll = ((directReward == null) ? ((Action)(() =>
				{
					m_skipAllPetEgg = true;
				})) : ((Action)(() =>
				{
				})));
				RewardManagerLuaBridge.OpenPage("pageGetPetEgg", param, ignoreQueueCheck: false);
				break;
			}
			catch
			{
				action();
				throw;
			}
		case "pageGachaShow":
			try
			{
				UIManager.Open("pageGachaShow", new PageGachaShowObtainOptions
				{
					items = param.gachaShowItems,
					onClose = param.closeCallback
				});
				break;
			}
			catch
			{
				action();
				throw;
			}
		default:
			try
			{
				RewardManagerLuaBridge.OpenPage(pageName, param, param.ignoreQueueCheck);
				break;
			}
			catch
			{
				action();
				throw;
			}
		}
	}

	private void DoNextReward()
	{
		m_queue.DeQueue();
		DoReward();
	}

	public bool HasMorePetEgg()
	{
		List<RewardQueueEntry> list = m_queue.list;
		for (int i = 1; i < list.Count; i++)
		{
			if (list.get_Item(i).pageName == "pageGetPetEgg")
			{
				return true;
			}
		}
		return false;
	}

	internal void AddQueuePage(string name, RewardPageParam param, bool delay)
	{
		if (param == null)
		{
			param = new RewardPageParam();
		}
		if (IsGetPetRewardJumping)
		{
			DoReward(new RewardQueueEntry(name, param));
			return;
		}
		if (param.replaceIfSame)
		{
			RewardQueueEntry first = m_queue.GetFirst();
			if (first != null && first.pageName == name)
			{
				m_queue.InsertAfterFirst(new RewardQueueEntry(name, param));
				RewardManagerLuaBridge.ClosePage(name);
				return;
			}
		}
		m_queue.EnQueue(new RewardQueueEntry(name, param));
		if (m_queue.GetLength() != 1)
		{
			return;
		}
		if (delay)
		{
			ScheduleRewardDelay(() =>
			{
				Resort();
				DoReward();
			}, 0.2f);
		}
		else
		{
			DoReward();
		}
	}

	private void Resort()
	{
		List<RewardQueueEntry> list = new List<RewardQueueEntry>();
		List<RewardQueueEntry> list2 = new List<RewardQueueEntry>();
		List<RewardQueueEntry> list3 = new List<RewardQueueEntry>();
		List<RewardQueueEntry> list4 = m_queue.list;
		int num = -1;
		for (int i = 0; i < m_queue.GetLength(); i++)
		{
			if (list4.get_Item(i).pageName == "pageFreeReward")
			{
				list.Add(list4.get_Item(i));
				continue;
			}
			if (list4.get_Item(i).pageName == "pageFlyReward")
			{
				list2.Add(list4.get_Item(i));
				continue;
			}
			num = i;
			break;
		}
		if (num >= 0)
		{
			for (int j = num; j < m_queue.GetLength(); j++)
			{
				list3.Add(list4.get_Item(j));
			}
		}
		m_queue.Clean();
		foreach (RewardQueueEntry item in list)
		{
			m_queue.EnQueue(item);
		}
		foreach (RewardQueueEntry item2 in list2)
		{
			m_queue.EnQueue(item2);
		}
		foreach (RewardQueueEntry item3 in list3)
		{
			m_queue.EnQueue(item3);
		}
	}

	private void ScheduleRewardDelay(Action callback, float seconds)
	{
		m_rewardDelayTimer = seconds;
		m_rewardDelayCallback = callback;
	}

	private void TryInvokeShowRewardsEndCallback()
	{
		RewardManagerLuaBridge.DispatchShowRewardsEnd();
	}

	private static void AppendBattleRewardItems(LuaTable rewardGroup, List<RewardCommonItem> data)
	{
		rewardGroup?.ForEach((object key, LuaTable value) =>
		{
			RewardCommonItem rewardCommonItem = RewardCommonItem.FromLuaRow(value);
			if (rewardCommonItem != null)
			{
				data.Add(rewardCommonItem);
			}
		});
	}

	private static void ReadLegacyPageData(object sData, out List<RewardCommonItem> items, out bool ignoreQueueCheck, out bool useStaticBackground, out bool forceShow, out string title)
	{
		ignoreQueueCheck = false;
		useStaticBackground = false;
		forceShow = false;
		title = null;
		items = new List<RewardCommonItem>();
		if (sData is List<RewardCommonItem> list)
		{
			items = list;
		}
		else if (sData is LuaTable luaTable)
		{
			if (luaTable.ContainsKey("ignoreQueueCheck"))
			{
				ignoreQueueCheck = luaTable.Get<bool>("ignoreQueueCheck");
			}
			if (luaTable.ContainsKey("useStaticBackground"))
			{
				useStaticBackground = luaTable.Get<bool>("useStaticBackground");
			}
			if (luaTable.ContainsKey("forceShow"))
			{
				forceShow = luaTable.Get<bool>("forceShow");
			}
			if (luaTable.ContainsKey("title"))
			{
				title = luaTable.Get<string>("title");
			}
			items = RewardCommonItem.FromLuaTable(luaTable);
		}
	}

	private void ShowNormalReward(List<RewardCommonItem> sData, int srcId, bool ignoreQueueCheck, bool useStaticBackground, bool forceShow, string title)
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		List<object> list2 = new List<object>();
		List<(int, ulong)> list3 = new List<(int, ulong)>();
		List<(ulong, int)> list4 = new List<(ulong, int)>();
		List<int> list5 = new List<int>();
		List<(int, bool, int)> list6 = new List<(int, bool, int)>();
		List<RewardCommonItem> list7 = new List<RewardCommonItem>();
		List<(int, int)> list8 = new List<(int, int)>();
		bool flag = false;
		TDReasonItemnumChange data = TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>.GetData(srcId, showErrorTips: false);
		if (data.rowOffset != 0 && data.id == 88)
		{
			flag = true;
		}
		foreach (RewardCommonItem sDatum in sData)
		{
			if (!RewardManagerLuaBridge.IsEmptyItemType(sDatum.itemtype))
			{
				if (sDatum.itemtype == 17)
				{
					RewardManagerLuaBridge.MarkTitleReddot(sDatum.itemid);
				}
				if (sDatum.itemtype == 14)
				{
					RewardManagerLuaBridge.MarkTitleReddot(sDatum.itemid);
					list3.Add((sDatum.itemid, sDatum.guid));
				}
				else if (sDatum.itemtype == 5 || sDatum.itemtype == 30)
				{
					RewardManagerLuaBridge.MarkPetNewReddot(sDatum.guid);
					(int, int) petGrade = RewardManagerLuaBridge.GetPetGrade(sDatum.guid);
					list4.Add((sDatum.guid, petGrade.Item1));
				}
				else if ((sDatum.itemtype == 1) & flag)
				{
					list5.Add(sDatum.itemid);
				}
				else if (sDatum.itemtype == 9)
				{
					int soulEssenceRarity = RewardTableHelper.GetSoulEssenceRarity(sDatum.itemid);
					list6.Add((sDatum.itemid, true, soulEssenceRarity));
				}
				else if (sDatum.itemtype == 10 && (sDatum.itemid == 901 || sDatum.itemid == 902))
				{
					list7.Add(sDatum);
				}
				else if (sDatum.itemtype == 34 || sDatum.itemtype == 37 || sDatum.itemtype == 39 || sDatum.itemtype == 40 || sDatum.itemtype == 41)
				{
					list8.Add((sDatum.itemtype, sDatum.itemid));
				}
				else if (sDatum.itemnum > 0)
				{
					list.Add(new CellBasicItemParams
					{
						itemNum = sDatum.itemnum,
						itemType = sDatum.itemtype,
						itemId = sDatum.itemid,
						guid = sDatum.guid
					});
				}
			}
		}
		foreach (var item in list8)
		{
			RewardPageParam rewardPageParam = new RewardPageParam();
			(rewardPageParam.itemType, rewardPageParam.itemId) = item;
			AddQueuePage("PageDressUpObtain", rewardPageParam, delay: false);
		}
		if (list7.Count > 0)
		{
			int num = 0;
			ulong guid = 0uL;
			foreach (RewardCommonItem item2 in list7)
			{
				num += item2.itemnum;
				guid = item2.guid;
			}
			list.Add(new CellBasicItemParams
			{
				itemNum = num,
				itemType = 10,
				itemId = 901,
				guid = guid
			});
		}
		list6.Sort(((int soulEssenceId, bool isPreview, int rarity) a, (int soulEssenceId, bool isPreview, int rarity) b) => b.rarity.CompareTo(a.rarity));
		foreach (var item3 in list6)
		{
			RewardPageParam rewardPageParam2 = new RewardPageParam();
			(rewardPageParam2.id, rewardPageParam2.isPreview, _) = item3;
			AddQueuePage("pageSoulEssenceInfo", rewardPageParam2, delay: false);
		}
		foreach (var item4 in list3)
		{
			RewardPageParam rewardPageParam3 = new RewardPageParam();
			(rewardPageParam3.configId, rewardPageParam3.guid) = item4;
			AddQueuePage("pageGetPetEgg", rewardPageParam3, delay: false);
		}
		list4.Sort(((ulong petId, int grade) a, (ulong petId, int grade) b) => b.grade.CompareTo(a.grade));
		foreach (var item5 in list4)
		{
			RequestRewardPetPage(item5.Item1, forceShow, ignoreQueueCheck: false);
		}
		if (list.Count > 0)
		{
			AddQueuePage("pageReward", new RewardPageParam
			{
				itemList = list,
				titleList = list2,
				ignoreQueueCheck = ignoreQueueCheck,
				title = title,
				useStaticBackground = useStaticBackground
			}, delay: false);
		}
		if (list2.Count > 0)
		{
			AddQueuePage("pageRewardTitle", new RewardPageParam
			{
				titleList = list2
			}, delay: false);
		}
		foreach (int item6 in list5)
		{
			AddQueuePage("pageGetHero", new RewardPageParam
			{
				configId = item6
			}, delay: false);
		}
	}

	public void ShowReward_Lua(object rewards, bool isOne = false, LuaTable interactType = null, int src = 0, bool needCombine = false)
	{
		RewardShowBundle rewardShowBundle = ResolveRewardBundle(rewards);
		if (rewardShowBundle?.rewards != null && rewardShowBundle.rewards.Count != 0)
		{
			rewardShowBundle.src = ((rewardShowBundle.src != 0) ? rewardShowBundle.src : src);
			ShowReward(rewardShowBundle, isOne, InteractType.CreateFromLua(interactType), needCombine);
		}
	}

	public void ShowReward(List<Protocal.Cs.CommonItem> commonItems, int src, bool isOne, InteractType interactType, bool needCombine = false)
	{
		ShowReward(RewardShowBundle.Create(commonItems, src, forceShow: false, "", ignoreQueueCheck: false, DataConst.rewardShowType.none), isOne, interactType, needCombine);
	}

	public void ShowRewardSort(List<Protocal.Cs.CommonItem> commonItems, int src, int rewardShowType, bool isOne, InteractType interactType, bool needCombine = false)
	{
		RewardShowBundle rewardShowBundle = RewardShowBundle.Create(DataUtil.ParseRewardConfig(commonItems, needSort: true, null, needCombine: true), src, forceShow: false, "", ignoreQueueCheck: false, DataConst.rewardShowType.none);
		rewardShowBundle.rewardShowType = rewardShowType;
		rewardShowBundle.rewardShowTypeSpecified = rewardShowType != 0;
		ShowReward(rewardShowBundle, isOne, interactType, needCombine);
	}

	public void ShowReward(Rewards rewards, int rewardShowType, bool fromShop, bool sort, bool needCombine = false)
	{
		if (sort)
		{
			ShowRewardSort(rewards.rewards, (int)rewards.src, rewardShowType, isOne: false, new InteractType
			{
				fromShop = fromShop
			}, needCombine);
			return;
		}
		RewardShowBundle rewardShowBundle = RewardShowBundle.Create(rewards);
		rewardShowBundle.rewardShowType = rewardShowType;
		rewardShowBundle.rewardShowTypeSpecified = rewardShowType != 0;
		ShowReward(rewardShowBundle, isOne: false, new InteractType
		{
			fromShop = fromShop
		});
	}

	public void ShowReward(Rewards rewards, bool isOne, InteractType interactType, bool needCombine = false)
	{
		ShowReward(RewardShowBundle.Create(rewards), isOne, interactType, needCombine);
	}

	public void ShowReward(RewardShowBundle bundle, bool isOne, InteractType interactType, bool needCombine = false)
	{
		bool ignoreQueueCheck = bundle.ignoreQueueCheck;
		string title = bundle.title;
		bool valueOrDefault = bundle.forceShow == true;
		FilterSpecialItems(bundle);
		MergeRewards(bundle);
		RewardCacheList rewardCacheList = new RewardCacheList();
		FilterSpecialSrc(bundle, rewardCacheList, interactType, bundle.rewardShowTypeSpecified);
		if (rewardCacheList.gachaShowList.Count > 0)
		{
			AddQueuePage("pageGachaShow", new RewardPageParam
			{
				gachaShowItems = rewardCacheList.gachaShowList
			}, delay: false);
		}
		foreach (var petEgg in rewardCacheList.petEggList)
		{
			RewardPageParam rewardPageParam = new RewardPageParam();
			(rewardPageParam.configId, rewardPageParam.guid) = petEgg;
			AddQueuePage("pageGetPetEgg", rewardPageParam, delay: false);
		}
		rewardCacheList.petList.Sort(PetComparer);
		foreach (var pet in rewardCacheList.petList)
		{
			RequestRewardPetPage(pet.petId, valueOrDefault, ignoreQueueCheck);
		}
		foreach (var fashion in rewardCacheList.fashionList)
		{
			RewardPageParam rewardPageParam2 = new RewardPageParam();
			(rewardPageParam2.itemType, rewardPageParam2.itemId) = fashion;
			AddQueuePage("PageDressUpObtain", rewardPageParam2, delay: false);
		}
		if ((rewardCacheList.gachaShowList.Count != 1 || rewardCacheList.listfull.Count != 1 || rewardCacheList.listhalf.Count != 0 || rewardCacheList.listfly.Count != 0 || rewardCacheList.listleftMiddle.Count != 0 || rewardCacheList.mountSaddleList.Count != 0 || rewardCacheList.petEggList.Count != 0 || rewardCacheList.petList.Count != 0 || rewardCacheList.fashionList.Count != 0 || rewardCacheList.listTitle.Count != 0) && rewardCacheList.listfull.Count > 0 && (rewardCacheList.interactType == null || rewardCacheList.interactType.interactSourcetype != 1))
		{
			SortFullList(rewardCacheList.listfull);
			AddQueuePage("pageReward", new RewardPageParam
			{
				itemList = rewardCacheList.listfull,
				useStaticBackground = (interactType == null || !interactType.fromShop),
				ignoreQueueCheck = ignoreQueueCheck,
				title = title,
				replaceIfSame = bundle.replaceIfSame,
				interactType = interactType
			}, delay: false);
		}
		if (rewardCacheList.listTitle.Count > 0)
		{
			AddQueuePage("pageRewardTitle", new RewardPageParam
			{
				titleList = rewardCacheList.listTitle
			}, delay: false);
		}
		if (rewardCacheList.listhalf.Count > 0)
		{
			AddQueuePage("pageFreeReward", new RewardPageParam
			{
				itemList = rewardCacheList.listhalf,
				ignoreQueueCheck = ignoreQueueCheck,
				title = title
			}, delay: false);
		}
		if (rewardCacheList.listleftMiddle.Count > 0)
		{
			RewardManagerLuaBridge.ShowPageLeftMiddleReward(ParseSortedRewardList(rewardCacheList.listleftMiddle, needCombine));
		}
		if (rewardCacheList.listfly.Count > 0)
		{
			List<Protocal.Cs.CommonItem> list = ParseSortedRewardList(rewardCacheList.listfly, needCombine);
			if (ignoreQueueCheck)
			{
				RewardManagerLuaBridge.ShowItemServerRewardsNotSort(list, ignoreQueueCheck, rewardCacheList.interactType, "rewardMsg_flyMsg");
			}
			else
			{
				AddQueuePage("pageFlyReward", new RewardPageParam
				{
					flyItemList = list,
					interactType = rewardCacheList.interactType
				}, isOne);
			}
		}
		if (rewardCacheList.mountSaddleList.Count <= 0 || (rewardCacheList.interactType != null && rewardCacheList.interactType.interactSourcetype == 1))
		{
			return;
		}
		AddQueuePage("pageReward", new RewardPageParam
		{
			itemList = rewardCacheList.mountSaddleList,
			useStaticBackground = (interactType == null || !interactType.fromShop),
			ignoreQueueCheck = ignoreQueueCheck,
			title = title,
			replaceIfSame = bundle.replaceIfSame,
			openCallback = (bool result) =>
			{
				if (result)
				{
					AzurWorld.mountMgr.ShowFlyMountSaddle();
				}
			}
		}, delay: false);
	}

	private static int PetComparer((ulong petId, int grade) a, (ulong petId, int grade) b)
	{
		return b.grade.CompareTo(a.grade);
	}

	private void FilterSpecialItems(RewardShowBundle rewards)
	{
		List<RewardCommonItem> rewards2 = rewards.rewards;
		for (int num = rewards2.Count - 1; num >= 0; num--)
		{
			RewardCommonItem rewardCommonItem = rewards2.get_Item(num);
			if (rewardCommonItem == null)
			{
				rewards2.RemoveAt(num);
			}
			else if (rewardCommonItem.itemtype == 10 && rewardCommonItem.itemid == 1003)
			{
				rewards2.RemoveAt(num);
			}
		}
	}

	private void MergeRewards(RewardShowBundle rewards)
	{
		List<RewardCommonItem> rewards2 = rewards.rewards;
		List<RewardCommonItem> list = new List<RewardCommonItem>();
		List<RewardCommonItem> list2 = new List<RewardCommonItem>();
		for (int num = rewards2.Count - 1; num >= 0; num--)
		{
			RewardCommonItem rewardCommonItem = rewards2.get_Item(num);
			if (rewardCommonItem.itemtype == 10 && rewardCommonItem.itemid == 901)
			{
				list.Add(rewardCommonItem);
				rewards2.RemoveAt(num);
			}
			else if (rewardCommonItem.itemtype == 10 && rewardCommonItem.itemid == 902)
			{
				list2.Add(rewardCommonItem);
				rewards2.RemoveAt(num);
			}
		}
		if (list.Count > 0)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				int num2 = i;
				if (num2 > list.Count - 1)
				{
					num2 = list.Count - 1;
				}
				list.get_Item(num2).itemnum += list2.get_Item(i).itemnum;
			}
			for (int j = 0; j < list.Count; j++)
			{
				rewards2.Add(list.get_Item(j));
			}
		}
		else if (list2.Count > 0)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				rewards2.Add(list2.get_Item(k));
			}
		}
	}

	private void FilterSpecialSrc(RewardShowBundle rewards, RewardCacheList cacheList, InteractType interactType, bool rewardShowTypeSpecified)
	{
		int src = rewards.src;
		List<RewardCommonItem> rewards2 = rewards.rewards;
		for (int i = 0; i < rewards2.Count; i++)
		{
			RewardCommonItem rewardCommonItem = rewards2.get_Item(i);
			if (RewardManagerLuaBridge.IsEmptyItemType(rewardCommonItem.itemtype))
			{
				continue;
			}
			if (rewardCommonItem.itemtype == 17)
			{
				RewardManagerLuaBridge.MarkTitleReddot(rewardCommonItem.itemid);
			}
			if (rewardCommonItem.itemtype == 14)
			{
				RewardManagerLuaBridge.MarkTitleReddot(rewardCommonItem.itemid);
				if (rewards.showPetEggAsNormalReward || (interactType != null && interactType.fromShop))
				{
					int itemTotalNum = GetItemTotalNum(rewardCommonItem);
					if (itemTotalNum > 0)
					{
						AddOrMergeToFull(cacheList, rewardCommonItem.itemtype, rewardCommonItem.itemid, itemTotalNum, rewardCommonItem.guid, rewardCommonItem.sort_arg1, rewardCommonItem.sort_arg2);
					}
				}
				else
				{
					cacheList.petEggList.Add((rewardCommonItem.itemid, rewardCommonItem.guid));
				}
				continue;
			}
			if (rewardCommonItem.itemtype == 5 || rewardCommonItem.itemtype == 30 || rewardCommonItem.itemtype == 44)
			{
				RewardManagerLuaBridge.MarkPetNewReddot(rewardCommonItem.guid);
				(int, int) petGrade = RewardManagerLuaBridge.GetPetGrade(rewardCommonItem.guid);
				cacheList.petList.Add((rewardCommonItem.guid, petGrade.Item1));
				continue;
			}
			if (rewardCommonItem.itemtype == 1)
			{
				if (rewardCommonItem.full_resonance)
				{
					AddVarItemsToFull(rewardCommonItem, cacheList);
					continue;
				}
				int num = 0;
				TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(rewardCommonItem.itemid);
				if (data != null)
				{
					num = data.rarity;
				}
				if (num >= 3)
				{
					cacheList.gachaShowList.Add(new RewardItemInfo
					{
						itemType = (uint)rewardCommonItem.itemtype,
						itemId = (uint)rewardCommonItem.itemid
					});
				}
				AddVarItemsToFull(rewardCommonItem, cacheList);
				continue;
			}
			if (rewardCommonItem.itemtype == 9)
			{
				if (RewardTableHelper.GetSoulEssenceRarity(rewardCommonItem.itemid) >= 3)
				{
					cacheList.gachaShowList.Add(new RewardItemInfo
					{
						itemType = (uint)rewardCommonItem.itemtype,
						itemId = (uint)rewardCommonItem.itemid
					});
				}
				AddVarItemsToFull(rewardCommonItem, cacheList);
				continue;
			}
			if (rewardCommonItem.itemtype == 34 || rewardCommonItem.itemtype == 37 || rewardCommonItem.itemtype == 39 || rewardCommonItem.itemtype == 40 || rewardCommonItem.itemtype == 41)
			{
				cacheList.fashionList.Add((rewardCommonItem.itemtype, rewardCommonItem.itemid));
				continue;
			}
			if (rewardCommonItem.itemtype == 25)
			{
				cacheList.mountSaddleList.Add(new CellBasicItemParams
				{
					itemType = rewardCommonItem.itemtype,
					itemId = rewardCommonItem.itemid,
					itemNum = 1,
					guid = rewardCommonItem.guid
				});
				continue;
			}
			bool flag = true;
			bool interactLimitFlag = false;
			if (RewardManagerLuaBridge.IsElementCurrency(rewardCommonItem.itemid))
			{
				if (!RewardManagerLuaBridge.GetShowElementCurrencyLimitFlag(rewardCommonItem.itemid))
				{
					if (RewardManagerLuaBridge.GetCurrencyNum(rewardCommonItem.itemid) >= RewardManagerLuaBridge.GetElementCurrencyMaxNum(rewardCommonItem.itemid))
					{
						interactLimitFlag = true;
						RewardManagerLuaBridge.SetShowElementCurrencyLimitFlag(rewardCommonItem.itemid, value: true);
					}
				}
				else
				{
					flag = false;
				}
			}
			if (!flag)
			{
				continue;
			}
			if (interactType == null)
			{
				interactType = new InteractType
				{
					interactSourcetype = 0,
					interactSourceToolType = 0
				};
			}
			interactType.interactLimitFlag = interactLimitFlag;
			int num2 = 3;
			num2 = ((!rewardShowTypeSpecified) ? (RewardTableHelper.GetShowTypeByTpl(rewardCommonItem, src) ?? 3) : rewards.rewardShowType);
			int itemTotalNum2 = GetItemTotalNum(rewardCommonItem);
			if (itemTotalNum2 > 0)
			{
				string txtCount = itemTotalNum2.ToString();
				switch (num2)
				{
				case 1:
					cacheList.listfly.Add(CloneFlyItem(rewardCommonItem, itemTotalNum2, txtCount));
					break;
				case 2:
					cacheList.listhalf.Add(new CellBasicItemParams
					{
						itemType = rewardCommonItem.itemtype,
						itemId = rewardCommonItem.itemid,
						itemNum = itemTotalNum2,
						guid = rewardCommonItem.guid
					});
					break;
				case 3:
					cacheList.listfull.Add(new CellBasicItemParams
					{
						itemType = rewardCommonItem.itemtype,
						itemId = rewardCommonItem.itemid,
						itemNum = itemTotalNum2,
						guid = rewardCommonItem.guid,
						sortArg1 = (uint)rewardCommonItem.sort_arg1,
						sortArg2 = (uint)rewardCommonItem.sort_arg2
					});
					break;
				case 5:
					cacheList.listleftMiddle.Add(rewardCommonItem);
					break;
				}
				cacheList.interactType = interactType;
			}
		}
	}

	private static void AddVarItemsToFull(RewardCommonItem item, RewardCacheList cacheList)
	{
		if (item.displayItems == null)
		{
			return;
		}
		foreach (RewardCommonItem displayItem in item.displayItems)
		{
			if (displayItem != null)
			{
				AddOrMergeToFull(cacheList, displayItem.itemtype, displayItem.itemid, displayItem.itemnum + displayItem.more_itemnum, displayItem.guid, displayItem.sort_arg1, displayItem.sort_arg2);
			}
		}
	}

	private static void SortFullList(List<CellBasicItemParams> listfull)
	{
		if (listfull == null || listfull.Count <= 1)
		{
			return;
		}
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>(listfull.Count);
		Dictionary<Protocal.Cs.CommonItem, CellBasicItemParams> dictionary = new Dictionary<Protocal.Cs.CommonItem, CellBasicItemParams>(listfull.Count);
		foreach (CellBasicItemParams item in listfull)
		{
			Protocal.Cs.CommonItem commonItem = new Protocal.Cs.CommonItem
			{
				itemtype = (uint)item.itemType,
				itemid = (uint)item.itemId,
				itemnum = (uint)item.itemNum,
				guid = item.guid,
				sortArg1 = item.sortArg1,
				sortArg2 = item.sortArg2
			};
			list.Add(commonItem);
			dictionary.set_Item(commonItem, item);
		}
		DataUtil.ParseRewardConfig(list, needSort: true);
		listfull.Clear();
		foreach (Protocal.Cs.CommonItem item2 in list)
		{
			listfull.Add(dictionary.get_Item(item2));
		}
	}

	private static void AddOrMergeToFull(RewardCacheList cacheList, int itemType, int itemId, int itemNum, ulong guid, int sortArg1 = 0, int sortArg2 = 0)
	{
		if (itemNum <= 0)
		{
			return;
		}
		for (int i = 0; i < cacheList.listfull.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = cacheList.listfull.get_Item(i);
			if (cellBasicItemParams.itemType == itemType && cellBasicItemParams.itemId == itemId)
			{
				cellBasicItemParams.itemNum += itemNum;
				return;
			}
		}
		cacheList.listfull.Add(new CellBasicItemParams
		{
			itemType = itemType,
			itemId = itemId,
			itemNum = itemNum,
			guid = guid,
			sortArg1 = (uint)sortArg1,
			sortArg2 = (uint)sortArg2
		});
	}

	private void SetShowListByTpl(RewardCommonItem item, int srcId, RewardCacheList cacheList)
	{
		int num = RewardTableHelper.GetShowTypeByTpl(item, srcId) ?? 3;
		int itemTotalNum = GetItemTotalNum(item);
		if (itemTotalNum > 0)
		{
			switch (num)
			{
			case 1:
				cacheList.listfly.Add(CloneFlyItem(item, itemTotalNum, itemTotalNum.ToString()));
				break;
			case 2:
				cacheList.listhalf.Add(new CellBasicItemParams
				{
					itemType = item.itemtype,
					itemId = item.itemid,
					itemNum = itemTotalNum,
					guid = item.guid
				});
				break;
			case 3:
				cacheList.listfull.Add(new CellBasicItemParams
				{
					itemType = item.itemtype,
					itemId = item.itemid,
					itemNum = itemTotalNum,
					guid = item.guid,
					sortArg1 = (uint)item.sort_arg1,
					sortArg2 = (uint)item.sort_arg2
				});
				break;
			}
		}
	}

	private static RewardCommonItem CloneFlyItem(RewardCommonItem v, int totalNum, string txtCount)
	{
		return new RewardCommonItem
		{
			itemtype = v.itemtype,
			itemid = v.itemid,
			itemnum = totalNum,
			guid = v.guid,
			sort_arg1 = v.sort_arg1,
			sort_arg2 = v.sort_arg2
		};
	}

	private static List<Protocal.Cs.CommonItem> ParseSortedRewardList(List<RewardCommonItem> items, bool needCombine)
	{
		return StoreItemsToProtoList(DataUtil.ParseRewardConfig(ToCommonItemList(items), needSort: true, null, needCombine));
	}

	private static List<Protocal.Cs.CommonItem> StoreItemsToProtoList(List<CommonItem> storeItems)
	{
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>(storeItems.Count);
		foreach (CommonItem storeItem in storeItems)
		{
			list.Add(new Protocal.Cs.CommonItem
			{
				itemid = storeItem.itemId,
				itemnum = storeItem.itemNum,
				itemtype = storeItem.itemType,
				guid = storeItem.guid,
				sortArg1 = storeItem.sortArg1,
				sortArg2 = storeItem.sortArg2
			});
		}
		return list;
	}

	private static List<Protocal.Cs.CommonItem> ToCommonItemList(List<RewardCommonItem> items)
	{
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>(items.Count);
		foreach (RewardCommonItem item in items)
		{
			list.Add(new Protocal.Cs.CommonItem
			{
				itemtype = (uint)item.itemtype,
				itemid = (uint)item.itemid,
				itemnum = (uint)item.itemnum,
				guid = item.guid,
				sortArg1 = (uint)item.sort_arg1,
				sortArg2 = (uint)item.sort_arg2
			});
		}
		return list;
	}

	private static RewardShowBundle ResolveRewardBundle(object rewards)
	{
		if (rewards is Rewards rewards2)
		{
			return RewardShowBundle.Create(rewards2);
		}
		if (rewards is RewardShowBundle result)
		{
			return result;
		}
		if (rewards is LuaTable luaTable)
		{
			RewardShowBundle rewardShowBundle = new RewardShowBundle();
			if (luaTable.ContainsKey("src"))
			{
				rewardShowBundle.src = luaTable.Get<int>("src");
			}
			if (luaTable.ContainsKey("ignoreQueueCheck"))
			{
				rewardShowBundle.ignoreQueueCheck = luaTable.Get<bool>("ignoreQueueCheck");
			}
			if (luaTable.ContainsKey("rewardShowType"))
			{
				rewardShowBundle.rewardShowType = luaTable.Get<int>("rewardShowType");
				rewardShowBundle.rewardShowTypeSpecified = rewardShowBundle.rewardShowType != 0;
			}
			if (luaTable.ContainsKey("showPetEggAsNormalReward"))
			{
				rewardShowBundle.showPetEggAsNormalReward = luaTable.Get<bool>("showPetEggAsNormalReward");
			}
			if (luaTable.ContainsKey("forceShow"))
			{
				rewardShowBundle.forceShow = luaTable.Get<bool>("forceShow");
			}
			if (luaTable.ContainsKey("title"))
			{
				rewardShowBundle.title = luaTable.Get<string>("title");
			}
			if (luaTable.ContainsKey("replaceIfSame"))
			{
				rewardShowBundle.replaceIfSame = luaTable.Get<bool>("replaceIfSame");
			}
			if (luaTable.ContainsKey("rewards"))
			{
				rewardShowBundle.ConstructList(luaTable.Get<object>("rewards"));
			}
			else
			{
				rewardShowBundle.ConstructList(luaTable);
			}
			return rewardShowBundle;
		}
		return null;
	}
}
