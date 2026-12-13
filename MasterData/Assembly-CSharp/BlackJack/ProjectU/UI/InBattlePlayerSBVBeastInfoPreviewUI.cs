using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InBattlePlayerSBVBeastInfoPreviewUI : UIControllerBase
{
	public SBSectHuanShouPrefabInstance m_huanShouPrefabInstance;

	public CommonUIStateController m_mainUIState;

	public bool m_isOpen;

	public SkillDescUIController m_skillDescUIController;

	public ConfigDataSBSectHuanShouBaseInfo m_huanshouConfig;

	public ConfigDataCharacterInfo m_characterConfig;

	public List<int> m_skillIdList;

	public List<InBattlePlayerSBVBeastInfoPreviewUISkillItemUI> m_skillItemUiList;

	public List<Image> m_skillImages;

	public Text m_jianglinText2;

	public Text m_jianglinText3;

	[AutoBind("./Detail/InfoGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_beastIconImage;

	[AutoBind("./Detail/InfoGroup/PropertyImage1/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackRangeText;

	[AutoBind("./Detail/InfoGroup/PropertyImage2/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveNumText;

	[AutoBind("./Detail/InfoGroup/NameAndHp/NameGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/InfoGroup/NameAndHp/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/InfoGroup/NameAndHp/HpGroup/HPValueProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hPValueProgress;

	[AutoBind("./Detail/InfoGroup/NameAndHp/HpGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	[AutoBind("./Detail/InfoGroup/NameAndHp/HpGroup/HpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpValueText;

	[AutoBind("./Detail/PropertyGroup/AT/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_atValueText;

	[AutoBind("./Detail/PropertyGroup/MG/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mgVlueText;

	[AutoBind("./Detail/PropertyGroup/DF/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dfValueText;

	[AutoBind("./Detail/PropertyGroup/MD/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mdValueText;

	[AutoBind("./Detail/PropertyGroup/CR/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crValueText;

	[AutoBind("./Detail/DescGroup/DescScrollView/Viewport/Content/DescItem", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jianglinText1;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./Detail/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillGroupBtn;

	[AutoBind("./Detail/SkillGroup/SkillGroup/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skill1;

	[AutoBind("./Detail/SkillGroup/SkillGroup/Skill2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skill2;

	[AutoBind("./Detail/SkillGroup/SkillGroup/Skill3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skill3;

	[AutoBind("./Detail/SkillGroup/TalentImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentImage;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastInfoDescUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_isOpen = false;
		GameObject gameObject = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SkillDescListUIPrefab.prefab"), transform);
		m_skillDescUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(gameObject);
		m_skillDescUIController.SetActiveSafely(_1: false);
		m_skillGroupBtn.OnClick.AddListener(OnSkillGroupBtnClick);
		m_skillImages = new List<Image> { m_skill1, m_skill2, m_skill3 };
		m_skillItemUiList = new List<InBattlePlayerSBVBeastInfoPreviewUISkillItemUI>();
		foreach (Image skillImage in m_skillImages)
		{
			InBattlePlayerSBVBeastInfoPreviewUISkillItemUI item = GameObjectUtility.AddControllerToGameObject<InBattlePlayerSBVBeastInfoPreviewUISkillItemUI>(skillImage.gameObject);
			m_skillItemUiList.Add(item);
		}
		m_skillIdList = new List<int>();
		m_jianglinText2 = UnityEngine.Object.Instantiate(m_jianglinText1, m_jianglinText1.transform.parent);
		m_jianglinText3 = UnityEngine.Object.Instantiate(m_jianglinText1, m_jianglinText1.transform.parent);
	}

	public void ShowAndUpdatePlayerBeastUI(bool _1)
	{
		SBSectHuanShouPrefabInstance playerHuanShouPrefabInstance = SBVBeastHelper.GetPlayerHuanShouPrefabInstance(Singleton<BattleManager>.Instance.mainBattle._0024ATC(BattleStaticVar.hostTeamControllerId).m_prefabIndex);
		SetBeastData(playerHuanShouPrefabInstance);
		RefreshBeastInfoUI();
		ShowUI(_1: true, _1);
	}

	public void HideUI(bool _1)
	{
		ShowUI(_1: false, _1);
	}

	private void SetBeastData(SBSectHuanShouPrefabInstance _1)
	{
		m_huanShouPrefabInstance = _1;
	}

	private void ShowUI(bool _1, bool _1)
	{
		if (!_1)
		{
			if (m_isOpen)
			{
				m_mainUIState.SetToUIStateExtra("Close", _1, _1: true, delegate
				{
					this.SetActiveSafely(_1: false);
				});
				m_isOpen = false;
			}
		}
		else if (!m_isOpen)
		{
			this.SetActiveSafely(_1: true);
			m_mainUIState.SetToUIStateExtra("Show", _1);
			m_isOpen = true;
		}
	}

	private void RefreshBeastInfoUI()
	{
		if (m_huanShouPrefabInstance == null)
		{
			return;
		}
		try
		{
			m_huanshouConfig = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_huanShouPrefabInstance._0024ege());
			m_characterConfig = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_huanshouConfig.CharId);
			RefreshBasicUI();
			RefreshPropertyUI();
			RefreshSkillUI();
			RefreshJiangLinText();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshBasicUI()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_huanshouConfig.CharId);
		m_beastIconImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		m_nameText.text = m_characterConfig.Name;
		m_levelText.text = m_huanShouPrefabInstance._0024Gge().ToString();
		m_hPValueProgress.fillAmount = 1f;
		m_hpValueText.text = $"{m_huanShouPrefabInstance._0024jge().ToString()}/{m_huanShouPrefabInstance._0024jge().ToString()}";
		m_attackRangeText.text = m_huanShouPrefabInstance.HuanShouAttackRangeStr();
		m_moveNumText.text = m_huanShouPrefabInstance.HuanShouMoveRange().ToString();
		m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign));
	}

	private void RefreshPropertyUI()
	{
		m_atValueText.text = m_huanShouPrefabInstance._0024kge().ToString();
		m_mgVlueText.text = m_huanShouPrefabInstance._0024mge().ToString();
		m_dfValueText.text = m_huanShouPrefabInstance._0024lge().ToString();
		m_mdValueText.text = m_huanShouPrefabInstance._0024nge().ToString();
		m_crValueText.text = ((int)((float)(int)(long)m_huanShouPrefabInstance._0024oge() / 10f)).ToString(CultureInfo.CurrentCulture);
	}

	private void RefreshSkillUI()
	{
		int num = m_characterConfig.StarSkillIdList.FirstOrDefault();
		RefreshTalentIcon(num, m_talentImage);
		m_skillIdList.Clear();
		m_skillIdList.AddRange(m_characterConfig.InitSkillIdList);
		m_skillIdList.AddRange(m_characterConfig.InitPassiveSkillIdList);
		for (int i = 0; i < m_skillItemUiList.Count; i++)
		{
			m_skillItemUiList.get_Item(i).Refresh((m_skillIdList.Count > i) ? m_skillIdList.get_Item(i) : 0);
		}
	}

	private void RefreshTalentIcon(int _1, Image _1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(_1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo == null)
				{
					_1.SetActiveSafely(_1: false);
					return;
				}
				_1.SetActiveSafely(_1: true);
				_1.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
				if (configDataPassiveSkillInfo == null)
				{
					_1.SetActiveSafely(_1: false);
					return;
				}
				_1.SetActiveSafely(_1: true);
				_1.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnSkillGroupBtnClick()
	{
		m_skillDescUIController.ShowBeastPreviewSkillDesc(m_huanShouPrefabInstance, _1: true);
	}

	private void RefreshJiangLinText()
	{
		m_jianglinText1.SetActiveSafely(!string.IsNullOrEmpty(m_huanshouConfig.ArriveDesc1));
		m_jianglinText2.SetActiveSafely(!string.IsNullOrEmpty(m_huanshouConfig.ArriveDesc2));
		m_jianglinText3.SetActiveSafely(!string.IsNullOrEmpty(m_huanshouConfig.ArriveDesc3));
		m_jianglinText1.text = m_huanshouConfig.ArriveDesc1;
		m_jianglinText2.text = m_huanshouConfig.ArriveDesc2;
		m_jianglinText3.text = m_huanshouConfig.ArriveDesc3;
	}
}
