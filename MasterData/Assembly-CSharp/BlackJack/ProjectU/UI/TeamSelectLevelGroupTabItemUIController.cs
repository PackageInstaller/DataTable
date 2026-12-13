using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectLevelGroupTabItemUIController : ToggleUIController
{
	private enum EState
	{
		Normal,
		Locked,
		Selected
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./TextSelect", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text1;

	[AutoBind("./TextGray", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text2;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text3;

	private List<Text> m_textList = new List<Text>();

	private bool m_isLocked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_textList.Add(m_text1);
		m_textList.Add(m_text2);
		m_textList.Add(m_text3);
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(string _1)
	{
		foreach (Text text in m_textList)
		{
			if (text != null)
			{
				text.text = _1;
			}
		}
	}

	protected override void OnToggleViewChanged(bool _1)
	{
		SetState(m_isLocked ? EState.Locked : (_1 ? EState.Selected : EState.Normal));
	}

	public void SetLocked(bool _1)
	{
		m_isLocked = _1;
		SetState(EState.Locked);
	}

	protected override void OnClicked()
	{
		if (!m_isLocked)
		{
			UnchartedUIUtility.CheckAutoMatchAndCancel(base.OnClicked);
		}
	}

	private void SetState(EState _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1));
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Selected => "Selected", 
			EState.Locked => "Locked", 
			EState.Normal => "Normal", 
			_ => string.Empty, 
		};
	}
}
