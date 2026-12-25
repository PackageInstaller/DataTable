using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoSkillDescItemUIController : UIControllerBase
{
	public CloseSelfUIWhenClickOut m_closeSelfUI;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_parentRectTransform;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_skillDetailRect;

	[AutoBind("./MainRoot/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillName;

	[AutoBind("./MainRoot/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillDesc;

	[AutoBind("./MainRoot/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_powerCastText;

	[AutoBind("./MainRoot/PropertyGroup/Category/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillTypeValue;

	[AutoBind("./MainRoot/PropertyGroup/CD/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillCdValue;

	[AutoBind("./MainRoot/PropertyGroup/SkillSelectRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillSelectRangeValue;

	[AutoBind("./MainRoot/PropertyGroup/SkillRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillRangeValue;

	[AutoBind("./MainRoot/PropertyGroup2/Hp/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_hpValueText;

	[AutoBind("./MainRoot/PropertyGroup2/AT/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_atValueText;

	[AutoBind("./MainRoot/PropertyGroup2/DF/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_dfValueText;

	[AutoBind("./MainRoot/PropertyGroup2/MG/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mgValueText;

	[AutoBind("./MainRoot/PropertyGroup2/MD/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mdValueText;

	[AutoBind("./MainRoot/Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_moduleDesc;

	[AutoBind("./MainRoot/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected UnderscoreLinkText m_moduleText;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/FaBaoDetailRoot.prefab";

	public static BattleFaBaoSkillDescItemUIController Create(Transform p1)
	{
		GameObject gameObject = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/FaBaoDetailRoot.prefab"), p1);
		BattleFaBaoSkillDescItemUIController ui = GameObjectUtility.AddControllerToGameObject<BattleFaBaoSkillDescItemUIController>(gameObject);
		ui.m_closeSelfUI = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		ui.m_closeSelfUI.EventOnCloseUI += () =>
		{
			ui.ShowOrHideUI(p1: false);
		};
		ui.m_closeSelfUI.AddSelfUIFromRoot(ui.gameObject);
		return ui;
	}

	public void OpenUI(BattleActorFaBao p1, ISkill p2)
	{
		if ((bool)m_closeSelfUI)
		{
			m_closeSelfUI.OpenUI();
		}
		UpdateAndShowFaBaoSkillInfo(p1, p2, null);
	}

	public void ShowOrHideUI(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: false, (bool flag) =>
		{
			m_mainStateCtrl.SetActiveSafely(p1);
		});
	}

	public void UpdateAndShowFaBaoSkillInfo(IFaBaoActor p1, ISkill p2, Vector2 p3)
	{
		if (p2 != null)
		{
			UpdateFaBaoSkillInfo(p1, p2);
			m_mainStateCtrl.SetActiveSafely(p2: true);
			ShowOrHideUI(p1: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillDetailRect);
			float num = m_parentRectTransform.rect.height / 2f - p3.y - m_skillDetailRect.sizeDelta.y;
			if (num < 0f)
			{
				p3.y += num;
			}
			m_skillDetailRect.anchoredPosition = p3;
			UpdateModuleDesc(p2);
		}
	}

	public void UpdateAndShowFaBaoSkillInfo(BattleActorFaBao p1, ISkill p2, Vector2? p3)
	{
		if (p2 == null)
		{
			return;
		}
		UpdateFaBaoSkillInfo(p1, p2);
		m_mainStateCtrl.SetActiveSafely(p2: true);
		ShowOrHideUI(p1: true);
		if (p3.HasValue)
		{
			Vector2 value = p3.Value;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillDetailRect);
			float num = m_parentRectTransform.rect.height / 2f - value.y - m_skillDetailRect.sizeDelta.y;
			if (num < 0f)
			{
				value.y += num;
			}
			m_skillDetailRect.anchoredPosition = value;
		}
		UpdateModuleDesc(p2);
	}

	private void UpdateFaBaoSkillInfo(BattleActorFaBao p1, ISkill p2)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024KgC()._0024LOC();
		if (configDataFaBaoInfo != null)
		{
			m_skillName.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
			m_skillDesc.text = BattleFaBaoHelper.GetFaBaoDescription(p1._0024KgC());
		}
		p1._0024iKC()._0024SOC(out var p3, out var p4);
		if (p4 != null)
		{
			m_powerCastText.text = BattleHelper._0024LVb(p4, p3, FaBaoCustomizeType.SkillConsume).ToString();
		}
		if (p3 != null)
		{
			SkillFormType skillFormType = p3.GridSelectFormType;
			SkillFormType skillFormType2 = p3.CastAreaFormType;
			Color p5 = m_skillSelectRangeValue.color;
			Color p6 = m_skillRangeValue.color;
			if (p2 is ActorSkillBase actorSkillBase && !actorSkillBase._0024FCA())
			{
				int num = (int)(long)actorSkillBase._0024UdA();
				SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType, num);
				if (skillFormType != effectFormByAdditionalRange)
				{
					if (num > 0)
					{
						p5 = Color.green;
					}
					else if (num < 0)
					{
						p5 = Color.red;
					}
					skillFormType = effectFormByAdditionalRange;
				}
				int num2 = (int)(long)actorSkillBase._0024vdA();
				SkillFormType effectFormByAdditionalRange2 = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num2);
				if (skillFormType2 != effectFormByAdditionalRange2)
				{
					if (num2 > 0)
					{
						p6 = Color.green;
					}
					else if (num2 < 0)
					{
						p6 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange2;
				}
			}
			UpdateFaBaoSkillRangeInfo(skillFormType, p5, skillFormType2, p6);
			m_skillTypeValue.text = ConfigDataUtils._0024Shb(p3.SkillTypeDescStrKey);
			int num3 = BattleHelper._0024LVb(p4, p3, FaBaoCustomizeType.CoolDown);
			m_skillCdValue.text = $"{num3}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
		}
		UpdateFaBaoSkillProperty(p1);
	}

	private void UpdateFaBaoSkillInfo(IFaBaoActor p1, ISkill p2)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		if (configDataFaBaoInfo != null)
		{
			m_skillName.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
			m_skillDesc.text = BattleFaBaoHelper.GetFaBaoDescription(p1);
		}
		p1._0024SOC(out var p3, out var p4);
		if (p4 != null)
		{
			m_powerCastText.text = BattleHelper._0024LVb(p4, p3, FaBaoCustomizeType.SkillConsume).ToString();
		}
		if (p3 != null)
		{
			SkillFormType skillFormType = p3.GridSelectFormType;
			SkillFormType skillFormType2 = p3.CastAreaFormType;
			Color p5 = m_skillSelectRangeValue.color;
			Color p6 = m_skillRangeValue.color;
			if (p2 is ActorSkillBase actorSkillBase && !actorSkillBase._0024FCA())
			{
				int num = (int)(long)actorSkillBase._0024UdA();
				SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType, num);
				if (skillFormType != effectFormByAdditionalRange)
				{
					if (num > 0)
					{
						p5 = Color.green;
					}
					else if (num < 0)
					{
						p5 = Color.red;
					}
					skillFormType = effectFormByAdditionalRange;
				}
				int num2 = (int)(long)actorSkillBase._0024vdA();
				SkillFormType effectFormByAdditionalRange2 = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num2);
				if (skillFormType2 != effectFormByAdditionalRange2)
				{
					if (num2 > 0)
					{
						p6 = Color.green;
					}
					else if (num2 < 0)
					{
						p6 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange2;
				}
			}
			UpdateFaBaoSkillRangeInfo(skillFormType, p5, skillFormType2, p6);
			m_skillTypeValue.text = ConfigDataUtils._0024Shb(p3.SkillTypeDescStrKey);
			int num3 = BattleHelper._0024LVb(p4, p3, FaBaoCustomizeType.CoolDown);
			m_skillCdValue.text = $"{num3}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
		}
		UpdateFaBaoSkillProperty(p1);
	}

	private void UpdateFaBaoSkillRangeInfo(SkillFormType p1, Color p2, SkillFormType p3, Color p4)
	{
		m_skillSelectRangeValue.text = "-";
		m_skillRangeValue.text = "-";
		Dictionary<int, ConfigDataSkillRangeInfo> allConfigDataSkillRangeInfo = ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in allConfigDataSkillRangeInfo)
		{
			if (!flag && item.Value.SrcSkillFromType == p1)
			{
				flag = true;
				string skillSelectRangeStrKey = item.Value.SkillSelectRangeStrKey;
				m_skillSelectRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024Shb(skillSelectRangeStrKey), p2);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == p3)
			{
				flag2 = true;
				string skillEffectRangeStrKey = item.Value.SkillEffectRangeStrKey;
				m_skillRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024Shb(skillEffectRangeStrKey), p4);
				if (flag)
				{
					break;
				}
			}
		}
	}

	private void UpdateFaBaoSkillProperty(IPropertiesCalculater p1)
	{
		m_hpValueText.text = p1._0024LGC(PropertiesId.PropertiesId_HpMax_F).ToString();
		m_atValueText.text = p1._0024LGC(PropertiesId.PropertiesId_Attack_F).ToString();
		m_dfValueText.text = p1._0024LGC(PropertiesId.PropertiesId_PhysicDefend_F).ToString();
		m_mgValueText.text = p1._0024LGC(PropertiesId.PropertiesId_Spirit_F).ToString();
		m_mdValueText.text = p1._0024LGC(PropertiesId.PropertiesId_MagicDefend_F).ToString();
	}

	private void UpdateModuleDesc(ISkill p1)
	{
		if (p1 == null || BattleStaticVar.battleType != BattleType.BattleType_GDTribulation)
		{
			return;
		}
		int p2 = GameStaticVar.gamePlayer._0024FmD();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(configDataGDTribulationEntryInfo.ID);
		if (gDTribulationEntryInfo == null)
		{
			return;
		}
		List<int> unlockFaBaoSlotIds = gDTribulationEntryInfo.UnlockFaBaoSlotIds;
		if (unlockFaBaoSlotIds.IsNullOrEmpty())
		{
			return;
		}
		m_moduleDesc.SetActiveSafely(p2: false);
		StringBuilder stringBuilder = new StringBuilder();
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1._0024wtC());
		stringBuilder.Append(ConfigDataUtils._0024Shb(configDataSkillInfo.SkillDescStrKey));
		stringBuilder.Append("\n");
		int count = unlockFaBaoSlotIds.Count;
		int num = 0;
		foreach (int item in unlockFaBaoSlotIds.OrderBy((int result) => result))
		{
			num++;
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(item);
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleName);
			stringBuilder.Append("：");
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleDesc);
			if (num < count)
			{
				stringBuilder.Append("\n");
			}
		}
		m_moduleDesc.SetActiveSafely(p2: true);
		m_moduleText.SetTextSafely(stringBuilder.ToString());
	}
}
