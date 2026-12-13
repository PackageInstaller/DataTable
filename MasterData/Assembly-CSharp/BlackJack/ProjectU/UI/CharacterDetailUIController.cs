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
		m_conditionItem1.SetActiveSafely(_1: false);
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

	public void UpdateCharacterStatusInfo(CharacterShowInfo _1, CharacterMode _1 = CharacterMode.MyCharacter)
	{
		if (_1.m_info == null)
		{
			Debug.LogError("in UpdateCharacterStatusInfo, get info error !");
		}
		else
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				return;
			}
			StaticActor info = _1.m_info;
			m_curInfo = _1;
			string format = "{0}<size=30>/{1}</size>";
			int num = projectUPlayerContext.GamePlayer._0024lud(_1.m_info._0024MIC());
			string text = info._0024Dld() + " / " + projectUPlayerContext.GamePlayer._0024kud(_1.m_info._0024MIC());
			float fillAmount = (float)info._0024Dld() / (float)projectUPlayerContext.GamePlayer._0024kud(_1.m_info._0024MIC());
			if (_1 == CharacterMode.ShowOther)
			{
				num = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
				text = info._0024Dld() + " / 0";
				fillAmount = 0f;
			}
			format = string.Format(format, info._0024bFC(), num);
			m_statusLevel.text = format;
			m_statusExpText.text = text;
			m_statusExpBar.fillAmount = fillAmount;
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(_1.m_confInfo.Career);
			if (careerShowInfo != null)
			{
				if (!string.IsNullOrEmpty(careerShowInfo.CareerImg))
				{
					m_jobImage.sprite = AssetUtility.GetSprite(careerShowInfo.CareerImg);
				}
				m_jobText.text = ConfigDataUtils._0024MGb(careerShowInfo.NameStrKey);
			}
			UpdateTalentInfo(_1);
			UpdateSkillInfo(_1);
			UpdateAttributeInfo(_1);
			InitHeroPro(_1);
			UpdateAssistToggle(_1);
			UpdateBattleAssistInfo(_1);
			UpdateStausByCharaterMode(_1);
		}
	}

	private void UpdateAttributeInfo(CharacterShowInfo _1)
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
		StaticActor info = _1.m_info;
		for (int i = 0; i < array.Length; i++)
		{
			if (i < childCount)
			{
				GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(m_statusAttributeObj.transform.GetChild(i).gameObject).UpdateAttributeItem(array[i], info);
			}
		}
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = info._0024Smd();
		m_attackTypeText.text = ConfigDataUtils._0024MGb(configDataSkillRangeInfo.AttackTypeNameStrKey);
		m_rangeValueText.text = ConfigDataUtils._0024MGb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
		m_moveValueText.text = ((int)(long)info._0024WfC() / 1000).ToString();
		m_moveTypeText.text = UIUtility.GetMoveTypeStr(info._0024MIC());
	}

	private void UpdateTalentInfo(CharacterShowInfo _1)
	{
		int num = _1.m_info._0024YoC();
		if (num != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(num);
			m_statusTalentName.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey);
			m_statusTalentIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			if (m_statusTalentDesc != null)
			{
				m_statusTalentDesc.SetContentText(ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.DescStrKey));
			}
		}
	}

	private void InitHeroPro(CharacterShowInfo _1)
	{
		string text = "None";
		ActorSign actorSign = _1.m_confInfo.ActorSign;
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

	private void UpdateSkillInfo(CharacterShowInfo _1)
	{
		int num = 0;
		int num2 = 0;
		m_skillPool.Deactive();
		int num3 = 3;
		StaticActor info = _1.m_info;
		foreach (int item in info._0024khC())
		{
			if (num >= num3)
			{
				break;
			}
			CharacterSkillItemUIController characterSkillItemUIController = CreateOrGetSkillItemCtrl();
			characterSkillItemUIController.ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, info);
			num++;
			num2 += characterSkillItemUIController.SkillCost;
		}
		foreach (int item2 in info._0024NhC())
		{
			if (num >= num3)
			{
				break;
			}
			CharacterSkillItemUIController characterSkillItemUIController2 = CreateOrGetSkillItemCtrl();
			characterSkillItemUIController2.ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, info);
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
		int num4 = info._0024RhC();
		UIUtility.SetGameObjectChildrenActive(m_costBGGroup.gameObject, num4);
		UIUtility.SetGameObjectChildrenActive(m_costImgGroup.gameObject, num2);
	}

	private void UpdateAssistToggle(CharacterShowInfo _1)
	{
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(_1.m_info._0024MIC());
		bool flag = GodDemonUIUtil.IsGodDemon(_1.m_confInfo.ActorSign);
		if (battleAssistByCharId > 0 && m_curDetailToggleShow == DetailToggleShow.BattleAssist)
		{
			m_formationToggle.isOn = true;
		}
		else if (flag && m_curDetailToggleShow == DetailToggleShow.HunLian && null != m_hunLianToggle)
		{
			m_hunLianToggle.isOn = true;
			UpdateHunlianInfo(_1: true);
		}
		else
		{
			m_talentToggle.isOn = true;
		}
		string text;
		if ((battleAssistByCharId > 0) & flag)
		{
			text = "Both3";
		}
		else if (flag)
		{
			text = "Both2";
		}
		else
		{
			text = ((battleAssistByCharId > 0) ? "Both" : "Talent");
		}
		m_toggleGroup.SetToUIStateExtra(text);
		m_explainButton.SetActiveSafely(battleAssistByCharId > 0);
	}

	private void UpdateStausByCharaterMode(CharacterMode _1)
	{
		bool flag = _1 == CharacterMode.MyCharacter;
		m_statusAddExpButton.SetActiveSafely(flag);
		m_changeButton.SetActiveSafely(flag);
	}

	private void UpdateBattleAssistInfo(CharacterShowInfo _1)
	{
		m_assistCondPool.Deactive();
		if (null == m_assistDescText || null == m_assistIconImage || null == m_assistNameText || null == m_assistTipTextGo)
		{
			return;
		}
		List<int> list = _1.m_info._0024wJC();
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(_1.m_info._0024MIC());
		if (battleAssistByCharId == 0)
		{
			return;
		}
		int num = battleAssistByCharId;
		ConfigDataBattleAssistInfo confAssist = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(num);
		if (!string.IsNullOrEmpty(confAssist.Icon))
		{
			m_assistIconImage.sprite = AssetUtility.GetSprite(confAssist.Icon);
		}
		m_assistNameText.text = ConfigDataUtils._0024MGb(confAssist.SceneNameStrKey);
		m_assistDescText.text = ConfigDataUtils._0024MGb(confAssist.AssistDescStrKey);
		m_assistTipTextGo.SetActiveSafely(list.Count == 0);
		bool _2 = false;
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out _2);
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
				battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out _2);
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
		bool  = false;
		CharacterSkillItemUIController characterSkillItemUIController = m_skillPool.Allocate(out );
		if ()
		{
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (_1.SkillId > 0 && EventOnShowSkillDesc != null)
		{
			EventOnShowSkillDesc(_1.SkillId, _1.SkillType);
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

	public void UpdateHunlianInfo(bool _1)
	{
		if (_1)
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

	private void OnHunLianSlotClick(int _1, int _1)
	{
		if (EventOnHunLianSlotClick != null)
		{
			EventOnHunLianSlotClick(_1, _1);
		}
	}

	private void OnTalentPointClick(string _1, string _1)
	{
		int result2;
		if (_1.Equals("skill"))
		{
			if (int.TryParse(_1, out var result) && EventOnShowSkillDesc != null)
			{
				EventOnShowSkillDesc(result, SkillTypeEnum.PositiveSkill);
			}
		}
		else if (_1.Equals("buff") && EventOnBufLinkCb != null && int.TryParse(_1, out result2) && EventOnBufLinkCb != null)
		{
			EventOnBufLinkCb(result2);
		}
	}
}
