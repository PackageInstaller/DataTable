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

	public void UpdateView(int p1, int p2, bool p3, LingMaiDamageRateInfo p4)
	{
		bool flag = p4 != null;
		bool flag2 = p3 | flag;
		gameObject.SetActiveSafely(p2: true);
		m_stateCtrl.SetToUIStateExtra(p3 ? "Select" : "Unselect", p2: true);
		m_headStateCtrl.SetToUIStateExtra(flag2 ? "Head" : "None", p2: true);
		m_numberText.SetTextSafely(p2);
		m_valueGroup.SetActiveSafely(flag);
		m_clickButton.interactable = flag2;
		if (flag2)
		{
			UIUtility.SetSmallHeadIcon(m_headImage, m_qualityImage, p1);
			if (flag)
			{
				m_rateText.SetTextSafely($"X{(float)p4.m_baseRate / 10000f:F1}");
				int num = p4.m_finalRate - p4.m_baseRate;
				m_addRateText.SetActiveSafely(num != 0);
				m_addRateText.SetTextSafely((num >= 0) ? $"+{(float)num / 10000f:F1}" : $"<color=#FF0000>{(float)num / 10000f:F1}</color>");
			}
		}
	}

	public void UpdateEmpty(int p1, bool p2)
	{
		gameObject.SetActiveSafely(p2: true);
		m_stateCtrl.SetToUIStateExtra(p2 ? "Select" : "Unselect", p2: true);
		m_headStateCtrl.SetToUIStateExtra("None", p2: true);
		m_numberText.SetTextSafely(p1);
		m_valueGroup.SetActiveSafely(p2: false);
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
