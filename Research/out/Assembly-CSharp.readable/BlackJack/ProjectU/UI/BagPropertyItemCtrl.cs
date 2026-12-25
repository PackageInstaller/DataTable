using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BagPropertyItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	public void ShowProp(CommonPropertyInfo p1, Fix64 p2, bool p3, bool p4 = false, int p5 = 0)
	{
		if (p3)
		{
			m_stateCtrl.SetToUIStateExtra((p5 > 0) ? "Random" : "Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Grey");
		}
		string text = "";
		PropertiesId id = p1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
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
			text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock), p5);
		}
		m_txtValue.text = (p3 ? text2 : text);
		UIUtility.SetCharacterPropImg(m_imgIcon, id);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
