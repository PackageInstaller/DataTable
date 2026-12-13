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

	public void SetCount(int _1)
	{
		m_countText.text = _1.ToString();
	}

	public void SetState(EState _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1, _1, _1);
	}

	private void OnBtnClicked()
	{
		if (actionOnBtnClicked != null)
		{
			actionOnBtnClicked();
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Disable => "Gray", 
			EState.Normal => "Harvest", 
			_ => string.Empty, 
		};
	}
}
