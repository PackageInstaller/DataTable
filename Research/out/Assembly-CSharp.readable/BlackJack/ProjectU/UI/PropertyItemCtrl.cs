using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./UnknowText2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_unlocktxt;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	public CommonUIStateController m_condensed;

	public Image m_condenIcon;

	public void ShowProp(CommonPropertyInfo p1, Fix64 p2, bool p3, bool p4 = false, int p5 = 0, int p6 = 0, int p7 = 0)
	{
		if (p3)
		{
			m_stateCtrl.SetToUIStateExtra((p5 > 0) ? "Random" : "Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Grey");
		}
		if (p5 > 0)
		{
			m_unlocktxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock), p5);
		}
		PropertiesId id = p1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		bool flag = p7 <= p1.Value && p7 > 0;
		string text = configDataPropertiesInfo.Name;
		string text2;
		if (p4)
		{
			text2 = "+" + CharacterUtil.GetPropertyValueById((int)id, (int)(long)((Fix64)p1.Value * p2));
			if (p5 == 0)
			{
				ConfigDataConstColor configDataConstColor = ConfigDataLoader.Instance.GetConfigDataConstColor(1);
				if (configDataConstColor != null)
				{
					text2 = UIUtility.AddColorTag(text2, new Color(configDataConstColor.R, configDataConstColor.G, configDataConstColor.B, configDataConstColor.A));
				}
			}
		}
		else
		{
			text2 = CharacterUtil.GetPropertyValueById((int)id, (int)(long)((Fix64)p1.Value * p2));
		}
		if (p5 > 0)
		{
			ConfigDataConstColor configDataConstColor2 = ConfigDataLoader.Instance.GetConfigDataConstColor(2);
			if (configDataConstColor2 != null)
			{
				if (flag)
				{
					configDataConstColor2 = ConfigDataLoader.Instance.GetConfigDataConstColor(3);
					text = UIUtility.AddColorTag(text, new Color(configDataConstColor2.R, configDataConstColor2.G, configDataConstColor2.B, configDataConstColor2.A));
				}
				text2 = UIUtility.AddColorTag(text2, new Color(configDataConstColor2.R, configDataConstColor2.G, configDataConstColor2.B, configDataConstColor2.A));
			}
		}
		m_txtValue.text = text2;
		m_txtTitle.text = text;
		UIUtility.SetCharacterPropImg(m_imgIcon, id);
		m_condensed.SetActiveSafely(p2: false);
		if (((m_condensed != null && p6 > 0) & p3) && id == (PropertiesId)p6)
		{
			m_condensed.SetActiveSafely(p2: true);
		}
	}

	public void ShowUnKnownProp(int p1 = 0)
	{
		m_stateCtrl.SetToUIStateExtra("Unknow");
		m_unlocktxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock), p1);
	}

	public void ShowProp(PropertiesId p1, int p2, Fix64 p3, bool p4, bool p5 = false)
	{
		m_stateCtrl.SetToUIStateExtra(p4 ? "Normal" : "Grey");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		if (p5)
		{
			m_txtValue.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, (int)(long)((Fix64)p2 * p3));
		}
		else
		{
			m_txtValue.text = CharacterUtil.GetPropertyValueById((int)p1, (int)(long)((Fix64)p2 * p3));
		}
		UIUtility.SetCharacterPropImg(m_imgIcon, p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_condensed = UIUtility.FindChildComponent<CommonUIStateController>(gameObject, "Condensed", p3: false);
		m_condenIcon = UIUtility.FindChildComponent<Image>(gameObject, "Condensed/ImageIcon", p3: false);
	}
}
