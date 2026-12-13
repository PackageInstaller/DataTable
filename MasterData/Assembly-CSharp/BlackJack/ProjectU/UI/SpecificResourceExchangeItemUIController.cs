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

	public void FillItem(int _1, int _1, int _1, int _1, int _1, bool _1 = false)
	{
		m_exchangeFromCtrl.FillInfo(_1, _1, _1: true);
		m_exchangeToCtrl.FillInfo(_1, _1);
		m_exchangeNumber.SetTextSafely($"{_1}/{_1}");
		bool flag = _1 > 0 && _1 > 0;
		m_exchangeBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}
}
