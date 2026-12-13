using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenSelectCardResultUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action ActionOnDrawAnimEnd;

	public Action<int, int> ActionOnDrawCard;

	private int m_cardPoolId;

	private int m_drawCount;

	private List<int> m_pureCardIds = new List<int>();

	private List<int> m_showCardIds = new List<int>();

	private List<SouShenCardItemUIController> m_cardCtrlList = new List<SouShenCardItemUIController>();

	private GameObjectPool<SouShenCardItemUIController> m_cardItemPool = new GameObjectPool<SouShenCardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnGroupState;

	[AutoBind("./Root/Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_drawBtn;

	[AutoBind("./Root/Detail/ButtonGroup/JumpOverButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jumpBtn;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_drawBtnState;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_drawTicketIcon;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_drawTicketCount;

	[AutoBind("./Root/Detail/CardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardItemPool.Setup(SouShenCardItemUIController.GetCardGameObject(), m_cardGroup);
		m_confirmBtn.AddClickListener(() =>
		{
			if (ActionOnCloseBtnClick != null)
			{
				ActionOnCloseBtnClick();
			}
		});
		m_drawBtn.AddClickListener(OnDrawContinueClick);
		m_jumpBtn.AddClickListener(JumpAnim);
	}

	public void ShowUI(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		m_cardPoolId = _1.Id;
		m_drawCount = _1;
		m_drawTicketCount.SetTextSafely("x" + _1.Conf.TicketNum * _1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.Conf.Ticket);
		if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
		{
			m_drawTicketIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		int num = 0;
		m_cardItemPool.Deactive();
		m_showCardIds.Clear();
		m_cardCtrlList.Clear();
		foreach (int item in _1)
		{
			_1.Remove(item);
		}
		m_pureCardIds.Clear();
		m_pureCardIds.AddRange(_1);
		bool _2;
		foreach (int item2 in _1)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out _2);
			if (_2)
			{
				souShenCardItemUIController.Init();
				souShenCardItemUIController.EventOnClick = OnCardClick;
			}
			souShenCardItemUIController.UpdateItem(num, item2, false, 1, IsCardNew(item2, _1), false);
			num++;
			m_cardCtrlList.Add(souShenCardItemUIController);
		}
		List<int> decomposeCardIdx = new List<int>();
		foreach (int item3 in _1)
		{
			SouShenCardItemUIController souShenCardItemUIController2 = m_cardItemPool.Allocate(out _2);
			if (_2)
			{
				souShenCardItemUIController2.Init();
				souShenCardItemUIController2.EventOnClick = OnCardClick;
			}
			souShenCardItemUIController2.UpdateItem(num, item3, false, 1, false, false);
			decomposeCardIdx.Add(num);
			num++;
			m_cardCtrlList.Add(souShenCardItemUIController2);
		}
		m_mainState.SetToUIStateExtra("Show", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				ShowCardAnim(decomposeCardIdx);
			}
		});
		m_btnGroupState.SetToUIStateExtra("Ani");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void ShowCardAnim(List<int> _1, bool _1 = false)
	{
		foreach (SouShenCardItemUIController cardCtrl in m_cardCtrlList)
		{
			SouShenCardItemUIController animCardCtrl = cardCtrl;
			cardCtrl.SetTurn2(_1: true, _1: true, _1, () =>
			{
				if (_1.Contains(animCardCtrl.CardIndex))
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(animCardCtrl.CardId);
					animCardCtrl.ShowFixedFragmentAni(configDataSouShenCardInfo.DecomposeGetItemNum, _1, () =>
					{
						OnCardAnimEnd(animCardCtrl.CardId);
					});
				}
				else
				{
					OnCardAnimEnd(animCardCtrl.CardId);
				}
			});
		}
	}

	private void OnCardAnimEnd(int _1)
	{
		m_showCardIds.Add(_1);
		if (m_showCardIds.Count == m_cardCtrlList.Count)
		{
			OnFinallyAnim();
		}
	}

	private void OnFinallyAnim()
	{
		bool flag = GameStaticVar.gamePlayer._0024qzD(m_cardPoolId, m_drawCount, out var _);
		m_drawBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
		m_btnGroupState.SetToUIStateExtra("Normal");
		if (ActionOnDrawAnimEnd != null)
		{
			ActionOnDrawAnimEnd();
		}
	}

	private void JumpAnim()
	{
		m_showCardIds.Clear();
		ShowCardAnim(m_pureCardIds, _1: true);
	}

	private void OnDrawContinueClick()
	{
		if (ActionOnDrawCard != null)
		{
			ActionOnDrawCard(m_cardPoolId, m_drawCount);
		}
	}

	private void OnCardClick(int _1, int _1)
	{
		int count = m_cardCtrlList.Count;
		int num = count >> 1;
		bool flag = _1 > num;
		if (count % 2 == 0)
		{
			flag = _1 >= num;
		}
		SouShenCardDetailUITask.StartUITask(null, 0, _1, _1: false, flag);
	}

	private bool IsCardNew(int _1, List<int> _1)
	{
		int num = GameStaticVar.gamePlayer._0024aWd(_1);
		int num2 = Enumerable.Count(_1, (int num3) => num3 == _1);
		return num == num2;
	}
}
