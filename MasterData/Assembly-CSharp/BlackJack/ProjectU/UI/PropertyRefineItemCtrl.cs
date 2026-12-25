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

	public void ShowProp(CommonPropertyInfo p1, int p2 = 0, bool p3 = false, int p4 = 0)
	{
		m_sfxstate.SetActiveSafely(p2: false);
		PropertiesId id = p1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		if (p2 > 0)
		{
			string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock), p2);
			m_txtValue.text = text;
			m_stateCtrl.SetToUIStateExtra("Gray");
			m_btn.interactable = false;
		}
		else
		{
			m_btn.interactable = !p3;
			m_stateCtrl.SetToUIStateExtra(p3 ? "Gray" : "Normal");
			string text2 = "+" + CharacterUtil.GetPropertyValueById((int)id, p1.Value);
			if (!p3)
			{
				ConfigDataConstColor configDataConstColor = ConfigDataLoader.Instance.GetConfigDataConstColor(1);
				if (configDataConstColor != null)
				{
					text2 = UIUtility.AddColorTag(text2, new Color(configDataConstColor.R, configDataConstColor.G, configDataConstColor.B, configDataConstColor.A));
				}
			}
			if (!p3 && p4 > 0 && p1.Value < p4)
			{
				text2 += $"<color=#EE8742FF>(~{CharacterUtil.GetPropertyValueById((int)id, p4)})</color>";
			}
			m_txtValue.text = text2;
		}
		UIUtility.SetCharacterPropImg(m_imgIcon, id);
		mPropID = p1.Id;
		mValue = p1.Value;
		mbSel = false;
	}

	public void SetSel(bool p1)
	{
		if (!p1)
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

	public void ShowRefineRes(bool p1)
	{
		if (p1)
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
