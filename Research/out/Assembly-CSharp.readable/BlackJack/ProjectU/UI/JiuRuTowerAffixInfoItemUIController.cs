using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerAffixInfoItemUIController : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public void UpdateItem(int p1, JiuruTowerType p2 = JiuruTowerType.JiuruTowerType_Unknow)
	{
		ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(p1);
		ConfigDataJiuruTowerInfo configDataJiuruTowerInfo;
		if (p2 != JiuruTowerType.JiuruTowerType_Unknow)
		{
			configDataJiuruTowerInfo = ((configDataJiuruAffixInfo.EffectType == JiuruAffixEffectType.JiuruAffixEffectType_Common) ? JiuRuTowerUtil.GetTowerInfoByTowerType(JiuruTowerType.JiuruTowerType_Main) : JiuRuTowerUtil.GetTowerInfoByTowerType(p2));
		}
		else
		{
			configDataJiuruTowerInfo = null;
		}
		if (configDataJiuruTowerInfo != null)
		{
			m_titleText.text = $"{ConfigDataUtils._0024Shb(configDataJiuruTowerInfo.NameStrKey)}·{ConfigDataUtils._0024Shb(configDataJiuruAffixInfo.NameStrKey)}";
		}
		else
		{
			m_titleText.text = ConfigDataUtils._0024Shb(configDataJiuruAffixInfo.NameStrKey);
		}
		m_descText.text = ConfigDataUtils._0024Shb(configDataJiuruAffixInfo.DescStrKey);
	}

	public void UpdateCompanionItem(int p1)
	{
		ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(p1);
		m_titleText.text = ConfigDataUtils._0024Shb(configDataJiuruCompanionAffixInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(configDataJiuruCompanionAffixInfo.DescStrKey);
	}

	public bool UpdateJiuRuProItem(int p1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (configDataBattleAssistInfo == null)
		{
			Debug.LogError("UpdateJiuRuProItem Error battleAssistId:" + p1);
			return false;
		}
		m_titleText.SetTextSafely(configDataBattleAssistInfo.AssistName);
		m_descText.SetTextSafely(configDataBattleAssistInfo.AssistDesc);
		return true;
	}
}
