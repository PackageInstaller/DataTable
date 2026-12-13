using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogOptionItemUIController : UIControllerBase
{
	private ConfigDataDialogChooseItem m_configData;

	private int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public event Action<int, int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClickCallBack);
	}

	public virtual void UpdateInfo(ConfigDataDialogChooseItem _1, int _1, Action<int, int> _1)
	{
		m_configData = _1;
		EventOnButtonClick = _1;
		m_index = _1;
		if (m_configData == null)
		{
			Debug.LogError("ConfigDataDialogChooseItem == null");
		}
		else
		{
			m_text.text = _1.Words;
		}
	}

	public void ShowOrHideItem(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	private void OnButtonClickCallBack(UIControllerBase _1)
	{
		int arg = 0;
		if (m_configData != null)
		{
			arg = m_configData.ID;
		}
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(arg, m_index);
		}
	}
}
