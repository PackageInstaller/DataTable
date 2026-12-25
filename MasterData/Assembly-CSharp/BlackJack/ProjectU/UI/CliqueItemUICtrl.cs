using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CliqueItemUICtrl : UIControllerBase
{
	public ConfigDataCliqueManual m_Cfg;

	public Action<ConfigDataCliqueManual> onSelect;

	private bool m_bIsLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./DetailGroup/Direction", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiDirState;

	[AutoBind("./DetailGroup/LogoImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_CliqueIcon;

	[AutoBind("./DetailGroup/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CliqueNameTxt;

	[AutoBind("./DetailGroup/BigText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_BigTxt;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_CliqueBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_CliqueBtn.onClick.AddListener(OnClick);
	}

	public void SetCollapse(bool p1)
	{
		if (!m_bIsLock)
		{
			if (p1)
			{
				m_uiDirState.SetToUIStateExtra("Left", p2: true);
			}
			else
			{
				m_uiDirState.SetToUIStateExtra("Right", p2: true);
			}
		}
	}

	public void Show(ConfigDataCliqueManual p1, bool p2 = false)
	{
		RedPointComponent component = GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024oPb(0, p1.ID.ToString());
			component._0024nPb();
		}
		if (p2)
		{
			m_uiState.SetToUIStateExtra("Unknow", p2: true);
			m_CliqueIcon.sprite = AssetUtility.GetAsset<Sprite>(p1.Icon);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", p2: true);
			string text = ConfigDataUtils._0024Shb(p1.NameStrKey);
			if (string.IsNullOrEmpty(text))
			{
				text = ConfigDataUtils._0024Shb(p1.NameStrKey);
			}
			m_CliqueNameTxt.text = text;
			m_BigTxt.text = text.Substring(0, 1);
			m_CliqueIcon.sprite = AssetUtility.GetAsset<Sprite>(p1.Icon);
		}
		m_Cfg = p1;
		m_bIsLock = p2;
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(m_Cfg);
		}
	}
}
