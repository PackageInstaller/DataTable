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

	public void Show(int _1, int _1, bool _1 = true)
	{
		bool flag = BuddhaUIUtil.isEnemyAffix(_1, _1);
		m_showImageBuff.SetActiveSafely(!flag & _1);
		m_showImageDebuff.SetActiveSafely(flag & _1);
		if (flag & _1)
		{
			m_showImageDebuff.SetToUIStateExtra("Show");
		}
		if (!flag & _1)
		{
			m_showImageBuff.SetToUIStateExtra("Show");
		}
		_ = GameManager.Instance.PlayerContext;
		m_valueText.text = BuddhaHelper._0024snB(_1, _1).ToString();
		string text = (flag ? "Value" : "Aid");
		if (!m_stateCtrl.CheckCurrentUIState(text))
		{
			m_stateCtrl.SetToUIStateExtra(text, false, false);
		}
		if (m_affixId != _1)
		{
			ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
			if (configDataBuddhaAffixInfo != null)
			{
				m_affixId = _1;
				m_descText.text = ConfigDataUtils._0024MGb(configDataBuddhaAffixInfo.BuddhaAffixInfoStrKey);
				m_icon.sprite = AssetUtility.GetSprite(configDataBuddhaAffixInfo.Icon);
			}
		}
	}
}
