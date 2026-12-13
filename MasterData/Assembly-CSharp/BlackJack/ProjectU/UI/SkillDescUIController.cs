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

	public static SkillDescUIController Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SkillDescListUIPrefab.prefab"), _1));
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
		m_skillDetailUIController.m_skillDesc.SetContentAutoData(new LinkClickAutoShowData(true));
		m_buffDetailUIController = GameObjectUtility.AddControllerToGameObject<BuffDescItemUIController>(m_buffDescStateCtrl.gameObject);
		SetButtonClickListener("m_quit", OnClickQuitButton);
		SetButtonClickListener("m_skillDescCloseBtn", OnClickCloseSkillDetailInfoButton);
		m_skillDescPanel.SetActiveSafely(_1: false);
		m_divineWeaponSkillDescPanelStateCtrl.SetActiveSafely(_1: false);
		m_skillDescOrganDescItemUI = GameObjectUtility.AddControllerToGameObject<SkillDescOrganDescItemUIController>(m_organDescItem);
		m_skillDescOrganDescItemUI.EventOnLinkTextClick += OnSkillLinkTextClickCallBack;
		m_organDescItem.SetActiveSafely(_1: false);
		m_talentSkillDescItem.SetActiveSafely(_1: false);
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

	public void SkillDescUpdateAndShow(BattleActorInfo _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_actorInfo = _1;
		m_isGiant = _1.CharacterInfo.IsGiantism;
		m_isListPosRight = _1;
		m_isDivineWeaponSkill = false;
		List<int> list = new List<int>();
		foreach (SkillWrap positiveSkill in _1.PositiveSkills)
		{
			list.Add(positiveSkill.SkillId);
		}
		List<int> list2 = new List<int>();
		foreach (SkillWrap passiveSkill in _1.PassiveSkills)
		{
			list2.Add(passiveSkill.SkillId);
		}
		int num = 0;
		ActorPassiveSkill actorPassiveSkill = _1.BattleActor._0024fIC();
		if (actorPassiveSkill != null)
		{
			num = actorPassiveSkill._0024YsC();
		}
		UpdateTalentSkillInfo(_1.TalentPassiveSkillId, num);
		UpdateSkillInfo(list, list2, _1, m_isGiant, _1);
		gameObject.SetActiveSafely(_1: true);
		m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void SkillDescUpdateAndShow(StaticActor _1, bool _1, bool _1)
	{
		if (_1 != null)
		{
			m_actorInfo = null;
			m_isGiant = _1._0024Old().IsGiantism;
			m_isListPosRight = _1;
			m_isDivineWeaponSkill = false;
			UpdateTalentSkillInfo(_1._0024YoC(), 0);
			IEnumerable<int> enumerable = _1._0024khC();
			IEnumerable<int> enumerable2 = _1._0024NhC();
			UpdateSkillInfo(enumerable, enumerable2, null, m_isGiant, _1);
			gameObject.SetActiveSafely(_1: true);
			m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
			m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
		}
	}

	public void SkillDescUpdateAndShow(ConfigDataCharacterInfo _1, bool _1, bool _1)
	{
		m_actorInfo = null;
		m_isGiant = _1.IsGiantism;
		m_isListPosRight = _1;
		m_isDivineWeaponSkill = false;
		UpdateTalentSkillInfo((_1.StarSkillIdList.Count > 0) ? _1.StarSkillIdList.get_Item(0) : 0, 0);
		UpdateSkillInfo(_1.InitSkillIdList, _1.InitPassiveSkillIdList, null, m_isGiant, _1);
		gameObject.SetActiveSafely(_1: true);
		m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void DivineWeaponSkillDescShow(BattleActorInfo _1)
	{
		if (_1 != null)
		{
			m_actorInfo = _1;
			m_isListPosRight = true;
			m_isDivineWeaponSkill = true;
			int skillUnitId = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterBaseInfo(_1.CharacterId).Weapon.DivineWeaponInfo.SkillUnitId;
			int num = _1.BattleActor._0024mI().m_divineWeaponUnitInfo._0024yFb();
			if (m_divineWeaponSkillDescUIController != null)
			{
				m_divineWeaponSkillDescUIController.UpdateDivineWeaponSkillInfo(skillUnitId, num);
			}
		}
	}

	public void SouShenMonsterEffectDescShow(ConfigDataSouShenMonsterCardInfo _1)
	{
		if (_1 != null)
		{
			m_actorInfo = null;
			m_isListPosRight = true;
			m_isDivineWeaponSkill = true;
			if (m_divineWeaponSkillDescUIController != null)
			{
				m_divineWeaponSkillDescUIController.UpdateSouShenMonsterEffect(_1);
			}
		}
	}

	public void ShowOrganSkillDesc(ConfigDataSelfBuildSectOrganLevelInfo _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			Debug.LogError($"organLevelInfo 为空");
			return;
		}
		m_actorInfo = null;
		gameObject.SetActiveSafely(_1: true);
		m_skillDescOrganDescItemUI.SetActiveSafely(_1: true);
		m_skillDescOrganDescItemUI.RefreshUI(_1);
		m_isListPosRight = _1;
		m_positiveSkillList.Clear();
		m_passiveSkillList.Clear();
		foreach (int skillId in _1.SkillIdList)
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
		UpdateSkillInfo(m_positiveSkillList, m_passiveSkillList, null, false, false);
		m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void ShowBeastPreviewSkillDesc(SBSectHuanShouPrefabInstance _1, bool _1)
	{
		if (_1 == null)
		{
			Debug.LogError("huanShouPrefabInstance==null");
			return;
		}
		m_actorInfo = null;
		m_isListPosRight = _1;
		try
		{
			ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1._0024qme());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			UpdateTalentSkillInfo(configDataCharacterInfo.StarSkillIdList.FirstOrDefault(), 0);
			UpdateSkillInfo(configDataCharacterInfo.InitSkillIdList, configDataCharacterInfo.InitPassiveSkillIdList, null, m_isGiant, _1: false);
			gameObject.SetActiveSafely(_1: true);
			m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
			m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void ShowSouShenCardSkillDesc(BattleCardInstanceInfo _1, bool _1)
	{
		if (_1 == null)
		{
			Debug.LogError("battleCardInstanceInfo==null");
			return;
		}
		m_actorInfo = null;
		m_isListPosRight = _1;
		if (BattleStaticVar.mainBattle._0024BVC(_1.ControllerId, _1.CardInstanceId) is BattleActorChar battleActorChar)
		{
			int? num = battleActorChar._0024hi();
			m_positiveSkillList.Clear();
			m_passiveSkillList.Clear();
			foreach (ActorSkillBase item in battleActorChar._0024fhC())
			{
				if (item._0024LSC())
				{
					continue;
				}
				int num2 = item._0024XsC();
				if (ConfigDataLoader.Instance.IsHomologySkill(num2))
				{
					int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(num2);
					if (!m_positiveSkillList.Contains(homologySkillParentIdByChildId))
					{
						m_positiveSkillList.Add(homologySkillParentIdByChildId);
					}
				}
				else
				{
					m_positiveSkillList.Add(item._0024XsC());
				}
			}
			foreach (ActorPassiveSkill item2 in battleActorChar._0024THC())
			{
				m_passiveSkillList.Add(item2._0024XsC());
			}
			UpdateTalentSkillInfo(num.GetValueOrDefault(), 0);
			UpdateSkillInfo(m_positiveSkillList, m_passiveSkillList, null, false, false);
		}
		else
		{
			IStaticActor staticActor = null;
			staticActor = ((_1.CardType != SouShenCardType.SouShenCardType_Character) ? GameStaticVar.gamePlayer._0024HbD(_1.CardConfigId) : GameStaticVar.gamePlayer._0024hbD(_1.CardConfigId));
			if (staticActor != null)
			{
				int? num3 = staticActor._0024YoC();
				m_positiveSkillList.Clear();
				m_passiveSkillList.Clear();
				ConfigDataCharacterInfo characterInfoConfig = _1.CharacterInfoConfig;
				m_positiveSkillList.AddRange(characterInfoConfig.InitSkillIdList);
				m_passiveSkillList.AddRange(characterInfoConfig.InitPassiveSkillIdList);
				UpdateTalentSkillInfo(num3.GetValueOrDefault(), 0);
				UpdateSkillInfo(m_positiveSkillList, m_passiveSkillList, null, false, false);
			}
		}
		gameObject.SetActiveSafely(_1: true);
		m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	public void ShowWithDrawSnapShotActorSkillDes(WithDrawSnapShotActorData _1, bool _1)
	{
		m_actorInfo = null;
		m_isListPosRight = _1;
		UpdateTalentSkillInfo(_1.TalentId, _1.TalentCD);
		UpdateSkillInfoForWithDrawSnapShot(_1);
		gameObject.SetActiveSafely(_1: true);
		m_positionUIState.SetToUIStateExtra(_1 ? "Right" : "Left");
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Show");
	}

	private void UpdateSkillInfoForWithDrawSnapShot(WithDrawSnapShotActorData _1)
	{
		int num = 0;
		for (int i = 0; i < _1.PositiveSkillIdList.Count; i++)
		{
			int num2 = _1.PositiveSkillIdList.get_Item(i);
			int num3 = _1.PositiveSkillCDList.get_Item(i);
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(num2) != null)
			{
				m_skillItems.get_Item(num).UpdatePositiveSkillInfoWithId(num2, num3, m_isGiant, _1: false, null);
				num++;
			}
		}
		for (int j = 0; j < _1.PassiveSkillIdList.Count; j++)
		{
			int num4 = _1.PassiveSkillIdList.get_Item(j);
			int num5 = _1.PassiveSkillCDList.get_Item(j);
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num4) != null)
			{
				m_skillItems.get_Item(num).UpdatePassiveSkillInfoWithId(num4, num5, m_isGiant, _1: false, null);
				num++;
			}
		}
		while (num < m_skillItems.Count)
		{
			m_skillItems.get_Item(num++).Close();
		}
	}

	private void UpdateTalentSkillInfo(int _1, int _1)
	{
		if (_1 != 0)
		{
			m_talentSkillDescUICtrl.UpdatePassiveSkillInfo(_1, _1);
		}
		else
		{
			m_talentSkillDescUICtrl.Close();
		}
	}

	private void UpdateSkillInfo(IEnumerable<int> _1, IEnumerable<int> _1, BattleActorInfo _1, bool _1, bool _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(item) == null)
			{
				continue;
			}
			if (_1 != null)
			{
				ActorSkillBase actorSkillBase = _1._0024PTb(item);
				int num2 = _1._0024rTb(item);
				if (actorSkillBase != null)
				{
					m_skillItems.get_Item(num).UpdatePositiveSkillInfo(actorSkillBase, num2, _1, _1, _1);
				}
				else
				{
					m_skillItems.get_Item(num).UpdatePositiveSkillInfoWithId(item, num2, _1, _1, _1);
				}
			}
			else
			{
				m_skillItems.get_Item(num).UpdatePositiveSkillInfoWithId(item, 0, _1, _1, null);
			}
			num++;
		}
		foreach (int item2 in _1)
		{
			if (num >= m_skillItems.Count)
			{
				break;
			}
			if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2) == null)
			{
				continue;
			}
			if (_1 != null)
			{
				ActorPassiveSkill actorPassiveSkill = _1._0024RTb(item2);
				if (actorPassiveSkill != null)
				{
					m_skillItems.get_Item(num).UpdatePassiveSkillInfo(actorPassiveSkill, actorPassiveSkill._0024YsC(), _1, _1, _1);
				}
				else
				{
					m_skillItems.get_Item(num).UpdatePassiveSkillInfoWithId(item2, 0, _1, _1, _1);
				}
			}
			else
			{
				m_skillItems.get_Item(num).UpdatePassiveSkillInfoWithId(item2, 0, _1, _1, null);
			}
			num++;
		}
		while (num < m_skillItems.Count)
		{
			m_skillItems.get_Item(num++).Close();
		}
	}

	private void OnClickQuitButton(UIControllerBase _1)
	{
		m_skillDescPanelStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_skillDescPanel.SetActiveSafely(_1: false);
			if (EventOnSkillDescCloseBtnClick != null)
			{
				EventOnSkillDescCloseBtnClick();
			}
		});
	}

	private void OnClickCloseSkillDetailInfoButton(UIControllerBase _1)
	{
		m_skillDescStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_skillDescStateCtrl.SetActiveSafely(_1: false);
		});
	}

	private void OnSkillLinkTextClickCallBack(string _1, int _1)
	{
		if (_1.Equals("skill"))
		{
			if (m_skillDetailUIController != null)
			{
				SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				ISkill skill = null;
				if (m_actorInfo != null)
				{
					skill = ((skillTypeEnum != SkillTypeEnum.PositiveSkill) ? ((ISkill)m_actorInfo._0024RTb(_1)) : ((ISkill)m_actorInfo._0024PTb(_1)));
				}
				if (skill != null)
				{
					m_skillDetailUIController.UpdateSkillInfo(skillTypeEnum, _1, skill, m_isGiant);
				}
				else
				{
					m_skillDetailUIController.UpdateSkillInfoWithId(_1, skillTypeEnum, m_isGiant);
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
		else if (_1.Equals("buff") && m_buffDetailUIController != null)
		{
			m_buffDetailUIController.UpdateAndShow(_1);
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
