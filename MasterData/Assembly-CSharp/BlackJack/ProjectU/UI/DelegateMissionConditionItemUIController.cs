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

	public void UpdateProgressView(DelegateAcceptCondInfo _1, IList<int> _1)
	{
		bool flag = DelegateUIUtility.CheckConditionReach(_1, _1);
		SetState(flag ? EState.Normal : EState.Grey);
		m_text.text = DelegateUIUtility.GetConditionProgressStr(_1, _1);
	}

	public void UpdateTargetView(DelegateAcceptCondInfo _1)
	{
		SetState(EState.Grey);
		m_text.text = DelegateUIUtility.GetConditionTargetStr(_1);
	}

	public void SetState(EState _1)
	{
		string stateName = GetStateName(_1);
		if (!string.IsNullOrEmpty(stateName))
		{
			m_mainStateCtrl.SetToUIStateExtra(stateName);
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.None => "None", 
			EState.Normal => "Normal", 
			EState.Grey => "Grey", 
			_ => string.Empty, 
		};
	}
}
