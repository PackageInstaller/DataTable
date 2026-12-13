using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BloodUIController : UIControllerBase
{
	public bool m_enableDebug;

	public BloodShowBit m_bloodShowBit;

	public int m_actorId;

	public float m_minScaleValue = 0.65f;

	public float m_maxScaleValue = 0.96f;

	private RectTransform m_canvasRectTransform;

	private Camera m_parentUICamera;

	private bool m_bloodColorIsNormal;

	private BattleSceneActor m_owner;

	private Image m_blood;

	private BattleBuffGroupUIController m_buffGroupCtrl;

	private bool m_cameraTopViewFlag;

	private bool m_bloodGameObjectShowState;

	private List<GameObject> m_actionPointLineList;

	private Queue<Tuple<int, Action>> m_immuneQueue;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_bloodGameObject;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bloodStateUIController;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bloodShowState;

	[AutoBind("./MainRoot/BloodColorState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bloodColorState;

	[AutoBind("./MainRoot/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldRoot;

	[AutoBind("./MainRoot/ShieldBar/ShieldPreviewFill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_shieldPreviewFill;

	[AutoBind("./MainRoot/ShieldBar/ShieldFill1", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_shieldFill1;

	[AutoBind("./MainRoot/ShieldBar/ShieldFill2", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_shieldFill2;

	[AutoBind("./MainRoot/ShieldBar/Icon_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./MainRoot/ShieldBar/Icon_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./MainRoot/Blood", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bloodState;

	[AutoBind("./MainRoot/Blood/RedFill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_redBlood;

	[AutoBind("./MainRoot/Blood/BlueFill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_greenBlood;

	[AutoBind("./MainRoot/Blood/FriendlyFill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_blueBlood;

	[AutoBind("./MainRoot/Blood/HurtFill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_bloodHurtFill;

	[AutoBind("./MainRoot/Blood/CureFill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_bloodCureFill;

	[AutoBind("./MainRoot/Blood/PiFuImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_piFuState;

	[AutoBind("./MainRoot/BeastPoint", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_beastPointRoot;

	[AutoBind("./MainRoot/BeastPoint/ProgressBar", AutoBindAttribute.InitState.NotInit, true)]
	protected Slider m_beastPointProgressBar;

	[AutoBind("./MainRoot/BeastPoint/LineGroup/LineImage", AutoBindAttribute.InitState.NotInit, true)]
	protected Image m_actionPointLine;

	[AutoBind("./MainRoot/RiderBar", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_shiRoot;

	[AutoBind("./MainRoot/RiderBar", AutoBindAttribute.InitState.NotInit, true)]
	protected Slider m_shiFill;

	[AutoBind("./MainRoot/RiderBar/PreviewShiBar", AutoBindAttribute.InitState.NotInit, true)]
	protected Slider m_shiPreviewFill;

	[AutoBind("./MainRoot/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./MainRoot/BuffContainer", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffGroupUIState;

	[AutoBind("./MainRoot/BuffContainer", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buffGroupRoot;

	[AutoBind("./MainRoot/SignCompareRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_signCompareUIState;

	[AutoBind("./MainRoot/CooperateRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_cooperateRoot;

	[AutoBind("./MainRoot/FriendRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_friendRoot;

	[AutoBind("./MainRoot/MissonRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_missonRoot;

	[AutoBind("./MainRoot/ForceRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_forceFormationRoot;

	[AutoBind("./MainRoot/LeaderRoot", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_leaderRoot;

	[AutoBind("./MainRoot/KillRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_killRoot;

	[AutoBind("./MainRoot/ProtectRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_protectRoot;

	[AutoBind("./MainRoot/TeamNumImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_teamNumUIState;

	[AutoBind("./MainRoot/BuffState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffUIState;

	[AutoBind("./MainRoot/XingDongState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_xinDongState;

	[AutoBind("./MainRoot/JiHuoState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_jiHuoState;

	[AutoBind("./MainRoot/YiDongState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_yiDongState;

	[AutoBind("./MainRoot/Death", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_deathRoot;

	[AutoBind("./MainRoot/Frame", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_frame;

	[AutoBind("./MainRoot/PercentValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_percentValueText;

	[AutoBind("./MainRoot/KeZhiGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_keZhiGroup;

	[AutoBind("./MainRoot/KeZhiGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_keZhiText;

	[AutoBind("./MainRoot/DifferentRoot", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_differentRoot;

	public bool BloodShowState => m_bloodShowBit == BloodShowBit.Nothing;

	public int BloodSortValue => m_owner.BattleActorInfo.RawLocation.m_y;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buffGroupCtrl = GameObjectUtility.AddControllerToGameObject<BattleBuffGroupUIController>(m_buffGroupRoot);
		m_buffGroupCtrl.PreInit(_1: false, 3);
		m_deathRoot.SetActiveSafely(_1: false);
	}

	protected override void OnDestroy()
	{
		Disable();
		base.OnDestroy();
	}

	public void Tick()
	{
		if (m_bloodGameObjectShowState)
		{
			if (m_owner != null && m_owner.gameObject != null)
			{
				if (BloodShowState)
				{
					UpdateBloodRectTransform();
				}
			}
			else if (m_owner == null)
			{
				Debug.LogError("m_owner == null");
			}
			else if (m_owner.gameObject == null)
			{
				Debug.LogError("m_owner.gameObject == null");
			}
		}
		if (m_bloodGameObjectShowState ^ m_bloodGameObject.activeSelf)
		{
			m_bloodGameObject.SetActiveSafely(m_bloodGameObjectShowState);
		}
	}

	public void Initialize(SceneActorBase _1)
	{
		m_owner = _1 as BattleSceneActor;
		m_actorId = _1.ActorId;
		_1.SceneActorMaterialHandle.EventOnValueChange += EventOnChangeBloodState;
		m_buffGroupCtrl.Init(m_actorId);
		if (m_parentUICamera == null)
		{
			m_parentUICamera = gameObject.GetComponentInParent<Camera>();
		}
		m_canvasRectTransform = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		if (BattleStaticVar.isInPrepareState)
		{
			ShowBloodSymbol();
		}
		else
		{
			HideAllBloodSymbol();
		}
		UpdateBloodState();
		ShowOrHideBloodPercentText(false);
		if (m_teamNumUIState != null)
		{
			m_teamNumUIState.SetActiveSafely(BattleStaticVar.isTeamUpMode);
			if (BattleStaticVar.isTeamUpMode)
			{
				switch (m_owner.BattleActorInfo.ControllerId)
				{
				case ControllerId.ControllerId_AttackPlayer0:
					m_teamNumUIState.SetToUIStateExtra("1");
					break;
				case ControllerId.ControllerId_AttackPlayer1:
					m_teamNumUIState.SetToUIStateExtra("2");
					break;
				case ControllerId.ControllerId_AttackPlayer2:
					m_teamNumUIState.SetToUIStateExtra("3");
					break;
				default:
					m_teamNumUIState.SetActiveSafely(_1: false);
					break;
				}
			}
		}
		if (MonoSingleton<BattleSceneCameraManager>.HasInstance())
		{
			m_cameraTopViewFlag = MonoSingleton<BattleSceneCameraManager>.Instance.IsTopCameraView();
		}
		switch (m_owner.CharacterInfo.BloodFrameType)
		{
		case BloodFrameType.BloodFrameType_Normal:
			m_frame.SetToUIStateExtra("Normal");
			break;
		case BloodFrameType.BloodFrameType_Rare:
			m_frame.SetToUIStateExtra("Rare");
			break;
		default:
			m_frame.SetToUIStateExtra("Normal");
			break;
		}
		InitBeastPointProgressBar();
		PostInit();
		string text = "Common";
		if (m_owner != null && m_owner.BattleActorInfo != null)
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
			{
				int num = GameStaticVar.gamePlayer._0024DlD();
				bool flag = GameStaticVar.gamePlayer._0024cxd(m_owner.BattleActorInfo.CharacterId);
				m_differentRoot.SetActiveSafely(!flag && GDTribulationMainUtil.IsSPCharacter(num, m_owner.BattleActorInfo.BattleActor));
			}
			if (BattleHelper._0024SUb() && m_piFuState != null)
			{
				int num2 = m_owner.BattleActorInfo.BattleActor._0024pIC();
				if (num2 > 0)
				{
					ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaBloodTitleInfo(num2);
					if (configDataPeakArenaBloodTitleInfo != null && !string.IsNullOrEmpty(configDataPeakArenaBloodTitleInfo.Icon))
					{
						text = "PiFu";
						m_piFuState.SetToUIStateExtra(configDataPeakArenaBloodTitleInfo.Icon);
					}
				}
			}
		}
		m_bloodState.SetToUIStateExtra(text);
	}

	public void UpdateBloodState()
	{
		bool flag = TeamUtility.IsHostTeamActor(m_owner.BattleActorInfo);
		bool flag2 = TeamUtility.IsFriendTeamType(m_owner.BattleActorInfo.TeamType);
		if (BattleStaticVar.hostTeam == null)
		{
			flag = ControllerIdHelper._0024deb(m_owner.BattleActorInfo.ControllerId) == BattleCamp.Attack;
		}
		m_greenBlood.gameObject.SetActive(flag);
		m_blueBlood.gameObject.SetActive(!flag & flag2);
		m_redBlood.gameObject.SetActive(!flag && !flag2);
		ref Image blood = ref m_blood;
		Image image;
		if (flag)
		{
			image = m_greenBlood;
		}
		else
		{
			image = (flag2 ? m_blueBlood : m_redBlood);
		}
		blood = image;
		m_blood.fillAmount = (float)m_owner.BattleActorInfo.Hp * 1f / (float)m_owner.BattleActorInfo.MaxHp;
		ActorSignCareerCtrl.SetInfo(m_owner.BattleActorInfo, m_propertyDummy);
		m_beastPointRoot.SetActiveSafely(m_owner.BattleActorInfo._0024Ztb());
		m_shiRoot.SetActiveSafely(m_owner.BattleActorInfo.CareerType == CareerType.CareerType_Rider);
		m_buffGroupUIState.SetToUIStateExtra((m_owner.BattleActorInfo._0024Rtb() || m_owner.BattleActorInfo._0024Ztb() || m_owner.BattleActorInfo.CareerType == CareerType.CareerType_Rider) ? "Up" : "Down");
		HidePropertyRelationSymbol();
		Enable();
		UpdateBloodValue();
	}

	public void ShowImmune(Action _1, int _1)
	{
		if (BloodShowState)
		{
			if (m_immuneQueue == null)
			{
				m_immuneQueue = new Queue<Tuple<int, Action>>();
			}
			if (m_immuneQueue.IsNullOrEmpty())
			{
				m_immuneQueue.Enqueue(new Tuple<int, Action>(_1, _1));
				ShowImmuneInQueue();
			}
			else
			{
				m_immuneQueue.Enqueue(new Tuple<int, Action>(_1, _1));
			}
		}
		else
		{
			_1?.Invoke();
		}
	}

	private void ShowImmuneInQueue()
	{
		if (m_immuneQueue.IsNullOrEmpty())
		{
			return;
		}
		Tuple<int, Action> immuneData = m_immuneQueue.Peek();
		switch ((ProcessImmuneType)immuneData.Item1)
		{
		case ProcessImmuneType.Buf:
			m_buffUIState.SetToUIStateExtra("Immune", _1: false, _1: true, delegate
			{
				if (immuneData.Item2 != null)
				{
					immuneData.Item2();
				}
				m_immuneQueue.Dequeue();
				ShowImmuneInQueue();
			});
			break;
		case ProcessImmuneType.ExtraAction:
			m_xinDongState.SetToUIStateExtra("Immune", _1: false, _1: true, delegate
			{
				if (immuneData.Item2 != null)
				{
					immuneData.Item2();
				}
				m_immuneQueue.Dequeue();
				ShowImmuneInQueue();
			});
			break;
		case ProcessImmuneType.ExtraMove:
			m_yiDongState.SetToUIStateExtra("Immune", _1: false, _1: true, delegate
			{
				if (immuneData.Item2 != null)
				{
					immuneData.Item2();
				}
				m_immuneQueue.Dequeue();
				ShowImmuneInQueue();
			});
			break;
		case ProcessImmuneType.ExtraActive:
			m_jiHuoState.SetToUIStateExtra("Immune", _1: false, _1: true, delegate
			{
				if (immuneData.Item2 != null)
				{
					immuneData.Item2();
				}
				m_immuneQueue.Dequeue();
				ShowImmuneInQueue();
			});
			break;
		default:
			m_immuneQueue.Dequeue();
			ShowImmuneInQueue();
			break;
		}
	}

	public void UpdateBlood(bool _1 = true)
	{
		UpdateBloodValue(_1);
	}

	public void UpdatePropertyRelationSymbol(BattleActorInfo _1, List<BattleGridInfo4Select> _1, int _1 = -1)
	{
		Grid2D rawLocation = m_owner.BattleActorInfo.RawLocation;
		HidePropertyRelationSymbol();
		foreach (BattleGridInfo4Select item in _1)
		{
			if (!Grid2D._0024bfb(item.m_battleGrid._0024DH(), rawLocation) || !item.m_selectable)
			{
				continue;
			}
			ActorSkillBase actorSkillBase = ((_1 == -1) ? _1.NormalSkill : _1._0024PTb(_1));
			string text = "Hide";
			if (actorSkillBase != null)
			{
				int num = BattleHelper._0024fUb(actorSkillBase, m_owner.BattleActorInfo.BattleActor);
				if (num > 0)
				{
					text = "Advantage";
				}
				else if (num < 0)
				{
					text = "Disadvantage";
				}
			}
			m_signCompareUIState.SetToUIStateExtra(text, false, false);
			break;
		}
	}

	public void HidePropertyRelationSymbol()
	{
		m_signCompareUIState.SetToUIStateExtra("Hide", false, false);
	}

	public void UpdateCooperateSymbol(bool _1)
	{
		m_cooperateRoot.SetActiveSafely(_1);
	}

	public void BattleStart()
	{
		HideAllBloodSymbol();
	}

	public void Disable()
	{
		m_bloodShowBit = BloodShowBit.Nothing;
		HideAllBloodSymbol();
		if (m_owner != null && m_owner.SceneActorMaterialHandle != null)
		{
			m_owner.SceneActorMaterialHandle.EventOnValueChange -= EventOnChangeBloodState;
		}
		if (m_buffGroupCtrl != null)
		{
			m_buffGroupCtrl.UnInit();
		}
		m_actorId = 0;
	}

	public void Enable()
	{
		m_bloodColorIsNormal = true;
	}

	public void PreviewSceneBloodChange(int _1)
	{
		if (_1 >= 0)
		{
			float num = m_owner.BattleActorInfo.Hp + _1;
			m_bloodCureFill.fillAmount = num / (float)m_owner.BattleActorInfo.MaxHp;
			m_bloodCureFill.SetActiveSafely(_1: true);
			return;
		}
		_1 = -_1;
		if (m_owner.BattleActorInfo.Shield > _1)
		{
			m_shieldFill1.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)(m_owner.BattleActorInfo.Shield - _1) * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldFill2.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)(m_owner.BattleActorInfo.Shield - _1) * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldPreviewFill.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)m_owner.BattleActorInfo.Shield * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldPreviewFill.SetActiveSafely(_1: true);
			m_deathRoot.SetActiveSafely(_1: false);
		}
		else if (m_owner.BattleActorInfo.Shield > 0)
		{
			m_shieldPreviewFill.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)m_owner.BattleActorInfo.Shield * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldPreviewFill.SetActiveSafely(_1: true);
			m_shieldFill1.fillAmount = 0f;
			m_shieldFill2.fillAmount = 0f;
			m_bloodHurtFill.fillAmount = 1f;
			m_bloodHurtFill.SetActiveSafely(_1: true);
			float num2 = m_owner.BattleActorInfo.Hp - _1 + m_owner.BattleActorInfo.Shield;
			m_blood.fillAmount = ((num2 < 0f) ? 0f : num2) / (float)m_owner.BattleActorInfo.MaxHp;
			m_deathRoot.SetActiveSafely(num2 <= 0f);
		}
		else
		{
			m_bloodHurtFill.fillAmount = (float)m_owner.BattleActorInfo.Hp * 1f / (float)m_owner.BattleActorInfo.MaxHp;
			m_bloodHurtFill.SetActiveSafely(_1: true);
			float num3 = m_owner.BattleActorInfo.Hp - _1;
			m_blood.fillAmount = ((num3 < 0f) ? 0f : num3) / (float)m_owner.BattleActorInfo.MaxHp;
			m_deathRoot.SetActiveSafely(num3 <= 0f);
		}
	}

	public void CancelPreviewSceneActorBlood()
	{
		m_shieldPreviewFill.SetActiveSafely(_1: false);
		m_bloodHurtFill.SetActiveSafely(_1: false);
		m_bloodCureFill.SetActiveSafely(_1: false);
		m_deathRoot.SetActiveSafely(_1: false);
		UpdateBloodValue();
	}

	public void UpdateShi(bool _1)
	{
		if (m_owner.BattleActorInfo.CareerType != CareerType.CareerType_Rider)
		{
			return;
		}
		ConfigDataCharacterRiderInfo configDataCharacterRiderInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRiderInfo(m_owner.CharacterId);
		ConfigDataBattleActorRiderInfo configDataBattleActorRiderInfo = ((configDataCharacterRiderInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(configDataCharacterRiderInfo.RiderId) : null);
		if (configDataBattleActorRiderInfo == null)
		{
			m_shiFill.value = 0f;
			m_shiPreviewFill.SetActiveSafely(_1: false);
			return;
		}
		float num = (float)m_owner.BattleActorInfo.RiderShi * 1f / (float)configDataBattleActorRiderInfo.MaxShiLevel;
		if (_1)
		{
			m_shiFill.value = num;
			return;
		}
		DOTween.Kill(m_shiFill);
		m_shiFill.DOValue(num, 0.55f).SetEase(Ease.Linear);
	}

	public void ResetPreviewRiderShi()
	{
		m_shiPreviewFill.SetActiveSafely(_1: false);
		UpdateShi(_1: true);
	}

	public void OnBaseCameraSwitch(bool _1)
	{
		m_bloodShowState.SetToUIStateExtra("FadeIn", _1: false, _1: true, delegate
		{
			m_cameraTopViewFlag = _1;
			m_bloodShowState.SetToUIStateExtra("FadeOut");
		});
	}

	public void ShowOrHideBloodPercentText(bool _1, int _1 = 0)
	{
		if (_1)
		{
			float num = (float)m_owner.BattleActorInfo.Hp * 100f / (float)m_owner.BattleActorInfo.MaxHp;
			if (num > 0f && num < 1f)
			{
				num = 1f;
			}
			int num2 = Mathf.FloorToInt(num);
			m_percentValueText.text = $"{num2}%";
		}
		m_percentValueText.SetActiveSafely(_1);
		ShowOrHideKeZhiView(_1, _1);
	}

	public void AddBloodMask(BloodShowBit _1)
	{
		m_bloodShowBit |= _1;
		UpdateBloodValue();
	}

	public void RemoveBloodMask(BloodShowBit _1)
	{
		m_bloodShowBit &= (BloodShowBit)(byte)(~(int)_1);
		UpdateBloodValue();
	}

	public void UpdateBuffGroup()
	{
		m_buffGroupCtrl.UpdateBuffGroup(m_actorId);
	}

	public void PreviewRiderShi(int _1)
	{
		if (m_owner.BattleActorInfo.CareerType != CareerType.CareerType_Rider)
		{
			return;
		}
		ConfigDataCharacterRiderInfo configDataCharacterRiderInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRiderInfo(m_owner.CharacterId);
		ConfigDataBattleActorRiderInfo configDataBattleActorRiderInfo = ((configDataCharacterRiderInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(configDataCharacterRiderInfo.RiderId) : null);
		if (configDataBattleActorRiderInfo != null)
		{
			if (_1 <= 1)
			{
				m_shiPreviewFill.SetActiveSafely(_1: false);
				return;
			}
			int num = (m_owner.BattleActorInfo.BattleActor._0024CkC() ? configDataBattleActorRiderInfo.MoveLengthToGetShiInRider : configDataBattleActorRiderInfo.MoveLengthToGetShiInNoRider);
			int num2 = (_1 - 1) / num;
			int num3 = Mathf.Clamp(m_owner.BattleActorInfo.RiderShi + num2, 0, configDataBattleActorRiderInfo.MaxShiLevel);
			m_shiPreviewFill.SetActiveSafely(_1: true);
			m_shiPreviewFill.value = (float)num3 * 1f / (float)configDataBattleActorRiderInfo.MaxShiLevel;
		}
	}

	private void PostInit()
	{
		if (!(m_owner == null) && !m_owner.BattleActorInfo.IsVisible)
		{
			AddBloodMask(BloodShowBit.SceneActorHide);
		}
	}

	private void EventOnChangeBloodState(SceneActorMaterialHandle.ActorMaterialType _1, float _1, params object[] _1)
	{
		if (!(m_owner == null))
		{
			bool flag = _1 == SceneActorMaterialHandle.ActorMaterialType.Transparent && _1.Length != 0;
			if (_1 != SceneActorMaterialHandle.ActorMaterialType.DeadDissolve && ((_1 != SceneActorMaterialHandle.ActorMaterialType.Transparent) | flag) && _1 != SceneActorMaterialHandle.ActorMaterialType.OutBattleGray)
			{
				RemoveBloodMask(BloodShowBit.SceneActorHide);
			}
			else
			{
				AddBloodMask(BloodShowBit.SceneActorHide);
			}
			switch (_1)
			{
			case SceneActorMaterialHandle.ActorMaterialType.ActionEndGray:
				UpdateBloodUIColorState(_1: false);
				break;
			case SceneActorMaterialHandle.ActorMaterialType.Normal:
			case SceneActorMaterialHandle.ActorMaterialType.Skill_Common:
			case SceneActorMaterialHandle.ActorMaterialType.Skill_Good:
			case SceneActorMaterialHandle.ActorMaterialType.Skill_Bad:
				UpdateBloodUIColorState(_1: true);
				break;
			case SceneActorMaterialHandle.ActorMaterialType.OutBattleGray:
				break;
			}
		}
	}

	private void UpdateBloodRectTransform()
	{
		if (MonoSingleton<BattleSceneCameraManager>.Instance == null)
		{
			return;
		}
		Vector3 position = m_owner.HudRoot.position;
		if (m_owner.BattleActorInfo._0024aTb())
		{
			position.y += 0.2f;
		}
		float num = 1f;
		if (m_cameraTopViewFlag)
		{
			position = new Vector3(position.x, 0f, position.z + (m_owner.CharacterInfo.IsGiantism ? (-1f) : (-0.3f)));
			num = Mathf.Clamp(MonoSingleton<BattleSceneCameraManager>.Instance.CameraZoomValue, m_minScaleValue, m_maxScaleValue);
		}
		if (MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera != null)
		{
			Vector3 position2 = MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera.WorldToViewportPoint(position);
			position2.z = m_canvasRectTransform.anchoredPosition3D.z;
			Vector3 vector = m_parentUICamera.ViewportToWorldPoint(position2);
			if (Vector3.SqrMagnitude(gameObject.transform.position - vector) > 1E-05f)
			{
				gameObject.transform.position = vector;
				gameObject.transform.localScale = new Vector3(num, num, 1f);
			}
		}
	}

	private void UpdateBloodUIColorState(bool _1)
	{
		m_bloodColorIsNormal = _1;
		if (BloodShowState)
		{
			m_bloodStateUIController.SetToUIStateExtra(m_bloodColorIsNormal ? "Normal" : "Gray", false, false);
			m_buffGroupCtrl.UpdateBuffUIState(m_bloodColorIsNormal);
		}
	}

	private void CheckAndHideBlood()
	{
		if (m_owner.BattleActorInfo.Hp + m_owner.BattleActorInfo.Shield <= 0)
		{
			HideBlood();
		}
	}

	private void HideBlood()
	{
		m_bloodGameObjectShowState = false;
	}

	private void ShowBlood()
	{
		m_bloodGameObjectShowState = true;
		UpdateBloodUIColorState(m_bloodColorIsNormal);
	}

	private void UpdateBloodValue(bool _1 = true)
	{
		if (BloodShowState)
		{
			if (_1)
			{
				m_blood.fillAmount = (float)m_owner.BattleActorInfo.Hp * 1f / (float)m_owner.BattleActorInfo.MaxHp;
				m_shieldFill1.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)m_owner.BattleActorInfo.Shield * 1f / (float)m_owner.BattleActorInfo.MaxShield));
				m_shieldFill2.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)m_owner.BattleActorInfo.Shield * 1f / (float)m_owner.BattleActorInfo.MaxShield));
				ShowOrHideShieldUI(m_owner.BattleActorInfo.Shield != 0);
			}
			else
			{
				int hp = m_owner.BattleActorInfo.Hp;
				int shield = m_owner.BattleActorInfo.Shield;
				m_blood.DOFillAmount((float)hp * 1f / (float)m_owner.BattleActorInfo.MaxHp, 0.55f).SetEase(Ease.Linear);
				if (!m_owner.BattleActorInfo._0024rtb())
				{
					ShowOrHideShieldUI(_1: false);
				}
				else if (!Mathf.Approximately((float)shield * 1f / (float)m_owner.BattleActorInfo.MaxShield, m_shieldFill1.fillAmount))
				{
					ShowOrHideShieldUI(_1: true);
					m_shieldFill1.DOFillAmount((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)shield * 1f / (float)m_owner.BattleActorInfo.MaxShield), 0.55f).SetEase(Ease.Linear);
					m_shieldFill2.DOFillAmount((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)shield * 1f / (float)m_owner.BattleActorInfo.MaxShield), 0.55f).SetEase(Ease.Linear);
					Singleton<TimerManager>.Instance.Start(1f, CheckAndHideShieldUI);
				}
				Singleton<TimerManager>.Instance.Start(1f, CheckAndHideBlood);
			}
			UpdateBeastActionPoint(_1);
			UpdateShi(_1);
			m_shieldPreviewFill.SetActiveSafely(_1: false);
			m_bloodHurtFill.SetActiveSafely(_1: false);
			m_bloodCureFill.SetActiveSafely(_1: false);
			m_deathRoot.SetActiveSafely(_1: false);
			BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, m_owner.BattleActorInfo.Shield, m_owner.BattleActorInfo.ShieldLifeTime);
			ShowBlood();
			UpdateBloodRectTransform();
		}
		else
		{
			HideBlood();
		}
	}

	private void UpdateBeastActionPoint(bool _1)
	{
		if (m_owner.BattleActorInfo._0024Ztb())
		{
			float num = ((m_owner.BattleActorInfo._0024zTb() == 0) ? 0f : ((float)m_owner.BattleActorInfo._0024zTb() * 1f / (float)m_owner.BattleActorInfo._0024ZTb()));
			if (_1)
			{
				m_beastPointProgressBar.value = num;
			}
			else
			{
				m_beastPointProgressBar.DOValue(num, 0.55f).SetEase(Ease.Linear);
			}
		}
	}

	private void HideAllBloodSymbol()
	{
		m_friendRoot.SetActiveSafely(_1: false);
		m_missonRoot.SetActiveSafely(_1: false);
		m_forceFormationRoot.SetActiveSafely(_1: false);
		m_killRoot.SetActiveSafely(_1: false);
		m_protectRoot.SetActiveSafely(_1: false);
		m_differentRoot.SetActiveSafely(_1: false);
		m_leaderRoot.SetActiveSafely(_1: false);
	}

	private void ShowBloodSymbol()
	{
		bool flag = TeamUtility.IsHostTeamActor(m_owner.BattleActorInfo);
		bool flag2 = TeamUtility.IsFriendTeamType(m_owner.BattleActorInfo.TeamType);
		bool flag3 = m_owner.BattleActorInfo._0024utb();
		bool flag4 = m_owner.BattleActorInfo._0024Ttb();
		bool flag5 = BattleStaticVar.battleType == BattleType.BattleType_GDTribulation && GameStaticVar.gamePlayer._0024cxd(m_owner.BattleActorInfo.CharacterId);
		m_friendRoot.SetActiveSafely((!flag & flag2) && !BattleStaticVar.isTeamUpMode);
		m_missonRoot.SetActiveSafely(flag & flag3);
		m_forceFormationRoot.SetActiveSafely(flag && !flag3 && !flag4);
		m_leaderRoot.SetActiveSafely(flag & flag5);
		m_killRoot.SetActiveSafely(m_owner.BattleActorInfo._0024Utb());
		m_protectRoot.SetActiveSafely(m_owner.BattleActorInfo._0024vtb());
	}

	private void InitBeastPointProgressBar()
	{
		if (!m_owner.BattleActorInfo._0024Ztb())
		{
			return;
		}
		if (m_actionPointLineList == null)
		{
			m_actionPointLineList = new List<GameObject>();
		}
		foreach (GameObject actionPointLine in m_actionPointLineList)
		{
			actionPointLine.SetActiveSafely(_1: false);
		}
		m_actionPointLine.SetActiveSafely(_1: false);
		int num = m_owner.BattleActorInfo._0024ZTb();
		int num2 = ((num % 5 != 0) ? (num / 5 + 1) : (num / 5)) - 1;
		for (int i = 0; i < num2; i++)
		{
			if (i < m_actionPointLineList.Count)
			{
				m_actionPointLineList.get_Item(i).SetActiveSafely(_1: true);
				continue;
			}
			Image image = UnityEngine.Object.Instantiate(m_actionPointLine, m_actionPointLine.transform.parent);
			image.SetActiveSafely(_1: true);
			m_actionPointLineList.Add(image.gameObject);
		}
	}

	private void ShowOrHideShieldUI(bool _1)
	{
		m_shieldRoot.SetActiveSafely(_1);
		m_buffGroupUIState.SetToUIStateExtra((_1 || m_owner.BattleActorInfo._0024Ztb() || m_owner.BattleActorInfo.CareerType == CareerType.CareerType_Rider) ? "Up" : "Down", true, false);
	}

	private void CheckAndHideShieldUI()
	{
		ShowOrHideShieldUI(m_owner.BattleActorInfo.Shield != 0);
	}

	private void ShowOrHideKeZhiView(bool _1, int _1)
	{
		m_keZhiGroup.SetActiveSafely(_1: false);
		if (!TeamUtility.IsFriendTeamActorId(_1) || TeamUtility.IsFriendTeamActorId(m_owner.ActorId) || LocalUserConfig.Instance == null || LocalUserConfig.Instance.Data == null || LocalUserConfig.Instance.Data.CombatKeZhi == 0)
		{
			return;
		}
		m_keZhiGroup.SetActiveSafely(_1);
		if (_1)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
			if (actor == null)
			{
				m_keZhiGroup.SetActiveSafely(_1: false);
				return;
			}
			int num = ((Singleton<BattleModeHandler>.HasInstance && Singleton<BattleModeHandler>.Instance.CastSkillInfo != null) ? Singleton<BattleModeHandler>.Instance.CastSkillInfo._0024XsC() : actor.NormalSkillId);
			m_keZhiText.SetTextSafely(GodDemonUIUtil.GetAttackPercent(actor, m_owner.BattleActorInfo, num));
		}
	}
}
