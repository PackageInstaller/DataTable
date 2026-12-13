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

	public void UpdateInfo(UserSummary _1, bool _1, int _1)
	{
		m_selectUIState.SetToUIStateExtra(_1 ? "Select" : "Normal");
		m_userInfo = _1;
		UIUtility.SetPlayerHeadIcon(_1, m_icon, m_rarityImage, m_headFrameDummy);
		m_name.text = _1.Name;
		m_redPointNum.text = _1.ToString();
		m_nameRedPoint._0024dpb(0, _1.UserId);
		m_nameRedPoint._0024cpb();
		Singleton<RedPointSystem>.Instance._0024Lpb(m_nameRedPoint.msTreeNodeName, _1);
	}

	private void OnClick(UIControllerBase _1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(m_userInfo);
		}
	}
}
