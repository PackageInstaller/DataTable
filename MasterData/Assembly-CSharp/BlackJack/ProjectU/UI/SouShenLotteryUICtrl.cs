using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenLotteryUICtrl : UIControllerBase
{
	private enum BtnStateEnum
	{
		jump,
		select,
		over
	}

	private GameObjectPool<SouShenCardItemUIController> m_cardItemPool;

	private List<SouShenCardItemUIController> m_cardCtrlList = new List<SouShenCardItemUIController>();

	private Dictionary<int, int> m_selectCardDic = new Dictionary<int, int>();

	public Action ActionOnClickOver;

	private List<int> m_cards;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CardFXGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cardGroupState;

	[AutoBind("./Detail/CardFXGroup/CardDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardParent;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupState;

	[AutoBind("./Detail/ButtonGroup/JumpOverButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jumpOverButton;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./Detail/ButtonGroup/ExtractButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	private BtnStateEnum m_btnState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardItemPool = new GameObjectPool<SouShenCardItemUIController>();
		m_cardItemPool.Setup(SouShenCardItemUIController.GetCardGameObject(), m_cardParent);
		m_jumpOverButton.onClick.AddListener(OnJumpPlayClick);
	}

	public UIProcess CreateUIProcess(bool p1, bool p2 = true)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p3;
		if (p1)
		{
			p3 = (p2 ? "Show1" : "Show");
		}
		else
		{
			p3 = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, p3);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(List<int> p1, List<int> p2, bool p3)
	{
		m_cards = p2;
		m_selectCardDic.Clear();
		m_btnState = ((!p3) ? BtnStateEnum.over : BtnStateEnum.jump);
		m_cardItemPool.Deactive();
		m_cardCtrlList.Clear();
		int num = 0;
		bool p4 = !p3;
		foreach (int item in p1)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out var p5);
			if (p5)
			{
				souShenCardItemUIController.Init();
				souShenCardItemUIController.EventOnClick = OnCardItemClick;
			}
			if (!p3)
			{
				p4 = IsCardNew(item);
			}
			souShenCardItemUIController.UpdateItem(num, item, p3: true, 1, p4, p6: false);
			num++;
			m_cardCtrlList.Add(souShenCardItemUIController);
		}
		UpdateBtnState();
	}

	public void NormalShow()
	{
		m_btnState = BtnStateEnum.over;
		m_selectCardDic.Clear();
		int num = 0;
		foreach (int card in m_cards)
		{
			m_selectCardDic.set_Item(num, card);
			num++;
		}
		UpdateBtnState();
	}

	public void PlayShuffleAni()
	{
		int count = m_cardCtrlList.Count;
		for (int i = 0; i < count; i++)
		{
			Action p = null;
			if (i == count - 1)
			{
				p = CardGroupUpset;
			}
			m_cardCtrlList.get_Item(i).SetTurn(p1: false, p2: true, p3: false, p);
		}
	}

	public bool CanClose()
	{
		return m_btnState == BtnStateEnum.over;
	}

	private void OnJumpPlayClick()
	{
		m_btnState = BtnStateEnum.select;
		m_cardGroupState.SetToUIStateExtra("JumpOver", p2: true);
		foreach (SouShenCardItemUIController cardCtrl in m_cardCtrlList)
		{
			cardCtrl.SetGuideState(p1: true);
		}
		UpdateBtnState();
	}

	private void CardGroupUpset()
	{
		if (m_btnState != BtnStateEnum.jump)
		{
			return;
		}
		m_cardGroupState.SetToUIStateExtra("Upset", p2: false, p3: true, (bool p1) =>
		{
			if (p1)
			{
				foreach (SouShenCardItemUIController cardCtrl in m_cardCtrlList)
				{
					cardCtrl.SetGuideState();
				}
				m_btnState = BtnStateEnum.select;
				UpdateBtnState();
			}
		});
	}

	private void OnCardItemClick(int p1, int p2)
	{
		if (m_btnState == BtnStateEnum.jump)
		{
			return;
		}
		if (m_selectCardDic.ContainsKey(p1))
		{
			if (BattleStaticVar.mainBattle == null)
			{
				SouShenCardDetailUITask.StartUITask(null, 0, m_selectCardDic.get_Item(p1));
			}
			else
			{
				SouShenCardDetailUITask.StartUITask(null, m_selectCardDic.get_Item(p1), p3: false);
			}
			return;
		}
		if (m_btnState == BtnStateEnum.over)
		{
			if (ActionOnClickOver != null)
			{
				ActionOnClickOver();
			}
			return;
		}
		int count = m_selectCardDic.Count;
		int newCardId = m_cards.GetValueSafely(count, 0);
		SouShenCardItemUIController ctrl = m_cardCtrlList.get_Item(p1);
		if (ctrl != null)
		{
			ctrl.UpdateItem(p1, newCardId, p3: false, 1, p5: false, p6: false);
			ctrl.SetTurn(p1: true, p2: true, p3: false, () =>
			{
				ctrl.UpdateItem(p1, newCardId, p3: true, 1, IsCardNew(newCardId), p6: false);
			});
		}
		m_selectCardDic.set_Item(p1, newCardId);
		if (m_selectCardDic.Count >= m_cards.Count)
		{
			m_btnState = BtnStateEnum.over;
		}
		UpdateBtnState();
	}

	private void UpdateBtnState()
	{
		switch (m_btnState)
		{
		case BtnStateEnum.jump:
			m_buttonGroupState.SetToUIStateExtra("Ani");
			break;
		case BtnStateEnum.select:
		{
			m_buttonGroupState.SetToUIStateExtra("Extract");
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShouShenLotteryInfo);
			m_text.text = string.Format(format, m_cards.Count - m_selectCardDic.Count);
			break;
		}
		case BtnStateEnum.over:
			m_buttonGroupState.SetToUIStateExtra("ClickToContinue");
			break;
		}
	}

	private bool IsCardNew(int p1)
	{
		int num = GameStaticVar.gamePlayer._0024mcD(p1);
		int num2 = Enumerable.Count(m_cards, (int num3) => num3 == p1);
		return num == num2;
	}
}
