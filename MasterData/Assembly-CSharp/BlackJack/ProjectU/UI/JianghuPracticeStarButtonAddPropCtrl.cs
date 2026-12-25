using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeStarButtonAddPropCtrl : UIControllerBase
{
	[AutoBind("./PropertyGroup/Hp/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpAddVal;

	[AutoBind("./PropertyGroup/AT/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_attAddVal;

	[AutoBind("./PropertyGroup/DF/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_defAddVal;

	[AutoBind("./PropertyGroup/MG/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_magicAddVal;

	[AutoBind("./PropertyGroup/MD/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_magicDefAddVal;

	[AutoBind("./PropertyGroup/CR/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_criticalAddVal;

	public void RefreshPanel(JianghuPracticeDataModel p1, CliqueChallengeCliqueType p2)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		foreach (CliqueChallengeEventInfo item in p1.ProvideAllCopiedEventsByCliqueType(p2))
		{
			if (!p1.CanEventHasBonus(item.LevelId, item.CharIds, out var _))
			{
				continue;
			}
			int eventBonusAssistId = p1.GetEventBonusAssistId(item.LevelId);
			foreach (CommonPropertyInfo item2 in p1.GetBuffPropertiesByBattleAssist(eventBonusAssistId))
			{
				switch (item2.Id)
				{
				case PropertiesId.PropertiesId_AttackMult_D:
					num2 += item2.Value / 100;
					break;
				case PropertiesId.PropertiesId_HpMaxMult_D:
					num += item2.Value / 100;
					break;
				case PropertiesId.PropertiesId_SpiritMult_D:
					num4 += item2.Value / 100;
					break;
				case PropertiesId.PropertiesId_PhysicDefendMult_D:
					num3 += item2.Value / 100;
					break;
				case PropertiesId.PropertiesId_MagicDefendMult_D:
					num5 += item2.Value / 100;
					break;
				case PropertiesId.PropertiesId_CriticalRateMult_D:
					num6 += item2.Value / 100;
					break;
				}
			}
		}
		m_hpAddVal.text = $"{num}%";
		m_attAddVal.text = $"{num2}%";
		m_defAddVal.text = $"{num3}%";
		m_magicAddVal.text = $"{num4}%";
		m_magicDefAddVal.text = $"{num5}%";
		m_criticalAddVal.text = $"{num6}%";
	}
}
