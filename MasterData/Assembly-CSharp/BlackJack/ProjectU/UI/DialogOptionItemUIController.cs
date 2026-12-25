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

	public virtual void UpdateInfo(ConfigDataDialogChooseItem p1, int p2, Action<int, int> p3)
	{
		m_configData = p1;
		EventOnButtonClick = p3;
		m_index = p2;
		if (m_configData == null)
		{
			Debug.LogError("ConfigDataDialogChooseItem == null");
		}
		else
		{
			m_text.text = p1.Words;
		}
	}

	public void ShowOrHideItem(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	private void OnButtonClickCallBack(UIControllerBase p1)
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
