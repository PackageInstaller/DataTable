using System;
using System.Collections.Generic;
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

public class SkillDescUIController : UIControllerBase
{
	private BattleActorInfo m_actorInfo;

	private bool m_isGiant;

	private bool m_isListPosRight;

	private bool m_isDivineWeaponSkill;

	private TalentSkillDescItemBaseUIController m_talentSkillDescUICtrl;

	private readonly List<SkillDescItemUIController> m_skillItems = new List<SkillDescItemUIController>();

	private DivineWeaponSkillDescUIController m_divineWeaponSkillDescUIController;

	private BattleSkillDescItemUIController m_skillDetailUIController;

	private BuffDescItemUIController m_buffDetailUIController;

	public SkillDescOrganDescItemUIController m_skillDescOrganDescItemUI;

	public List<int> m_positiveSkillList = new List<int>();

	public List<int> m_passiveSkillList = new List<int>();

	[AutoBind("./BigState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillDescPanelStateCtrl;

	[AutoBind("./TransformParent", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillDescPanel;

	[AutoBind("./GodWeaponDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_divineWeaponSkillDescPanelStateCtrl;

	[AutoBind("./Close", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_quit;

	[AutoBind("./TransformParent", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_positionUIState;

	[AutoBind("./TransformParent/Viewport/Content/ListGroup/TalentSkillDescItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_talentSkillDescItem;

	[AutoBind("./TransformParent/Viewport/Content/ListGroup/SkillDescItem1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillDescItem1;

	[AutoBind("./TransformParent/Viewport/Content/ListGroup/SkillDescItem2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillDescItem2;

	[AutoBind("./TransformParent/Viewport/Content/ListGroup/SkillDescItem3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillDescItem3;

	[AutoBind("./GodWeaponDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_divineWeaponSkill;

	[AutoBind("./SkillDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillDescCloseBtn;

	[AutoBind("./SkillDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillDescStateCtrl;

	[AutoBind("./SkillDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillDetailInfo;

	[AutoBind("./SkillDetailRoot/PosState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillDescPosStateCtrl;

	[AutoBind("./BuffDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffDescStateCtrl;

	[AutoBind("./BuffDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffDetailInfo;

	[AutoBind("./BuffDetailRoot/PosState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffDescPosStateCtrl;

	[AutoBind("./TransformParent/Viewport/Content/ListGroup/OrganDescItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organDescItem;

	[AutoBind("./TransformParent/Viewport/Content/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SkillDescListUIPrefab.prefab";

	public event Action EventOnSkillDescCloseBtnClick;

	public static SkillDescUIController Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SkillDescListUIPrefab.prefab"), p1));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_talentSkillDescUICtrl = GameObjectUtility.AddControllerToGameObject<TalentSkillDescItemBaseUIController>(m_talentSkillDescItem);
		m_talentSkillDescUICtrl.EventOnLinkTextClick += OnSkillLinkTextClickCallBack;
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillDescItemUIController>(m_skillDescItem1));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillDescItemUIController>(m_skillDescItem2));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillDescItemUIController>(m_skillDescItem3));
		foreach (SkillDescItemUIController skillItem in m_skillItems)
		{
			skillItem.EventOnLinkTextClick += OnSkillLinkTextClickCallBack;
		}
		m_divineWeaponSkillDescUIController = GameObjectUtility.AddControllerToGameObject<DivineWeaponSkillDescUIController>(m_divineWeaponSkill);
		m_divineWeaponSkillDescUIController.EventOnLinkTextClick += OnSkillLinkTextClickCallBack;
		m_skillDetailUIController = GameObjectUtility.AddControllerToGameObject<BattleSkillDescItemUIController>(m_skillDetailInfo.gameObject);
		m_skillDetailUIController.m_skillDesc.SetContentAutoData(new LinkClickAutoShowData(p1: true));
		m_buffDetailUIController = GameObjectUtility.AddControllerToGameObject<BuffDescItemUIController>(m_buffDescStateCtrl.gameObject);
		SetButtonClickListener("m_quit", OnClickQuitButton);
		SetButtonClickListener("m_skillDescCloseBtn", OnClickCloseSkillDetailInfoButton);
		m_skillDescPanel.SetActiveSafely(p2: false);
		m_divineWeaponSkillDescPanelStateCtrl.SetActiveSafely(p2: false);
		m_skillDescOrganDescItemUI = GameObjectUtility.AddControllerToGameObject<SkillDescOrganDescItemUIController>(m_organDescItem);
		m_skillDescOrganDescItemUI.EventOnLinkTextClick += OnSkillLinkTextClickCallBack;
		m_organDescItem.SetActiveSafely(p2: false);
		m_talentSkillDescItem.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (SkillDescItemUIController skillItem in m_skillItems)
		{
			skillItem.EventOnLinkTextClick -= OnSkillLinkTextClickCallBack;
			skillItem.Clear();
		}
		m_skillItems.Clear();
		if (m_talentSkillDescUICtrl != null)
		{
			m_talentSkillDescUICtrl.EventOnLinkTextClick -= OnSkillLinkTextClickCallBack;
			m_talentSkillDescUICtrl.Clear();
		}
		if (m_divineWeaponSkillDescUIController != null)
		{
			m_divineWeaponSkillDescUIController.EventOnLinkTextClick -= OnSkillLinkTextClickCallBack;
			m_divineWeaponSkillDescUIController.Clear();
		}
	}

	public void SkillDescUpdateAndShow(BattleActorInfo p1, bool p2, bool p3)
	{
		if (p1 == null)
		{
			return;
		}
		m_actorInfo = p1;
		m_isGiant = p1.CharacterInfo.IsGiantism;
		m_isListPosRight = p2;
		m_isDivineWeaponSkill = false;
		List<int> list = new List<int>();
		foreach (SkillWrap positiveSkill in p1.PositiveSkills)
		{
			list.Add(positiveSkill.SkillId);
		}
		List<int> list2 = new List<int>();
		foreach (SkillWrap passiveSkill in p1.PassiveSkills)
		{
			list2.Add(passiveSkill.SkillId);
		}
		int p4 = 0;
		ActorPassiveSkill actorPassiveSkill = p1.BattleActor._0024bJC();
		if (actorPassiveSkill != null)
		{
			p4 = actorPassiveSkill._0024xtC();
		}
		UpdateTalentSkillInfo(p1.TalentPassiveSkillId, p4);
		UpdateSkillInfo(list, list2, p1, m_isGiant, p3);
		gameObject.SetActiveSafely(p2: true);
		m_positionUIState.SetToUIStateExtra(p2 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void SkillDescUpdateAndShow(StaticActor p1, bool p2, bool p3)
	{
		if (p1 != null)
		{
			m_actorInfo = null;
			m_isGiant = p1._0024Qmd().IsGiantism;
			m_isListPosRight = p2;
			m_isDivineWeaponSkill = false;
			UpdateTalentSkillInfo(p1._0024xpC(), 0);
			IEnumerable<int> p4 = p1._0024giC();
			IEnumerable<int> p5 = p1._0024JiC();
			UpdateSkillInfo(p4, p5, null, m_isGiant, p3);
			gameObject.SetActiveSafely(p2: true);
			m_positionUIState.SetToUIStateExtra(p2 ? "Right" : "Left");
			m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
		}
	}

	public void SkillDescUpdateAndShow(ConfigDataCharacterInfo p1, bool p2, bool p3)
	{
		m_actorInfo = null;
		m_isGiant = p1.IsGiantism;
		m_isListPosRight = p2;
		m_isDivineWeaponSkill = false;
		UpdateTalentSkillInfo((p1.StarSkillIdList.Count > 0) ? p1.StarSkillIdList.get_Item(0) : 0, 0);
		UpdateSkillInfo(p1.InitSkillIdList, p1.InitPassiveSkillIdList, null, m_isGiant, p3);
		gameObject.SetActiveSafely(p2: true);
		m_positionUIState.SetToUIStateExtra(p2 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void DivineWeaponSkillDescShow(BattleActorInfo p1)
	{
		if (p1 != null)
		{
			m_actorInfo = p1;
			m_isListPosRight = true;
			m_isDivineWeaponSkill = true;
			int skillUnitId = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterBaseInfo(p1.CharacterId).Weapon.DivineWeaponInfo.SkillUnitId;
			int p2 = p1.BattleActor._0024mI().m_divineWeaponUnitInfo._0024eGb();
			if (m_divineWeaponSkillDescUIController != null)
			{
				m_divineWeaponSkillDescUIController.UpdateDivineWeaponSkillInfo(skillUnitId, p2);
			}
		}
	}

	public void SouShenMonsterEffectDescShow(ConfigDataSouShenMonsterCardInfo p1)
	{
		if (p1 != null)
		{
			m_actorInfo = null;
			m_isListPosRight = true;
			m_isDivineWeaponSkill = true;
			if (m_divineWeaponSkillDescUIController != null)
			{
				m_divineWeaponSkillDescUIController.UpdateSouShenMonsterEffect(p1);
			}
		}
	}

	public void ShowOrganSkillDesc(ConfigDataSelfBuildSectOrganLevelInfo p1, bool p2, bool p3)
	{
		if (p1 == null)
		{
			Debug.LogError($"organLevelInfo 为空");
			return;
		}
		m_actorInfo = null;
		gameObject.SetActiveSafely(p2: true);
		m_skillDescOrganDescItemUI.SetActiveSafely(p2: true);
		m_skillDescOrganDescItemUI.RefreshUI(p1);
		m_isListPosRight = p3;
		m_positiveSkillList.Clear();
		m_passiveSkillList.Clear();
		foreach (int skillId in p1.SkillIdList)
		{
			if (SBSectMechanismUIUtil.GetSkillType(skillId) == SkillTypeEnum.PositiveSkill)
			{
				m_positiveSkillList.Add(skillId);
			}
			else
			{
				m_passiveSkillList.Add(skillId);
			}
		}
		UpdateSkillInfo(m_positiveSkillList, m_passiveSkillList, null, p4: false, p5: false);
		m_positionUIState.SetToUIStateExtra(p3 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void ShowBeastPreviewSkillDesc(SBSectHuanShouPrefabInstance p1, bool p2)
	{
		if (p1 == null)
		{
			Debug.LogError("huanShouPrefabInstance==null");
			return;
		}
		m_actorInfo = null;
		m_isListPosRight = p2;
		try
		{
			ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p1._0024fNe());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			UpdateTalentSkillInfo(configDataCharacterInfo.StarSkillIdList.FirstOrDefault(), 0);
			UpdateSkillInfo(configDataCharacterInfo.InitSkillIdList, configDataCharacterInfo.InitPassiveSkillIdList, null, m_isGiant, p5: false);
			gameObject.SetActiveSafely(p2: true);
			m_positionUIState.SetToUIStateExtra(p2 ? "Right" : "Left");
			m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void ShowSouShenCardSkillDesc(BattleCardInstanceInfo p1, bool p2)
	{
		if (p1 == null)
		{
			Debug.LogError("battleCardInstanceInfo==null");
			return;
		}
		m_actorInfo = null;
		m_isListPosRight = p2;
		if (BattleStaticVar.mainBattle._0024cWC(p1.ControllerId, p1.CardInstanceId) is BattleActorChar battleActorChar)
		{
			int? num = battleActorChar._0024hi();
			m_positiveSkillList.Clear();
			m_passiveSkillList.Clear();
			foreach (ActorSkillBase item in battleActorChar._0024biC())
			{
				if (item._0024kTC())
				{
					continue;
				}
				int p3 = item._0024wtC();
				if (ConfigDataLoader.Instance.IsHomologySkill(p3))
				{
					int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(p3);
					if (!m_positiveSkillList.Contains(homologySkillParentIdByChildId))
					{
						m_positiveSkillList.Add(homologySkillParentIdByChildId);
					}
				}
				else
				{
					m_positiveSkillList.Add(item._0024wtC());
				}
			}
			foreach (ActorPassiveSkill item2 in battleActorChar._0024PIC())
			{
				m_passiveSkillList.Add(item2._0024wtC());
			}
			UpdateTalentSkillInfo(num.GetValueOrDefault(), 0);
			UpdateSkillInfo(m_positiveSkillList, m_passiveSkillList, null, p4: false, p5: false);
		}
		else
		{
			IStaticActor staticActor = null;
			staticActor = ((p1.CardType != SouShenCardType.SouShenCardType_Character) ? GameStaticVar.gamePlayer._0024JcD(p1.CardConfigId) : GameStaticVar.gamePlayer._0024jcD(p1.CardConfigId));
			if (staticActor != null)
			{
				int? num2 = staticActor._0024xpC();
				m_positiveSkillList.Clear();
				m_passiveSkillList.Clear();
				ConfigDataCharacterInfo characterInfoConfig = p1.CharacterInfoConfig;
				m_positiveSkillList.AddRange(characterInfoConfig.InitSkillIdList);
				m_passiveSkillList.AddRange(characterInfoConfig.InitPassiveSkillIdList);
				UpdateTalentSkillInfo(num2.GetValueOrDefault(), 0);
				UpdateSkillInfo(m_positiveSkillList, m_passiveSkillList, null, p4: false, p5: false);
			}
		}
		gameObject.SetActiveSafely(p2: true);
		m_positionUIState.SetToUIStateExtra(p2 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void ShowWithDrawSnapShotActorSkillDes(WithDrawSnapShotActorData p1, bool p2)
	{
		m_actorInfo = null;
		m_isListPosRight = p2;
		UpdateTalentSkillInfo(p1.TalentId, p1.TalentCD);
		UpdateSkillInfoForWithDrawSnapShot(p1);
		gameObject.SetActiveSafely(p2: true);
		m_positionUIState.SetToUIStateExtra(p2 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	private void UpdateSkillInfoForWithDrawSnapShot(WithDrawSnapShotActorData p1)
	{
		int num = 0;
		for (int i = 0; i < p1.PositiveSkillIdList.Count; i++)
		{
			int p2 = p1.PositiveSkillIdList.get_Item(i);
			int p3 = p1.PositiveSkillCDList.get_Item(i);
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2) != null)
			{
				m_skillItems.get_Item(num).UpdatePositiveSkillInfoWithId(p2, p3, m_isGiant, p4: false, null);
				num++;
			}
		}
		for (int j = 0; j < p1.PassiveSkillIdList.Count; j++)
		{
			int p4 = p1.PassiveSkillIdList.get_Item(j);
			int p5 = p1.PassiveSkillCDList.get_Item(j);
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p4) != null)
			{
				m_skillItems.get_Item(num).UpdatePassiveSkillInfoWithId(p4, p5, m_isGiant, p4: false, null);
				num++;
			}
		}
		while (num < m_skillItems.Count)
		{
			m_skillItems.get_Item(num++).Close();
		}
	}

	private void UpdateTalentSkillInfo(int p1, int p2)
	{
		if (p1 != 0)
		{
			m_talentSkillDescUICtrl.UpdatePassiveSkillInfo(p1, p2);
		}
		else
		{
			m_talentSkillDescUICtrl.Close();
		}
	}

	private void UpdateSkillInfo(IEnumerable<int> p1, IEnumerable<int> p2, BattleActorInfo p3, bool p4, bool p5)
	{
		int num = 0;
		foreach (int item in p1)
		{
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) == null)
			{
				continue;
			}
			if (p3 != null)
			{
				ActorSkillBase actorSkillBase = p3._0024xub(item);
				int p6 = p3._0024Yub(item);
				if (actorSkillBase != null)
				{
					m_skillItems.get_Item(num).UpdatePositiveSkillInfo(actorSkillBase, p6, p4, p5, p3);
				}
				else
				{
					m_skillItems.get_Item(num).UpdatePositiveSkillInfoWithId(item, p6, p4, p5, p3);
				}
			}
			else
			{
				m_skillItems.get_Item(num).UpdatePositiveSkillInfoWithId(item, 0, p4, p5, null);
			}
			num++;
		}
		foreach (int item2 in p2)
		{
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2) == null)
			{
				continue;
			}
			if (p3 != null)
			{
				ActorPassiveSkill actorPassiveSkill = p3._0024zub(item2);
				if (actorPassiveSkill != null)
				{
					m_skillItems.get_Item(num).UpdatePassiveSkillInfo(actorPassiveSkill, actorPassiveSkill._0024xtC(), p4, p5, p3);
				}
				else
				{
					m_skillItems.get_Item(num).UpdatePassiveSkillInfoWithId(item2, 0, p4, p5, p3);
				}
			}
			else
			{
				m_skillItems.get_Item(num).UpdatePassiveSkillInfoWithId(item2, 0, p4, p5, null);
			}
			num++;
		}
		while (num < m_skillItems.Count)
		{
			m_skillItems.get_Item(num++).Close();
		}
	}

	private void OnClickQuitButton(UIControllerBase p1)
	{
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_skillDescPanel.SetActiveSafely(p2: false);
			if (EventOnSkillDescCloseBtnClick != null)
			{
				EventOnSkillDescCloseBtnClick();
			}
		});
	}

	private void OnClickCloseSkillDetailInfoButton(UIControllerBase p1)
	{
		m_skillDescStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_skillDescStateCtrl.SetActiveSafely(p2: false);
		});
	}

	private void OnSkillLinkTextClickCallBack(string p1, int p2)
	{
		if (p1.Equals("skill"))
		{
			if (m_skillDetailUIController != null)
			{
				SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				ISkill skill = null;
				if (m_actorInfo != null)
				{
					skill = ((skillTypeEnum != SkillTypeEnum.PositiveSkill) ? ((ISkill)m_actorInfo._0024zub(p2)) : ((ISkill)m_actorInfo._0024xub(p2)));
				}
				if (skill != null)
				{
					m_skillDetailUIController.UpdateSkillInfo(skillTypeEnum, p2, skill, m_isGiant);
				}
				else
				{
					m_skillDetailUIController.UpdateSkillInfoWithId(p2, skillTypeEnum, m_isGiant);
				}
				if (m_isDivineWeaponSkill)
				{
					m_skillDescPosStateCtrl.SetToUIStateExtra("Down");
				}
				else
				{
					m_skillDetailInfo.SetToUIStateExtra(m_isListPosRight ? "Left" : "Right");
				}
			}
		}
		else if (p1.Equals("buff") && m_buffDetailUIController != null)
		{
			m_buffDetailUIController.UpdateAndShow(p2);
			if (m_isDivineWeaponSkill)
			{
				m_buffDescPosStateCtrl.SetToUIStateExtra("Down");
			}
			else
			{
				m_buffDetailInfo.SetToUIStateExtra(m_isListPosRight ? "Left" : "Right");
			}
		}
	}
}
