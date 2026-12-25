using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamModifyItemUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Selected
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text1;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text2;

	public Action<int> actionOnClicked;

	private int m_index;

	public int index => m_index;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
	}

	public void UpdateView(int p1, string p2)
	{
		m_index = p1;
		m_text1.text = p2;
		m_text2.text = p2;
	}

	public void SetState(EState p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1));
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Selected => "Selected", 
			_ => string.Empty, 
		};
	}

	private void OnBtnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_index);
		}
	}
}
