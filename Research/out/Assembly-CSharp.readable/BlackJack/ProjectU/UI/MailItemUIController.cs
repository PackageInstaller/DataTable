using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MailItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mailItemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mailTitleText;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sendTimeText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	public Mail CurrentMailInfo { get; private set; }

	public bool IsSelect { get; private set; }

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<MailItemUIController> EventOnMailItemButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mailItemButton.onClick.AddListener(OnMailItemClick);
	}

	public void UpdateMailInfo(Mail p1, bool p2 = false)
	{
		gameObject.SetActiveSafely(p2: true);
		CurrentMailInfo = p1;
		IsSelect = p2;
		if (p1 != null)
		{
			m_mailTitleText.text = p1._0024tId();
			m_sendTimeText.text = UIUtility.DateTimeToString(p1.SendTime);
			SetStateIconSpriteByMailState(p1);
			m_selectedImage.SetActiveSafely(p2);
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("NoLetter");
			m_selectedImage.SetActiveSafely(p2: false);
		}
	}

	private void SetStateIconSpriteByMailState(Mail p1)
	{
		if (p1._0024SId())
		{
			if (p1._0024sJb())
			{
				m_uiStateCtrl.SetToUIStateExtra(p1._0024rJb() ? "Open" : "HaveItemOpen");
			}
			else
			{
				m_uiStateCtrl.SetToUIStateExtra(p1._0024rJb() ? "UnRead" : "HaveItem");
			}
		}
		else if (p1._0024sJb())
		{
			m_uiStateCtrl.SetToUIStateExtra("Open");
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("UnRead");
		}
	}

	private void OnMailItemClick()
	{
		if (EventOnMailItemButtonClick != null)
		{
			EventOnMailItemButtonClick(this);
		}
	}
}
