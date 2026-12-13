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

	public void UpdateMailInfo(Mail _1, bool _1 = false)
	{
		gameObject.SetActiveSafely(_1: true);
		CurrentMailInfo = _1;
		IsSelect = _1;
		if (_1 != null)
		{
			m_mailTitleText.text = _1._0024pdd();
			m_sendTimeText.text = UIUtility.DateTimeToString(_1.SendTime);
			SetStateIconSpriteByMailState(_1);
			m_selectedImage.SetActiveSafely(_1);
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("NoLetter");
			m_selectedImage.SetActiveSafely(_1: false);
		}
	}

	private void SetStateIconSpriteByMailState(Mail _1)
	{
		if (_1._0024Odd())
		{
			if (_1._0024Jjb())
			{
				m_uiStateCtrl.SetToUIStateExtra(_1._0024Ijb() ? "Open" : "HaveItemOpen");
			}
			else
			{
				m_uiStateCtrl.SetToUIStateExtra(_1._0024Ijb() ? "UnRead" : "HaveItem");
			}
		}
		else if (_1._0024Jjb())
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
