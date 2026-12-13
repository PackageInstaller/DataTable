using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DivineWeaponItemUIController : MonoBehaviour
{
	public Image m_heroBgImage;

	public Image m_heroImage;

	public Text m_heroNameTxt;

	public Text m_skillNameTxt;

	public Image m_divineImage;

	public ButtonEx m_tipBtn;

	private int m_charId;

	private ConfigDataDivineWeaponEnhanceUnitInfo m_unitInfo;

	private void Awake()
	{
		m_heroBgImage = transform.Find("Hero/Image4").GetComponent<Image>();
		m_heroImage = transform.Find("Hero/Image4 (1)").GetComponent<Image>();
		m_divineImage = transform.Find("Slot/SlotBig/SoulImage").GetComponent<Image>();
		m_heroNameTxt = transform.Find("TextGroup/Text1").GetComponent<Text>();
		m_skillNameTxt = transform.Find("TextGroup/Text2").GetComponent<Text>();
		m_tipBtn = transform.Find("Slot").GetComponent<ButtonEx>();
		m_tipBtn.onClick.AddListener(OnTipBtnClick);
	}

	public void UpdateInfo(int _1, int _1)
	{
		m_charId = _1;
		m_unitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(_1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null && m_unitInfo != null && m_unitInfo.UnitLevelInfos.Count >= 1)
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = m_unitInfo.UnitLevelInfos.get_Item(0);
			UIUtility.SetSmallHeadIcon(m_heroImage, m_heroBgImage, _1);
			m_heroNameTxt.text = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
			m_skillNameTxt.text = ConfigDataUtils._0024kGb(configDataDivineWeaponEnhanceUnitLevelInfo.NameStrKey);
			m_divineImage.sprite = AssetUtility.GetSprite(configDataDivineWeaponEnhanceUnitLevelInfo.Icon);
		}
	}

	private void OnTipBtnClick()
	{
		if (GameStaticVar.gamePlayer._0024ahD(m_charId) != null)
		{
			ArtifactSkillUITask.StartUITask(null, m_charId, m_unitInfo);
		}
		else
		{
			ArtifactSkillUITask.StartUITask(null, m_charId, m_unitInfo, null, ArtifactShowType.Fake);
		}
	}
}
