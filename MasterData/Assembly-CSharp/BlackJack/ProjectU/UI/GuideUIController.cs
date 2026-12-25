using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuideUIController : UIControllerBase
{
	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_skipBtn;

	public Action actionOnSkipBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skipBtn.onClick.AddListener(OnSkipBtnClicked);
		m_skipBtn.SetActiveSafely(p2: false);
	}

	public void ShowSkipBtn()
	{
		m_skipBtn.SetActiveSafely(p2: true);
	}

	public void HideSkipBtn()
	{
		m_skipBtn.SetActiveSafely(p2: false);
	}

	private void OnSkipBtnClicked()
	{
		if (actionOnSkipBtnClicked != null)
		{
			actionOnSkipBtnClicked();
		}
	}
}
