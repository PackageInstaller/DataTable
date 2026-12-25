using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenPropertyItemUIController : MonoBehaviour
{
	private PropertiesId m_id;

	public Text m_valueTxt;

	public Text m_nameTxt;

	public Image m_progress;

	public Image m_iconBg;

	public Image m_icon;

	private void Awake()
	{
		m_valueTxt = transform.Find("ValueText").GetComponent<Text>();
		m_nameTxt = transform.Find("Text").GetComponent<Text>();
		m_progress = transform.Find("IconLight").GetComponent<Image>();
		m_icon = transform.Find("IconLight").GetComponent<Image>();
		m_iconBg = transform.Find("IconBg").GetComponent<Image>();
	}

	public void UpdateView(int p1, PropertiesId p2, int p3, int p4, bool p5)
	{
		transform.SetActiveSafely(p5);
		m_id = p2;
		if (p5 && !(null == m_nameTxt))
		{
			m_progress.fillAmount = (float)p4 / ((float)p3 * 1f);
			m_valueTxt.text = ((p4 >= p3) ? string.Format("<color=#814031FF>{0}</color>", p4 + "/" + p3) : string.Format("<color=#7D693FFF>{0}</color>", p4 + "/" + p3));
			ConfigDataInnerForceRefinedProperties configDataInnerForceRefinedProperties = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedProperties((int)p2);
			if (configDataInnerForceRefinedProperties != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024Shb(configDataInnerForceRefinedProperties.NameStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.Icon);
				m_iconBg.sprite = AssetUtility.GetSprite(configDataInnerForceRefinedProperties.IconGrey);
				m_icon.SetNativeSize();
				m_iconBg.SetNativeSize();
			}
		}
	}
}
