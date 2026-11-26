using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class GachaManager : BasePlay
{
	public enum GuaranteeTypeEnum
	{
		FiveStarUp = 1,
		FiveStar,
		FourStar
	}

	public class GachaHistory : IClass
	{
		public int itemId;

		public int itemType;

		public int itemNum;

		public int recordId;

		public int poolId;

		public long gachaTime;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			itemId = 0;
			itemType = 0;
			itemNum = 0;
			recordId = 0;
			poolId = 0;
			gachaTime = 0L;
		}
	}

	private SCGetGachaInfo gachaInfo;

	private readonly Dictionary<int, bool> gachaPoolOpenStates = new Dictionary<int, bool>();

	private long lastGachaPoolCheckSecond = -1L;

	private SCGachaHistoryNtf gachaHistoryRsp;

	private List<GachaHistory> listHistory = new List<GachaHistory>();

	private Dictionary<int, CardPoolDetail> cardPoolDetailCache = new Dictionary<int, CardPoolDetail>();

	private int currentGachaType;

	protected override void OnCreate()
	{
		NetManager.AddListener<SCGetGachaInfo>(CSProtoIDType.CSProtoGachaData, OnReceiveGachaInfo);
		NetManager.AddListener<SCDoGachaRsp>(CSProtoIDType.CSProtoGachaDraw, OnReceiveGacha);
		NetManager.AddListener<SCGachaRewardRsp>(CSProtoIDType.CSProtoGachaStep, OnReceiveGachaStep);
		NetManager.AddListener<SCGachaRewardRsp>(CSProtoIDType.CSProtoGachaUp, OnReceiveGachaUp);
		NetManager.AddListener<SCGachaRewardRsp>(CSProtoIDType.CSProtoGachaGetNewPlayerHero, OnReceiveGachaPlayerChooseerHero);
		NetManager.AddListener<SCGachaAimTargetRsp>(CSProtoIDType.CSProtoGachaAimTarget, OnReceiveGachaAimTarget);
		NetManager.AddListener<SCGachaHistoryNtf>(CSProtoIDType.CSProtoGachaHistoryNtf, OnReceiveGachaHistory);
		LuaShitManager.GameStore.DoAction<string, Action>("listenCallFunc", "gameStore_enterGame", OnEnterGame);
	}

	protected override void OnDispose()
	{
		NetManager.RemoveListener<SCGetGachaInfo>(CSProtoIDType.CSProtoGachaData, OnReceiveGachaInfo);
		NetManager.RemoveListener<SCDoGachaRsp>(CSProtoIDType.CSProtoGachaDraw, OnReceiveGacha);
		NetManager.RemoveListener<SCGachaRewardRsp>(CSProtoIDType.CSProtoGachaStep, OnReceiveGachaStep);
		NetManager.RemoveListener<SCGachaRewardRsp>(CSProtoIDType.CSProtoGachaUp, OnReceiveGachaUp);
		NetManager.RemoveListener<SCGachaRewardRsp>(CSProtoIDType.CSProtoGachaGetNewPlayerHero, OnReceiveGachaPlayerChooseerHero);
		NetManager.RemoveListener<SCGachaAimTargetRsp>(CSProtoIDType.CSProtoGachaAimTarget, OnReceiveGachaAimTarget);
		NetManager.RemoveListener<SCGachaHistoryNtf>(CSProtoIDType.CSProtoGachaHistoryNtf, OnReceiveGachaHistory);
		LuaShitManager.GameStore.DoAction<string, Action>("unListenCallFunc", "gameStore_enterGame", OnEnterGame);
		gachaPoolOpenStates.Clear();
		lastGachaPoolCheckSecond = -1L;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (gachaInfo == null || gachaInfo.gachaPools == null)
		{
			return;
		}
		double nowServer = TimeUtility.NowServer;
		long num = (long)nowServer;
		if (num == lastGachaPoolCheckSecond)
		{
			return;
		}
		lastGachaPoolCheckSecond = num;
		for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
		{
			int poolId = (int)gachaInfo.gachaPools.get_Item(i).gachaPool.poolId;
			bool flag = IsGachaPoolOpen(poolId, nowServer);
			if (!gachaPoolOpenStates.TryGetValue(poolId, out var value) || value != flag)
			{
				gachaPoolOpenStates.set_Item(poolId, flag);
				AzurWorld.RedDotMgr.MarkDirty($"GachaPoolNew_{poolId}");
				AzurWorld.RedDotMgr.MarkDirty($"GachaChoose_{poolId}");
				AzurWorld.RedDotMgr.MarkDirty($"GachaAimTarget_{poolId}");
				AzurWorld.RedDotMgr.MarkDirty($"GachaReward_{poolId}");
			}
		}
	}

	private void OnEnterGame()
	{
		if (gachaInfo != null)
		{
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				int poolId = (int)gachaInfo.gachaPools.get_Item(i).gachaPool.poolId;
				string id = $"GachaPoolNew_{poolId}";
				AzurWorld.RedDotMgr.MarkDirty(id);
			}
		}
	}

	public void ReqGachaInfo()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoGachaData);
	}

	private void OnReceiveGachaInfo(int errorCode, SCGetGachaInfo rspData)
	{
		gachaInfo = rspData;
		gachaPoolOpenStates.Clear();
		lastGachaPoolCheckSecond = -1L;
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("Gacha");
		double nowServer = TimeUtility.NowServer;
		if (rspData != null)
		{
			for (int i = 0; i < rspData.gachaPools.Count; i++)
			{
				int poolId = (int)rspData.gachaPools.get_Item(i).gachaPool.poolId;
				gachaPoolOpenStates.set_Item(poolId, IsGachaPoolOpen(poolId, nowServer));
				AzurWorld.RedDotMgr.RegistRedDot($"GachaPoolNew_{poolId}", parent, CheckGachaNewReddot);
				TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
				if (data != null && data.selfChoose != 0)
				{
					AzurWorld.RedDotMgr.RegistRedDot($"GachaChoose_{poolId}", parent, CheckGachaChooseReddot, isRefresh: true);
				}
				if (data != null && data.gachaType == 10)
				{
					AzurWorld.RedDotMgr.RegistRedDot($"GachaAimTarget_{poolId}", CheckGachaAimTargetReddot, isRefresh: true);
				}
			}
		}
		EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.GachaInfo);
	}

	public SCGetGachaInfo GetGachaInfo()
	{
		return gachaInfo;
	}

	public bool CanGacha(int poolId)
	{
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		if (data == null)
		{
			return false;
		}
		if (data.gachaLimit == 0)
		{
			return true;
		}
		if (gachaInfo == null || gachaInfo.gachaPools == null)
		{
			return false;
		}
		for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
		{
			GachaPoolInfo gachaPoolInfo = gachaInfo.gachaPools.get_Item(i);
			if (gachaPoolInfo.gachaPool.poolId == poolId)
			{
				return data.gachaLimit - gachaPoolInfo.gachaPool.poolDrawCount > 0;
			}
		}
		return false;
	}

	public void Gacha(int poolId, int drawCount, Action callback = null)
	{
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		if (data == null || !CanGacha(poolId) || !IsGachaAimTargetReady(poolId))
		{
			return;
		}
		TDGachaType data2 = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(data.gachaType);
		GachaPoolInfo gachaPoolInfo = GetGachaPoolInfo(poolId);
		if ((drawCount != 1 || !CheckFirstFree(data, gachaPoolInfo)) && !CheckGachaEnough(poolId, drawCount, data, data2))
		{
			return;
		}
		if (AzurWorld.SoulEssenceMgr.getSoulEssenceListCount() >= TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.autoClose = true;
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_tips_soulessencebag_full");
			pageCommonTipParams.confirmCallback = () =>
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("bagType", 1);
				UIManager.Open("pageBag", luaOptions);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			ReqGacha(poolId, drawCount);
			callback?.Invoke();
		}
	}

	private GachaPoolInfo GetGachaPoolInfo(int poolId)
	{
		if (gachaInfo == null || gachaInfo.gachaPools == null)
		{
			return null;
		}
		for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
		{
			if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == poolId)
			{
				return gachaInfo.gachaPools.get_Item(i);
			}
		}
		return null;
	}

	public bool IsGachaAimTargetReady(int poolId)
	{
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		if (data == null || data.gachaType != 10)
		{
			return true;
		}
		GachaPoolInfo gachaPoolInfo = GetGachaPoolInfo(poolId);
		if (gachaPoolInfo != null && gachaPoolInfo.gachaPool != null && gachaPoolInfo.gachaPool.aimedItemIds != null && gachaPoolInfo.gachaPool.aimedItemIds.Length != 0)
		{
			return gachaPoolInfo.gachaPool.aimedItemIds[0] != 0;
		}
		return false;
	}

	private bool CheckFirstFree(TDGacha gacha, GachaPoolInfo poolInfo)
	{
		if (gacha.specialRule == null || poolInfo == null || poolInfo.gachaPool == null)
		{
			return false;
		}
		for (int i = 0; i < gacha.specialRule.Count; i++)
		{
			if (string.Equals(gacha.specialRule.get_Item(i), "FIRST_FREE"))
			{
				return poolInfo.gachaPool.poolDrawCount == 0;
			}
		}
		return false;
	}

	private bool CheckGachaEnough(int poolId, int drawCount, TDGacha gacha, TDGachaType gachaType)
	{
		int costItem = gachaType.costItem;
		int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(costItem);
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, costItem);
		if (!ChargeUtil.CheckPaidDiamondNoDebt())
		{
			return false;
		}
		int num = drawCount;
		if (drawCount == 10 && gacha.tenPullDiscount > 0)
		{
			num = (int)((float)drawCount * ((float)gacha.tenPullDiscount / 10f));
		}
		bool flag = num <= itemNumByItemId;
		if (!flag)
		{
			List<TDCommonItemChange> originItemByChange = TDCommonItemChangeTable.GetOriginItemByChange(costItem);
			if (originItemByChange == null || originItemByChange.Count == 0)
			{
				MJLog.LogError("未找到配置合成 change:{0}", costItem);
				return false;
			}
			if (originItemByChange.Count > 1)
			{
				MJLog.LogError("commonitemchange表有重复的change:{0}", costItem);
				for (int i = 0; i < originItemByChange.Count; i++)
				{
					MJLog.LogError("重复的origins id:{0}", originItemByChange.get_Item(i).id);
				}
				return false;
			}
			TDCommonItemChange tDCommonItemChange = originItemByChange.get_Item(0);
			int itemNum = tDCommonItemChange.itemNum;
			int itemType = tDCommonItemChange.itemType;
			int itemId = tDCommonItemChange.itemId;
			int num2 = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", itemType, itemId);
			ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.autoClose = true;
			int num3 = num - itemNumByItemId;
			int num4 = num3 * itemNum;
			string txtContent;
			if (num2 >= num4)
			{
				txtContent = string.Format(TDWordsTable.GetValue("pay_needtickets_00"), num3, itemConfig.name, num4, itemConfig2.name);
				pageCommonTipParams.confirmCallback = () =>
				{
					ReqGacha(poolId, drawCount);
				};
			}
			else
			{
				List<TDCommonItemChange> originItemByChange2 = TDCommonItemChangeTable.GetOriginItemByChange(itemId);
				if (originItemByChange2 == null || originItemByChange2.Count != 1)
				{
					MJLog.LogError("commonitemchange表配置错误 change:{0}", itemId);
					return false;
				}
				TDCommonItemChange tDCommonItemChange2 = originItemByChange2.get_Item(0);
				ItemManager.ItemConfigData paidDiamondCfg = AzurWorld.ItemMgr.getItemConfig(tDCommonItemChange2.itemType, tDCommonItemChange2.itemId);
				int num5 = Mathf.CeilToInt((float)(num4 - num2) / (float)tDCommonItemChange2.itemNum);
				txtContent = string.Format(TDWordsTable.GetValue("pay_needtickets_01"), num3, itemConfig.name, num4, itemConfig2.name, num2, itemConfig2.name, num5, paidDiamondCfg.name);
				pageCommonTipParams.confirmCallback = () =>
				{
					ReqGacha(poolId, drawCount);
				};
				if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(tDCommonItemChange2.itemId) < num4 - num2)
				{
					pageCommonTipParams.autoClose = false;
					pageCommonTipParams.confirmCallback = () =>
					{
						UIManager.Close(UIPageName.pageCommonTip);
						PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
						pageCommonTipParams2.txtContent = TDWordsTable.Get("pay_needcrystal", paidDiamondCfg.name);
						pageCommonTipParams2.confirmCallback = () =>
						{
							AzurWorld.JumpMgr.JumpToCs(10066);
						};
						GameUtil.ShowCommonTip(pageCommonTipParams2);
					};
				}
			}
			pageCommonTipParams.txtContent = txtContent;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		return flag;
	}

	public void ReqGacha(int poolId, int drawCount)
	{
		CSDoGachaReq cSDoGachaReq = ProtoFactory.Get<CSDoGachaReq>();
		cSDoGachaReq.poolId = (uint)poolId;
		cSDoGachaReq.drawCount = (uint)drawCount;
		NetManager.SendMessage(CSProtoIDType.CSProtoGachaDraw, cSDoGachaReq);
	}

	private void OnReceiveGacha(int errorCode, SCDoGachaRsp rspData)
	{
		List<GachaResult> gachaResults = rspData.gachaResults;
		if (gachaResults == null || gachaInfo == null || gachaInfo.gachaPools == null || rspData.poolInfo == null)
		{
			return;
		}
		for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
		{
			if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == rspData.poolInfo.gachaPool.poolId)
			{
				gachaInfo.gachaPools.get_Item(i).gachaPool = rspData.poolInfo.gachaPool;
				gachaInfo.gachaPools.get_Item(i).pities.Clear();
				gachaInfo.gachaPools.get_Item(i).pities.AddRange(rspData.poolInfo.pities);
			}
			if (rspData.otherPoolInfos == null)
			{
				continue;
			}
			for (int j = 0; j < rspData.otherPoolInfos.Count; j++)
			{
				if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == rspData.otherPoolInfos.get_Item(j).gachaPool.poolId)
				{
					gachaInfo.gachaPools.get_Item(i).gachaPool = rspData.otherPoolInfos.get_Item(j).gachaPool;
					gachaInfo.gachaPools.get_Item(i).pities.Clear();
					gachaInfo.gachaPools.get_Item(i).pities.AddRange(rspData.otherPoolInfos.get_Item(j).pities);
				}
			}
		}
		int poolId = (int)rspData.poolInfo.gachaPool.poolId;
		PageGachaShowShowOptions pageGachaShowShowOptions = ClassManager.Get<PageGachaShowShowOptions>();
		pageGachaShowShowOptions.gachas = gachaResults;
		pageGachaShowShowOptions.poolId = poolId;
		if (gachaResults.Count > 0)
		{
			pageGachaShowShowOptions.isGuaranteeTriggered = CheckGuaranteeTriggered(poolId, gachaResults.Count);
		}
		UIManager.Open("pageGachaShow", pageGachaShowShowOptions, null, ignoreQueue: true);
		UIManager.Close("pageGachaResult");
		EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.RefreshCurrentGachaPool);
		AzurWorld.RedDotMgr.MarkDirty($"GachaReward_{rspData.poolInfo.gachaPool.poolId}");
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData((int)rspData.poolInfo.gachaPool.poolId);
		if (data != null && data.selfChoose != 0)
		{
			AzurWorld.RedDotMgr.MarkDirty($"GachaChoose_{rspData.poolInfo.gachaPool.poolId}");
		}
	}

	private bool CheckGuaranteeTriggered(int poolId, int drawCount)
	{
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		GachaPoolInfo gachaPoolInfo = GetGachaPoolInfo(poolId);
		if (data == null || data.guaranteeId == null || gachaPoolInfo == null || gachaPoolInfo.pities == null)
		{
			return false;
		}
		foreach (GachaPity pity in gachaPoolInfo.pities)
		{
			if (data.guaranteeId.Contains((int)pity.pityId) && drawCount > pity.pityCount)
			{
				return true;
			}
		}
		return false;
	}

	public void ReqGachaStep(int poolId)
	{
	}

	private void OnReceiveGachaStep(int errorCode, SCGachaRewardRsp rspData)
	{
		GachaPoolInfo gachaPoolInfo = null;
		if (rspData != null && gachaInfo != null && gachaInfo.gachaPools != null)
		{
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == rspData.gachaPool.poolId)
				{
					gachaInfo.gachaPools.get_Item(i).gachaPool = rspData.gachaPool;
					gachaPoolInfo = gachaInfo.gachaPools.get_Item(i);
					break;
				}
			}
		}
		if (gachaPoolInfo != null)
		{
			EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.RefreshCurrentGachaPool, VarList.Get() < gachaPoolInfo);
		}
		AzurWorld.RedDotMgr.MarkDirty($"GachaReward_{rspData.gachaPool.poolId}");
		if (rspData.rewards != null)
		{
			DataUtil.ParseRewardConfig(rspData.rewards.rewards, needSort: true);
			AzurWorld.RewardManager.ShowReward(rspData.rewards, 0, fromShop: false, sort: false);
		}
	}

	public void ReqGachaUp(int poolId)
	{
	}

	private void OnReceiveGachaUp(int errorCode, SCGachaRewardRsp rspData)
	{
		GachaPoolInfo gachaPoolInfo = null;
		if (rspData != null && gachaInfo != null && gachaInfo.gachaPools != null)
		{
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == rspData.gachaPool.poolId)
				{
					gachaInfo.gachaPools.get_Item(i).gachaPool = rspData.gachaPool;
					gachaPoolInfo = gachaInfo.gachaPools.get_Item(i);
					break;
				}
			}
		}
		if (gachaPoolInfo != null)
		{
			EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.RefreshCurrentGachaPool, VarList.Get() < gachaPoolInfo);
		}
		AzurWorld.RedDotMgr.MarkDirty($"GachaReward_{rspData.gachaPool.poolId}");
		if (rspData.rewards != null)
		{
			DataUtil.ParseRewardConfig(rspData.rewards.rewards, needSort: true);
			AzurWorld.RewardManager.ShowReward(rspData.rewards, 0, fromShop: false, sort: false);
		}
	}

	public void ReqGachaPlayChooseerHero(int poolId, int[] chooseIds)
	{
		CSGacheChooseReq cSGacheChooseReq = ProtoFactory.Get<CSGacheChooseReq>();
		cSGacheChooseReq.poolId = (uint)poolId;
		if (chooseIds != null && chooseIds.Length != 0)
		{
			cSGacheChooseReq.itemId = (uint)chooseIds[0];
			uint[] array = new uint[chooseIds.Length];
			for (int i = 0; i < chooseIds.Length; i++)
			{
				array[i] = (uint)chooseIds[i];
			}
			cSGacheChooseReq.itemIdRepeateds = array;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoGachaGetNewPlayerHero, cSGacheChooseReq);
	}

	public void ReqGachaSoulessenceChooseUp(int poolId, int soulessenceId)
	{
		CSGachaAimTargetReq cSGachaAimTargetReq = ProtoFactory.Get<CSGachaAimTargetReq>();
		cSGachaAimTargetReq.poolId = (uint)poolId;
		cSGachaAimTargetReq.itemId = (uint)soulessenceId;
		NetManager.SendMessage(CSProtoIDType.CSProtoGachaAimTarget, cSGachaAimTargetReq);
	}

	private void OnReceiveGachaAimTarget(int errorCode, SCGachaAimTargetRsp rspData)
	{
		if (rspData == null || rspData.gachaPool == null || gachaInfo == null || gachaInfo.gachaPools == null)
		{
			return;
		}
		uint poolId = rspData.gachaPool.poolId;
		for (int num = gachaInfo.gachaPools.Count - 1; num >= 0; num--)
		{
			if (gachaInfo.gachaPools.get_Item(num).gachaPool.poolId == poolId)
			{
				gachaInfo.gachaPools.get_Item(num).gachaPool = rspData.gachaPool;
				break;
			}
		}
		AzurWorld.RedDotMgr.MarkDirty($"GachaChoose_{poolId}");
		AzurWorld.RedDotMgr.MarkDirty($"GachaAimTarget_{poolId}");
		EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.RefreshCurrentGachaPool);
		UIManager.Close("pageGachaChooseUp");
	}

	private void OnReceiveGachaPlayerChooseerHero(int errorCode, SCGachaRewardRsp rspData)
	{
		if (rspData.rewards != null)
		{
			DataUtil.ParseRewardConfig(rspData.rewards.rewards, needSort: true);
			AzurWorld.RewardManager.ShowReward(rspData.rewards, 0, fromShop: false, sort: false);
		}
		if (rspData == null || gachaInfo == null || gachaInfo.gachaPools == null)
		{
			return;
		}
		uint poolId = rspData.gachaPool.poolId;
		for (int num = gachaInfo.gachaPools.Count - 1; num >= 0; num--)
		{
			if (gachaInfo.gachaPools.get_Item(num).gachaPool.poolId == poolId)
			{
				gachaInfo.gachaPools.get_Item(num).gachaPool = rspData.gachaPool;
				break;
			}
		}
		AzurWorld.RedDotMgr.MarkDirty($"GachaChoose_{poolId}");
		EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.RefreshCurrentGachaPool);
		UIManager.Close("pageGachaChoose");
		UIManager.Close("pageGachaChooseUp");
	}

	private bool IsGachaPoolOpen(int poolId, double nowServer)
	{
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		if (data == null || !GameUtil.GetTimelimitById(data.timelimit, out var startTime, out var endTime))
		{
			return false;
		}
		if (startTime <= nowServer)
		{
			return nowServer <= endTime;
		}
		return false;
	}

	private bool CheckGachaNewReddot(RedDotNode node)
	{
		string name = node.name;
		int key = int.Parse(name.Split('_')[1]);
		if (!AzurWorld.RedDotMgr.HaveNew(name))
		{
			GameUtil.GetTimelimitById(TDBaseTable<TDGachaTable, TDGacha, int>.GetData(key).timelimit, out var startTime, out var endTime);
			if (startTime <= TimeUtility.NowServer && endTime >= TimeUtility.NowServer)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private bool CheckGachaRwdReddot(RedDotNode node)
	{
		int num = int.Parse(node.name.Split('_')[1]);
		if (gachaInfo != null && gachaInfo.gachaPools != null)
		{
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				GachaPool gachaPool = gachaInfo.gachaPools.get_Item(i).gachaPool;
				if (gachaPool.poolId != num)
				{
					continue;
				}
				if (gachaPool.poolDrawCount > gachaPool.receivedStageCount)
				{
					foreach (KeyValuePair<int, TDGachaStep> item in TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance())
					{
						if (item.Value.stepCount > gachaPool.receivedStageCount && item.Value.stepCount <= gachaPool.poolDrawCount)
						{
							return true;
						}
					}
				}
				if (gachaPool.drawUpHeroCount <= gachaPool.receivedUpCount)
				{
					continue;
				}
				foreach (KeyValuePair<int, TDGachaUpReward> item2 in TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance())
				{
					if (item2.Value.upCount > gachaPool.receivedUpCount && item2.Value.upCount <= gachaPool.drawUpHeroCount)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckGachaChooseReddot(RedDotNode node)
	{
		int num = int.Parse(node.name.Split('_')[1]);
		if (gachaInfo != null && gachaInfo.gachaPools != null)
		{
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				GachaPool gachaPool = gachaInfo.gachaPools.get_Item(i).gachaPool;
				if (gachaPool.poolId == num)
				{
					return GetSelfChooseClaimCount(num) - (int)gachaPool.receivedSelfChooseCount > 0;
				}
			}
		}
		return false;
	}

	private bool CheckGachaAimTargetReddot(RedDotNode node)
	{
		int poolId = int.Parse(node.name.Split('_')[1]);
		return !IsGachaAimTargetReady(poolId);
	}

	public CardPoolDetail GetCardPoolDetail(int poolId)
	{
		if (cardPoolDetailCache.TryGetValue(poolId, out var value))
		{
			return value;
		}
		return null;
	}

	public void ReqHttpGachaPoolDetail(int poolId, Action<CardPoolDetail> callback)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string tag = InfoManager.SelectServer.tag;
		dictionary.Add("serverId", int.Parse((tag == null) ? "0" : tag));
		dictionary.Add("poolId", poolId);
		string text = JsonMapper.ToJson(dictionary);
		string value = CommonUtil.CreateSignNew(text, InfoManager.LaunchKey);
		KeyValuePair<string, string>[] headers = new KeyValuePair<string, string>[2]
		{
			KeyValuePair.Create("Content-Type", "application/json"),
			KeyValuePair.Create("client_sign", value)
		};
		NetSupport.RequestUrlByTask(VersionClientUrlBuilder.Build(InfoManager.ApiUrl, "gachapooldetail"), backupUrls: VersionClientUrlBuilder.BuildMany(InfoManager.ApiUrlBackList, "gachapooldetail"), method: "POST", headers: headers, postContent: text, onComplete: (bool over, string url, string rsp) =>
		{
			if (!over || string.IsNullOrEmpty(rsp))
			{
				MJLog.LogError("请求卡池详情数据失败");
			}
			else
			{
				CardPoolMsg cardPoolMsg = JsonMapper.ToObject<CardPoolMsg>(rsp);
				if (cardPoolMsg.code == 0 && cardPoolMsg.data != null)
				{
					callback(cardPoolMsg.data.detail);
				}
				else
				{
					MJLog.LogError("请求卡池详情数据失败，错误码：{0},错误信息:{1}", cardPoolMsg.code, cardPoolMsg.message);
				}
			}
		});
	}

	public void ClearGachaHistory()
	{
		currentGachaType = 0;
		for (int i = 0; i < listHistory.Count; i++)
		{
			ClassManager.Free(listHistory.get_Item(i));
		}
		listHistory.Clear();
		gachaHistoryRsp = null;
	}

	public void ReqGachaHistory(int gachaType, long cursor, int selectNum)
	{
		CSGetGachaHistoryReq cSGetGachaHistoryReq = ProtoFactory.Get<CSGetGachaHistoryReq>();
		cSGetGachaHistoryReq.gachaType = (uint)gachaType;
		cSGetGachaHistoryReq.cursor = (ulong)cursor;
		cSGetGachaHistoryReq.selectNum = (uint)selectNum;
		NetManager.SendMessage(CSProtoIDType.CSProtoGachaHistory, cSGetGachaHistoryReq);
		currentGachaType = gachaType;
	}

	public void OnReceiveGachaHistory(int errorCode, SCGachaHistoryNtf rspData)
	{
		gachaHistoryRsp = rspData;
		for (int i = 0; i < rspData.items.Count; i++)
		{
			GachaHistoryItem gachaHistoryItem = rspData.items.get_Item(i);
			for (int j = 0; j < gachaHistoryItem.items.Count; j++)
			{
				GachaHistory gachaHistory = ClassManager.Get<GachaHistory>();
				gachaHistory.recordId = (int)gachaHistoryItem.recordId;
				gachaHistory.poolId = (int)gachaHistoryItem.poolId;
				gachaHistory.gachaTime = (long)gachaHistoryItem.gachaTime;
				RewardItemInfo rewardItemInfo = gachaHistoryItem.items.get_Item(j);
				gachaHistory.itemId = (int)rewardItemInfo.itemId;
				gachaHistory.itemNum = (int)rewardItemInfo.itemNum;
				gachaHistory.itemType = (int)rewardItemInfo.itemType;
				listHistory.Add(gachaHistory);
			}
		}
		if (rspData != null && rspData.items != null)
		{
			EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.GachaHistory);
		}
	}

	public SCGachaHistoryNtf GetGachaHistory()
	{
		return gachaHistoryRsp;
	}

	public List<GachaHistory> GetGachaHistoryList()
	{
		return listHistory;
	}

	public int GetSelfChooseClaimCount(int poolId)
	{
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(poolId);
		if (data == null || data.selfChoose <= 0)
		{
			return 0;
		}
		GachaPool gachaPool = null;
		if (gachaInfo != null && gachaInfo.gachaPools != null)
		{
			for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
			{
				if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == poolId)
				{
					gachaPool = gachaInfo.gachaPools.get_Item(i).gachaPool;
					break;
				}
			}
		}
		if (gachaPool == null || gachaPool.poolDrawCount < data.selfChoose)
		{
			return 0;
		}
		int result = 1;
		if (data.selfChooseLoop > 0)
		{
			result = 1 + ((int)gachaPool.poolDrawCount - data.selfChoose) / data.selfChooseLoop;
		}
		return result;
	}
}
