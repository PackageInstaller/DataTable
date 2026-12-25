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

public class SouShenDrawCardUICtrl : UIControllerBase
{
	private GameObjectPool<SouShenCardItemUIController> m_cardItemPool;

	private List<SouShenCardItemUIController> m_cardCtrlList = new List<SouShenCardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Detail/CardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardGroup;

	[AutoBind("./Root/Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonState;

	[AutoBind("./Root/Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_continueButton;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_continueBtnState;

	[AutoBind("./Root/Detail/ButtonGroup/JumpOverButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jumpOverButton;

	[AutoBind("./Root/Detail/ButtonGroup/ContinueButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardItemPool = new GameObjectPool<SouShenCardItemUIController>();
		m_cardItemPool.Setup(SouShenCardItemUIController.GetCardGameObject(), m_cardGroup);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "None", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(List<int> p1)
	{
		m_cardItemPool.Deactive();
		m_cardCtrlList.Clear();
		int num = 0;
		foreach (int item in p1)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardItemPool.Allocate(out var p2);
			if (p2)
			{
				souShenCardItemUIController.Init();
				souShenCardItemUIController.EventOnClick = OnCardClick;
			}
			souShenCardItemUIController.UpdateItem(num, item, p3: false, 1, IsCardNew(item, p1), p6: false);
			num++;
			m_cardCtrlList.Add(souShenCardItemUIController);
		}
		InnerUpdateView();
		m_buttonState.SetToUIStateExtra("Normal");
	}

	public void PlayCardAni(Action p1)
	{
		int count = m_cardCtrlList.Count;
		Action p2 = null;
		for (int i = 0; i < count; i++)
		{
			SouShenCardItemUIController souShenCardItemUIController = m_cardCtrlList.get_Item(i);
			if (i == count - 1)
			{
				p2 = p1;
			}
			souShenCardItemUIController.SetTurn(p1: true, p2: true, p3: false, p2);
		}
	}

	public void JumpCardAni()
	{
		m_buttonState.SetToUIStateExtra("Normal");
	}

	private void InnerUpdateView()
	{
		int num = GameStaticVar.gamePlayer._0024KFe() * ConfigDataSouShenConstInfo.ConstValue.RollOnceNeedYaoChen;
		m_valueText.text = num.ToString();
		m_continueBtnState.SetToUIStateExtra((num > 0) ? "Normal" : "Grey");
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
