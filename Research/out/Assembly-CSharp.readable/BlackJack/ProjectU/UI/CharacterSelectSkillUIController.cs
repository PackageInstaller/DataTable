using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSelectSkillUIController : UIControllerBase
{
	private List<int> m_allSkills = new List<int>();

	private List<int> m_passitiveSkill = new List<int>();

	private List<int> m_allKindSkillIds = new List<int>();

	private string m_userId;

	private CharacterShowInfo m_characterShowInfo;

	private CharacterSelectChgType m_selectChgType;

	private EquipSeparatorType m_equipSeparatorType;

	private int m_curEquipt3cSkill;

	private int m_maxInnerPoint;

	private GameObjectPool<CharacterSkillItemUIController> m_detailItemPool = new GameObjectPool<CharacterSkillItemUIController>();

	private GameObjectPool<CharacterSkillItemUIController> m_hasSkillItemPool = new GameObjectPool<CharacterSkillItemUIController>();

	private GameObjectPoolIns m_pointPoolIns = new GameObjectPoolIns();

	private CharacterSkillItemUIController m_curSkillItemCtrl;

	private CommonSkillDescUIControllder m_skillDescCtrl;

	private bool m_isPlayShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Detail/CarrySkillGroup/BGImages/CostBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costBGGroup;

	[AutoBind("./Detail/CarrySkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./Detail/CarrySkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listScrollRect;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView/Viewport/PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_listScrollPointContent;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView/Viewport/PointGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollPointItem;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView/Viewport/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollContentTra;

	[AutoBind("./Detail/SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_skillDescDummy;

	[AutoBind("./Detail/HaveSkillGroup/LevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<int, int, bool, bool, string> EventOnHeroSkillsSelect;

	public void UpdateCharacterView(CharacterShowInfo p1, CharacterSelectChgType p2 = CharacterSelectChgType.Change, string p3 = null, EquipSeparatorType p4 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		m_characterShowInfo = p1;
		m_selectChgType = p2;
		m_userId = p3;
		m_equipSeparatorType = p4;
		if (m_characterShowInfo == null || m_characterShowInfo.m_info == null)
		{
			Debug.LogError("in CharacterSelectSkillUIController, m_characterShowInfo is null !");
			return;
		}
		m_allSkills.Clear();
		m_passitiveSkill.Clear();
		UpdateActorSkillList();
		if (!m_isPlayShow)
		{
			m_panelState.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		m_isPlayShow = true;
		m_curSkillItemCtrl = null;
		m_curEquipt3cSkill = 0;
		m_skillDescCtrl.gameObject.SetActive(value: false);
		UpdateSkillGroup();
		UpdateSkillList();
		UpdatePointImage();
		UpdateSkillCost();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_detailItemPool.Setup(asset, m_scrollContentTra.gameObject);
		m_hasSkillItemPool.Setup(asset, m_skillGroup.gameObject);
		SetButtonClickListener("m_quitBtn", OnQuitCb);
		SetButtonClickListener("m_confirmBtn", OnQuitCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
		gameObject.transform.SetParent(m_skillDescDummy.transform, worldPositionStays: false);
		m_skillDescCtrl.SetActiveSafely(p2: false);
		m_skillDescCtrl.EventOnClose += CloseSkillDesc;
		m_skillDescCtrl.EventOnEquiptOrRemoveSkill += OnEquiptOrPutoffCb;
		m_pointPoolIns.Setup(m_listScrollPointItem, m_listScrollPointContent.gameObject);
		m_listScrollPointContent.SetActiveSafely(p2: true);
		m_listScrollRect.onValueChanged.AddListener((Vector2 p1) =>
		{
			RectTransform component = m_listScrollPointContent.GetComponent<RectTransform>();
			RectTransform component2 = m_scrollContentTra.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
	}

	private void UpdateSkillGroup()
	{
		StaticActor info = m_characterShowInfo.m_info;
		m_hasSkillItemPool.Deactive();
		foreach (int item in info._0024giC())
		{
			CharacterSkillItemUIController characterSkillItemUIController = m_hasSkillItemPool.Allocate(out var p);
			characterSkillItemUIController.ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, p4: true, p5: false, UISkillStatus.Unknow, info);
			if (p)
			{
				characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			}
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				m_curEquipt3cSkill = item;
			}
		}
		foreach (int item2 in info._0024JiC())
		{
			CharacterSkillItemUIController characterSkillItemUIController2 = m_hasSkillItemPool.Allocate(out var p2);
			characterSkillItemUIController2.ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill, SkillStatus.Learned, p4: true, p5: false, UISkillStatus.Unknow, info);
			if (p2)
			{
				characterSkillItemUIController2.EventOnSkillItemClick += OnSkillItemClick;
			}
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item2))
			{
				m_curEquipt3cSkill = item2;
			}
		}
		int num = 3 - info._0024giC().Count();
		num -= info._0024JiC().Count();
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			CharacterSkillItemUIController characterSkillItemUIController3 = m_hasSkillItemPool.Allocate(out var p3);
			characterSkillItemUIController3.ShowSkillItemInfo(0, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, p4: true, p5: false, UISkillStatus.Unknow, info);
			if (p3)
			{
				characterSkillItemUIController3.EventOnSkillItemClick += OnSkillItemClick;
			}
		}
	}

	private void UpdateSkillList()
	{
		m_detailItemPool.Deactive();
		StaticActor info = m_characterShowInfo.m_info;
		m_allKindSkillIds.Clear();
		m_allKindSkillIds.AddRange(m_allSkills);
		m_allKindSkillIds.AddRange(m_passitiveSkill);
		if (m_selectChgType == CharacterSelectChgType.FengShen || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			m_allKindSkillIds.Sort(SortAllKindSkillFengShen);
		}
		else
		{
			m_allKindSkillIds.Sort(SortAllKindSkillNormal);
		}
		List<int> list = info._0024giC().ToList();
		List<int> list2 = info._0024JiC().ToList();
		for (int i = 0; i < m_allKindSkillIds.Count; i++)
		{
			int num = m_allKindSkillIds.get_Item(i);
			bool flag = m_allSkills.Contains(num);
			ShowItemSkill(num, flag ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, flag ? list : list2);
		}
		ShowLeftBg();
	}

	private int SortAllKindSkillNormal(int p1, int p2)
	{
		bool flag = m_allSkills.Contains(p1);
		bool flag2 = m_allSkills.Contains(p2);
		bool flag3 = false;
		if (flag)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			flag3 = configDataSkillInfo != null && configDataSkillInfo.SkillPointsCost == 3;
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			flag3 = configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.SkillPointsCost == 3;
		}
		bool flag4 = false;
		if (flag2)
		{
			ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
			flag4 = configDataSkillInfo2 != null && configDataSkillInfo2.SkillPointsCost == 3;
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
			flag4 = configDataPassiveSkillInfo2 != null && configDataPassiveSkillInfo2.SkillPointsCost == 3;
		}
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return p1 - p2;
	}

	private int SortAllKindSkillFengShen(int p1, int p2)
	{
		bool flag = FengShenGameUtil.IsSkillUnlock(p1, m_characterShowInfo.m_info._0024IJC());
		bool flag2 = FengShenGameUtil.IsSkillUnlock(p2, m_characterShowInfo.m_info._0024IJC());
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		if (!flag)
		{
			int skillUnlockLevel = FengShenGameUtil.GetSkillUnlockLevel(p1, m_characterShowInfo.m_info._0024IJC());
			int skillUnlockLevel2 = FengShenGameUtil.GetSkillUnlockLevel(p2, m_characterShowInfo.m_info._0024IJC());
			return skillUnlockLevel - skillUnlockLevel2;
		}
		return SortAllKindSkillNormal(p1, p2);
	}

	private void ShowItemSkill(int p1, SkillTypeEnum p2, List<int> p3)
	{
		StaticActor info = m_characterShowInfo.m_info;
		CharacterSkillItemUIController characterSkillItemUIController = m_detailItemPool.Allocate(out var p4);
		bool flag = IsSkillCantEquip(p2 == SkillTypeEnum.PositiveSkill, p1);
		bool flag2 = p3.Contains(p1);
		SkillStatus p5 = ((!(flag | flag2)) ? SkillStatus.Unlocked : SkillStatus.Learned);
		UISkillStatus p6 = UISkillStatus.Unknow;
		if ((m_selectChgType == CharacterSelectChgType.FengShenPreview || m_selectChgType == CharacterSelectChgType.FengShen) && !FengShenGameUtil.IsSkillUnlock(p1, info._0024IJC()))
		{
			characterSkillItemUIController.SetUnlockCondtion(string.Format(StringTableId.StringTableId_SoulPropUnLock.GetString(), FengShenGameUtil.GetSkillUnlockLevel(p1, info._0024IJC())));
			p6 = UISkillStatus.LockCondition;
		}
		characterSkillItemUIController.ShowSkillItemInfo(p1, p2, p5, p4: true, p5: false, p6, info);
		characterSkillItemUIController.SetCheckImgActive(flag2);
		characterSkillItemUIController.SetCostGroupActive(p1: true);
		if (p4)
		{
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
	}

	private void UpdateActorSkillList()
	{
		if (m_allSkills.Count != 0 && m_passitiveSkill.Count != 0)
		{
			return;
		}
		StaticActor info = m_characterShowInfo.m_info;
		if (info == null)
		{
			return;
		}
		m_maxInnerPoint = info._0024NiC();
		if (m_selectChgType == CharacterSelectChgType.YunShan)
		{
			ConfigDataYunShanCharSkillInfo.GetCharSkills(info._0024IJC(), info._0024WgC(), ref m_allSkills, ref m_passitiveSkill);
			return;
		}
		if (m_selectChgType == CharacterSelectChgType.FengShen || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			FengShenGameUtil.GetAllSkillIds(p1: true, info._0024IJC(), ref m_allSkills);
			FengShenGameUtil.GetAllSkillIds(p1: false, info._0024IJC(), ref m_passitiveSkill);
			return;
		}
		m_allSkills = info._0024IiC().ToList();
		m_passitiveSkill = info._0024MiC().ToList();
		if (m_equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorWrapper.GetCustomSkillInfo(info, ref m_allSkills, ref m_passitiveSkill, ref m_maxInnerPoint);
		}
	}

	private void ShowLeftBg()
	{
		StaticActor info = m_characterShowInfo.m_info;
		int num = Enumerable.Count(m_allSkills) + Enumerable.Count(m_passitiveSkill);
		int num2 = ((num < 9) ? 9 : num);
		int num3 = num2 % 3;
		int num4 = num2 / 3;
		int num5 = ((num3 == 0) ? (num4 * 3) : ((num4 + 1) * 3)) - num;
		if (num5 <= 0)
		{
			return;
		}
		for (int i = 0; i < num5; i++)
		{
			CharacterSkillItemUIController characterSkillItemUIController = m_detailItemPool.Allocate(out var p);
			characterSkillItemUIController.ShowSkillItemInfo(0, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, p4: false, p5: false, UISkillStatus.Unknow, info);
			if (p)
			{
				characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			}
		}
	}

	private bool IsSkillCantEquip(bool p1, int p2)
	{
		StaticActor info = m_characterShowInfo.m_info;
		int p3 = 0;
		bool flag = false;
		flag = ((m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow) ? (!info._0024oiC(p1, p2, out p3)) : (!EquipSeparatorWrapper.CheckSkillConflict(info, p2, p1, out p3)));
		if (m_selectChgType == CharacterSelectChgType.FengShen)
		{
			flag &= FengShenGameUtil.IsSkillUnlock(p2, m_characterShowInfo.m_info._0024IJC());
		}
		return flag;
	}

	private bool IsSkilllockCondition(bool p1, int p2)
	{
		_ = m_characterShowInfo.m_info;
		bool result = false;
		if (m_selectChgType == CharacterSelectChgType.FengShen)
		{
			result = !FengShenGameUtil.IsSkillUnlock(p2, m_characterShowInfo.m_info._0024IJC());
		}
		return result;
	}

	private void UpdatePointImage()
	{
		m_pointPoolIns.Deactive();
		int num = ((Enumerable.Count(m_allSkills) + Enumerable.Count(m_passitiveSkill) <= 9) ? 12 : 15);
		for (int i = 0; i < num; i++)
		{
			m_pointPoolIns.Allocate(out var _);
		}
	}

	private void UpdateSkillCost()
	{
		int p = CalcTotalCostFromSkillList();
		UIUtility.SetGameObjectChildrenActive(m_costGroup.gameObject, p);
		UIUtility.SetGameObjectChildrenActive(m_costBGGroup.gameObject, m_maxInnerPoint);
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl(GameObject p1)
	{
		CharacterSkillItemUIController characterSkillItemUIController = p1.GetComponent<CharacterSkillItemUIController>();
		if (characterSkillItemUIController == null)
		{
			characterSkillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p1);
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void OnSkillItemClick(CharacterSkillItemUIController p1, IStaticActor p2)
	{
		if (!(m_skillDescCtrl == null) && p1.SkillId > 0)
		{
			if (m_curSkillItemCtrl != null)
			{
				m_curSkillItemCtrl.SetSelectActive(p1: false);
				m_curSkillItemCtrl.SetCostGroupActive(p1: true);
			}
			p1.SetSelectActive(p1: true);
			p1.SetCostGroupActive(p1: true);
			m_curSkillItemCtrl = p1;
			m_skillDescCtrl.ShowSkillDesc(p1.SkillId, p1.SkillType);
			bool p3 = IsInSelect(p1.SkillId, p1.SkillType);
			bool flag = true;
			switch (m_selectChgType)
			{
			case CharacterSelectChgType.FengShenPreview:
				flag = false;
				break;
			case CharacterSelectChgType.FengShen:
				flag = !IsSkilllockCondition(p1.SkillType == SkillTypeEnum.PositiveSkill, p1.SkillId);
				break;
			}
			if (flag)
			{
				m_skillDescCtrl.ShowEquiptBtnGroup(p3);
			}
		}
	}

	private void CloseSkillDesc()
	{
		m_skillDescCtrl.SetActiveSafely(p2: false);
	}

	private void OnQuitCb(UIControllerBase p1)
	{
		m_isPlayShow = false;
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnEquiptOrPutoffCb()
	{
		if (m_curSkillItemCtrl == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChooseOneShill);
			return;
		}
		int p = m_characterShowInfo.m_info._0024IJC();
		int skillId = m_curSkillItemCtrl.SkillId;
		SkillTypeEnum skillType = m_curSkillItemCtrl.SkillType;
		bool flag = IsInSelect(skillId, skillType);
		OnSkillSelect(p, skillId, skillType, !flag);
	}

	private bool CanSelectSkill(int p1, SkillTypeEnum p2, bool p3)
	{
		if (m_selectChgType == CharacterSelectChgType.YunShan)
		{
			return true;
		}
		if (m_selectChgType == CharacterSelectChgType.FengShen || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			return true;
		}
		StaticActorSourceFromType staticActorSourceFromType = m_characterShowInfo.m_info._0024qMD();
		bool flag = staticActorSourceFromType == StaticActorSourceFromType.BotGameAid || staticActorSourceFromType == StaticActorSourceFromType.FriendAid;
		int p4;
		if (m_equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow && !flag)
		{
			bool flag2 = EquipSeparatorWrapper.CanSelectSkill(m_characterShowInfo.m_info, p1, p2 == SkillTypeEnum.PositiveSkill, p3, out p4);
			if (!flag2)
			{
				CommonUtility.ShowErrorCodeStringInfo(p4);
			}
			return flag2;
		}
		if (p3 && !m_characterShowInfo.m_info._0024Ond(p2 == SkillTypeEnum.PositiveSkill, p1, out p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return false;
		}
		return true;
	}

	private void OnSkillSelect(int p1, int p2, SkillTypeEnum p3, bool p4)
	{
		if (!CanSelectSkill(p2, p3, p4))
		{
			return;
		}
		if (m_selectChgType == CharacterSelectChgType.ByYourSelf || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			if (EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(p1, p2, p3 == SkillTypeEnum.PositiveSkill, p4, m_userId);
			}
			return;
		}
		bool flag = p3 == SkillTypeEnum.PositiveSkill;
		if (p4)
		{
			switch (m_selectChgType)
			{
			case CharacterSelectChgType.Mercenary:
				StartMercenaryEquipSkillReqNetTask(p1, p2, flag);
				return;
			case CharacterSelectChgType.YunShan:
				StartYunShanEquipSkillReqNetTask(p1, p2, flag);
				return;
			case CharacterSelectChgType.Pvp:
				StartPvpEquipSkillReqNetTask(p1, p2, flag, p4: false);
				return;
			case CharacterSelectChgType.PvpBattle:
				StartPvpEquipSkillReqNetTask(p1, p2, flag, p4: true);
				return;
			case CharacterSelectChgType.SBSect:
				StartSBSectEquipSkillReqNetTask(p1, p2, flag, p4: false);
				return;
			case CharacterSelectChgType.SBSectBattle:
				StartSBSectEquipSkillReqNetTask(p1, p2, flag, p4: true);
				return;
			case CharacterSelectChgType.EquipSeparator:
				StartEquipSeparatorEquipSkillReqNetTask(m_equipSeparatorType, p1, p2, flag, p5: true);
				return;
			case CharacterSelectChgType.FengShen:
				StartFengShenEquipSkillReqNetTask(p1, p2, flag);
				return;
			}
			if (flag)
			{
				StartEquipActiveSkillNetTask(p1, p2);
			}
			else
			{
				StartEquipPassiveSkillNetTask(p1, p2);
			}
			return;
		}
		switch (m_selectChgType)
		{
		case CharacterSelectChgType.Mercenary:
			StartMercenaryUnequipSkillReqNetTask(p1, p2, flag);
			return;
		case CharacterSelectChgType.YunShan:
			StartYunShanUnequipSkillReqNetTask(p1, p2, flag);
			return;
		case CharacterSelectChgType.Pvp:
			StartPvpUnEquipSkillReqNetTask(p1, p2, flag, p4: false);
			return;
		case CharacterSelectChgType.PvpBattle:
			StartPvpUnEquipSkillReqNetTask(p1, p2, flag, p4: true);
			return;
		case CharacterSelectChgType.SBSect:
			StartSBSectUnEquipSkillReqNetTask(p1, p2, flag, p4: false);
			return;
		case CharacterSelectChgType.SBSectBattle:
			StartSBSectUnEquipSkillReqNetTask(p1, p2, flag, p4: true);
			return;
		case CharacterSelectChgType.EquipSeparator:
			StartEquipSeparatorEquipSkillReqNetTask(m_equipSeparatorType, p1, p2, flag, p5: false);
			return;
		case CharacterSelectChgType.FengShen:
			StartFengShenUnequipSkillReqNetTask(p1, p2, flag);
			return;
		}
		if (flag)
		{
			StartUnequipActiveSkillNetTask(p1, p2);
		}
		else
		{
			StartUnequipPassiveSkillNetTask(p1, p2);
		}
	}

	private void StartEquipActiveSkillNetTask(int p1, int p2)
	{
		EquipActiveSkillNetTask equipActiveSkillNetTask = new EquipActiveSkillNetTask(p1, p2);
		equipActiveSkillNetTask.EventOnStop += (Task task) =>
		{
			EquipActiveSkillNetTask equipActiveSkillNetTask2 = task as EquipActiveSkillNetTask;
			if (equipActiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(p1, p2, arg3: true, arg4: true, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(equipActiveSkillNetTask2.Result);
			}
		};
		equipActiveSkillNetTask.Start();
	}

	private void StartUnequipActiveSkillNetTask(int p1, int p2)
	{
		UnequipActiveSkillNetTask unequipActiveSkillNetTask = new UnequipActiveSkillNetTask(p1, p2);
		unequipActiveSkillNetTask.EventOnStop += (Task task) =>
		{
			UnequipActiveSkillNetTask unequipActiveSkillNetTask2 = task as UnequipActiveSkillNetTask;
			if (unequipActiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(p1, p2, arg3: true, arg4: false, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(unequipActiveSkillNetTask2.Result);
			}
		};
		unequipActiveSkillNetTask.Start();
	}

	private void StartEquipPassiveSkillNetTask(int p1, int p2)
	{
		EuqipPassiveSkillNetTask euqipPassiveSkillNetTask = new EuqipPassiveSkillNetTask(p1, p2);
		euqipPassiveSkillNetTask.EventOnStop += (Task task) =>
		{
			EuqipPassiveSkillNetTask euqipPassiveSkillNetTask2 = task as EuqipPassiveSkillNetTask;
			if (euqipPassiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(p1, p2, arg3: false, arg4: true, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(euqipPassiveSkillNetTask2.Result);
			}
		};
		euqipPassiveSkillNetTask.Start();
	}

	private void StartUnequipPassiveSkillNetTask(int p1, int p2)
	{
		UnequipPassiveSkillNetTask unequipPassiveSkillNetTask = new UnequipPassiveSkillNetTask(p1, p2);
		unequipPassiveSkillNetTask.EventOnStop += (Task task) =>
		{
			UnequipPassiveSkillNetTask unequipPassiveSkillNetTask2 = task as UnequipPassiveSkillNetTask;
			if (unequipPassiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(p1, p2, arg3: false, arg4: false, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(unequipPassiveSkillNetTask2.Result);
			}
		};
		unequipPassiveSkillNetTask.Start();
	}

	private void StartMercenaryEquipSkillReqNetTask(int p1, int p2, bool p3)
	{
		new PeakArenaMercenaryEquipSkillReqNetTask(p1, p2, p3).Send((PeakArenaMercenaryEquipSkillReqNetTask peakArenaMercenaryEquipSkillReqNetTask) =>
		{
			if (peakArenaMercenaryEquipSkillReqNetTask.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(peakArenaMercenaryEquipSkillReqNetTask.charId, peakArenaMercenaryEquipSkillReqNetTask.skillId, peakArenaMercenaryEquipSkillReqNetTask.isActiveSkill, arg4: true, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaMercenaryEquipSkillReqNetTask.Result);
			}
		});
	}

	private void StartMercenaryUnequipSkillReqNetTask(int p1, int p2, bool p3)
	{
		new PeakArenaMercenaryUnequipSkillReqNetTask(p1, p2, p3).Send((PeakArenaMercenaryUnequipSkillReqNetTask peakArenaMercenaryUnequipSkillReqNetTask) =>
		{
			if (peakArenaMercenaryUnequipSkillReqNetTask.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(peakArenaMercenaryUnequipSkillReqNetTask.charId, peakArenaMercenaryUnequipSkillReqNetTask.skillId, peakArenaMercenaryUnequipSkillReqNetTask.isActiveSkill, arg4: false, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaMercenaryUnequipSkillReqNetTask.Result);
			}
		});
	}

	private void StartYunShanEquipSkillReqNetTask(int p1, int p2, bool p3)
	{
		new YunShanEquipSkillReqNetTask(YunShanBigMapUIUtil.GetCurActivityEntryId(), p1, p2, p3).Send((YunShanEquipSkillReqNetTask yunShanEquipSkillReqNetTask) =>
		{
			if (yunShanEquipSkillReqNetTask.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(yunShanEquipSkillReqNetTask.charId, yunShanEquipSkillReqNetTask.skillId, yunShanEquipSkillReqNetTask.isActiveSkill, arg4: true, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(yunShanEquipSkillReqNetTask.Result);
			}
		});
	}

	private void StartYunShanUnequipSkillReqNetTask(int p1, int p2, bool p3)
	{
		new YunShanUnequipSkillReqNetTask(YunShanBigMapUIUtil.GetCurActivityEntryId(), p1, p2, p3).Send((YunShanUnequipSkillReqNetTask yunShanUnequipSkillReqNetTask) =>
		{
			if (yunShanUnequipSkillReqNetTask.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(yunShanUnequipSkillReqNetTask.charId, yunShanUnequipSkillReqNetTask.skillId, yunShanUnequipSkillReqNetTask.isActiveSkill, arg4: false, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(yunShanUnequipSkillReqNetTask.Result);
			}
		});
	}

	private void StartPvpEquipSkillReqNetTask(int p1, int p2, bool p3, bool p4)
	{
		if (!GameStaticVar.gamePlayer._0024gQD())
		{
			if (p3)
			{
				StartEquipActiveSkillNetTask(p1, p2);
			}
			else
			{
				StartEquipPassiveSkillNetTask(p1, p2);
			}
			return;
		}
		new CustomizedCharEquipSkillReqNetTask(p1, p2, p3, p4).Send((CustomizedCharEquipSkillReqNetTask customizedCharEquipSkillReqNetTask) =>
		{
			if (customizedCharEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(customizedCharEquipSkillReqNetTask.charId, customizedCharEquipSkillReqNetTask.skillId, customizedCharEquipSkillReqNetTask.isActiveSkill, arg4: true, m_userId);
			}
		});
	}

	private void StartPvpUnEquipSkillReqNetTask(int p1, int p2, bool p3, bool p4)
	{
		if (!GameStaticVar.gamePlayer._0024gQD())
		{
			if (p3)
			{
				StartUnequipActiveSkillNetTask(p1, p2);
			}
			else
			{
				StartUnequipPassiveSkillNetTask(p1, p2);
			}
			return;
		}
		new CustomizedCharUnEquipSkillReqNetTask(p1, p2, p3, p4).Send((CustomizedCharUnEquipSkillReqNetTask customizedCharUnEquipSkillReqNetTask) =>
		{
			if (customizedCharUnEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(customizedCharUnEquipSkillReqNetTask.charId, customizedCharUnEquipSkillReqNetTask.skillId, customizedCharUnEquipSkillReqNetTask.isActiveSkill, arg4: false, m_userId);
			}
		});
	}

	private void StartSBSectEquipSkillReqNetTask(int p1, int p2, bool p3, bool p4)
	{
		new SBSectCharEquipSkillReqNetTask(p1, p2, p3, p4).Send((SBSectCharEquipSkillReqNetTask sBSectCharEquipSkillReqNetTask) =>
		{
			if (sBSectCharEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(sBSectCharEquipSkillReqNetTask.charId, sBSectCharEquipSkillReqNetTask.skillId, sBSectCharEquipSkillReqNetTask.isActiveSkill, arg4: true, m_userId);
			}
		});
	}

	private void StartSBSectUnEquipSkillReqNetTask(int p1, int p2, bool p3, bool p4)
	{
		new SBSectCharUnEquipSkillReqNetTask(p1, p2, p3, p4).Send((SBSectCharUnEquipSkillReqNetTask sBSectCharUnEquipSkillReqNetTask) =>
		{
			if (sBSectCharUnEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(sBSectCharUnEquipSkillReqNetTask.charId, sBSectCharUnEquipSkillReqNetTask.skillId, sBSectCharUnEquipSkillReqNetTask.isActiveSkill, arg4: false, m_userId);
			}
		});
	}

	private void StartEquipSeparatorEquipSkillReqNetTask(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5)
	{
		new EquipSeparatorEquipSkillReqNetTask(p1, p2, p3, p4, p5).Send((EquipSeparatorEquipSkillReqNetTask equipSeparatorEquipSkillReqNetTask) =>
		{
			if (equipSeparatorEquipSkillReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(p2);
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(equipSeparatorEquipSkillReqNetTask.m_charId, equipSeparatorEquipSkillReqNetTask.m_skillId, equipSeparatorEquipSkillReqNetTask.m_isPositiveSkill, equipSeparatorEquipSkillReqNetTask.m_isEquip, m_userId);
				}
			}
		});
	}

	private void StartFengShenEquipSkillReqNetTask(int p1, int p2, bool p3)
	{
		new FengShenEquipSkillReqNetTask(p1, p2, p3).Send((FengShenEquipSkillReqNetTask fengShenEquipSkillReqNetTask) =>
		{
			if (fengShenEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(fengShenEquipSkillReqNetTask.m_charId, fengShenEquipSkillReqNetTask.m_skillId, fengShenEquipSkillReqNetTask.m_isPositiveSkill, arg4: true, m_userId);
			}
		});
	}

	private void StartFengShenUnequipSkillReqNetTask(int p1, int p2, bool p3)
	{
		new FengShenUnequipSkillReqNetTask(p1, p2, p3).Send((FengShenUnequipSkillReqNetTask fengShenUnequipSkillReqNetTask) =>
		{
			if (fengShenUnequipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(fengShenUnequipSkillReqNetTask.m_charId, fengShenUnequipSkillReqNetTask.m_skillId, fengShenUnequipSkillReqNetTask.m_isPositiveSkill, arg4: false, m_userId);
			}
		});
	}

	private bool IsInSelect(int p1, SkillTypeEnum p2)
	{
		StaticActor info = m_characterShowInfo.m_info;
		bool result = false;
		switch (p2)
		{
		case SkillTypeEnum.PassiveSkill:
			result = info._0024JiC().Contains(p1);
			break;
		case SkillTypeEnum.PositiveSkill:
			result = info._0024giC().Contains(p1);
			break;
		}
		return result;
	}

	private int CalcTotalCostFromSkillList()
	{
		int num = 0;
		StaticActor info = m_characterShowInfo.m_info;
		foreach (int item in info._0024giC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			num += configDataSkillInfo.SkillPointsCost;
		}
		foreach (int item2 in info._0024JiC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			num += configDataPassiveSkillInfo.SkillPointsCost;
		}
		return num;
	}
}
