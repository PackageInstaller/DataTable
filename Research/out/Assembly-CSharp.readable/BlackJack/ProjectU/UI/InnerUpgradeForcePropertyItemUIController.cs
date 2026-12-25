using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForcePropertyItemUIController : MonoBehaviour
{
	public Text m_valueTxt;

	public Text m_nameTxt;

	public Image m_icon;

	private void Awake()
	{
		m_valueTxt = transform.Find("DetailGroup/NumGroup/NumText").GetComponent<Text>();
		m_nameTxt = transform.Find("TitleGroup/Text").GetComponent<Text>();
		m_icon = transform.Find("DetailGroup/IconImage").GetComponent<Image>();
	}

	public void UpdateView(PropertiesId p1, int p2, int p3, bool p4)
	{
		transform.SetActiveSafely(p4);
		if (p4 && !(null == m_valueTxt))
		{
			m_valueTxt.text = ((p3 >= p2) ? string.Format("<color=#fff3c2FF>{0}</color>", p3 + "/" + p2) : string.Format("<color=#FFFFFFFF>{0}</color>", p3 + "/" + p2));
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
			if (configDataPropertiesInfo != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataPropertiesInfo.SmallIconImage);
			}
		}
	}
}
