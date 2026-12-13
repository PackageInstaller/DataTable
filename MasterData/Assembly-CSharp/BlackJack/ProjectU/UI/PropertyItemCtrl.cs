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

	public void ShowProp(CommonPropertyInfo _1, Fix64 _1, bool _1, bool _1 = false, int _1 = 0, int _1 = 0, int _1 = 0)
	{
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra((_1 > 0) ? "Random" : "Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Grey");
		}
		if (_1 > 0)
		{
			m_unlocktxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulPropUnLock), _1);
		}
		PropertiesId id = _1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		bool flag = _1 <= _1.Value && _1 > 0;
		string text = configDataPropertiesInfo.Name;
		string text2;
		if (_1)
		{
			text2 = "+" + CharacterUtil.GetPropertyValueById((int)id, (int)(long)((Fix64)_1.Value * _1));
			if (_1 == 0)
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
			text2 = CharacterUtil.GetPropertyValueById((int)id, (int)(long)((Fix64)_1.Value * _1));
		}
		if (_1 > 0)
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
		m_condensed.SetActiveSafely(_1: false);
		if (((m_condensed != null && _1 > 0) & _1) && id == (PropertiesId)_1)
		{
			m_condensed.SetActiveSafely(_1: true);
		}
	}

	public void ShowUnKnownProp(int _1 = 0)
	{
		m_stateCtrl.SetToUIStateExtra("Unknow");
		m_unlocktxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulPropUnLock), _1);
	}

	public void ShowProp(PropertiesId _1, int _1, Fix64 _1, bool _1, bool _1 = false)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Grey");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_txtTitle.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		if (_1)
		{
			m_txtValue.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, (int)(long)((Fix64)_1 * _1));
		}
		else
		{
			m_txtValue.text = CharacterUtil.GetPropertyValueById((int)_1, (int)(long)((Fix64)_1 * _1));
		}
		UIUtility.SetCharacterPropImg(m_imgIcon, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_condensed = UIUtility.FindChildComponent<CommonUIStateController>(gameObject, "Condensed", _1: false);
		m_condenIcon = UIUtility.FindChildComponent<Image>(gameObject, "Condensed/ImageIcon", _1: false);
	}
}
