using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganLevelUpResultUIController : UIControllerBase
{
	private class PropertyItemUICtrl : UIControllerBase
	{
		[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_valueText;

		[AutoBind("./TextNumAdd", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_addValueText;

		public void UpdateItem(ConfigDataCharPropertiesTemplate _1, ConfigDataCharPropertiesTemplate _1, PropertiesId _1)
		{
			if (_1 == null)
			{
				return;
			}
			int num = 0;
			foreach (CommonPropertyInfo properties in _1.PropertiesList)
			{
				if (properties.Id == _1)
				{
					num = properties.Value;
					break;
				}
			}
			int num2 = 0;
			if (_1 != null)
			{
				foreach (CommonPropertyInfo properties2 in _1.PropertiesList)
				{
					if (properties2.Id == _1)
					{
						num2 = properties2.Value;
						break;
					}
				}
			}
			UpdateItem(num, num2);
		}

		public void UpdateItem(int _1, int _1)
		{
			m_valueText.gameObject.SetActiveSafely(_1: false);
			m_addValueText.gameObject.SetActiveSafely(_1: false);
			if (_1 == _1)
			{
				m_valueText.gameObject.SetActiveSafely(_1: true);
				m_valueText.text = _1.ToString();
				return;
			}
			m_valueText.gameObject.SetActiveSafely(_1: true);
			m_addValueText.gameObject.SetActiveSafely(_1: true);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((_1 - _1 > 0) ? "+ " : "- ");
			stringBuilder.Append(Mathf.Abs(_1 - _1));
			m_valueText.text = _1.ToString();
			m_addValueText.text = stringBuilder.ToString();
		}
	}

	private PropertyItemUICtrl m_hpPropCtrl;

	private PropertyItemUICtrl m_countPropCtrl;

	private PropertyItemUICtrl m_dfPropCtrl;

	private PropertyItemUICtrl m_atPropCtrl;

	private PropertyItemUICtrl m_mdPropCtrl;

	private PropertyItemUICtrl m_maPropCtrl;

	private CharacterSkillItemUIController m_skillCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Detail/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillRoot;

	[AutoBind("./Detail/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_featureRoot;

	[AutoBind("./Detail/ItemGroup/Item1/AttributeGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hpPropRoot;

	[AutoBind("./Detail/ItemGroup/Item1/AttributeGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countPropRoot;

	[AutoBind("./Detail/ItemGroup/Item1/AttributeGroup/Item5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_atPropRoot;

	[AutoBind("./Detail/ItemGroup/Item1/AttributeGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dfPropRoot;

	[AutoBind("./Detail/ItemGroup/Item1/AttributeGroup/Item6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_maPropRoot;

	[AutoBind("./Detail/ItemGroup/Item1/AttributeGroup/Item4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mdPropRoot;

	[AutoBind("./Detail/ItemGroup/Item2/IconGroup/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDummy;

	[AutoBind("./Detail/LevelUp/Level1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preNameText;

	[AutoBind("./Detail/LevelUp/Level2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curNameText;

	[AutoBind("./Detail/ItemGroup/Item3/LevelUp/Level1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preFeatureNameText;

	[AutoBind("./Detail/ItemGroup/Item3/LevelUp/Level2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curFeatureNameText;

	[AutoBind("./Detail/ItemGroup/Item3/TextGroup/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_featureDescText;

	public event Action<int, SkillTypeEnum> EventOnShowSkillDesc;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillDummy.transform);
		m_skillCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject);
		m_skillCtrl.EventOnSkillItemClick += OnSkillItemClick;
		m_hpPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_hpPropRoot);
		m_countPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_countPropRoot);
		m_dfPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_dfPropRoot);
		m_atPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_atPropRoot);
		m_mdPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_mdPropRoot);
		m_maPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_maPropRoot);
		m_featureDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, int _1)
	{
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(_1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganLevelInfo(_1);
		ConfigDataCharacterInfo characterInfo = configDataSelfBuildSectOrganLevelInfo.CharacterInfo;
		ConfigDataCharacterInfo characterInfo2 = configDataSelfBuildSectOrganLevelInfo2.CharacterInfo;
		m_preNameText.text = characterInfo2?.Name;
		m_curNameText.text = characterInfo?.Name;
		m_propRoot.SetActiveSafely(_1: false);
		m_skillRoot.SetActiveSafely(_1: false);
		m_featureRoot.SetActiveSafely(_1: false);
		if (configDataSelfBuildSectOrganLevelInfo.CharacterId != 0 && configDataSelfBuildSectOrganLevelInfo2.CharacterId != 0)
		{
			m_propRoot.SetActiveSafely(_1: true);
			ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ((characterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(characterInfo.PropertiesTemplateGroupIds.get_Item(0)) : null);
			ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate2 = ((characterInfo2 != null) ? ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(characterInfo2.PropertiesTemplateGroupIds.get_Item(0)) : null);
			int num = GameStaticVar.gamePlayer._0024ide(configDataSelfBuildSectOrganLevelInfo.OrganId);
			m_hpPropCtrl.UpdateItem(configDataCharPropertiesTemplate, configDataCharPropertiesTemplate2, PropertiesId.PropertiesId_HpBaseMax);
			m_countPropCtrl.UpdateItem(num, num);
			m_dfPropCtrl.UpdateItem(configDataCharPropertiesTemplate, configDataCharPropertiesTemplate2, PropertiesId.PropertiesId_PhysicDefendBase);
			m_atPropCtrl.UpdateItem(configDataCharPropertiesTemplate, configDataCharPropertiesTemplate2, PropertiesId.PropertiesId_AttackBase);
			m_mdPropCtrl.UpdateItem(configDataCharPropertiesTemplate, configDataCharPropertiesTemplate2, PropertiesId.PropertiesId_MagicDefendBase);
			m_maPropCtrl.UpdateItem(configDataCharPropertiesTemplate, configDataCharPropertiesTemplate2, PropertiesId.PropertiesId_SpiritBase);
		}
		List<int> source = new List<int>(configDataSelfBuildSectOrganLevelInfo.SkillIdList.Except(configDataSelfBuildSectOrganLevelInfo2.SkillIdList));
		if (source.Any() && m_skillCtrl != null)
		{
			int num2 = source.First();
			m_skillRoot.SetActiveSafely(_1: true);
			m_skillCtrl.ShowSkillItemInfo(num2, SBSectMechanismUIUtil.GetSkillType(num2));
		}
		if (configDataSelfBuildSectOrganLevelInfo.Feature != configDataSelfBuildSectOrganLevelInfo2.Feature)
		{
			m_featureRoot.SetActiveSafely(_1: true);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(configDataSelfBuildSectOrganLevelInfo2.Feature);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(configDataSelfBuildSectOrganLevelInfo.Feature);
			m_preFeatureNameText.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey);
			m_curFeatureNameText.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo2.NameStrKey);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo3 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(configDataSelfBuildSectOrganLevelInfo.Feature);
			m_featureDescText.SetContentText(ConfigDataUtils._0024MGb(configDataPassiveSkillInfo3.DescStrKey));
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (_1.SkillId > 0 && EventOnShowSkillDesc != null)
		{
			EventOnShowSkillDesc(_1.SkillId, _1.SkillType);
		}
	}
}
