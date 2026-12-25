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
		m_buffGroupCtrl.PreInit(p1: false, 3);
		m_deathRoot.SetActiveSafely(p2: false);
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

	public void Initialize(SceneActorBase p1)
	{
		m_owner = p1 as BattleSceneActor;
		m_actorId = p1.ActorId;
		p1.SceneActorMaterialHandle.EventOnValueChange += EventOnChangeBloodState;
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
		m_shiPreviewFill.SetActiveSafely(p2: false);
		UpdateBloodState();
		ShowOrHideBloodPercentText(p1: false);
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
					m_teamNumUIState.SetActiveSafely(p2: false);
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
		string p2 = "Common";
		if (m_owner != null && m_owner.BattleActorInfo != null)
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_GDTribulation)
			{
				int p3 = GameStaticVar.gamePlayer._0024FmD();
				bool flag = GameStaticVar.gamePlayer._0024eyd(m_owner.BattleActorInfo.CharacterId);
				m_differentRoot.SetActiveSafely(!flag && GDTribulationMainUtil.IsSPCharacter(p3, m_owner.BattleActorInfo.BattleActor));
			}
			if (BattleHelper._0024aVb() && m_piFuState != null)
			{
				int num = m_owner.BattleActorInfo.BattleActor._0024lJC();
				if (num > 0)
				{
					ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaBloodTitleInfo(num);
					if (configDataPeakArenaBloodTitleInfo != null && !string.IsNullOrEmpty(configDataPeakArenaBloodTitleInfo.Icon))
					{
						p2 = "PiFu";
						m_piFuState.SetToUIStateExtra(configDataPeakArenaBloodTitleInfo.Icon);
					}
				}
			}
		}
		m_bloodState.SetToUIStateExtra(p2);
	}

	public void UpdateBloodState()
	{
		bool flag = TeamUtility.IsHostTeamActor(m_owner.BattleActorInfo);
		bool flag2 = TeamUtility.IsFriendTeamType(m_owner.BattleActorInfo.TeamType);
		if (BattleStaticVar.hostTeam == null)
		{
			flag = ControllerIdHelper._0024IEb(m_owner.BattleActorInfo.ControllerId) == BattleCamp.Attack;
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
		m_beastPointRoot.SetActiveSafely(m_owner.BattleActorInfo._0024hub());
		m_shiRoot.SetActiveSafely(m_owner.BattleActorInfo.CareerType == CareerType.CareerType_Rider);
		m_buffGroupUIState.SetToUIStateExtra((m_owner.BattleActorInfo._0024zTb() || m_owner.BattleActorInfo._0024hub() || m_owner.BattleActorInfo.CareerType == CareerType.CareerType_Rider) ? "Up" : "Down");
		HidePropertyRelationSymbol();
		Enable();
		UpdateBloodValue();
	}

	public void ShowImmune(Action p1, int p2)
	{
		if (BloodShowState)
		{
			if (m_immuneQueue == null)
			{
				m_immuneQueue = new Queue<Tuple<int, Action>>();
			}
			if (m_immuneQueue.IsNullOrEmpty())
			{
				m_immuneQueue.Enqueue(new Tuple<int, Action>(p2, p1));
				ShowImmuneInQueue();
			}
			else
			{
				m_immuneQueue.Enqueue(new Tuple<int, Action>(p2, p1));
			}
		}
		else
		{
			p1?.Invoke();
		}
	}

	private void ShowImmuneInQueue()
	{
		if (m_immuneQueue.IsNullOrEmpty())
		{
			return;
		}
		Tuple<int, Action> immuneData = m_immuneQueue.Peek();
		ProcessImmuneType item = (ProcessImmuneType)immuneData.Item1;
		switch (item)
		{
		case ProcessImmuneType.Buf:
			m_buffUIState.SetToUIStateExtra("Immune", p2: false, p3: true, (bool p1) =>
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
		case ProcessImmuneType.ExtraActionCountLimited:
			m_xinDongState.SetToUIStateExtra((item == ProcessImmuneType.ExtraActionCountLimited) ? "ExtraActionCountLimited" : "Immune", p2: false, p3: true, (bool p1) =>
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
			m_yiDongState.SetToUIStateExtra("Immune", p2: false, p3: true, (bool p1) =>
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
			m_jiHuoState.SetToUIStateExtra("Immune", p2: false, p3: true, (bool p1) =>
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

	public void UpdateBlood(bool p1 = true)
	{
		UpdateBloodValue(p1);
	}

	public void UpdatePropertyRelationSymbol(BattleActorInfo p1, List<BattleGridInfo4Select> p2, int p3 = -1)
	{
		Grid2D rawLocation = m_owner.BattleActorInfo.RawLocation;
		HidePropertyRelationSymbol();
		foreach (BattleGridInfo4Select item in p2)
		{
			if (!Grid2D._0024hFb(item.m_battleGrid._0024DH(), rawLocation) || !item.m_selectable)
			{
				continue;
			}
			ActorSkillBase actorSkillBase = ((p3 == -1) ? p1.NormalSkill : p1._0024xub(p3));
			string p4 = "Hide";
			if (actorSkillBase != null)
			{
				int num = BattleHelper._0024Mvb(actorSkillBase, m_owner.BattleActorInfo.BattleActor);
				if (num > 0)
				{
					p4 = "Advantage";
				}
				else if (num < 0)
				{
					p4 = "Disadvantage";
				}
			}
			m_signCompareUIState.SetToUIStateExtra(p4, p2: false, p3: false);
			break;
		}
	}

	public void HidePropertyRelationSymbol()
	{
		m_signCompareUIState.SetToUIStateExtra("Hide", p2: false, p3: false);
	}

	public void UpdateCooperateSymbol(bool p1)
	{
		m_cooperateRoot.SetActiveSafely(p1);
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

	public void PreviewSceneBloodChange(int p1)
	{
		if (p1 >= 0)
		{
			float num = m_owner.BattleActorInfo.Hp + p1;
			m_bloodCureFill.fillAmount = num / (float)m_owner.BattleActorInfo.MaxHp;
			m_bloodCureFill.SetActiveSafely(p2: true);
			return;
		}
		p1 = -p1;
		if (m_owner.BattleActorInfo.Shield > p1)
		{
			m_shieldFill1.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)(m_owner.BattleActorInfo.Shield - p1) * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldFill2.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)(m_owner.BattleActorInfo.Shield - p1) * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldPreviewFill.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)m_owner.BattleActorInfo.Shield * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldPreviewFill.SetActiveSafely(p2: true);
			m_deathRoot.SetActiveSafely(p2: false);
		}
		else if (m_owner.BattleActorInfo.Shield > 0)
		{
			m_shieldPreviewFill.fillAmount = ((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)m_owner.BattleActorInfo.Shield * 1f / (float)m_owner.BattleActorInfo.MaxShield));
			m_shieldPreviewFill.SetActiveSafely(p2: true);
			m_shieldFill1.fillAmount = 0f;
			m_shieldFill2.fillAmount = 0f;
			m_bloodHurtFill.fillAmount = 1f;
			m_bloodHurtFill.SetActiveSafely(p2: true);
			float num2 = m_owner.BattleActorInfo.Hp - p1 + m_owner.BattleActorInfo.Shield;
			m_blood.fillAmount = ((num2 < 0f) ? 0f : num2) / (float)m_owner.BattleActorInfo.MaxHp;
			m_deathRoot.SetActiveSafely(num2 <= 0f);
		}
		else
		{
			m_bloodHurtFill.fillAmount = (float)m_owner.BattleActorInfo.Hp * 1f / (float)m_owner.BattleActorInfo.MaxHp;
			m_bloodHurtFill.SetActiveSafely(p2: true);
			float num3 = m_owner.BattleActorInfo.Hp - p1;
			m_blood.fillAmount = ((num3 < 0f) ? 0f : num3) / (float)m_owner.BattleActorInfo.MaxHp;
			m_deathRoot.SetActiveSafely(num3 <= 0f);
		}
	}

	public void CancelPreviewSceneActorBlood()
	{
		m_shieldPreviewFill.SetActiveSafely(p2: false);
		m_bloodHurtFill.SetActiveSafely(p2: false);
		m_bloodCureFill.SetActiveSafely(p2: false);
		m_deathRoot.SetActiveSafely(p2: false);
		UpdateBloodValue();
	}

	public void UpdateShi(bool p1)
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
			m_shiPreviewFill.SetActiveSafely(p2: false);
			return;
		}
		float num = (float)m_owner.BattleActorInfo.RiderShi * 1f / (float)configDataBattleActorRiderInfo.MaxShiLevel;
		DOTween.Kill(m_shiFill);
		if (p1)
		{
			m_shiFill.value = num;
		}
		else
		{
			m_shiFill.DOValue(num, 0.55f).SetEase(Ease.Linear);
		}
	}

	public void ResetPreviewRiderShi()
	{
		m_shiPreviewFill.SetActiveSafely(p2: false);
		UpdateShi(p1: true);
	}

	public void OnBaseCameraSwitch(bool p1)
	{
		m_bloodShowState.SetToUIStateExtra("FadeIn", p2: false, p3: true, (bool flag) =>
		{
			m_cameraTopViewFlag = p1;
			m_bloodShowState.SetToUIStateExtra("FadeOut");
		});
	}

	public void ShowOrHideBloodPercentText(bool p1, int p2 = 0)
	{
		if (p1)
		{
			float num = (float)m_owner.BattleActorInfo.Hp * 100f / (float)m_owner.BattleActorInfo.MaxHp;
			if (num > 0f && num < 1f)
			{
				num = 1f;
			}
			int num2 = Mathf.FloorToInt(num);
			m_percentValueText.text = $"{num2}%";
		}
		m_percentValueText.SetActiveSafely(p1);
		ShowOrHideKeZhiView(p1, p2);
	}

	public void AddBloodMask(BloodShowBit p1)
	{
		m_bloodShowBit |= p1;
		UpdateBloodValue();
	}

	public void RemoveBloodMask(BloodShowBit p1)
	{
		m_bloodShowBit &= (BloodShowBit)(byte)(~(int)p1);
		UpdateBloodValue();
	}

	public void UpdateBuffGroup()
	{
		m_buffGroupCtrl.UpdateBuffGroup(m_actorId);
	}

	public void PreviewRiderShi(int p1)
	{
		if (m_owner.BattleActorInfo.CareerType != CareerType.CareerType_Rider)
		{
			return;
		}
		ConfigDataCharacterRiderInfo configDataCharacterRiderInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRiderInfo(m_owner.CharacterId);
		ConfigDataBattleActorRiderInfo configDataBattleActorRiderInfo = ((configDataCharacterRiderInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(configDataCharacterRiderInfo.RiderId) : null);
		if (configDataBattleActorRiderInfo != null)
		{
			if (p1 <= 1)
			{
				m_shiPreviewFill.SetActiveSafely(p2: false);
				return;
			}
			int num = (m_owner.BattleActorInfo.BattleActor._0024alC() ? configDataBattleActorRiderInfo.MoveLengthToGetShiInRider : configDataBattleActorRiderInfo.MoveLengthToGetShiInNoRider);
			int num2 = (p1 - 1) / num;
			int num3 = Mathf.Clamp(m_owner.BattleActorInfo.RiderShi + num2, 0, configDataBattleActorRiderInfo.MaxShiLevel);
			m_shiPreviewFill.SetActiveSafely(p2: true);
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

	private void EventOnChangeBloodState(SceneActorMaterialHandle.ActorMaterialType p1, float p2, params object[] p3)
	{
		if (!(m_owner == null))
		{
			bool flag = p1 == SceneActorMaterialHandle.ActorMaterialType.Transparent && p3.Length != 0;
			if (p1 != SceneActorMaterialHandle.ActorMaterialType.DeadDissolve && ((p1 != SceneActorMaterialHandle.ActorMaterialType.Transparent) | flag) && p1 != SceneActorMaterialHandle.ActorMaterialType.OutBattleGray)
			{
				RemoveBloodMask(BloodShowBit.SceneActorHide);
			}
			else
			{
				AddBloodMask(BloodShowBit.SceneActorHide);
			}
			switch (p1)
			{
			case SceneActorMaterialHandle.ActorMaterialType.ActionEndGray:
				UpdateBloodUIColorState(p1: false);
				break;
			case SceneActorMaterialHandle.ActorMaterialType.Normal:
			case SceneActorMaterialHandle.ActorMaterialType.Skill_Common:
			case SceneActorMaterialHandle.ActorMaterialType.Skill_Good:
			case SceneActorMaterialHandle.ActorMaterialType.Skill_Bad:
				UpdateBloodUIColorState(p1: true);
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
		if (m_owner.BattleActorInfo._0024Hub())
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

	private void UpdateBloodUIColorState(bool p1)
	{
		m_bloodColorIsNormal = p1;
		if (BloodShowState)
		{
			m_bloodStateUIController.SetToUIStateExtra(m_bloodColorIsNormal ? "Normal" : "Gray", p2: false, p3: false);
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

	private void UpdateBloodValue(bool p1 = true)
	{
		if (BloodShowState)
		{
			if (p1)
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
				if (!m_owner.BattleActorInfo._0024YTb())
				{
					ShowOrHideShieldUI(p1: false);
				}
				else if (!Mathf.Approximately((float)shield * 1f / (float)m_owner.BattleActorInfo.MaxShield, m_shieldFill1.fillAmount))
				{
					ShowOrHideShieldUI(p1: true);
					m_shieldFill1.DOFillAmount((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)shield * 1f / (float)m_owner.BattleActorInfo.MaxShield), 0.55f).SetEase(Ease.Linear);
					m_shieldFill2.DOFillAmount((m_owner.BattleActorInfo.MaxShield == 0) ? 0f : ((float)shield * 1f / (float)m_owner.BattleActorInfo.MaxShield), 0.55f).SetEase(Ease.Linear);
					Singleton<TimerManager>.Instance.Start(1f, CheckAndHideShieldUI);
				}
				Singleton<TimerManager>.Instance.Start(1f, CheckAndHideBlood);
			}
			UpdateBeastActionPoint(p1);
			UpdateShi(p1);
			m_shieldPreviewFill.SetActiveSafely(p2: false);
			m_bloodHurtFill.SetActiveSafely(p2: false);
			m_bloodCureFill.SetActiveSafely(p2: false);
			m_deathRoot.SetActiveSafely(p2: false);
			BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, m_owner.BattleActorInfo.Shield, m_owner.BattleActorInfo.ShieldLifeTime);
			ShowBlood();
			UpdateBloodRectTransform();
		}
		else
		{
			HideBlood();
		}
	}

	private void UpdateBeastActionPoint(bool p1)
	{
		if (m_owner.BattleActorInfo._0024hub())
		{
			float num = ((m_owner.BattleActorInfo._0024GUb() == 0) ? 0f : ((float)m_owner.BattleActorInfo._0024GUb() * 1f / (float)m_owner.BattleActorInfo._0024hUb()));
			if (p1)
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
		m_friendRoot.SetActiveSafely(p2: false);
		m_missonRoot.SetActiveSafely(p2: false);
		m_forceFormationRoot.SetActiveSafely(p2: false);
		m_killRoot.SetActiveSafely(p2: false);
		m_protectRoot.SetActiveSafely(p2: false);
		m_differentRoot.SetActiveSafely(p2: false);
		m_leaderRoot.SetActiveSafely(p2: false);
	}

	private void ShowBloodSymbol()
	{
		bool flag = TeamUtility.IsHostTeamActor(m_owner.BattleActorInfo);
		bool flag2 = TeamUtility.IsFriendTeamType(m_owner.BattleActorInfo.TeamType);
		bool flag3 = m_owner.BattleActorInfo._0024Bub();
		bool flag4 = m_owner.BattleActorInfo._0024bub();
		bool flag5 = BattleStaticVar.battleType == BattleType.BattleType_GDTribulation && GameStaticVar.gamePlayer._0024eyd(m_owner.BattleActorInfo.CharacterId);
		m_friendRoot.SetActiveSafely((!flag & flag2) && !BattleStaticVar.isTeamUpMode);
		m_missonRoot.SetActiveSafely(flag & flag3);
		m_forceFormationRoot.SetActiveSafely(flag && !flag3 && !flag4);
		m_leaderRoot.SetActiveSafely(flag & flag5);
		m_killRoot.SetActiveSafely(m_owner.BattleActorInfo._0024cub());
		m_protectRoot.SetActiveSafely(m_owner.BattleActorInfo._0024Cub());
	}

	private void InitBeastPointProgressBar()
	{
		if (!m_owner.BattleActorInfo._0024hub())
		{
			return;
		}
		if (m_actionPointLineList == null)
		{
			m_actionPointLineList = new List<GameObject>();
		}
		foreach (GameObject actionPointLine in m_actionPointLineList)
		{
			actionPointLine.SetActiveSafely(p2: false);
		}
		m_actionPointLine.SetActiveSafely(p2: false);
		int num = m_owner.BattleActorInfo._0024hUb();
		int num2 = ((num % 5 != 0) ? (num / 5 + 1) : (num / 5)) - 1;
		for (int i = 0; i < num2; i++)
		{
			if (i < m_actionPointLineList.Count)
			{
				m_actionPointLineList.get_Item(i).SetActiveSafely(p2: true);
				continue;
			}
			Image image = UnityEngine.Object.Instantiate(m_actionPointLine, m_actionPointLine.transform.parent);
			image.SetActiveSafely(p2: true);
			m_actionPointLineList.Add(image.gameObject);
		}
	}

	private void ShowOrHideShieldUI(bool p1)
	{
		m_shieldRoot.SetActiveSafely(p1);
		m_buffGroupUIState.SetToUIStateExtra((p1 || m_owner.BattleActorInfo._0024hub() || m_owner.BattleActorInfo.CareerType == CareerType.CareerType_Rider) ? "Up" : "Down", p2: true, p3: false);
	}

	private void CheckAndHideShieldUI()
	{
		ShowOrHideShieldUI(m_owner.BattleActorInfo.Shield != 0);
	}

	private void ShowOrHideKeZhiView(bool p1, int p2)
	{
		m_keZhiGroup.SetActiveSafely(p2: false);
		if (!TeamUtility.IsFriendTeamActorId(p2) || TeamUtility.IsFriendTeamActorId(m_owner.ActorId) || LocalUserConfig.Instance == null || LocalUserConfig.Instance.Data == null || LocalUserConfig.Instance.Data.CombatKeZhi == 0)
		{
			return;
		}
		m_keZhiGroup.SetActiveSafely(p1);
		if (p1)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2);
			if (actor == null)
			{
				m_keZhiGroup.SetActiveSafely(p2: false);
				return;
			}
			int p3 = ((Singleton<BattleModeHandler>.HasInstance && Singleton<BattleModeHandler>.Instance.CastSkillInfo != null) ? Singleton<BattleModeHandler>.Instance.CastSkillInfo._0024wtC() : actor.NormalSkillId);
			m_keZhiText.SetTextSafely(GodDemonUIUtil.GetAttackPercent(actor, m_owner.BattleActorInfo, p3));
		}
	}
}
