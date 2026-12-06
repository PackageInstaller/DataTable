using System;
using App.GameLogic.Model;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace App.GameLogic.Controller;

public class Ctrl_Gacha : UIController<GachaModel>
{
	private int _jumpPoolId;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_UpdateData>(CallBack_UpdateData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_JumpPage>(CallBack_JumpPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_RefreshPoolOpen>(CallBack_RefreshPoolOpen);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_UpdateData>(CallBack_UpdateData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_JumpPage>(CallBack_JumpPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_RefreshPoolOpen>(CallBack_RefreshPoolOpen);
	}

	public int GetCurrGachaPage()
	{
		return Model.NowDetailPage;
	}

	private void CallBack_UpdateData()
	{
		Model.Proto_GetGachaPoolList(() =>
		{
			FlushData_UpdatePool();
		});
	}

	private void CallBack_JumpPage(int poolId)
	{
		_jumpPoolId = poolId;
	}

	private void CallBack_RefreshPoolOpen(int detailId)
	{
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		if (currGachaDetail != null && detailId == currGachaDetail.ID)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RefreshGachaPool>()?.Invoke(Model.GetCurrGachaDetail(), Model.GetGachaPoolInfo(currGachaDetail.detailId));
		}
	}

	public void InitData()
	{
		Model.NowDetailPage = 0;
		Model.Proto_GetGachaPoolList(() =>
		{
			FlushData_UpdatePool();
			FlushData_JumpToPool();
		});
	}

	public void RP_SelectGachaPool(int pageIndex)
	{
		Model.NowDetailPage = pageIndex;
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		if (currGachaDetail != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RefreshGachaPool>()?.Invoke(Model.GetCurrGachaDetail(), Model.GetGachaPoolInfo(currGachaDetail.detailId));
			FlushData_RefreshOptionalBtn();
		}
	}

	public void GachaCard(int count, Action action = null)
	{
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		if (currGachaDetail == null)
		{
			return;
		}
		int gachaPoolId = currGachaDetail.detailId;
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(gachaPoolId);
		if (data == null)
		{
			return;
		}
		int num = data.maxLotteryCount;
		ProtoData_Gacha__getPool gachaPoolInfo = Model.GetGachaPoolInfo(gachaPoolId);
		if (gachaPoolInfo != null)
		{
			num = data.maxLotteryCount - gachaPoolInfo.count;
		}
		if (num < count)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1001"));
			return;
		}
		if (GachaDailyLimit.HasDailyLimit(gachaPoolId) && GachaDailyLimit.GetDailyRemainCount(gachaPoolId) < count)
		{
			GachaDailyLimit.ShowDailyLimitNotEnoughTip();
			return;
		}
		int coinId = data.gachaCoinId;
		int num2 = ((count == 10) ? GetGachaPoolTenCost(gachaPoolId) : count);
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(coinId);
		if (itemNumber < num2)
		{
			EasyBuy.QuickExchange(coinId, num2 - itemNumber, () =>
			{
				DoGachaWithDailyLimit(gachaPoolId, count, coinId, action);
			});
		}
		else
		{
			DoGachaWithDailyLimit(gachaPoolId, count, coinId, action);
		}
	}

	private void DoGachaWithDailyLimit(int gachaPoolId, int count, int coinId, Action action)
	{
		int num = (GachaDailyLimit.HasDailyLimit(gachaPoolId) ? GachaDailyLimit.GetBindShopItemId(gachaPoolId) : 0);
		if (num <= 0)
		{
			Model.Proto_GachaLottery(gachaPoolId, count, coinId, () =>
			{
				FlushData_UpdatePool();
				FlushData_RefreshOptionalBtn();
				action?.Invoke();
			});
			return;
		}
		GachaDailyLimit.SilentBuy(num, count, () =>
		{
			Model.Proto_GachaLottery(gachaPoolId, count, coinId, () =>
			{
				FlushData_UpdatePool();
				FlushData_RefreshOptionalBtn();
				action?.Invoke();
			});
		});
	}

	public void InitGachaDetail()
	{
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		if (currGachaDetail != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_InitDetailData>()?.Invoke(currGachaDetail);
		}
	}

	public void GetGachaHistory()
	{
		Model.TryGetGachaHIstoryStr();
	}

	public int GetGachaPoolTenCost(int poolId)
	{
		int result = 10;
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(poolId);
		if (data != null)
		{
			int num = 0;
			ProtoData_Gacha__getPool gachaPoolInfo = Model.GetGachaPoolInfo(poolId);
			if (gachaPoolInfo != null)
			{
				num = gachaPoolInfo.discount;
			}
			result = ((!GLMisc.CheckInDateTime(data.discountStartDate, data.discountEndDate) || num >= data.discountCount) ? (GLMisc.ParseVec2FromStr_noCache(data.lotteryItemCost).y * 10) : GLMisc.ParseVec2FromStr_noCache(data.discountCost).y);
		}
		return result;
	}

	public void RP_CharacterOptional()
	{
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		if (currGachaDetail == null)
		{
			return;
		}
		ProtoData_Gacha__optionalInfo gachaOptionalInfo = Model.GetGachaOptionalInfo(currGachaDetail.flag);
		if (gachaOptionalInfo != null)
		{
			GameData_GachaRuleExt data = Singleton<DataHub>.Get().GetData<GameData_GachaRuleExt>(currGachaDetail.flag);
			if (data != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaOptional });
				Singleton<SignalManager>.Get().Find<Signal_Flush_GachaOptional_RefreshPanel>()?.Invoke(data.ID, gachaOptionalInfo);
			}
		}
	}

	public void RP_SelectOptionalReward(int id, int target)
	{
		Model.proto_Gacha__selectReward(id, target, () =>
		{
			FlushData_RefreshOptionalBottom();
			FlushData_RefreshOptionalBtn();
		});
	}

	public void RP_GotoPlayBuddy(int buddyId)
	{
		Singleton<DataModelManager>.Get().GetModel<BuddyPlayModel>().SetData(buddyId);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BuddyPlay });
	}

	private void FlushData_RefreshOptionalBtn()
	{
		bool flag = false;
		bool isShowRed = false;
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		ProtoData_Gacha__optionalInfo gachaOptionalInfo = Model.GetGachaOptionalInfo(currGachaDetail.flag);
		GameData_GachaRuleExt data = Singleton<DataHub>.Get().GetData<GameData_GachaRuleExt>(currGachaDetail.flag);
		string progress = string.Empty;
		if (currGachaDetail != null && gachaOptionalInfo != null && data != null)
		{
			int rewardCount = gachaOptionalInfo.rewardCount;
			int count = data.Count;
			int count2 = gachaOptionalInfo.count;
			if (data.Repeat == 1)
			{
				int num = count * (rewardCount + 1);
				flag = true;
				isShowRed = count2 >= num;
				int val = count2 - rewardCount * count;
				progress = $"{Math.Max(val, 0)}/{count}";
			}
			else
			{
				flag = rewardCount < 1;
				isShowRed = flag && count2 >= count;
				progress = $"{count2}/{count}";
			}
		}
		Singleton<RedManager>.Get().UpdateGachaPoolRed(currGachaDetail.detailId, isShowRed);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_RefreshOptionalBtn>()?.Invoke(flag, isShowRed, progress);
	}

	private void FlushData_RefreshOptionalBottom()
	{
		GameData_GachaDetail currGachaDetail = Model.GetCurrGachaDetail();
		if (currGachaDetail != null)
		{
			ProtoData_Gacha__optionalInfo gachaOptionalInfo = Model.GetGachaOptionalInfo(currGachaDetail.flag);
			if (gachaOptionalInfo != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_GachaOptional_RefreshBottom>()?.Invoke(gachaOptionalInfo);
			}
		}
	}

	private void FlushData_UpdatePool()
	{
		Model.InitGachaDetailList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_InitData>()?.Invoke(Model.AllGachaDetailList, Model.GachaGETPools);
		if (Model.NowDetailPage > Model.AllGachaDetailList.Count)
		{
			Model.NowDetailPage = 0;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_SwitchPage>()?.Invoke(Model.NowDetailPage);
	}

	private void FlushData_JumpToPool()
	{
		if (_jumpPoolId == 0)
		{
			return;
		}
		for (int i = 0; i < Model.AllGachaDetailList.Count; i++)
		{
			if (_jumpPoolId == Model.AllGachaDetailList.get_Item(i).detailId)
			{
				Model.NowDetailPage = i;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_SwitchPage>()?.Invoke(Model.NowDetailPage);
			}
		}
		_jumpPoolId = 0;
	}

	public bool CheckGachaPoolIsJudgeCount(int poolId)
	{
		GameData_GachaPool data = Singleton<DataHub>.Get().GetData<GameData_GachaPool>(poolId);
		if (data != null && !Model.IsGachaPoolActive(data))
		{
			return false;
		}
		return true;
	}
}
