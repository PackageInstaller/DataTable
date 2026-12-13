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

	public static BattleFaBaoSkillDescItemUIController Create(Transform _1)
	{
		GameObject gameObject = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/FaBaoDetailRoot.prefab"), _1);
		BattleFaBaoSkillDescItemUIController ui = GameObjectUtility.AddControllerToGameObject<BattleFaBaoSkillDescItemUIController>(gameObject);
		ui.m_closeSelfUI = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		ui.m_closeSelfUI.EventOnCloseUI += () =>
		{
			ui.ShowOrHideUI(_1: false);
		};
		ui.m_closeSelfUI.AddSelfUIFromRoot(ui.gameObject);
		return ui;
	}

	public void OpenUI(BattleActorFaBao _1, ISkill _1)
	{
		if ((bool)m_closeSelfUI)
		{
			m_closeSelfUI.OpenUI();
		}
		UpdateAndShowFaBaoSkillInfo(_1, _1, null);
	}

	public void ShowOrHideUI(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: false, delegate
		{
			m_mainStateCtrl.SetActiveSafely(_1);
		});
	}

	public void UpdateAndShowFaBaoSkillInfo(IFaBaoActor _1, ISkill _1, Vector2 _1)
	{
		if (_1 != null)
		{
			UpdateFaBaoSkillInfo(_1, _1);
			m_mainStateCtrl.SetActiveSafely(_1: true);
			ShowOrHideUI(_1: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillDetailRect);
			float num = m_parentRectTransform.rect.height / 2f - _1.y - m_skillDetailRect.sizeDelta.y;
			if (num < 0f)
			{
				_1.y += num;
			}
			m_skillDetailRect.anchoredPosition = _1;
			UpdateModuleDesc(_1);
		}
	}

	public void UpdateAndShowFaBaoSkillInfo(BattleActorFaBao _1, ISkill _1, Vector2? _1)
	{
		if (_1 == null)
		{
			return;
		}
		UpdateFaBaoSkillInfo(_1, _1);
		m_mainStateCtrl.SetActiveSafely(_1: true);
		ShowOrHideUI(_1: true);
		if (_1.HasValue)
		{
			Vector2 value = _1.Value;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_skillDetailRect);
			float num = m_parentRectTransform.rect.height / 2f - value.y - m_skillDetailRect.sizeDelta.y;
			if (num < 0f)
			{
				value.y += num;
			}
			m_skillDetailRect.anchoredPosition = value;
		}
		UpdateModuleDesc(_1);
	}

	private void UpdateFaBaoSkillInfo(BattleActorFaBao _1, ISkill _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024pfC()._0024nNC();
		if (configDataFaBaoInfo != null)
		{
			m_skillName.text = ConfigDataUtils._0024MGb(configDataFaBaoInfo.NameStrKey);
			m_skillDesc.text = BattleFaBaoHelper.GetFaBaoDescription(_1._0024pfC());
		}
		_1._0024KJC()._0024uNC(out var _2, out var _3);
		if (_3 != null)
		{
			m_powerCastText.text = BattleHelper._0024evb(_3, _2, FaBaoCustomizeType.SkillConsume).ToString();
		}
		if (_2 != null)
		{
			SkillFormType skillFormType = _2.GridSelectFormType;
			SkillFormType skillFormType2 = _2.CastAreaFormType;
			Color color = m_skillSelectRangeValue.color;
			Color color2 = m_skillRangeValue.color;
			if (_1 is ActorSkillBase actorSkillBase && !actorSkillBase._0024ACA())
			{
				int num = (int)(long)actorSkillBase._0024PdA();
				SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType, num);
				if (skillFormType != effectFormByAdditionalRange)
				{
					if (num > 0)
					{
						color = Color.green;
					}
					else if (num < 0)
					{
						color = Color.red;
					}
					skillFormType = effectFormByAdditionalRange;
				}
				int num2 = (int)(long)actorSkillBase._0024qdA();
				SkillFormType effectFormByAdditionalRange2 = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num2);
				if (skillFormType2 != effectFormByAdditionalRange2)
				{
					if (num2 > 0)
					{
						color2 = Color.green;
					}
					else if (num2 < 0)
					{
						color2 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange2;
				}
			}
			UpdateFaBaoSkillRangeInfo(skillFormType, color, skillFormType2, color2);
			m_skillTypeValue.text = ConfigDataUtils._0024MGb(_2.SkillTypeDescStrKey);
			int num3 = BattleHelper._0024evb(_3, _2, FaBaoCustomizeType.CoolDown);
			m_skillCdValue.text = $"{num3}{ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnTip)}";
		}
		UpdateFaBaoSkillProperty(_1);
	}

	private void UpdateFaBaoSkillInfo(IFaBaoActor _1, ISkill _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024Dpd();
		if (configDataFaBaoInfo != null)
		{
			m_skillName.text = ConfigDataUtils._0024MGb(configDataFaBaoInfo.NameStrKey);
			m_skillDesc.text = BattleFaBaoHelper.GetFaBaoDescription(_1);
		}
		_1._0024uNC(out var _2, out var _3);
		if (_3 != null)
		{
			m_powerCastText.text = BattleHelper._0024evb(_3, _2, FaBaoCustomizeType.SkillConsume).ToString();
		}
		if (_2 != null)
		{
			SkillFormType skillFormType = _2.GridSelectFormType;
			SkillFormType skillFormType2 = _2.CastAreaFormType;
			Color color = m_skillSelectRangeValue.color;
			Color color2 = m_skillRangeValue.color;
			if (_1 is ActorSkillBase actorSkillBase && !actorSkillBase._0024ACA())
			{
				int num = (int)(long)actorSkillBase._0024PdA();
				SkillFormType effectFormByAdditionalRange = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType, num);
				if (skillFormType != effectFormByAdditionalRange)
				{
					if (num > 0)
					{
						color = Color.green;
					}
					else if (num < 0)
					{
						color = Color.red;
					}
					skillFormType = effectFormByAdditionalRange;
				}
				int num2 = (int)(long)actorSkillBase._0024qdA();
				SkillFormType effectFormByAdditionalRange2 = SkillRangeInfoHelper.GetEffectFormByAdditionalRange(skillFormType2, num2);
				if (skillFormType2 != effectFormByAdditionalRange2)
				{
					if (num2 > 0)
					{
						color2 = Color.green;
					}
					else if (num2 < 0)
					{
						color2 = Color.red;
					}
					skillFormType2 = effectFormByAdditionalRange2;
				}
			}
			UpdateFaBaoSkillRangeInfo(skillFormType, color, skillFormType2, color2);
			m_skillTypeValue.text = ConfigDataUtils._0024MGb(_2.SkillTypeDescStrKey);
			int num3 = BattleHelper._0024evb(_3, _2, FaBaoCustomizeType.CoolDown);
			m_skillCdValue.text = $"{num3}{ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnTip)}";
		}
		UpdateFaBaoSkillProperty(_1);
	}

	private void UpdateFaBaoSkillRangeInfo(SkillFormType _1, Color _1, SkillFormType _1, Color _1)
	{
		m_skillSelectRangeValue.text = "-";
		m_skillRangeValue.text = "-";
		Dictionary<int, ConfigDataSkillRangeInfo> allConfigDataSkillRangeInfo = ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ConfigDataSkillRangeInfo> item in allConfigDataSkillRangeInfo)
		{
			if (!flag && item.Value.SrcSkillFromType == _1)
			{
				flag = true;
				string skillSelectRangeStrKey = item.Value.SkillSelectRangeStrKey;
				m_skillSelectRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024MGb(skillSelectRangeStrKey), _1);
				if (flag2)
				{
					break;
				}
			}
			if (!flag2 && item.Value.SrcSkillFromType == _1)
			{
				flag2 = true;
				string skillEffectRangeStrKey = item.Value.SkillEffectRangeStrKey;
				m_skillRangeValue.text = UIUtility.AddColorTag(ConfigDataUtils._0024MGb(skillEffectRangeStrKey), _1);
				if (flag)
				{
					break;
				}
			}
		}
	}

	private void UpdateFaBaoSkillProperty(IPropertiesCalculater _1)
	{
		m_hpValueText.text = _1._0024qFC(PropertiesId.PropertiesId_HpMax_F).ToString();
		m_atValueText.text = _1._0024qFC(PropertiesId.PropertiesId_Attack_F).ToString();
		m_dfValueText.text = _1._0024qFC(PropertiesId.PropertiesId_PhysicDefend_F).ToString();
		m_mgValueText.text = _1._0024qFC(PropertiesId.PropertiesId_Spirit_F).ToString();
		m_mdValueText.text = _1._0024qFC(PropertiesId.PropertiesId_MagicDefend_F).ToString();
	}

	private void UpdateModuleDesc(ISkill _1)
	{
		if (_1 == null || BattleStaticVar.battleType != BattleType.BattleType_GDTribulation)
		{
			return;
		}
		int num = GameStaticVar.gamePlayer._0024DlD();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(num);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(configDataGDTribulationEntryInfo.ID);
		if (gDTribulationEntryInfo == null)
		{
			return;
		}
		List<int> unlockFaBaoSlotIds = gDTribulationEntryInfo.UnlockFaBaoSlotIds;
		if (unlockFaBaoSlotIds.IsNullOrEmpty())
		{
			return;
		}
		m_moduleDesc.SetActiveSafely(_1: false);
		StringBuilder stringBuilder = new StringBuilder();
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1._0024XsC());
		stringBuilder.Append(ConfigDataUtils._0024MGb(configDataSkillInfo.SkillDescStrKey));
		stringBuilder.Append("\n");
		int count = unlockFaBaoSlotIds.Count;
		int num2 = 0;
		foreach (int item in unlockFaBaoSlotIds.OrderBy((int result) => result))
		{
			num2++;
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(item);
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleName);
			stringBuilder.Append("：");
			stringBuilder.Append(configDataGDTribulationFaBaoInfo.ModuleDesc);
			if (num2 < count)
			{
				stringBuilder.Append("\n");
			}
		}
		m_moduleDesc.SetActiveSafely(_1: true);
		m_moduleText.SetTextSafely(stringBuilder.ToString());
	}
}
