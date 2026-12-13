using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeEnchantSelectItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_panelButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./SoulItem/Image/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./DescGroup/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoItem1Text;

	[AutoBind("./DescGroup/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoItem2Text;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameText/ChooseImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chooseImage;

	public bool IsActive { get; protected set; }

	public event Action<ComposeEnchantSelectItemUIController> EventOnClickCb;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_panelButton.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (EventOnClickCb != null)
		{
			EventOnClickCb(this);
		}
	}
}
