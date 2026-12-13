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

	public void UpdateCharacterView(CharacterShowInfo _1, CharacterSelectChgType _1 = CharacterSelectChgType.Change, string _1 = null, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		m_characterShowInfo = _1;
		m_selectChgType = _1;
		m_userId = _1;
		m_equipSeparatorType = _1;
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
			m_panelState.SetToUIStateExtra("Show", false, false);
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
		m_skillDescCtrl.SetActiveSafely(_1: false);
		m_skillDescCtrl.EventOnClose += CloseSkillDesc;
		m_skillDescCtrl.EventOnEquiptOrRemoveSkill += OnEquiptOrPutoffCb;
		m_pointPoolIns.Setup(m_listScrollPointItem, m_listScrollPointContent.gameObject);
		m_listScrollPointContent.SetActiveSafely(_1: true);
		m_listScrollRect.onValueChanged.AddListener(delegate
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
		foreach (int item in info._0024OCC())
		{
			CharacterSkillItemUIController characterSkillItemUIController = m_hasSkillItemPool.Allocate(out var );
			characterSkillItemUIController.ShowSkillItemInfo(item, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, info);
			if ()
			{
				characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			}
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				m_curEquipt3cSkill = item;
			}
		}
		foreach (int item2 in info._0024sCC())
		{
			CharacterSkillItemUIController characterSkillItemUIController2 = m_hasSkillItemPool.Allocate(out var _2);
			characterSkillItemUIController2.ShowSkillItemInfo(item2, SkillTypeEnum.PassiveSkill, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, info);
			if (_2)
			{
				characterSkillItemUIController2.EventOnSkillItemClick += OnSkillItemClick;
			}
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item2))
			{
				m_curEquipt3cSkill = item2;
			}
		}
		int num = 3 - info._0024OCC().Count();
		num -= info._0024sCC().Count();
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			CharacterSkillItemUIController characterSkillItemUIController3 = m_hasSkillItemPool.Allocate(out var _3);
			characterSkillItemUIController3.ShowSkillItemInfo(0, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, info);
			if (_3)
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
		List<int> list = info._0024OCC().ToList();
		List<int> list2 = info._0024sCC().ToList();
		for (int i = 0; i < m_allKindSkillIds.Count; i++)
		{
			int num = m_allKindSkillIds.get_Item(i);
			bool flag = m_allSkills.Contains(num);
			ShowItemSkill(num, flag ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill, flag ? list : list2);
		}
		ShowLeftBg();
	}

	private int SortAllKindSkillNormal(int _1, int _1)
	{
		bool flag = m_allSkills.Contains(_1);
		bool flag2 = m_allSkills.Contains(_1);
		bool flag3 = false;
		if (flag)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			flag3 = configDataSkillInfo != null && configDataSkillInfo.SkillPointsCost == 3;
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			flag3 = configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.SkillPointsCost == 3;
		}
		bool flag4 = false;
		if (flag2)
		{
			ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			flag4 = configDataSkillInfo2 != null && configDataSkillInfo2.SkillPointsCost == 3;
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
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
		return _1 - _1;
	}

	private int SortAllKindSkillFengShen(int _1, int _1)
	{
		bool flag = FengShenGameUtil.IsSkillUnlock(_1, m_characterShowInfo.m_info._0024QeC());
		bool flag2 = FengShenGameUtil.IsSkillUnlock(_1, m_characterShowInfo.m_info._0024QeC());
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
			int skillUnlockLevel = FengShenGameUtil.GetSkillUnlockLevel(_1, m_characterShowInfo.m_info._0024QeC());
			int skillUnlockLevel2 = FengShenGameUtil.GetSkillUnlockLevel(_1, m_characterShowInfo.m_info._0024QeC());
			return skillUnlockLevel - skillUnlockLevel2;
		}
		return SortAllKindSkillNormal(_1, _1);
	}

	private void ShowItemSkill(int _1, SkillTypeEnum _1, List<int> _1)
	{
		StaticActor info = m_characterShowInfo.m_info;
		CharacterSkillItemUIController characterSkillItemUIController = m_detailItemPool.Allocate(out var _2);
		bool flag = IsSkillCantEquip(_1 == SkillTypeEnum.PositiveSkill, _1);
		bool flag2 = _1.Contains(_1);
		SkillStatus skillStatus = ((!(flag | flag2)) ? SkillStatus.Unlocked : SkillStatus.Learned);
		UISkillStatus uISkillStatus = UISkillStatus.Unknow;
		if ((m_selectChgType == CharacterSelectChgType.FengShenPreview || m_selectChgType == CharacterSelectChgType.FengShen) && !FengShenGameUtil.IsSkillUnlock(_1, info._0024QeC()))
		{
			characterSkillItemUIController.SetUnlockCondtion(string.Format(StringTableId.StringTableId_SoulPropUnLock.GetString(), FengShenGameUtil.GetSkillUnlockLevel(_1, info._0024QeC())));
			uISkillStatus = UISkillStatus.LockCondition;
		}
		characterSkillItemUIController.ShowSkillItemInfo(_1, _1, skillStatus, _1: true, _1: false, uISkillStatus, info);
		characterSkillItemUIController.SetCheckImgActive(flag2);
		characterSkillItemUIController.SetCostGroupActive(_1: true);
		if (_2)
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
		m_maxInnerPoint = info._0024wCC();
		if (m_selectChgType == CharacterSelectChgType.YunShan)
		{
			ConfigDataYunShanCharSkillInfo.GetCharSkills(info._0024QeC(), info._0024fbC(), ref m_allSkills, ref m_passitiveSkill);
			return;
		}
		if (m_selectChgType == CharacterSelectChgType.FengShen || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			FengShenGameUtil.GetAllSkillIds(_1: true, info._0024QeC(), ref m_allSkills);
			FengShenGameUtil.GetAllSkillIds(_1: false, info._0024QeC(), ref m_passitiveSkill);
			return;
		}
		m_allSkills = info._0024rCC().ToList();
		m_passitiveSkill = info._0024vCC().ToList();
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
			CharacterSkillItemUIController characterSkillItemUIController = m_detailItemPool.Allocate(out var );
			characterSkillItemUIController.ShowSkillItemInfo(0, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, _1: false, _1: false, UISkillStatus.Unknow, info);
			if ()
			{
				characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			}
		}
	}

	private bool IsSkillCantEquip(bool _1, int _1)
	{
		StaticActor info = m_characterShowInfo.m_info;
		int _2 = 0;
		bool flag = false;
		flag = ((m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow) ? (!info._0024WCC(_1, _1, out _2)) : (!EquipSeparatorWrapper.CheckSkillConflict(info, _1, _1, out _2)));
		if (m_selectChgType == CharacterSelectChgType.FengShen)
		{
			flag &= FengShenGameUtil.IsSkillUnlock(_1, m_characterShowInfo.m_info._0024QeC());
		}
		return flag;
	}

	private bool IsSkilllockCondition(bool _1, int _1)
	{
		_ = m_characterShowInfo.m_info;
		bool result = false;
		if (m_selectChgType == CharacterSelectChgType.FengShen)
		{
			result = !FengShenGameUtil.IsSkillUnlock(_1, m_characterShowInfo.m_info._0024QeC());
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
		int num = CalcTotalCostFromSkillList();
		UIUtility.SetGameObjectChildrenActive(m_costGroup.gameObject, num);
		UIUtility.SetGameObjectChildrenActive(m_costBGGroup.gameObject, m_maxInnerPoint);
	}

	private CharacterSkillItemUIController CreateOrGetSkillItemCtrl(GameObject _1)
	{
		CharacterSkillItemUIController characterSkillItemUIController = _1.GetComponent<CharacterSkillItemUIController>();
		if (characterSkillItemUIController == null)
		{
			characterSkillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(_1);
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
		}
		return characterSkillItemUIController;
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (!(m_skillDescCtrl == null) && _1.SkillId > 0)
		{
			if (m_curSkillItemCtrl != null)
			{
				m_curSkillItemCtrl.SetSelectActive(_1: false);
				m_curSkillItemCtrl.SetCostGroupActive(_1: true);
			}
			_1.SetSelectActive(_1: true);
			_1.SetCostGroupActive(_1: true);
			m_curSkillItemCtrl = _1;
			m_skillDescCtrl.ShowSkillDesc(_1.SkillId, _1.SkillType);
			bool flag = IsInSelect(_1.SkillId, _1.SkillType);
			bool flag2 = true;
			switch (m_selectChgType)
			{
			case CharacterSelectChgType.FengShenPreview:
				flag2 = false;
				break;
			case CharacterSelectChgType.FengShen:
				flag2 = !IsSkilllockCondition(_1.SkillType == SkillTypeEnum.PositiveSkill, _1.SkillId);
				break;
			}
			if (flag2)
			{
				m_skillDescCtrl.ShowEquiptBtnGroup(flag);
			}
		}
	}

	private void CloseSkillDesc()
	{
		m_skillDescCtrl.SetActiveSafely(_1: false);
	}

	private void OnQuitCb(UIControllerBase _1)
	{
		m_isPlayShow = false;
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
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
		int num = m_characterShowInfo.m_info._0024QeC();
		int skillId = m_curSkillItemCtrl.SkillId;
		SkillTypeEnum skillType = m_curSkillItemCtrl.SkillType;
		bool flag = IsInSelect(skillId, skillType);
		OnSkillSelect(num, skillId, skillType, !flag);
	}

	private bool CanSelectSkill(int _1, SkillTypeEnum _1, bool _1)
	{
		if (m_selectChgType == CharacterSelectChgType.YunShan)
		{
			return true;
		}
		if (m_selectChgType == CharacterSelectChgType.FengShen || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			return true;
		}
		StaticActorSourceFromType staticActorSourceFromType = m_characterShowInfo.m_info._0024PGD();
		bool flag = staticActorSourceFromType == StaticActorSourceFromType.BotGameAid || staticActorSourceFromType == StaticActorSourceFromType.FriendAid;
		int _2;
		if (m_equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow && !flag)
		{
			bool flag2 = EquipSeparatorWrapper.CanSelectSkill(m_characterShowInfo.m_info, _1, _1 == SkillTypeEnum.PositiveSkill, _1, out _2);
			if (!flag2)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return flag2;
		}
		if (_1 && !m_characterShowInfo.m_info._0024kHd(_1 == SkillTypeEnum.PositiveSkill, _1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return false;
		}
		return true;
	}

	private void OnSkillSelect(int _1, int _1, SkillTypeEnum _1, bool _1)
	{
		if (!CanSelectSkill(_1, _1, _1))
		{
			return;
		}
		if (m_selectChgType == CharacterSelectChgType.ByYourSelf || m_selectChgType == CharacterSelectChgType.FengShenPreview)
		{
			if (EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(_1, _1, _1 == SkillTypeEnum.PositiveSkill, _1, m_userId);
			}
			return;
		}
		bool flag = _1 == SkillTypeEnum.PositiveSkill;
		if (_1)
		{
			switch (m_selectChgType)
			{
			case CharacterSelectChgType.Mercenary:
				StartMercenaryEquipSkillReqNetTask(_1, _1, flag);
				return;
			case CharacterSelectChgType.YunShan:
				StartYunShanEquipSkillReqNetTask(_1, _1, flag);
				return;
			case CharacterSelectChgType.Pvp:
				StartPvpEquipSkillReqNetTask(_1, _1, flag, _1: false);
				return;
			case CharacterSelectChgType.PvpBattle:
				StartPvpEquipSkillReqNetTask(_1, _1, flag, _1: true);
				return;
			case CharacterSelectChgType.SBSect:
				StartSBSectEquipSkillReqNetTask(_1, _1, flag, _1: false);
				return;
			case CharacterSelectChgType.SBSectBattle:
				StartSBSectEquipSkillReqNetTask(_1, _1, flag, _1: true);
				return;
			case CharacterSelectChgType.EquipSeparator:
				StartEquipSeparatorEquipSkillReqNetTask(m_equipSeparatorType, _1, _1, flag, _1: true);
				return;
			case CharacterSelectChgType.FengShen:
				StartFengShenEquipSkillReqNetTask(_1, _1, flag);
				return;
			}
			if (flag)
			{
				StartEquipActiveSkillNetTask(_1, _1);
			}
			else
			{
				StartEquipPassiveSkillNetTask(_1, _1);
			}
			return;
		}
		switch (m_selectChgType)
		{
		case CharacterSelectChgType.Mercenary:
			StartMercenaryUnequipSkillReqNetTask(_1, _1, flag);
			return;
		case CharacterSelectChgType.YunShan:
			StartYunShanUnequipSkillReqNetTask(_1, _1, flag);
			return;
		case CharacterSelectChgType.Pvp:
			StartPvpUnEquipSkillReqNetTask(_1, _1, flag, _1: false);
			return;
		case CharacterSelectChgType.PvpBattle:
			StartPvpUnEquipSkillReqNetTask(_1, _1, flag, _1: true);
			return;
		case CharacterSelectChgType.SBSect:
			StartSBSectUnEquipSkillReqNetTask(_1, _1, flag, _1: false);
			return;
		case CharacterSelectChgType.SBSectBattle:
			StartSBSectUnEquipSkillReqNetTask(_1, _1, flag, _1: true);
			return;
		case CharacterSelectChgType.EquipSeparator:
			StartEquipSeparatorEquipSkillReqNetTask(m_equipSeparatorType, _1, _1, flag, _1: false);
			return;
		case CharacterSelectChgType.FengShen:
			StartFengShenUnequipSkillReqNetTask(_1, _1, flag);
			return;
		}
		if (flag)
		{
			StartUnequipActiveSkillNetTask(_1, _1);
		}
		else
		{
			StartUnequipPassiveSkillNetTask(_1, _1);
		}
	}

	private void StartEquipActiveSkillNetTask(int _1, int _1)
	{
		EquipActiveSkillNetTask equipActiveSkillNetTask = new EquipActiveSkillNetTask(_1, _1);
		equipActiveSkillNetTask.EventOnStop += (Task task) =>
		{
			EquipActiveSkillNetTask equipActiveSkillNetTask2 = task as EquipActiveSkillNetTask;
			if (equipActiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(_1, _1, arg3: true, arg4: true, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(equipActiveSkillNetTask2.Result);
			}
		};
		equipActiveSkillNetTask.Start();
	}

	private void StartUnequipActiveSkillNetTask(int _1, int _1)
	{
		UnequipActiveSkillNetTask unequipActiveSkillNetTask = new UnequipActiveSkillNetTask(_1, _1);
		unequipActiveSkillNetTask.EventOnStop += (Task task) =>
		{
			UnequipActiveSkillNetTask unequipActiveSkillNetTask2 = task as UnequipActiveSkillNetTask;
			if (unequipActiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(_1, _1, arg3: true, arg4: false, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(unequipActiveSkillNetTask2.Result);
			}
		};
		unequipActiveSkillNetTask.Start();
	}

	private void StartEquipPassiveSkillNetTask(int _1, int _1)
	{
		EuqipPassiveSkillNetTask euqipPassiveSkillNetTask = new EuqipPassiveSkillNetTask(_1, _1);
		euqipPassiveSkillNetTask.EventOnStop += (Task task) =>
		{
			EuqipPassiveSkillNetTask euqipPassiveSkillNetTask2 = task as EuqipPassiveSkillNetTask;
			if (euqipPassiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(_1, _1, arg3: false, arg4: true, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(euqipPassiveSkillNetTask2.Result);
			}
		};
		euqipPassiveSkillNetTask.Start();
	}

	private void StartUnequipPassiveSkillNetTask(int _1, int _1)
	{
		UnequipPassiveSkillNetTask unequipPassiveSkillNetTask = new UnequipPassiveSkillNetTask(_1, _1);
		unequipPassiveSkillNetTask.EventOnStop += (Task task) =>
		{
			UnequipPassiveSkillNetTask unequipPassiveSkillNetTask2 = task as UnequipPassiveSkillNetTask;
			if (unequipPassiveSkillNetTask2.Result == 0)
			{
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(_1, _1, arg3: false, arg4: false, m_userId);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(unequipPassiveSkillNetTask2.Result);
			}
		};
		unequipPassiveSkillNetTask.Start();
	}

	private void StartMercenaryEquipSkillReqNetTask(int _1, int _1, bool _1)
	{
		new PeakArenaMercenaryEquipSkillReqNetTask(_1, _1, _1).Send((PeakArenaMercenaryEquipSkillReqNetTask peakArenaMercenaryEquipSkillReqNetTask) =>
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

	private void StartMercenaryUnequipSkillReqNetTask(int _1, int _1, bool _1)
	{
		new PeakArenaMercenaryUnequipSkillReqNetTask(_1, _1, _1).Send((PeakArenaMercenaryUnequipSkillReqNetTask peakArenaMercenaryUnequipSkillReqNetTask) =>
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

	private void StartYunShanEquipSkillReqNetTask(int _1, int _1, bool _1)
	{
		new YunShanEquipSkillReqNetTask(YunShanBigMapUIUtil.GetCurActivityEntryId(), _1, _1, _1).Send((YunShanEquipSkillReqNetTask yunShanEquipSkillReqNetTask) =>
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

	private void StartYunShanUnequipSkillReqNetTask(int _1, int _1, bool _1)
	{
		new YunShanUnequipSkillReqNetTask(YunShanBigMapUIUtil.GetCurActivityEntryId(), _1, _1, _1).Send((YunShanUnequipSkillReqNetTask yunShanUnequipSkillReqNetTask) =>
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

	private void StartPvpEquipSkillReqNetTask(int _1, int _1, bool _1, bool _1)
	{
		if (!GameStaticVar.gamePlayer._0024okD())
		{
			if (_1)
			{
				StartEquipActiveSkillNetTask(_1, _1);
			}
			else
			{
				StartEquipPassiveSkillNetTask(_1, _1);
			}
			return;
		}
		new CustomizedCharEquipSkillReqNetTask(_1, _1, _1, _1).Send((CustomizedCharEquipSkillReqNetTask customizedCharEquipSkillReqNetTask) =>
		{
			if (customizedCharEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(customizedCharEquipSkillReqNetTask.charId, customizedCharEquipSkillReqNetTask.skillId, customizedCharEquipSkillReqNetTask.isActiveSkill, arg4: true, m_userId);
			}
		});
	}

	private void StartPvpUnEquipSkillReqNetTask(int _1, int _1, bool _1, bool _1)
	{
		if (!GameStaticVar.gamePlayer._0024okD())
		{
			if (_1)
			{
				StartUnequipActiveSkillNetTask(_1, _1);
			}
			else
			{
				StartUnequipPassiveSkillNetTask(_1, _1);
			}
			return;
		}
		new CustomizedCharUnEquipSkillReqNetTask(_1, _1, _1, _1).Send((CustomizedCharUnEquipSkillReqNetTask customizedCharUnEquipSkillReqNetTask) =>
		{
			if (customizedCharUnEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(customizedCharUnEquipSkillReqNetTask.charId, customizedCharUnEquipSkillReqNetTask.skillId, customizedCharUnEquipSkillReqNetTask.isActiveSkill, arg4: false, m_userId);
			}
		});
	}

	private void StartSBSectEquipSkillReqNetTask(int _1, int _1, bool _1, bool _1)
	{
		new SBSectCharEquipSkillReqNetTask(_1, _1, _1, _1).Send((SBSectCharEquipSkillReqNetTask sBSectCharEquipSkillReqNetTask) =>
		{
			if (sBSectCharEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(sBSectCharEquipSkillReqNetTask.charId, sBSectCharEquipSkillReqNetTask.skillId, sBSectCharEquipSkillReqNetTask.isActiveSkill, arg4: true, m_userId);
			}
		});
	}

	private void StartSBSectUnEquipSkillReqNetTask(int _1, int _1, bool _1, bool _1)
	{
		new SBSectCharUnEquipSkillReqNetTask(_1, _1, _1, _1).Send((SBSectCharUnEquipSkillReqNetTask sBSectCharUnEquipSkillReqNetTask) =>
		{
			if (sBSectCharUnEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(sBSectCharUnEquipSkillReqNetTask.charId, sBSectCharUnEquipSkillReqNetTask.skillId, sBSectCharUnEquipSkillReqNetTask.isActiveSkill, arg4: false, m_userId);
			}
		});
	}

	private void StartEquipSeparatorEquipSkillReqNetTask(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		new EquipSeparatorEquipSkillReqNetTask(_1, _1, _1, _1, _1).Send((EquipSeparatorEquipSkillReqNetTask equipSeparatorEquipSkillReqNetTask) =>
		{
			if (equipSeparatorEquipSkillReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(_1);
				if (EventOnHeroSkillsSelect != null)
				{
					EventOnHeroSkillsSelect(equipSeparatorEquipSkillReqNetTask.m_charId, equipSeparatorEquipSkillReqNetTask.m_skillId, equipSeparatorEquipSkillReqNetTask.m_isPositiveSkill, equipSeparatorEquipSkillReqNetTask.m_isEquip, m_userId);
				}
			}
		});
	}

	private void StartFengShenEquipSkillReqNetTask(int _1, int _1, bool _1)
	{
		new FengShenEquipSkillReqNetTask(_1, _1, _1).Send((FengShenEquipSkillReqNetTask fengShenEquipSkillReqNetTask) =>
		{
			if (fengShenEquipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(fengShenEquipSkillReqNetTask.m_charId, fengShenEquipSkillReqNetTask.m_skillId, fengShenEquipSkillReqNetTask.m_isPositiveSkill, arg4: true, m_userId);
			}
		});
	}

	private void StartFengShenUnequipSkillReqNetTask(int _1, int _1, bool _1)
	{
		new FengShenUnequipSkillReqNetTask(_1, _1, _1).Send((FengShenUnequipSkillReqNetTask fengShenUnequipSkillReqNetTask) =>
		{
			if (fengShenUnequipSkillReqNetTask.Result == 0 && EventOnHeroSkillsSelect != null)
			{
				EventOnHeroSkillsSelect(fengShenUnequipSkillReqNetTask.m_charId, fengShenUnequipSkillReqNetTask.m_skillId, fengShenUnequipSkillReqNetTask.m_isPositiveSkill, arg4: false, m_userId);
			}
		});
	}

	private bool IsInSelect(int _1, SkillTypeEnum _1)
	{
		StaticActor info = m_characterShowInfo.m_info;
		bool result = false;
		switch (_1)
		{
		case SkillTypeEnum.PassiveSkill:
			result = info._0024sCC().Contains(_1);
			break;
		case SkillTypeEnum.PositiveSkill:
			result = info._0024OCC().Contains(_1);
			break;
		}
		return result;
	}

	private int CalcTotalCostFromSkillList()
	{
		int num = 0;
		StaticActor info = m_characterShowInfo.m_info;
		foreach (int item in info._0024OCC())
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			num += configDataSkillInfo.SkillPointsCost;
		}
		foreach (int item2 in info._0024sCC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			num += configDataPassiveSkillInfo.SkillPointsCost;
		}
		return num;
	}
}
