using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankTeamDamageHeroUIController : UIControllerBase
{
	private CharSimpleInfo m_charInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./QaulityImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_qualityImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_iconImage;

	[AutoBind("./Job/PropertyDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_propertyDummy;

	[AutoBind("./Level/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelText;

	public event Action<CharSimpleInfo> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			m_button.onClick.AddListener(OnButtonClick);
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
		}
		EventOnHeroItemClick = null;
		m_charInfo = null;
		base.Clear();
	}

	public void UpdateView(CharSimpleInfo _1)
	{
		m_charInfo = _1;
		bool flag = m_charInfo != null && m_charInfo.CharId > 0;
		m_stateCtrl.SetToUIStateExtra(flag ? "Common" : "None");
		if (flag)
		{
			UIUtility.SetSmallHeadIconWithCharSimpleInfo(m_iconImage, m_qualityImage, m_charInfo);
			if (m_propertyDummy != null)
			{
				ActorSignCareerCtrl.SetInfo(m_charInfo, m_propertyDummy);
			}
			m_levelText.SetTextSafely(m_charInfo.CharLevel.ToString());
		}
	}

	private void OnButtonClick()
	{
		if (m_charInfo != null && EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(m_charInfo);
		}
	}
}
