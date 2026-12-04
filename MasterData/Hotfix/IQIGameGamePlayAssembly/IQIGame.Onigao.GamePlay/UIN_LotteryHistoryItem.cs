using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryHistoryItem : UIBaseNode
{
	protected class UIB_UIN_LotteryHistoryItem
	{
		public ExText txtType { get; protected set; }

		public ExText txtName { get; protected set; }

		public ExText txtTime { get; protected set; }

		public GameObject bgRowOdd { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txtType", out var value);
			txtType = value;
			__binding.TryGetVariableValue<ExText>("txtName", out var value2);
			txtName = value2;
			__binding.TryGetVariableValue<ExText>("txtTime", out var value3);
			txtTime = value3;
			__binding.TryGetVariableValue<GameObject>("bgRowOdd", out var value4);
			bgRowOdd = value4;
		}
	}

	protected UIB_UIN_LotteryHistoryItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryHistoryItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(LotteryHistoryPOD lotteryHistoryPOD, int index)
	{
		int num = index % 2;
		ui.bgRowOdd.SetActive(num == 1);
		LotteryCardPOD card = lotteryHistoryPOD.card;
		CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(card.cardId);
		string text = string.Empty;
		string text2 = string.Empty;
		int quality = 0;
		if (cfgLotteryCard != null)
		{
			if (cfgLotteryCard.HeroId == 0)
			{
				CfgItem cfgItem = TableCenter.item.Get(cfgLotteryCard.ItemId);
				text = cfgItem.TypeDesc;
				text2 = cfgItem.Name;
				quality = cfgItem.Quality;
			}
			else
			{
				CfgHero cfgHero = TableCenter.hero.Get(cfgLotteryCard.HeroId);
				text = APIUILotteryHistory.GetCardHeroTypeStr();
				text2 = cfgHero.Name;
				quality = cfgHero.GetDefaultBigStar() + 2;
			}
		}
		ui.txtType.text = APIUILotteryHistory.GetQualityColorText(text, quality);
		ui.txtName.text = APIUILotteryHistory.GetQualityColorText(text2, quality);
		int time = lotteryHistoryPOD.time;
		string text3 = Singleton<GameServerModule>.Instance.GetDateTime(time.SecToMilliTimestamp()).ToString("yyyy-MM-dd HH:mm");
		ui.txtTime.text = APIUILotteryHistory.GetQualityColorText(text3, quality);
	}
}
