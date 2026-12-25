using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyCompareItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtAddValue;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	public void ShowProp(PropertiesId p1, int p2)
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		string text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p2);
		ConfigDataConstColor configDataConstColor = ConfigDataLoader.Instance.GetConfigDataConstColor(1);
		if (configDataConstColor != null)
		{
			text = UIUtility.AddColorTag(text, new Color(configDataConstColor.R, configDataConstColor.G, configDataConstColor.B, configDataConstColor.A));
		}
		m_txtValue.text = text;
	}

	public void ShowPropCompare(PropertiesId p1, int p2, int p3)
	{
		if (p2 == p3)
		{
			ShowProp(p1, p2);
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Add");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		m_txtValue.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p2);
		string text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p3);
		if (p3 > p2)
		{
			ConfigDataConstColor configDataConstColor = ConfigDataLoader.Instance.GetConfigDataConstColor(1);
			if (configDataConstColor != null)
			{
				text = UIUtility.AddColorTag(text, new Color(configDataConstColor.R, configDataConstColor.G, configDataConstColor.B, configDataConstColor.A));
			}
		}
		else
		{
			text = UIUtility.AddColorTag(text, Color.red);
		}
		m_txtAddValue.text = text;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
