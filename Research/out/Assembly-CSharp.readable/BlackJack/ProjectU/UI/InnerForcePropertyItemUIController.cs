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

	public void UpdateView(PropertiesId p1, int p2, int p3, int p4, bool p5)
	{
		transform.SetActiveSafely(p5);
		if (p5 && !(null == m_nameTxt))
		{
			ConfigDataInnerForceRefinedProperties configDataInnerForceRefinedProperties = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedProperties((int)p1);
			if (configDataInnerForceRefinedProperties != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024Shb(configDataInnerForceRefinedProperties.NameStrKey);
				m_progressImg.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.Icon);
				m_progressImg.fillAmount = (float)p2 / ((float)p4 * 1f);
				m_progressImg.SetNativeSize();
				m_valueTxt.text = ((p2 >= p4) ? $"<color=#814031FF>{p2}</color>+<color=#00FF5AFF>{p3}</color>/{p4}" : $"<color=#7D693FFF>{p2}</color>+<color=#00FF5AFF>{p3}</color>/{p4}");
				m_iconBg.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.IconGrey);
				m_iconBg.SetNativeSize();
			}
		}
	}
}
