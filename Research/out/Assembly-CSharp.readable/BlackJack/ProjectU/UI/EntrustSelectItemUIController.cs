using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EntrustSelectItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./BGImages/ViewPort/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headImage;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_groupNameText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_placeText;

	[AutoBind("./TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_timeRoot;

	[AutoBind("./TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	public Action<EntrustInfo> actionOnClicked;

	private EntrustInfo m_info;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
	}

	public void UpdateView(EntrustInfo p1)
	{
		m_info = p1;
		ConfigDataCliqueManual configDataCliqueManual = ConfigDataLoader.Instance.GetConfigDataCliqueManual(p1.cliqueId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.actorId);
		m_groupNameText.text = ((configDataCliqueManual != null) ? ConfigDataUtils._0024Shb(configDataCliqueManual.NameStrKey) : string.Empty);
		if (configDataCharacterInfo != null)
		{
			m_headImage.enabled = true;
			m_headImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo().Head);
			m_nameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		}
		else
		{
			m_headImage.enabled = false;
			m_nameText.text = string.Empty;
		}
		m_placeText.text = p1.groupItemInfo.groupInfo.name;
	}

	private void OnBtnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_info);
		}
	}
}
