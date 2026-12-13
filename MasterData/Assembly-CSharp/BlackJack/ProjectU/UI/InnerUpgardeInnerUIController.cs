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

	public void UpdateView(InnerPowerBranch _1, InnerPowerType _1, int _1, InnerPowerBranch _1)
	{
		Branch = _1;
		PowerType = _1;
		m_stateCtrl.SetToUIStateExtra(CharacterInnerUIUtil.TypeStateNames[(int)(PowerType - 1)]);
		int curInnerLevel = CharacterInnerUIUtil.GetCurInnerLevel(_1, _1);
		UIGraphicGrayComponent component = transform.GetComponent<UIGraphicGrayComponent>();
		m_levelTxt.text = ((curInnerLevel > 0) ? UIUtility.GetComplexChineseNumber(curInnerLevel) : string.Empty);
		if (null != component)
		{
			component.SetGrayState(CharacterInnerUIUtil.IsInnerBranchLock(_1, _1));
		}
		AddBranchClickListner(m_branchBtn.transform);
	}

	public void FadeInOut(bool _1)
	{
		if (PowerType != InnerPowerType.InnerPowerType_Unknow)
		{
			string text = CharacterInnerUIUtil.TypeStateNames[(int)(PowerType - 1)];
			string text2 = TypeStateAlphaNames[(int)(PowerType - 1)];
			m_stateCtrl.SetToUIStateExtra(_1 ? text : text2);
		}
	}

	private void AddBranchClickListner(Transform _1)
	{
		if (null == _1)
		{
			return;
		}
		Button component = _1.GetComponent<Button>();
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
