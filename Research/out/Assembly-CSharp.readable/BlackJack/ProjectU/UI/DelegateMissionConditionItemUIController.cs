using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateMissionConditionItemUIController : UIControllerBase
{
	public enum EState
	{
		None,
		Normal,
		Grey
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateProgressView(DelegateAcceptCondInfo p1, IList<int> p2)
	{
		bool flag = DelegateUIUtility.CheckConditionReach(p1, p2);
		SetState(flag ? EState.Normal : EState.Grey);
		m_text.text = DelegateUIUtility.GetConditionProgressStr(p1, p2);
	}

	public void UpdateTargetView(DelegateAcceptCondInfo p1)
	{
		SetState(EState.Grey);
		m_text.text = DelegateUIUtility.GetConditionTargetStr(p1);
	}

	public void SetState(EState p1)
	{
		string stateName = GetStateName(p1);
		if (!string.IsNullOrEmpty(stateName))
		{
			m_mainStateCtrl.SetToUIStateExtra(stateName);
		}
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.None => "None", 
			EState.Normal => "Normal", 
			EState.Grey => "Grey", 
			_ => string.Empty, 
		};
	}
}
