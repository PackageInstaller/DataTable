using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterDetailUIController : UIControllerBase
{
	private enum DetailToggleShow
	{
		Talent,
		BattleAssist,
		HunLian
	}

	public CharacterShowInfo m_curInfo;

	private GameObjectPool<CharacterSkillItemUIController> m_skillPool = new GameObjectPool<CharacterSkillItemUIController>();

	private GameObjectPool<BattleAssistConditionBaseItemUIController> m_assistCondPool = new GameObjectPool<BattleAssistConditionBaseItemUIController>();

	private DetailToggleShow m_curDetailToggleShow;

	private GodDemonHunLianUIController m_hunLianCtrl;

	[AutoBind("./ExpGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_statusSignGroup;

	[AutoBind("./ExpGroup/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_statusLevel;

	[AutoBind("./ExpGroup/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_statusExpText;

	[AutoBind("./ExpGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_statusExpBar;

	[AutoBind("./ExpGroup/AddExpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_statusAddExpButton;

	[AutoBind("./InfoGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_statusAttributeObj;

	[AutoBind("./InfoGroup/TypeGroup/AttackTypeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeText;

	[AutoBind("./InfoGroup/TypeGroup/RangeValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeValueText;

	[AutoBind("./InfoGroup/TypeGroup/MoveTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveTypeText;

	[AutoBind("./InfoGroup/TypeGroup/MoveValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveValueText;

	[AutoBind("./InfoGroup/SkillGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_statusTalentIcon;

	[AutoBind("./InfoGroup/SkillGroup/GiftNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_statusTalentName;

	[AutoBind("./InfoGroup/SkillGroup/GiftDescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_statusTalentDesc;

	[AutoBind("./SkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_statusSkillGroup;

	[AutoBind("./SkillGroup/BGImages/CostBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costBGGroup;

	[AutoBind("./SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costImgGroup;

	[AutoBind("./SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeButton;

	[AutoBind("./InfoGroup/TypeGroup/JobText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobText;

	[AutoBind("./InfoGroup/TypeGroup/JobIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobImage;

	[AutoBind("./InfoGroup/TypeGroup/JobIconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_jobButton;

	[AutoBind("./InfoGroup/SkillGroup/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleGroup;

	[AutoBind("./InfoGroup/SkillGroup/ToggleGroup/TalentToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_talentToggle;

	[AutoBind("./InfoGroup/SkillGroup/ToggleGroup/FormationToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_formationToggle;

	[AutoBind("./InfoGroup/SkillGroup/ToggleGroup/HunLianToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_hunLianToggle;

	[AutoBind("./InfoGroup/SkillGroup/HunLianDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunLianDummy;

	[AutoBind("./InfoGroup/SkillGroup/FormationGroup/DescScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_heroGroup;

	[AutoBind("./InfoGroup/SkillGroup/FormationGroup/DescScrollView/Viewport/Content/HeroGroup/ConditionItem1", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_conditionItem1;

	[AutoBind("./InfoGroup/SkillGroup/FormationGroup/IconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_assistIconImage;

	[AutoBind("./InfoGroup/SkillGroup/FormationGroup/TextGroup/NameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_assistNameText;

	[AutoBind("./InfoGroup/SkillGroup/FormationGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_assistTipTextGo;

	[AutoBind("./InfoGroup/SkillGroup/FormationGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_assistDescText;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_explainButton;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnAddExp;

	public event Action EventOnSelectSkill;

	public event Action<int, SkillTypeEnum> EventOnShowSkillDesc;

	public event Action<int> EventOnBufLinkCb;

	public event Action<int, int> EventOnHunLianSlotClick;

	public event Action<CareerType, GameObject> EventOnJobButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_skillPool.Setup(asset, m_statusSkillGroup);
		m_statusAddExpButton.onClick.AddListener(OnAddExpButtonCb);
		m_changeButton.onClick.AddListener(OnSelectSkillCb);
		if (m_jobButton == null)
		{
			m_jobButton = m_jobImage.gameObject.GetOrAddComponent<Button>();
		}
		m_jobButton.onClick.AddListener(OnJobCb);
		m_conditionItem1.SetActiveSafely(p2: false);
		m_assistCondPool.Setup(m_conditionItem1, m_heroGroup);
		if (m_hunLianToggle != null)
		{
			m_hunLianToggle.onValueChanged.AddListener(UpdateHunlianInfo);
		}
		if (null != m_explainButton)
		{
			m_explainButton.onClick.AddListener(OnShowAssistInfo);
		}
		m_statusTalentDesc.OnLinkClick.AddListener(OnTalentPointClick);
	}

	public void UpdateCharacterStatusInfo(CharacterShowInfo p1, CharacterMode p2 = CharacterMode.MyCharacter)
	{
		if (p1.m_info == null)
		{
			Debug.LogError("in UpdateCharacterStatusInfo, get info error !");
		}
		else
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				return;
			}
			StaticActor info = p1.m_info;
			m_curInfo = p1;
			string format = "{0}<size=30>/{1}</size>";
			int num = projectUPlayerContext.GamePlayer._0024nvd(p1.m_info._0024IJC());
			int num2 = Math.Max(0, projectUPlayerContext.GamePlayer._0024mvd(p1.m_info._0024IJC()));
			int num3 = Mathf.Clamp(info._0024Fmd(), 0, num2);
			string text = num3 + " / " + num2;
			float fillAmount = ((num2 > 0) ? ((float)num3 / (float)num2) : 0f);
			if (p2 == CharacterMode.ShowOther)
			{
				num = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
				text = info._0024Fmd() + " / 0";
				fillAmount = 0f;
			}
			format = string.Format(format, info._0024WgC(), num);
			m_statusLevel.text = format;
			m_statusExpText.text = text;
			m_statusExpBar.fillAmount = fillAmount;
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(p1.m_confInfo.Career);
			if (careerShowInfo != null)
			{
				if (!string.IsNullOrEmpty(careerShowInfo.CareerImg))
				{
					m_jobImage.sprite = AssetUtility.GetSprite(careerShowInfo.CareerImg);
				}
				m_jobText.text = ConfigDataUtils._0024Shb(careerShowInfo.NameStrKey);
			}
			UpdateTalentInfo(p1);
			UpdateSkillInfo(p1);
			UpdateAttributeInfo(p1);
			InitHeroPro(p1);
			UpdateAssistToggle(p1);
			UpdateBattleAssistInfo(p1);
			UpdateStausByCharaterMode(p2);
		}
	}

	private void UpdateAttributeInfo(CharacterShowInfo p1)
	{
		int childCount = m_statusAttributeObj.transform.childCount;
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		StaticActor info = p1.m_info;
		for (int i = 0; i < array.Length; i++)
		{
			if (i < childCount)
			{
				GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(m_statusAttributeObj.transform.GetChild(i).gameObject).UpdateAttributeItem(array[i], info);
			}
		}
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = info._0024Und();
		m_attackTypeText.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.AttackTypeNameStrKey);
		m_rangeValueText.text = ConfigDataUtils._0024Shb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
		m_moveValueText.text = ((int)(long)info._0024sgC() / 1000).ToString();
		m_moveTypeText.text = UIUtility.GetMoveTypeStr(info._0024IJC());
	}

	private void UpdateTalentInfo(CharacterShowInfo p1)
	{
		int num = p1.m_info._0024xpC();
		if (num != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(num);
			m_statusTalentName.text = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey);
			m_statusTalentIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			if (m_statusTalentDesc != null)
			{
				m_statusTalentDesc.SetContentText(ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.DescStrKey));
			}
		}
	}

	private void InitHeroPro(CharacterShowInfo p1)
	{
		string text = "None";
		ActorSign actorSign = p1.m_confInfo.ActorSign;
		m_statusSignGroup.SetToUIStateExtra(actorSign switch
		{
			ActorSign.ActorSign_Fire => "Fire", 
			ActorSign.ActorSign_Ice => "Ice", 
			ActorSign.ActorSign_Electricity => "Electricty", 
			ActorSign.ActorSign_Light => "Light", 
			ActorSign.ActorSign_Shadow => "Shadow", 
			ActorSign.ActorSign_Dusk => "Dusk", 
			ActorSign.ActorSign_Demon => "Demon", 
			ActorSign.ActorSign_God => "God", 
			ActorSign.ActorSign_None => "None", 
			_ => "None", 
		});
	}

	private void UpdateSkillInfo(CharacterShowInfo p1)
	{
		int num = 0;
		int num2 = 0;
		m_skillPool.Deactive();
		int num3 = 3;
		StaticActor info = p1.m_info;
		foreach (int item in info._0024giC())
		{
			if (num >= num3)
			{
				break;
			}
			CharacterSkillItemUIController characterSkillItemUIController = CreateOrGetSkillItemCtrl();
			characterSkillItemUIController.ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, p4: true, p5: false, UISkillStatus.Unknow, info);
			num++;
			num2 += characterSkillItemUIController.SkillCost;
		}
		foreach (int item2 in info._0024JiC())
		{
			if (num >= num3)
			{
				break;
			}
			CharacterSkillItemUIController characterSkillItemUIController2 = CreateOrGetSkillItemCtrl();
			characterSkillItemUIController2.ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill, SkillStatus.Learned, p4: true, p5: false, UISkillStatus.Unknow, info);
			num++;
			num2 += characterSkillItemUIController2.SkillCost;
		}
		if (num < num3)
		{
			for (int i = num; i < num3; i++)
			{
				CreateOrGetSkillItemCtrl().ShowSkillItemInfo(0, SkillTypeEnum.PassiveSkill);
			}
		}
		int p2 = info._0024NiC();
		UIUtility.SetGameObjectChildrenActive(m_costBGGroup.gameObject, p2);
		UIUtility.SetGameObjectChildrenActive(m_costImgGroup.gameObject, num2);
	}

	private void UpdateAssistToggle(CharacterShowInfo p1)
	{
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(p1.m_info._0024IJC());
		bool flag = GodDemonUIUtil.IsGodDemon(p1.m_confInfo.ActorSign);
		if (battleAssistByCharId > 0 && m_curDetailToggleShow == DetailToggleShow.BattleAssist)
		{
			m_formationToggle.isOn = true;
		}
		else if (flag && m_curDetailToggleShow == DetailToggleShow.HunLian && null != m_hunLianToggle)
		{
			m_hunLianToggle.isOn = true;
			UpdateHunlianInfo(p1: true);
		}
		else
		{
			m_talentToggle.isOn = true;
		}
		string p2;
		if ((battleAssistByCharId > 0) & flag)
		{
			p2 = "Both3";
		}
		else if (flag)
		{
			p2 = "Both2";
		}
		else
		{
			p2 = ((battleAssistByCharId > 0) ? "Both" : "Talent");
		}
		m_toggleGroup.SetToUIStateExtra(p2);
		m_explainButton.SetActiveSafely(battleAssistByCharId > 0);
	}

	private void UpdateStausByCharaterMode(CharacterMode p1)
	{
		bool p2 = p1 == CharacterMode.MyCharacter;
		m_statusAddExpButton.SetActiveSafely(p2);
		m_changeButton.SetActiveSafely(p2);
	}

	private void UpdateBattleAssistInfo(CharacterShowInfo p1)
	{
		m_assistCondPool.Deactive();
		if (null == m_assistDescText || null == m_assistIconImage || null == m_assistNameText || null == m_assistTipTextGo)
		{
			return;
		}
		List<int> list = p1.m_info._0024TKC();
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(p1.m_info._0024IJC());
		if (battleAssistByCharId == 0)
		{
			return;
		}
		int p2 = battleAssistByCharId;
		ConfigDataBattleAssistInfo confAssist = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2);
		if (!string.IsNullOrEmpty(confAssist.Icon))
		{
			m_assistIconImage.sprite = AssetUtility.GetSprite(confAssist.Icon);
		}
		m_assistNameText.text = ConfigDataUtils._0024Shb(confAssist.SceneNameStrKey);
		m_assistDescText.text = ConfigDataUtils._0024Shb(confAssist.AssistDescStrKey);
		m_assistTipTextGo.SetActiveSafely(list.Count == 0);
		bool p3 = false;
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out p3);
		battleAssistConditionBaseItemUIController.UpdateInfo(confAssist.EyeCharacter);
		Button btn = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, confAssist.EyeCharacter, null);
		});
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(confAssist.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo == null)
		{
			return;
		}
		foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
		{
			ConfigDataBattleAssistActiveCondInfo activeCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond);
			if (activeCondInfo != null)
			{
				battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out p3);
				battleAssistConditionBaseItemUIController.UpdateInfo(activeCondInfo);
				Button orAddComponent = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
				orAddComponent.onClick.RemoveAllListeners();
				orAddComponent.onClick.AddListener(() =>
				{
					CharacterAssistTipUITask.StartTask(btn.gameObject, 0, activeCondInfo);
				});
			}
		}
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl()
	{
		bool p = false;
		CharacterSkillItemUIController characterSkillItemUIController = m_skillPool.Allocate(out p);
		if (p)
		{
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void OnSkillItemClick(CharacterSkillItemUIController p1, IStaticActor p2)
	{
		if (p1.SkillId > 0 && EventOnShowSkillDesc != null)
		{
			EventOnShowSkillDesc(p1.SkillId, p1.SkillType);
		}
	}

	private void OnAddExpButtonCb()
	{
		if (EventOnAddExp != null)
		{
			EventOnAddExp();
		}
	}

	private void OnSelectSkillCb()
	{
		if (EventOnSelectSkill != null)
		{
			EventOnSelectSkill();
		}
	}

	private void OnJobCb()
	{
		if (EventOnJobButtonClick != null && m_curInfo != null)
		{
			EventOnJobButtonClick(m_curInfo.m_confInfo.Career, m_jobButton.gameObject);
		}
	}

	private void OnShowAssistInfo()
	{
		CharacterAssistInfoUITask.StartTask(null, m_curInfo.m_confInfo.ID);
	}

	public void UpdateHunlianInfo(bool p1)
	{
		if (p1)
		{
			if (null == m_hunLianCtrl)
			{
				m_hunLianCtrl = GodDemonHunLianUIController.Bind(m_hunLianDummy);
				m_hunLianCtrl.EventOnClickSlot = OnHunLianSlotClick;
			}
			if (m_curInfo.m_info != null)
			{
				m_hunLianCtrl.UpdateView(m_curInfo.m_info, CharacterDetailDataType.Normal);
			}
			else
			{
				m_hunLianCtrl.UpdateView(m_curInfo.m_confInfo.ID);
			}
		}
	}

	private void OnHunLianSlotClick(int p1, int p2)
	{
		if (EventOnHunLianSlotClick != null)
		{
			EventOnHunLianSlotClick(p1, p2);
		}
	}

	private void OnTalentPointClick(string p1, string p2)
	{
		int result2;
		if (p1.Equals("skill"))
		{
			if (int.TryParse(p2, out var result) && EventOnShowSkillDesc != null)
			{
				EventOnShowSkillDesc(result, SkillTypeEnum.PositiveSkill);
			}
		}
		else if (p1.Equals("buff") && EventOnBufLinkCb != null && int.TryParse(p2, out result2) && EventOnBufLinkCb != null)
		{
			EventOnBufLinkCb(result2);
		}
	}
}
