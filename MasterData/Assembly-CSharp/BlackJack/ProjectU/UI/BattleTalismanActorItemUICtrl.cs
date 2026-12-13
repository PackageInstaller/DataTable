using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleTalismanActorItemUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickButton;

	[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_headStateCtrl;

	[AutoBind("./HeadGroup/HeroHeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headImage;

	[AutoBind("./HeadGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_qualityImage;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numberText;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_valueGroup;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rateText;

	[AutoBind("./ValueGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_addRateText;

	public event Action<RectTransform> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.onClick.AddListener(OnClick);
	}

	public override void Clear()
	{
		m_clickButton.onClick.RemoveListener(OnClick);
		base.Clear();
	}

	public void UpdateView(int _1, int _1, bool _1, LingMaiDamageRateInfo _1)
	{
		bool flag = _1 != null;
		bool flag2 = _1 | flag;
		gameObject.SetActiveSafely(_1: true);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		m_headStateCtrl.SetToUIStateExtra(flag2 ? "Head" : "None", true);
		m_numberText.SetTextSafely(_1);
		m_valueGroup.SetActiveSafely(flag);
		m_clickButton.interactable = flag2;
		if (flag2)
		{
			UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, _1);
			if (flag)
			{
				m_rateText.SetTextSafely($"X{(float)_1.m_baseRate / 10000f:F1}");
				int num = _1.m_finalRate - _1.m_baseRate;
				m_addRateText.SetActiveSafely(num != 0);
				m_addRateText.SetTextSafely((num >= 0) ? $"+{(float)num / 10000f:F1}" : $"<color=#FF0000>{(float)num / 10000f:F1}</color>");
			}
		}
	}

	public void UpdateEmpty(int _1, bool _1)
	{
		gameObject.SetActiveSafely(_1: true);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		m_headStateCtrl.SetToUIStateExtra("None", true);
		m_numberText.SetTextSafely(_1);
		m_valueGroup.SetActiveSafely(_1: false);
		m_clickButton.interactable = false;
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(transform as RectTransform);
		}
	}
}
