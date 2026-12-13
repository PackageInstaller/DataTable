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

	public void UpdateView(PropertiesId _1, int _1, int _1, bool _1)
	{
		transform.SetActiveSafely(_1);
		if (_1 && !(null == m_valueTxt))
		{
			m_valueTxt.text = ((_1 >= _1) ? string.Format("<color=#fff3c2FF>{0}</color>", _1 + "/" + _1) : string.Format("<color=#FFFFFFFF>{0}</color>", _1 + "/" + _1));
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
			if (configDataPropertiesInfo != null)
			{
				m_nameTxt.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataPropertiesInfo.SmallIconImage);
			}
		}
	}
}
