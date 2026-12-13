using System;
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

public class YunShanHeroStatusUIController : UIControllerBase
{
	private IStaticActor m_sActor;

	private int m_entryId;

	private CharacterSkillItemUIController[] m_skillCtrlArr;

	[AutoBind("./LevelGroup/LevelGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./LevelGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./InfoGroup/JobBG/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	[AutoBind("./InfoGroup/JobGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jobTxt;

	[AutoBind("./InfoGroup/AttackTypeGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTypeTxt;

	[AutoBind("./InfoGroup/RangeGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackDistanceTxt;

	[AutoBind("./InfoGroup/MovementGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveDistanceTxt;

	[AutoBind("./PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyRoot;

	[AutoBind("./GiftGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentIcon;

	[AutoBind("./GiftGroup/GiftDescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_talentDescScrollView;

	[AutoBind("./GiftGroup/GiftNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_talentNameTxt;

	[AutoBind("./GiftGroup/GiftDescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_talentDescTxt;

	[AutoBind("./SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillCostGroup;

	[AutoBind("./SkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./SkillGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillChangeBtn;

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private int m_heroId
	{
		get
		{
			if (m_sActor == null)
			{
				return 0;
			}
			return m_sActor._0024MIC();
		}
	}

	public event Action<IStaticActor> EventOnSkillChangeClick;

	public event Action<int, SkillTypeEnum> EventOnShowSkillDesc;

	public event Action<int> EventOnBufLinkCb;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillChangeBtn", OnSkillChangeBtnClick);
		m_talentDescTxt.OnLinkClick.AddListener(OnEventTalentTextLinkClick);
		InitSkillCtrls(3);
	}

	public override void Clear()
	{
		base.Clear();
		Dispose();
		EventOnSkillChangeClick = null;
		EventOnShowSkillDesc = null;
		EventOnBufLinkCb = null;
	}

	public void Dispose()
	{
		m_sActor = null;
	}

	public void RefreshView(int _1, IStaticActor _1)
	{
		m_entryId = _1;
		m_sActor = _1;
		RefreshProfession();
		RefreshProperty();
		RefreshTalent();
		RefreshSkill();
	}

	private void RefreshProfession()
	{
		if (m_sActor != null)
		{
			m_levelTxt.text = m_sActor._0024bFC().ToString();
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_sActor._0024cFC());
			m_propertyIcon.sprite = ((configDataActorSignInfo != null) ? AssetUtility.GetSprite(configDataActorSignInfo.RectIconPath) : null);
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(m_sActor._0024eFC());
			if (careerShowInfo != null)
			{
				m_jobIcon.sprite = AssetUtility.GetSprite(careerShowInfo.CareerImg);
				m_jobTxt.text = ConfigDataUtils._0024MGb(careerShowInfo.NameStrKey);
			}
			ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_sActor._0024Smd();
			if (configDataSkillRangeInfo != null)
			{
				m_attackTypeTxt.text = ConfigDataUtils._0024MGb(configDataSkillRangeInfo.AttackTypeNameStrKey);
				m_attackDistanceTxt.text = ConfigDataUtils._0024MGb(configDataSkillRangeInfo.CommonSkillSelectRangeStrKey);
				m_moveDistanceTxt.text = ((int)(long)m_sActor._0024WfC() / 1000).ToString();
			}
		}
	}

	public void RefreshProperty()
	{
		if (m_sActor == null)
		{
			return;
		}
		PropertiesId[] array = new PropertiesId[6]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_MagicDefend_F,
			PropertiesId.PropertiesId_CriticalRate_F
		};
		for (int i = 0; i < m_propertyRoot.transform.childCount; i++)
		{
			Transform child = m_propertyRoot.transform.GetChild(i);
			child.SetActiveSafely(i < array.Length);
			if (i < array.Length)
			{
				CharacterAttributeUIController characterAttributeUIController = child.GetComponent<CharacterAttributeUIController>();
				if (characterAttributeUIController == null)
				{
					characterAttributeUIController = GameObjectUtility.AddControllerToGameObject<CharacterAttributeUIController>(child.gameObject);
				}
				if (characterAttributeUIController != null)
				{
					characterAttributeUIController.UpdateAttributeItem(array[i], m_sActor);
				}
			}
		}
	}

	private void RefreshTalent()
	{
		if (m_sActor != null)
		{
			int num = m_sActor._0024YoC();
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(num);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentIcon.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
				m_talentNameTxt.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey);
				m_talentDescTxt.SetContentText(configDataPassiveSkillInfo.Desc);
			}
		}
	}

	public void RefreshSkill()
	{
		if (m_sActor == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in m_sActor._0024khC())
		{
			if (num2 < m_skillCtrlArr.Length)
			{
				m_skillCtrlArr[num2].ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill);
				num += m_skillCtrlArr[num2].SkillCost;
				num2++;
				continue;
			}
			break;
		}
		foreach (int item2 in m_sActor._0024NhC())
		{
			if (num2 < m_skillCtrlArr.Length)
			{
				m_skillCtrlArr[num2].ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill);
				num += m_skillCtrlArr[num2].SkillCost;
				num2++;
				continue;
			}
			break;
		}
		for (int i = num2; i < m_skillCtrlArr.Length; i++)
		{
			m_skillCtrlArr[i].ShowSkillItemInfo(0, SkillTypeEnum.PassiveSkill);
		}
		UIUtility.SetGameObjectChildrenActive(m_skillCostGroup, num);
	}

	private void OnSkillChangeBtnClick(UIControllerBase _1)
	{
		if (EventOnSkillChangeClick != null)
		{
			EventOnSkillChangeClick(m_sActor);
		}
	}

	private void OnTalentBtnClick(UIControllerBase _1)
	{
		if (m_sActor != null)
		{
			OnEventSkillClick(m_sActor._0024YoC(), SkillTypeEnum.PassiveSkill);
		}
	}

	private void OnSkillClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (_1 != null)
		{
			OnEventSkillClick(_1.SkillId, _1.SkillType);
		}
	}

	private void OnEventSkillClick(int _1, SkillTypeEnum _1)
	{
		if (_1 > 0 && EventOnShowSkillDesc != null)
		{
			EventOnShowSkillDesc(_1, _1);
		}
	}

	private void OnEventTalentTextLinkClick(string _1, string _1)
	{
		int result2;
		if (_1.Equals("skill"))
		{
			if (int.TryParse(_1, out var result) && EventOnShowSkillDesc != null)
			{
				EventOnShowSkillDesc(result, SkillTypeEnum.PositiveSkill);
			}
		}
		else if (_1.Equals("buff") && int.TryParse(_1, out result2) && EventOnBufLinkCb != null)
		{
			EventOnBufLinkCb(result2);
		}
	}

	private void InitSkillCtrls(int _1)
	{
		m_skillCtrlArr = new CharacterSkillItemUIController[_1];
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		for (int i = 0; i < m_skillCtrlArr.Length; i++)
		{
			CharacterSkillItemUIController characterSkillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(GameObjectInstanteUtil.Instantiate(asset, m_skillGroup.transform));
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillClick;
			m_skillCtrlArr[i] = characterSkillItemUIController;
		}
	}
}
