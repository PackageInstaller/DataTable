using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryIntroCategory : UIBaseNode
{
	protected class UIB_UIN_LotteryIntroCategory
	{
		public ExText textName { get; protected set; }

		public RectTransform itemRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<RectTransform>("itemRoot", out var value2);
			itemRoot = value2;
		}
	}

	protected UIB_UIN_LotteryIntroCategory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryIntroCategory();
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

	public void Show(UILotteryTips.Category category, List<CfgLotteryCard> cards, UIItemPool<UIN_LotteryIntroItem> itemPool)
	{
		ui.textName.text = APIUILotteryTips.GetCategoryName(category);
		foreach (CfgLotteryCard card in cards)
		{
			UIN_LotteryIntroItem one = itemPool.GetOne();
			one.Show(card);
			one.transform.SetParent(ui.itemRoot, worldPositionStays: false);
		}
	}
}
