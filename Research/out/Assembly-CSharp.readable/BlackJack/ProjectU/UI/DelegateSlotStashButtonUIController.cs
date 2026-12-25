using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateSlotStashButtonUIController : UIControllerBase
{
	public enum EState
	{
		Disable,
		Normal
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./HarvestGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	public Action actionOnBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
	}

	public void SetCount(int p1)
	{
		m_countText.text = p1.ToString();
	}

	public void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
	}

	private void OnBtnClicked()
	{
		if (actionOnBtnClicked != null)
		{
			actionOnBtnClicked();
		}
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Disable => "Gray", 
			EState.Normal => "Harvest", 
			_ => string.Empty, 
		};
	}
}
