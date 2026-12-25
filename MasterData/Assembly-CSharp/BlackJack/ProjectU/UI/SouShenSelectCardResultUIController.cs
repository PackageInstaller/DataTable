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

	public void ShowUI(SouShenCardPoolInfo p1, int p2, List<int> p3, List<int> p4, int p5)
	{
		m_cardPoolId = p1.Id;
		m_drawCount = p2;
		m_drawTicketCount.SetTextSafely("x" + p1.Conf.TicketNum * p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.Conf.Ticket);
		if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
		{
			m_drawTicketIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		int num = 0;
		m_cardItemPool.Deactive();
		m_showCardIds.Clear();
		m_cardCtrlList.Clear();
		foreach (int item in p4)
		{
			p3.Remove(item);
		}
		m_pureCardIds.Clear();
		m_pureCardIds.AddRange(p3);
		bool p6;
		foreach (int item2 in p3)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out p6);
			if (p6)
			{
				souShenCardItemUIController.Init();
				souShenCardItemUIController.EventOnClick = OnCardClick;
			}
			souShenCardItemUIController.UpdateItem(num, item2, p3: false, 1, IsCardNew(item2, p3), p6: false);
			num++;
			m_cardCtrlList.Add(souShenCardItemUIController);
		}
		List<int> decomposeCardIdx = new List<int>();
		foreach (int item3 in p4)
		{
			SouShenCardItemUIController souShenCardItemUIController2 = m_cardItemPool.Allocate(out p6);
			if (p6)
			{
				souShenCardItemUIController2.Init();
				souShenCardItemUIController2.EventOnClick = OnCardClick;
			}
			souShenCardItemUIController2.UpdateItem(num, item3, p3: false, 1, p5: false, p6: false);
			decomposeCardIdx.Add(num);
			num++;
			m_cardCtrlList.Add(souShenCardItemUIController2);
		}
		m_mainState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				ShowCardAnim(decomposeCardIdx);
			}
		});
		m_btnGroupState.SetToUIStateExtra("Ani");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void ShowCardAnim(List<int> p1, bool p2 = false)
	{
		foreach (SouShenCardItemUIController cardCtrl in m_cardCtrlList)
		{
			SouShenCardItemUIController animCardCtrl = cardCtrl;
			cardCtrl.SetTurn2(p1: true, p2: true, p2, () =>
			{
				if (p1.Contains(animCardCtrl.CardIndex))
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(animCardCtrl.CardId);
					animCardCtrl.ShowFixedFragmentAni(configDataSouShenCardInfo.DecomposeGetItemNum, p2, () =>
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

	private void OnCardAnimEnd(int p1)
	{
		m_showCardIds.Add(p1);
		if (m_showCardIds.Count == m_cardCtrlList.Count)
		{
			OnFinallyAnim();
		}
	}

	private void OnFinallyAnim()
	{
		bool flag = GameStaticVar.gamePlayer._0024WFe(m_cardPoolId, m_drawCount, out var _);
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
		ShowCardAnim(m_pureCardIds, p2: true);
	}

	private void OnDrawContinueClick()
	{
		if (ActionOnDrawCard != null)
		{
			ActionOnDrawCard(m_cardPoolId, m_drawCount);
		}
	}

	private void OnCardClick(int p1, int p2)
	{
		int count = m_cardCtrlList.Count;
		int num = count >> 1;
		bool p3 = p1 > num;
		if (count % 2 == 0)
		{
			p3 = p1 >= num;
		}
		SouShenCardDetailUITask.StartUITask(null, 0, p2, p4: false, p3);
	}

	private bool IsCardNew(int p1, List<int> p2)
	{
		int num = GameStaticVar.gamePlayer._0024mcD(p1);
		int num2 = Enumerable.Count(p2, (int num3) => num3 == p1);
		return num == num2;
	}
}
