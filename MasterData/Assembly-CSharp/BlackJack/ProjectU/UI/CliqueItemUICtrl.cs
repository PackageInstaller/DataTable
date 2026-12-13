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

	public void SetCollapse(bool _1)
	{
		if (!m_bIsLock)
		{
			if (_1)
			{
				m_uiDirState.SetToUIStateExtra("Left", true);
			}
			else
			{
				m_uiDirState.SetToUIStateExtra("Right", true);
			}
		}
	}

	public void Show(ConfigDataCliqueManual _1, bool _1 = false)
	{
		RedPointComponent component = GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024dpb(0, _1.ID.ToString());
			component._0024cpb();
		}
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Unknow", true);
			m_CliqueIcon.sprite = AssetUtility.GetAsset<Sprite>(_1.Icon);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal", true);
			string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			if (string.IsNullOrEmpty(text))
			{
				text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			}
			m_CliqueNameTxt.text = text;
			m_BigTxt.text = text.Substring(0, 1);
			m_CliqueIcon.sprite = AssetUtility.GetAsset<Sprite>(_1.Icon);
		}
		m_Cfg = _1;
		m_bIsLock = _1;
	}

	private void OnClick()
	{
		if (onSelect != null)
		{
			onSelect(m_Cfg);
		}
	}
}
