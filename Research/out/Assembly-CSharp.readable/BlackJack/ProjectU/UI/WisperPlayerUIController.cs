using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WisperPlayerUIController : UIControllerBase
{
	private UserSummary m_userInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_selectUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_selectButton;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_headFrameDummy;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected RedPointComponent m_nameRedPoint;

	[AutoBind("./NameText/RedMark/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_redPointNum;

	public event Action<UserSummary> EventOnSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_selectButton", OnClick);
	}

	public void UpdateInfo(UserSummary p1, bool p2, int p3)
	{
		m_selectUIState.SetToUIStateExtra(p2 ? "Select" : "Normal");
		m_userInfo = p1;
		UIUtility.SetPlayerHeadIcon(p1, m_icon, m_rarityImage, m_headFrameDummy);
		m_name.text = p1.Name;
		m_redPointNum.text = p3.ToString();
		m_nameRedPoint._0024oPb(0, p1.UserId);
		m_nameRedPoint._0024nPb();
		Singleton<RedPointSystem>.Instance._0024WPb(m_nameRedPoint.msTreeNodeName, p3);
	}

	private void OnClick(UIControllerBase p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(m_userInfo);
		}
	}
}
