using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpecificResourceExchangeItemUIController : UIControllerBase
{
	public Action ActionOnExchange;

	private SpecificItem4ExchangeUIController m_exchangeFromCtrl;

	private SpecificItem4ExchangeUIController m_exchangeToCtrl;

	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exchangeFrom;

	[AutoBind("./Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_exchangeTo;

	[AutoBind("./RightButtonGroup/NumGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_exchangeNumber;

	[AutoBind("./RightButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_exchangeBtnState;

	[AutoBind("./RightButtonGroup/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exchangeBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_exchangeFromCtrl = GameObjectUtility.AddControllerToGameObject<SpecificItem4ExchangeUIController>(m_exchangeFrom);
		m_exchangeToCtrl = GameObjectUtility.AddControllerToGameObject<SpecificItem4ExchangeUIController>(m_exchangeTo);
		m_exchangeBtn.AddClickListener(() =>
		{
			if (ActionOnExchange != null)
			{
				ActionOnExchange();
			}
		});
	}

	public void FillItem(int p1, int p2, int p3, int p4, int p5, bool p6 = false)
	{
		m_exchangeFromCtrl.FillInfo(p1, p2, p3: true);
		m_exchangeToCtrl.FillInfo(p3, p4);
		m_exchangeNumber.SetTextSafely($"{p4}/{p5}");
		bool flag = p5 > 0 && p4 > 0;
		m_exchangeBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}
}
