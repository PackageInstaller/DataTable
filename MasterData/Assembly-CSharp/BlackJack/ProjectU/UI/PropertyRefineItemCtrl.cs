using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyRefineItemCtrl : UIControllerBase
{
	public PropertiesId mPropID;

	public int mValue;

	public bool mbSel;

	public Action<PropertyRefineItemCtrl> onSel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./SORF", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sfxstate;

	public void ShowProp(CommonPropertyInfo _1, int _1 = 0, bool _1 = false, int _1 = 0)
	{
		m_sfxstate.SetActiveSafely(_1: false);
		PropertiesId id = _1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		m_txtTitle.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		if (_1 > 0)
		{
			string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulPropUnLock), _1);
			m_txtValue.text = text;
			m_stateCtrl.SetToUIStateExtra("Gray");
			m_btn.interactable = false;
		}
		else
		{
			m_btn.interactable = !_1;
			m_stateCtrl.SetToUIStateExtra(_1 ? "Gray" : "Normal");
			string text2 = "+" + CharacterUtil.GetPropertyValueById((int)id, _1.Value);
			if (!_1)
			{
				ConfigDataConstColor configDataConstColor = ConfigDataLoader.Instance.GetConfigDataConstColor(1);
				if (configDataConstColor != null)
				{
					text2 = UIUtility.AddColorTag(text2, new Color(configDataConstColor.R, configDataConstColor.G, configDataConstColor.B, configDataConstColor.A));
				}
			}
			if (!_1 && _1 > 0 && _1.Value < _1)
			{
				text2 += $"<color=#EE8742FF>(~{CharacterUtil.GetPropertyValueById((int)id, _1)})</color>";
			}
			m_txtValue.text = text2;
		}
		UIUtility.SetCharacterPropImg(m_imgIcon, id);
		mPropID = _1.Id;
		mValue = _1.Value;
		mbSel = false;
	}

	public void SetSel(bool _1)
	{
		if (!_1)
		{
			if (mbSel)
			{
				mbSel = false;
				m_stateCtrl.SetToUIStateExtra("Normal");
			}
		}
		else
		{
			mbSel = true;
			m_stateCtrl.SetToUIStateExtra("Selected");
		}
	}

	public void SetSelLock()
	{
		m_stateCtrl.SetToUIStateExtra("Lock");
	}

	public void SetGrey()
	{
		m_stateCtrl.SetToUIStateExtra("Gray");
	}

	public void ShowRefineRes(bool _1)
	{
		if (_1)
		{
			m_sfxstate.SetToUIStateExtra("ShowS");
		}
		else
		{
			m_sfxstate.SetToUIStateExtra("ShowF");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.AddClickListener(OnSel);
	}

	public void OnSel()
	{
		if (onSel != null)
		{
			onSel(this);
		}
	}
}
