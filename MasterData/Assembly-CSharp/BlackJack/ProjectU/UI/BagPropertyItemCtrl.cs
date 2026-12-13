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

	public void ShowProp(CommonPropertyInfo _1, Fix64 _1, bool _1, bool _1 = false, int _1 = 0)
	{
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra((_1 > 0) ? "Random" : "Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Grey");
		}
		string text = "";
		PropertiesId id = _1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		m_txtTitle.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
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
			text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulPropUnLock), _1);
		}
		m_txtValue.text = (_1 ? text2 : text);
		UIUtility.SetCharacterPropImg(m_imgIcon, id);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
