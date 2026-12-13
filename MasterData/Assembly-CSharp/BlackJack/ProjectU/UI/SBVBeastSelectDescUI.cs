using System;
using System.Collections.Generic;
using System.Globalization;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBVBeastSelectDescUI : UIControllerBase
{
	public HuanShouPlateUIController m_plateUI;

	public ConfigDataSBSectHuanShouCrystalPlateInfo m_plateInfo;

	public SBSectHuanShouPrefabInstance m_huanShouPrefabInstance;

	public GameObjectPool m_crystalTermPool;

	public int m_currentSelectIndex;

	private List<Turple<int, int, int>> m_outTermLst = new List<Turple<int, int, int>>();

	[AutoBind("./Root/InfoGroup/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIconImage;

	[AutoBind("./Root/InfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./Root/InfoGroup/RangeValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeValueText;

	[AutoBind("./Root/InfoGroup/MoveValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveValueText;

	[AutoBind("./Root/InfoGroup/AttributeGroup/Item1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fireProperty;

	[AutoBind("./Root/InfoGroup/AttributeGroup/Item2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_electricityProperty;

	[AutoBind("./Root/InfoGroup/AttributeGroup/Item3/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iceProperty;

	[AutoBind("./Root/InfoGroup/AttributeGroup/Item4/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lightProperty;

	[AutoBind("./Root/InfoGroup/AttributeGroup/Item5/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shadowProperty;

	[AutoBind("./Root/InfoGroup/AttributeGroup/Item6/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_duskProperty;

	[AutoBind("./Root/PropertyGroup/HP/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpvalueText;

	[AutoBind("./Root/PropertyGroup/DF/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dfValueText;

	[AutoBind("./Root/PropertyGroup/AT/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_atValueText;

	[AutoBind("./Root/PropertyGroup/MD/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mdValueText;

	[AutoBind("./Root/PropertyGroup/MG/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mgValueText;

	[AutoBind("./Root/PropertyGroup/CR/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crValueText;

	[AutoBind("./Root/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_plateUiState;

	[AutoBind("./Root/SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editPlanButton;

	[AutoBind("./Root/SkillGroup/SkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_plateIcon;

	[AutoBind("./Root/SkillGroup/ScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_plateDescText;

	[AutoBind("./Root/WordsGroup/ScrollView/Viewport/Content/WordItem", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystalTermItemPrefab;

	[AutoBind("./Root/WordsGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_termScrollView;

	[AutoBind("./Root/WordsGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_termScrollcontent;

	[AutoBind("./Root/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeBeastConfirmButton;

	[AutoBind("./Root/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beastNameText;

	[AutoBind("./Root/SkillGroup/PlateDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plateDummy;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastProgrammeDescPanel.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_crystalTermPool = gameObject.AddComponent<GameObjectPool>();
		m_crystalTermPool.Init(m_crystalTermItemPrefab.gameObject);
		m_crystalTermItemPrefab.SetActiveSafely(_1: false);
	}

	public void RefreshAndShowUI(SBSectHuanShouPrefabInstance _1, int _1)
	{
		m_huanShouPrefabInstance = _1;
		m_currentSelectIndex = _1;
		RefreshUI();
		this.SetActiveSafely(_1: true);
	}

	public void RefreshUI()
	{
		try
		{
			RefreshBaseInfo();
			RefreshActorSign();
			RefreshFightProperty();
			RefreshPlateInfo();
			m_changeBeastConfirmButton.SetActiveSafely(m_huanShouPrefabInstance._0024yhc() != m_currentSelectIndex);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void HideUI()
	{
		this.SetActiveSafely(_1: false);
	}

	private void RefreshBaseInfo()
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_huanShouPrefabInstance._0024qme());
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			Debug.LogError("huanshouConfig==null id:" + m_huanShouPrefabInstance._0024qme());
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		m_headIconImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		m_levelValueText.text = m_huanShouPrefabInstance._0024Sme().ToString();
		m_moveValueText.text = m_huanShouPrefabInstance.HuanShouMoveRange().ToString();
		m_rangeValueText.text = m_huanShouPrefabInstance.HuanShouAttackRangeValue().ToString();
		m_beastNameText.text = HuanShouUtils.GetPrefabName(m_huanShouPrefabInstance._0024Pme(), m_huanShouPrefabInstance._0024yhc());
	}

	private void RefreshActorSign()
	{
		m_fireProperty.text = m_huanShouPrefabInstance._0024AMe(ActorSign.ActorSign_Fire).ToString();
		m_electricityProperty.text = m_huanShouPrefabInstance._0024AMe(ActorSign.ActorSign_Electricity).ToString();
		m_iceProperty.text = m_huanShouPrefabInstance._0024AMe(ActorSign.ActorSign_Ice).ToString();
		m_lightProperty.text = m_huanShouPrefabInstance._0024AMe(ActorSign.ActorSign_Light).ToString();
		m_shadowProperty.text = m_huanShouPrefabInstance._0024AMe(ActorSign.ActorSign_Shadow).ToString();
		m_duskProperty.text = m_huanShouPrefabInstance._0024AMe(ActorSign.ActorSign_Dusk).ToString();
	}

	private void RefreshFightProperty()
	{
		m_hpvalueText.text = m_huanShouPrefabInstance._0024vme().ToString();
		m_atValueText.text = m_huanShouPrefabInstance._0024wme().ToString();
		m_mgValueText.text = m_huanShouPrefabInstance._0024yme().ToString();
		m_dfValueText.text = m_huanShouPrefabInstance._0024xme().ToString();
		m_mdValueText.text = m_huanShouPrefabInstance._0024zme().ToString();
		m_crValueText.text = ((int)((float)(int)(long)m_huanShouPrefabInstance._0024aMe() / 10f)).ToString(CultureInfo.CurrentCulture);
	}

	private void RefreshPlateInfo()
	{
		try
		{
			int num = ((m_plateInfo != null) ? m_plateInfo.ID : 0);
			m_crystalTermPool.ReleaseAll(_1: true);
			int num2 = m_huanShouPrefabInstance._0024rme();
			if (num2 == 0)
			{
				m_plateUiState.SetToUIStateExtra("Empty", true);
				return;
			}
			m_plateUiState.SetToUIStateExtra(m_huanShouPrefabInstance._0024sme() ? "Activate" : "Unactivate", true);
			m_plateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(num2);
			m_plateIcon.sprite = AssetUtility.GetSprite(m_plateInfo.Icon);
			m_plateDescText.text = m_plateInfo.FeatureTermStr;
			RefreshWords();
			RefreshPlateUI(num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshWords()
	{
		HuanShouUtils.GetCombineTerms(m_huanShouPrefabInstance._0024bMe(), ref m_outTermLst);
		foreach (Turple<int, int, int> item in m_outTermLst)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.Elem2);
			PropertiesId value = PropertiesId.PropertiesId_Level;
			SelfBuildHelper4HuanShou.s_TermFuncType2Property.TryGetValue(configDataSBSectHuanShouCrystalTermInfo.TermFuncType, out value);
			string format = ConfigDataUtils._0024MGb(configDataSBSectHuanShouCrystalTermInfo.DescForNumStrKey);
			if (configDataSBSectHuanShouCrystalTermInfo.TermGroup == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top && configDataSBSectHuanShouCrystalTermInfo.m_rarity2EffectDict.TryGetValue((SBSectHuanShouCrystalTermRarity)item.Elem3, out var value2))
			{
				format = ConfigDataUtils._0024MGb(value2.DescStrKey);
			}
			format = string.Format(format, CharacterUtil.GetPropertyValueById((int)value, item.Elem3));
			m_crystalTermPool.Fetch(m_termScrollcontent).GetComponent<Text>().text = format;
		}
	}

	private void RefreshValueWords()
	{
		foreach (KeyValuePair<int, int> item in m_huanShouPrefabInstance._0024bMe())
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.Key);
			if (configDataSBSectHuanShouCrystalTermInfo.TermFuncType != SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff)
			{
				m_crystalTermPool.Fetch(m_termScrollcontent).GetComponent<Text>().text = string.Format(configDataSBSectHuanShouCrystalTermInfo.DescForNum, item.Value.ToString());
			}
		}
	}

	private void RefreshEffectWords()
	{
		foreach (KeyValuePair<int, int> item in m_huanShouPrefabInstance._0024bMe())
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.Key);
			if (configDataSBSectHuanShouCrystalTermInfo.TermFuncType == SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff)
			{
				int num = 0;
				switch ((Rarity)item.Value)
				{
				case Rarity.Rarity_R:
					num = configDataSBSectHuanShouCrystalTermInfo.LevelEffectList.get_Item(0);
					break;
				case Rarity.Rarity_SR:
					num = configDataSBSectHuanShouCrystalTermInfo.LevelEffectList.get_Item(1);
					break;
				case Rarity.Rarity_SSR:
					num = configDataSBSectHuanShouCrystalTermInfo.LevelEffectList.get_Item(2);
					break;
				}
				ConfigDataSBSectHuanShouCrystalTermEffectInfo configDataSBSectHuanShouCrystalTermEffectInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermEffectInfo(num);
				if (configDataSBSectHuanShouCrystalTermEffectInfo != null)
				{
					m_crystalTermPool.Fetch(m_termScrollcontent).GetComponent<Text>().text = configDataSBSectHuanShouCrystalTermEffectInfo.Desc;
				}
			}
		}
	}

	private void RefreshPlateUI(int _1)
	{
		if (m_plateInfo != null)
		{
			if (m_plateInfo.ID != _1 && m_plateUI != null)
			{
				UnityEngine.Object.Destroy(m_plateUI.gameObject);
				m_plateUI = null;
			}
			if (m_plateUI == null)
			{
				m_plateUI = HuanShouPlateUIController.CreateItemIcon(m_plateDummy.transform, m_plateInfo);
			}
			SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024ude().GetValueSafely(m_huanShouPrefabInstance._0024Qme());
			m_plateUI.ShowView(valueSafely, _1: false);
			m_plateUI.SetAllAddVisible(_1: false);
		}
	}
}
