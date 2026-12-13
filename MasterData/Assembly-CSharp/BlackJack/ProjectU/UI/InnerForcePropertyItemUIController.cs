using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerForcePropertyItemUIController : UIControllerBase
{
	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./IconLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImg;

	[AutoBind("./IconBg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconBg;

	public void UpdateView(PropertiesId _1, int _1, int _1, int _1, bool _1)
	{
		transform.SetActiveSafely(_1);
		if (_1 && !(null == m_nameTxt))
		{
			ConfigDataInnerForceRefinedProperties configDataInnerForceRefinedProperties = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedProperties((int)_1);
			if (configDataInnerForceRefinedProperties != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024kGb(configDataInnerForceRefinedProperties.NameStrKey);
				m_progressImg.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.Icon);
				m_progressImg.fillAmount = (float)_1 / ((float)_1 * 1f);
				m_progressImg.SetNativeSize();
				m_valueTxt.text = ((_1 >= _1) ? $"<color=#814031FF>{_1}</color>+<color=#00FF5AFF>{_1}</color>/{_1}" : $"<color=#7D693FFF>{_1}</color>+<color=#00FF5AFF>{_1}</color>/{_1}");
				m_iconBg.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.IconGrey);
				m_iconBg.SetNativeSize();
			}
		}
	}
}
