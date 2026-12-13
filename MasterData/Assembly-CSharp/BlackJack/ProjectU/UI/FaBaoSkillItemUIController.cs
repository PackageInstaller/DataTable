using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSkillItemUIController : UIControllerBase
{
	private bool m_clickInvokeFlag = true;

	private bool m_isUnLock;

	private bool m_isEmpty = true;

	private bool m_isExpand;

	private int m_currentUnLockFaBaoSlotCount = -1;

	private int m_currentTotalPowerEnergy = -1;

	private int m_currentFaBaoSkillEnergyCost = int.MaxValue;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_posChangeState;

	[AutoBind("./SkillParentRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillParentRoot;

	[AutoBind("./SkillParentRoot/AfterGlow", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_glow;

	[AutoBind("./SkillParentRoot/BretheLight", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_breatheLight;

	[AutoBind("./SkillParentRoot/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage;

	[AutoBind("./SkillParentRoot/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_iconImageUIState;

	[AutoBind("./SkillParentRoot/CDText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_cdText;

	[AutoBind("./NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_numUIState;

	[AutoBind("./NumGroup/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_numGroup;

	[AutoBind("./NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_powerCastText;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillButton;

	public ISkill FaBaoSkill { get; private set; }

	public BattleActorInfo ActorInfo { get; private set; }

	public IFaBaoActor FaBaoActor { get; private set; }

	public BattleActorFaBao BattleActorFaBao { get; private set; }

	private int FaBaoSkillCd
	{
		get
		{
			int val = 0;
			if (FaBaoSkill != null)
			{
				val = FaBaoSkill._0024BoC();
			}
			int val2 = 0;
			if (BattleStaticVar.hostTeam != null)
			{
				val2 = BattleStaticVar.hostTeam._0024UPC();
			}
			return Math.Max(val, val2);
		}
	}

	public event Action<BattleActorInfo, ISkill> EventOnSkillButtonClick;

	public event Action<IFaBaoActor, ISkill, BattleActorFaBao> EventOnSkillButtonLongPressBegin;

	public event Action EventOnSkillButtonLongPressEnd;

	protected override void OnBindFiledsCompleted()
	{
		SetButtonClickListener("m_skillButton", OnSkillButtonClick);
		SetButtonLongPressStartListener("m_skillButton", SkillButtonOnLongPressBegin);
		SetButtonLongPressEndListener("m_skillButton", SkillButtonOnLongPressEnd);
		m_iconImage.sprite = null;
	}

	public override void Clear()
	{
		base.Clear();
		EventOnSkillButtonClick = null;
		EventOnSkillButtonLongPressBegin = null;
		EventOnSkillButtonLongPressEnd = null;
		FaBaoSkill = null;
		ActorInfo = null;
		FaBaoActor = null;
		m_isUnLock = false;
		m_isEmpty = true;
		m_isExpand = false;
		m_currentUnLockFaBaoSlotCount = -1;
		m_currentTotalPowerEnergy = -1;
		m_currentFaBaoSkillEnergyCost = int.MaxValue;
	}

	public void UpdateBaseInfo(IFaBaoActor _1, bool _1, int _1)
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillItemUIController.UpdateBaseInfo");
		FaBaoActor = _1;
		m_isUnLock = _1;
		m_currentUnLockFaBaoSlotCount = _1;
		m_currentFaBaoSkillEnergyCost = int.MaxValue;
		gameObject.SetActiveSafely(m_isUnLock);
		m_isEmpty = true;
		if (!m_isUnLock)
		{
			return;
		}
		if (FaBaoActor != null)
		{
			m_isEmpty = false;
			ActorInfo = BattleActorInfoManager.Instance.GetFaBaoActorInfo(FaBaoActor._0024vjC());
			if (ActorInfo != null && ActorInfo.PositiveSkills.Count > 0)
			{
				FaBaoSkill = ActorInfo.PositiveSkills.get_Item(0).Skill;
			}
			_1._0024XjC(out var _2, out var _3);
			if (_3 != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(_2.Icon);
				int num = (m_currentFaBaoSkillEnergyCost = BattleHelper._0024ZUb(_3, _2, FaBaoCustomizeType.SkillConsume));
				m_powerCastText.text = num.ToString();
			}
		}
		m_iconImage.SetActiveSafely(!m_isEmpty);
	}

	public void UpdateBaseInfo(BattleActorFaBao _1, bool _1, int _1)
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillItemUIController.UpdateBaseInfo");
		BattleActorFaBao = _1;
		FaBaoActor = null;
		m_isUnLock = _1;
		m_currentUnLockFaBaoSlotCount = _1;
		m_currentFaBaoSkillEnergyCost = int.MaxValue;
		gameObject.SetActiveSafely(m_isUnLock);
		m_isEmpty = true;
		if (!m_isUnLock)
		{
			return;
		}
		if (BattleActorFaBao != null)
		{
			m_isEmpty = false;
			ActorInfo = BattleActorInfoManager.Instance.GetFaBaoActorInfo(BattleActorFaBao._0024Hj());
			if (ActorInfo != null && ActorInfo.PositiveSkills.Count > 0)
			{
				FaBaoSkill = ActorInfo.PositiveSkills.get_Item(0).Skill;
			}
			BattleActorFaBao._0024tAC()._0024XjC(out var _2, out var _3);
			if (_3 != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(_2.Icon);
				int num = (m_currentFaBaoSkillEnergyCost = BattleHelper._0024ZUb(_3, _2, FaBaoCustomizeType.SkillConsume));
				m_powerCastText.text = num.ToString();
			}
		}
		m_iconImage.SetActiveSafely(!m_isEmpty);
	}

	public void UpdateDynamicInfo(int _1)
	{
		m_currentTotalPowerEnergy = _1;
		if (FaBaoActor != null || BattleActorFaBao != null)
		{
			int faBaoSkillCd = FaBaoSkillCd;
			m_cdText.text = faBaoSkillCd.ToString();
			m_cdText.SetActiveSafely(faBaoSkillCd > 0);
			UpdateGreyState(!CanUseSkill(FaBaoSkill, out var _));
		}
		else
		{
			m_powerCastText.text = "";
			m_cdText.SetActiveSafely(_1: false);
		}
		m_skillParentRoot.SetToUIStateExtra(m_isEmpty ? "Empty" : "Normal");
		UpdateSkillActiveState();
	}

	public void ExpandOrShrinkUI(bool _1, bool _1, bool _1)
	{
		if (m_isUnLock)
		{
			m_isExpand = _1;
			m_cdText.SetActiveSafely(!m_isEmpty && FaBaoSkillCd > 0);
			m_numUIState.SetToUIStateExtra((m_isExpand && !m_isEmpty) ? "Show" : "Close", _1, _1);
			m_skillButton.SetActiveSafely(m_isExpand);
			switch (m_currentUnLockFaBaoSlotCount)
			{
			case 1:
				m_posChangeState.SetToUIStateExtra(_1 ? "1/1Expand" : "1/1Shrink", _1, _1);
				break;
			case 2:
				m_posChangeState.SetToUIStateExtra(_1 ? "1/2Expand" : "1/2Shrink", _1, _1);
				break;
			case 3:
				m_posChangeState.SetToUIStateExtra(_1 ? "1/3Expand" : "1/3Shrink", _1, _1);
				break;
			}
			UpdateSkillActiveState();
		}
	}

	public void UpdateGreyState(bool _1)
	{
		if (m_isUnLock && !m_isEmpty)
		{
			m_iconImageUIState.SetToUIStateExtra(_1 ? "Grey" : "Activate");
			m_numGroup.SetToUIStateExtra(_1 ? "Grey" : "Normal");
		}
	}

	private void UpdateSkillActiveState()
	{
		if (m_isUnLock)
		{
			bool flag = !m_isEmpty && FaBaoSkillCd == 0 && m_currentTotalPowerEnergy >= m_currentFaBaoSkillEnergyCost;
			m_glow.SetActiveSafely(flag);
			m_breatheLight.SetActiveSafely(flag);
		}
		else
		{
			m_glow.SetActiveSafely(_1: false);
			m_breatheLight.SetActiveSafely(_1: false);
		}
	}

	private bool CanUseSkill(ISkill _1, out int _1)
	{
		bool result = false;
		if (BattleStaticVar.hostTeam._0024UPC() > 0)
		{
			_1 = 1027;
		}
		else if (_1 == null)
		{
			Debug.LogError("FaBaoSkillItemUIController.CanUseSkill  skill == null");
			_1 = int.MinValue;
		}
		else if (ActorInfo._0024iTb(_1._0024AoC(), out _1))
		{
			result = true;
		}
		return result;
	}

	private void OnSkillButtonClick(UIControllerBase _1)
	{
		BattleFaBaoHelper.DebugLogError("FaBaoSkillItemUIController.OnSkillButtonClick");
		if (!m_isUnLock || m_isEmpty)
		{
			return;
		}
		if (!m_clickInvokeFlag)
		{
			m_clickInvokeFlag = true;
			return;
		}
		if (CanUseSkill(FaBaoSkill, out var _2))
		{
			if (EventOnSkillButtonClick != null)
			{
				EventOnSkillButtonClick(ActorInfo, FaBaoSkill);
			}
			return;
		}
		switch (_2)
		{
		case 1027:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FaBaoSkillInCDTip);
			break;
		case 1049:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkillDisableByHpLessTip);
			break;
		case 1060:
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkillAngerNotEnoughTip);
			break;
		default:
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			break;
		}
	}

	private void SkillButtonOnLongPressBegin(UIControllerBase _1)
	{
		if (FaBaoSkill != null && !Singleton<GuideManager>.Instance.isGuidingAction)
		{
			BattleFaBaoHelper.DebugLogError("FaBaoSkillItemUIController.SkillButtonOnLongPressBegin");
			m_clickInvokeFlag = false;
			if (EventOnSkillButtonLongPressBegin != null)
			{
				EventOnSkillButtonLongPressBegin(FaBaoActor, FaBaoSkill, BattleActorFaBao);
			}
		}
	}

	private void SkillButtonOnLongPressEnd(UIControllerBase _1)
	{
		if (FaBaoSkill == null)
		{
			return;
		}
		if (Singleton<GuideManager>.Instance.isGuidingAction)
		{
			OnSkillButtonClick(_1);
			return;
		}
		BattleFaBaoHelper.DebugLogError("FaBaoSkillItemUIController.SkillButtonOnLongPressEnd");
		m_clickInvokeFlag = false;
		if (EventOnSkillButtonLongPressEnd != null)
		{
			EventOnSkillButtonLongPressEnd();
		}
	}
}
