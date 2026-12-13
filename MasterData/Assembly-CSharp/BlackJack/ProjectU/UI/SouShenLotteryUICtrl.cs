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

	public UIProcess CreateUIProcess(bool _1, bool _1 = true)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string text;
		if (_1)
		{
			text = (_1 ? "Show1" : "Show");
		}
		else
		{
			text = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, text);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(List<int> _1, List<int> _1, bool _1)
	{
		m_cards = _1;
		m_selectCardDic.Clear();
		m_btnState = ((!_1) ? BtnStateEnum.over : BtnStateEnum.jump);
		m_cardItemPool.Deactive();
		m_cardCtrlList.Clear();
		int num = 0;
		bool flag = !_1;
		foreach (int item in _1)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out var _2);
			if (_2)
			{
				souShenCardItemUIController.Init();
				souShenCardItemUIController.EventOnClick = OnCardItemClick;
			}
			if (!_1)
			{
				flag = IsCardNew(item);
			}
			souShenCardItemUIController.UpdateItem(num, item, true, 1, flag, false);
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
			Action action = null;
			if (i == count - 1)
			{
				action = CardGroupUpset;
			}
			m_cardCtrlList.get_Item(i).SetTurn(_1: false, _1: true, _1: false, action);
		}
	}

	public bool CanClose()
	{
		return m_btnState == BtnStateEnum.over;
	}

	private void OnJumpPlayClick()
	{
		m_btnState = BtnStateEnum.select;
		m_cardGroupState.SetToUIStateExtra("JumpOver", true);
		foreach (SouShenCardItemUIController cardCtrl in m_cardCtrlList)
		{
			cardCtrl.SetGuideState(_1: true);
		}
		UpdateBtnState();
	}

	private void CardGroupUpset()
	{
		if (m_btnState != BtnStateEnum.jump)
		{
			return;
		}
		m_cardGroupState.SetToUIStateExtra("Upset", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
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

	private void OnCardItemClick(int _1, int _1)
	{
		if (m_btnState == BtnStateEnum.jump)
		{
			return;
		}
		if (m_selectCardDic.ContainsKey(_1))
		{
			if (BattleStaticVar.mainBattle == null)
			{
				SouShenCardDetailUITask.StartUITask(null, 0, m_selectCardDic.get_Item(_1));
			}
			else
			{
				SouShenCardDetailUITask.StartUITask(null, m_selectCardDic.get_Item(_1), _1: false);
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
		SouShenCardItemUIController ctrl = m_cardCtrlList.get_Item(_1);
		if (ctrl != null)
		{
			ctrl.UpdateItem(_1, newCardId, false, 1, false, false);
			ctrl.SetTurn(_1: true, _1: true, _1: false, () =>
			{
				ctrl.UpdateItem(_1, newCardId, true, 1, IsCardNew(newCardId), false);
			});
		}
		m_selectCardDic.set_Item(_1, newCardId);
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
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ShouShenLotteryInfo);
			m_text.text = string.Format(format, m_cards.Count - m_selectCardDic.Count);
			break;
		}
		case BtnStateEnum.over:
			m_buttonGroupState.SetToUIStateExtra("ClickToContinue");
			break;
		}
	}

	private bool IsCardNew(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024kbD(_1);
		int num2 = Enumerable.Count(m_cards, (int num3) => num3 == _1);
		return num == num2;
	}
}
