using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaAffixDetailItemUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Text m_descText;

	public Text m_valueText;

	public CommonUIStateController m_showImageDebuff;

	public CommonUIStateController m_showImageBuff;

	public Image m_icon;

	public int m_affixId { get; private set; }

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_descText = transform.Find("DescText").GetComponent<Text>();
		m_valueText = transform.Find("TitleGroup/ValueText").GetComponent<Text>();
		m_icon = transform.Find("TitleGroup/IconImage").GetComponent<Image>();
		m_showImageDebuff = transform.Find("ShowImageDebuff").GetComponent<CommonUIStateController>();
		m_showImageBuff = transform.Find("ShowImageBuff").GetComponent<CommonUIStateController>();
	}

	public void Show(int p1, int p2, bool p3 = true)
	{
		bool flag = BuddhaUIUtil.isEnemyAffix(p1, p2);
		m_showImageBuff.SetActiveSafely(!flag & p3);
		m_showImageDebuff.SetActiveSafely(flag & p3);
		if (flag & p3)
		{
			m_showImageDebuff.SetToUIStateExtra("Show");
		}
		if (!flag & p3)
		{
			m_showImageBuff.SetToUIStateExtra("Show");
		}
		_ = GameManager.Instance.PlayerContext;
		m_valueText.text = BuddhaHelper._0024AoB(p1, p2).ToString();
		string p4 = (flag ? "Value" : "Aid");
		if (!m_stateCtrl.CheckCurrentUIState(p4))
		{
			m_stateCtrl.SetToUIStateExtra(p4, p2: false, p3: false);
		}
		if (m_affixId != p2)
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
			if (configDataBuddhaAffixInfo != null)
			{
				m_affixId = p2;
				m_descText.text = ConfigDataUtils._0024Shb(configDataBuddhaAffixInfo.BuddhaAffixInfoStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataBuddhaAffixInfo.Icon);
			}
		}
	}
}
