using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectLevelTabItemUIController : ToggleUIController
{
	private enum EState
	{
		WordNormal,
		WordLocked,
		WordSelected,
		NumNormal,
		NumLocked,
		NumSelected
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./NumTextLight", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text1;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text2;

	[AutoBind("./WordTextLight", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text3;

	[AutoBind("./WordText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text4;

	[AutoBind("./NumText2", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text5;

	private List<Text> m_textList = new List<Text>();

	private bool m_isLocked;

	private bool m_isNum;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_textList.Add(m_text1);
		m_textList.Add(m_text2);
		m_textList.Add(m_text3);
		m_textList.Add(m_text4);
		m_textList.Add(m_text5);
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(string _1, bool _1, bool _1)
	{
		m_isNum = _1;
		m_isLocked = _1;
		foreach (Text text in m_textList)
		{
			if (text != null)
			{
				text.text = _1;
			}
		}
	}

	protected override void OnClicked()
	{
		UnchartedUIUtility.CheckAutoMatchAndCancel(base.OnClicked);
	}

	protected override void OnToggleViewChanged(bool _1)
	{
		EState state;
		if (m_isNum)
		{
			if (m_isLocked)
			{
				state = EState.NumLocked;
			}
			else
			{
				state = ((!_1) ? EState.NumNormal : EState.NumSelected);
			}
		}
		else
		{
			state = (m_isLocked ? EState.WordLocked : (_1 ? EState.WordSelected : EState.WordNormal));
		}
		SetState(state);
	}

	private void SetState(EState _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1));
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.WordNormal => "WordNormal", 
			EState.WordLocked => "WordLocked", 
			EState.WordSelected => "WordSelected", 
			EState.NumNormal => "NumNormal", 
			EState.NumLocked => "NumLocked", 
			EState.NumSelected => "NumSelected", 
			_ => string.Empty, 
		};
	}
}
