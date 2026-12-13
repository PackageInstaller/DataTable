using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public class FatigueToastView : BaseToastView<FatigueToastData>
{
	[AutoBind("./Detail/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[AutoBind("./Detail/AddText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addText;

	[AutoBind("./Detail/MinusText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_minusText;

	protected override string PathOfAnimStateCtrl => "./Detail";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetEmpty();
	}

	public void SetEmpty()
	{
		SetNumText(string.Empty);
	}

	public void SetNumText(string _1)
	{
		m_txtNum.SetTextSafely(_1);
	}

	public void SetNumText(int _1)
	{
		if (_1 > 0)
		{
			m_txtNum.SetTextSafely("+" + _1);
		}
		else if (_1 < 0)
		{
			m_txtNum.SetTextSafely("-" + -_1);
		}
		else
		{
			m_txtNum.SetTextSafely("0");
		}
	}

	public void SetContentText()
	{
		if (m_data.m_energyType == M_FatigueType.Fatigue)
		{
			m_addText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateTip6);
			m_minusText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateTip7);
		}
		else
		{
			m_addText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateTip8);
			m_minusText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateTip9);
		}
	}

	public override void Inflate(IToastData _1)
	{
		base.Inflate(_1);
		SetContentText();
		SetNumText(m_data.Value);
	}

	public override void Play(Action _1)
	{
		base.Play(_1);
		if (!(m_animStateCtrl != null))
		{
			return;
		}
		string text = ((m_data.Value >= 0) ? "ShowGreen" : "ShowRed");
		m_animStateCtrl.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			SetActive(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
