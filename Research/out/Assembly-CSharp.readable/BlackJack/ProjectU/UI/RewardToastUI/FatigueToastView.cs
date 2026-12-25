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

	public void SetNumText(string p1)
	{
		m_txtNum.SetTextSafely(p1);
	}

	public void SetNumText(int p1)
	{
		if (p1 > 0)
		{
			m_txtNum.SetTextSafely("+" + p1);
		}
		else if (p1 < 0)
		{
			m_txtNum.SetTextSafely("-" + -p1);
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
			m_addText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTip6);
			m_minusText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTip7);
		}
		else
		{
			m_addText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTip8);
			m_minusText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTip9);
		}
	}

	public override void Inflate(IToastData p1)
	{
		base.Inflate(p1);
		SetContentText();
		SetNumText(m_data.Value);
	}

	public override void Play(Action p1)
	{
		base.Play(p1);
		if (!(m_animStateCtrl != null))
		{
			return;
		}
		string p2 = ((m_data.Value >= 0) ? "ShowGreen" : "ShowRed");
		m_animStateCtrl.SetToUIStateExtra(p2, p2: false, p3: true, (bool flag) =>
		{
			SetActive(p1: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}
}
