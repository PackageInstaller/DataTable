using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgardeInnerUIController : MonoBehaviour
{
	private static readonly string[] TypeStateAlphaNames = new string[5] { "Shen_Alph", "Mo_Alph", "Xun_Alph", "Lie_Alph", "Hun_Alph" };

	public CommonUIStateController m_stateCtrl;

	public ButtonEx m_branchBtn;

	public Text m_levelTxt;

	public InnerPowerBranch Branch { get; private set; }

	public InnerPowerType PowerType { get; private set; }

	public event Action<InnerPowerBranch> EventOnBranchClick;

	private void Awake()
	{
		m_stateCtrl = transform.Find("ItemButton").GetComponent<CommonUIStateController>();
		m_branchBtn = transform.Find("ItemButton").GetComponent<ButtonEx>();
		m_levelTxt = transform.Find("ItemButton/Nums").GetComponent<Text>();
	}

	public void UpdateView(InnerPowerBranch p1, InnerPowerType p2, int p3, InnerPowerBranch p4)
	{
		Branch = p1;
		PowerType = p2;
		m_stateCtrl.SetToUIStateExtra(CharacterInnerUIUtil.TypeStateNames[(int)(PowerType - 1)]);
		int curInnerLevel = CharacterInnerUIUtil.GetCurInnerLevel(p3, p1);
		UIGraphicGrayComponent component = transform.GetComponent<UIGraphicGrayComponent>();
		m_levelTxt.text = ((curInnerLevel > 0) ? UIUtility.GetComplexChineseNumber(curInnerLevel) : string.Empty);
		if (null != component)
		{
			component.SetGrayState(CharacterInnerUIUtil.IsInnerBranchLock(p3, p1));
		}
		AddBranchClickListner(m_branchBtn.transform);
	}

	public void FadeInOut(bool p1)
	{
		if (PowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			string text = CharacterInnerUIUtil.TypeStateNames[(int)(PowerType - 1)];
			string text2 = TypeStateAlphaNames[(int)(PowerType - 1)];
			m_stateCtrl.SetToUIStateExtra(p1 ? text : text2);
		}
	}

	private void AddBranchClickListner(Transform p1)
	{
		if (null == p1)
		{
			return;
		}
		Button component = p1.GetComponent<Button>();
		if (null == component)
		{
			return;
		}
		component.onClick.RemoveAllListeners();
		component.onClick.AddListener(() =>
		{
			if (EventOnBranchClick != null)
			{
				EventOnBranchClick(Branch);
			}
		});
	}
}
