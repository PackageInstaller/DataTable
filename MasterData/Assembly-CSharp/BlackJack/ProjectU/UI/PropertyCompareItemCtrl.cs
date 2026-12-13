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

	public void ShowProp(PropertiesId _1, int _1)
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_txtTitle.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		string text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		ConfigDataConstColor configDataConstColor = ConfigDataLoader.Instance.GetConfigDataConstColor(1);
		if (configDataConstColor != null)
		{
			text = UIUtility.AddColorTag(text, new Color(configDataConstColor.R, configDataConstColor.G, configDataConstColor.B, configDataConstColor.A));
		}
		m_txtValue.text = text;
	}

	public void ShowPropCompare(PropertiesId _1, int _1, int _1)
	{
		if (_1 == _1)
		{
			ShowProp(_1, _1);
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Add");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_txtTitle.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		m_txtValue.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		string text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		if (_1 > _1)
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
