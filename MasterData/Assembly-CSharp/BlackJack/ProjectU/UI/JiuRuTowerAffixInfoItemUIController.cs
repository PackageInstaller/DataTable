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

	public void UpdateItem(int _1, JiuruTowerType _1 = JiuruTowerType.JiuruTowerType_Unknow)
	{
		ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(_1);
		ConfigDataJiuruTowerInfo configDataJiuruTowerInfo;
		if (_1 != JiuruTowerType.JiuruTowerType_Unknow)
		{
			configDataJiuruTowerInfo = ((configDataJiuruAffixInfo.EffectType == JiuruAffixEffectType.JiuruAffixEffectType_Common) ? JiuRuTowerUtil.GetTowerInfoByTowerType(JiuruTowerType.JiuruTowerType_Main) : JiuRuTowerUtil.GetTowerInfoByTowerType(_1));
		}
		else
		{
			configDataJiuruTowerInfo = null;
		}
		if (configDataJiuruTowerInfo != null)
		{
			m_titleText.text = $"{ConfigDataUtils._0024MGb(configDataJiuruTowerInfo.NameStrKey)}·{ConfigDataUtils._0024MGb(configDataJiuruAffixInfo.NameStrKey)}";
		}
		else
		{
			m_titleText.text = ConfigDataUtils._0024MGb(configDataJiuruAffixInfo.NameStrKey);
		}
		m_descText.text = ConfigDataUtils._0024MGb(configDataJiuruAffixInfo.DescStrKey);
	}

	public void UpdateCompanionItem(int _1)
	{
		ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(_1);
		m_titleText.text = ConfigDataUtils._0024MGb(configDataJiuruCompanionAffixInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024MGb(configDataJiuruCompanionAffixInfo.DescStrKey);
	}

	public bool UpdateJiuRuProItem(int _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			Debug.LogError("UpdateJiuRuProItem Error battleAssistId:" + _1);
			return false;
		}
		m_titleText.SetTextSafely(configDataBattleAssistInfo.AssistName);
		m_descText.SetTextSafely(configDataBattleAssistInfo.AssistDesc);
		return true;
	}
}
