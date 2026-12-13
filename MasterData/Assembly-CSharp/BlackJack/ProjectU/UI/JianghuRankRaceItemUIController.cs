using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuRankRaceItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	public CommonUIStateController m_rankStateCtrl;

	public Text m_rankText;

	public Image m_playerImage;

	public ButtonEx m_playerButton;

	public Text m_playerNameText;

	public Text m_serverText;

	public Text m_clearTimeText;

	public int Index => m_scrollItemCtrl.ItemIndex;

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void UpdateItem()
	{
	}
}
