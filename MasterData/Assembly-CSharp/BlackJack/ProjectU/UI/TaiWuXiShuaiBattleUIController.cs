using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBattleUIController : UIControllerBase
{
	private sealed class FighterState
	{
		public readonly TaiWuXiShuaiBattleCricketSnapshot Snapshot;

		public readonly List<TaiWuXiShuaiBattlePropertyModify> PropertyModifies = new List<TaiWuXiShuaiBattlePropertyModify>();

		public int Hp;

		public int Sp;

		public int Durability;

		public int VigorInjury;

		public int StrengthInjury;

		public int BiteInjury;

		public FighterState(TaiWuXiShuaiBattleCricketSnapshot _1)
		{
			Snapshot = _1;
			Hp = _1.InitialHp;
			Sp = _1.InitialSp;
			Durability = _1.InitialDurability;
			VigorInjury = _1.Injury.Vigor;
			StrengthInjury = _1.Injury.Strength;
			BiteInjury = _1.Injury.Bite;
		}

		public int GetProperty(TaiWuXiShuaiBattlePropertyType _1)
		{
			long num = GetCoreProperty(_1) - GetInjuryProperty(_1);
			int num2 = 0;
			int num3 = 0;
			foreach (TaiWuXiShuaiBattlePropertyModify propertyModify in PropertyModifies)
			{
				if (propertyModify.PropertyType == _1)
				{
					if (propertyModify.ModifyType == TaiWuXiShuaiBattlePropertyModifyType.Add)
					{
						num += propertyModify.ModifyValue;
					}
					else if (propertyModify.ModifyType == TaiWuXiShuaiBattlePropertyModifyType.AddPercent)
					{
						num2 += propertyModify.ModifyValue;
					}
					else if (propertyModify.ModifyType == TaiWuXiShuaiBattlePropertyModifyType.TotalPercent)
					{
						num3 += propertyModify.ModifyValue;
					}
				}
			}
			num = num * (100L + (long)num2) / 100;
			num = num * (100L + (long)num3) / 100;
			if (num > 0)
			{
				if (num < int.MaxValue)
				{
					return (int)num;
				}
				return int.MaxValue;
			}
			return 0;
		}

		private int GetCoreProperty(TaiWuXiShuaiBattlePropertyType _1)
		{
			return _1 switch
			{
				TaiWuXiShuaiBattlePropertyType.Vigor => Snapshot.Core.Vigor, 
				TaiWuXiShuaiBattlePropertyType.Strength => Snapshot.Core.Strength, 
				TaiWuXiShuaiBattlePropertyType.Bite => Snapshot.Core.Bite, 
				_ => 0, 
			};
		}

		private int GetInjuryProperty(TaiWuXiShuaiBattlePropertyType _1)
		{
			return _1 switch
			{
				TaiWuXiShuaiBattlePropertyType.Vigor => VigorInjury, 
				TaiWuXiShuaiBattlePropertyType.Strength => StrengthInjury, 
				TaiWuXiShuaiBattlePropertyType.Bite => BiteInjury, 
				_ => 0, 
			};
		}
	}

	public Action ActionOnExit;

	public Action<int> ActionOnSlotClick;

	public Action ActionOnBattle;

	public Action<int> ActionOnSpeedChanged;

	private const string AnimationIdle2 = "idle2";

	private const string AnimationJump = "jump";

	private const string AnimationAttack = "attack";

	private const string AnimationAttack2 = "attack2";

	private const string AnimationAnti = "anti";

	private const string AnimationDef = "def";

	private const string AnimationHit = "hit";

	private const string AnimationCriticalHit = "criticalhit";

	private const string AnimationDie = "die";

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string PlaceholderHitSound = "UI_TWHJ_DQQ_MingZhong";

	private const float BattleNoticeSpacing = -10f;

	private const float CallingDuration = 1.2f;

	private const float CallingFadeDelay = 0.6f;

	private const float CallingFadeDuration = 0.6f;

	private const float CallingGap = 0.15f;

	private const float DamageCallingScaleRatio = 0.55f;

	private const float DamageReactionDuration = 0.28f;

	private const float AttackReturnDuration = 0.25f;

	private static readonly Vector2 DamageShakeStrength = new Vector2(12f, 7f);

	private static readonly Vector2 SelfBasePosition = new Vector2(-190f, 20f);

	private static readonly Vector2 EnemyBasePosition = new Vector2(190f, 20f);

	private int m_speed = 1;

	private System.Random m_random = new System.Random(0);

	private Sequence m_sequence;

	private TaiWuXiShuaiBattleReplayResult m_replay;

	private TaiWuXiShuaiBattleReplayMatchResult m_currentMatch;

	private TaiWuXiShuaiBattleTopUICtrl m_battleTopCtrl;

	private TaiWuXiShuaiUICtrlBattleRoleGroupUICtrl m_selfRoleGroupCtrl;

	private TaiWuXiShuaiUICtrlBattleRoleGroupUICtrl m_enemyRoleGroupCtrl;

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl[] m_selfSlots;

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl[] m_enemySlots;

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl m_activeSelf;

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl m_activeEnemy;

	private readonly List<TaiWuXiShuaiCricketInfo> m_prepareSelfCrickets = new List<TaiWuXiShuaiCricketInfo>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_prepareEnemyCrickets = new List<TaiWuXiShuaiCricketInfo>();

	private int m_prepareEnemyDisplayIndex = -1;

	private Sequence m_prepareCallingSequence;

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl m_prepareCallingSlot;

	private GameObject m_callingSoundEmitter;

	private readonly Dictionary<long, FighterState> m_states = new Dictionary<long, FighterState>();

	private readonly Dictionary<long, TaiWuXiShuaiUICtrlBattleRoleUICtrl> m_slotByRuntimeId = new Dictionary<long, TaiWuXiShuaiUICtrlBattleRoleUICtrl>();

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./Root/CharRight/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enemyMasterNameText;

	[AutoBind("./Root/CharRight/CharDummy", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_enemyActorWrap;

	[AutoBind("./Root/MiddleGroup/Middle/Image/FighterRoot", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_fighterRoot;

	[AutoBind("./Root/MiddleGroup/Middle/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_battleButton;

	[AutoBind("./Root/MiddleGroup/Middle/SpeedGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_speedButton;

	[AutoBind("./Root/MiddleGroup/Middle/SpeedGroup/BottomImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_speedText;

	[AutoBind("./Root/MiddleGroup/Middle/SpeedGroup/UpButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_speedUpButton;

	[AutoBind("./Root/MiddleGroup/Middle/SpeedGroup/DownButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_speedDownButton;

	[AutoBind("./Root/BattleTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_battleTopGroup;

	[AutoBind("./Root/BattleNotice/NoticePanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_noticePanelState;

	[AutoBind("./Root/BattleNotice/NoticePanel/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_noticeText;

	[AutoBind("./Root/BattleNotice/PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_propertyPanel;

	[AutoBind("./Root/BattleNotice/PropertyPanel/Group/Property1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_property1State;

	[AutoBind("./Root/BattleNotice/PropertyPanel/Group/Property1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_property1Text;

	[AutoBind("./Root/BattleNotice/PropertyPanel/Group/Property2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_property2State;

	[AutoBind("./Root/BattleNotice/PropertyPanel/Group/Property2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_property2Text;

	[AutoBind("./Root/BattleNotice/PropertyPanel/Group/CriticalHit", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_criticalHitState;

	[AutoBind("./Root/BattleNotice/PropertyPanel/Group/CriticalHit/Root/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_criticalHitValueText;

	[AutoBind("./Root/BattleNotice/Skill", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillState;

	[AutoBind("./Root/BattleNotice/Skill/Root/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillText;

	[AutoBind("./Root/BattleNotice/ValuePanel", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_valuePanel;

	[AutoBind("./Root/BattleNotice/ValuePanel/Property1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_value1State;

	[AutoBind("./Root/BattleNotice/ValuePanel/Property2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_value2State;

	[AutoBind("./Root/BattleNotice/CircleEffect", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_circleEffectRect;

	[AutoBind("./Root/BattleNotice/CircleEffect/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_circleEffectImage;

	[AutoBind("./Root/MiddleGroup/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selfRoleGroup;

	[AutoBind("./Root/MiddleGroup/RighGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyRoleGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_battleTopCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiBattleTopUICtrl>(m_battleTopGroup);
		m_selfRoleGroupCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiUICtrlBattleRoleGroupUICtrl>(m_selfRoleGroup);
		m_enemyRoleGroupCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiUICtrlBattleRoleGroupUICtrl>(m_enemyRoleGroup);
		m_selfRoleGroupCtrl?.Initialize(_1: true, OnSlotButtonClick);
		m_enemyRoleGroupCtrl?.Initialize(_1: false, null);
		m_selfSlots = m_selfRoleGroupCtrl?.Roles;
		m_enemySlots = m_enemyRoleGroupCtrl?.Roles;
		m_backButton.onClick.AddListener(OnBackButtonClick);
		m_battleButton.onClick.AddListener(OnBattleButtonClick);
		m_speedButton.onClick.AddListener(OnSpeedButtonClick);
		m_speedUpButton.onClick.AddListener(OnSpeedUpButtonClick);
		m_speedDownButton.onClick.AddListener(OnSpeedDownButtonClick);
	}

	public override void Clear()
	{
		StopPresentation();
		RestoreActiveFighters();
		if (m_backButton != null)
		{
			m_backButton.onClick.RemoveListener(OnBackButtonClick);
		}
		if (m_battleButton != null)
		{
			m_battleButton.onClick.RemoveListener(OnBattleButtonClick);
		}
		if (m_speedButton != null)
		{
			m_speedButton.onClick.RemoveListener(OnSpeedButtonClick);
		}
		if (m_speedUpButton != null)
		{
			m_speedUpButton.onClick.RemoveListener(OnSpeedUpButtonClick);
		}
		if (m_speedDownButton != null)
		{
			m_speedDownButton.onClick.RemoveListener(OnSpeedDownButtonClick);
		}
		if (m_fighterRoot != null)
		{
			UnityEngine.Object.Destroy(m_fighterRoot.gameObject);
		}
		m_enemyActorWrap?.ClearCachedRes();
		m_battleTopCtrl?.Clear();
		m_selfRoleGroupCtrl?.Clear();
		m_enemyRoleGroupCtrl?.Clear();
		ActionOnExit = null;
		ActionOnSlotClick = null;
		ActionOnBattle = null;
		ActionOnSpeedChanged = null;
		base.Clear();
	}

	public void DeSpawnSpine()
	{
		StopPrepareCalling();
		m_enemyActorWrap?.ClearCachedRes();
		m_selfRoleGroupCtrl?.DeSpawnSpine();
		m_enemyRoleGroupCtrl?.DeSpawnSpine();
	}

	public void ShowPrepare(ConfigDataTaiWuXiShuaiMasterNodeInfo _1, List<TaiWuXiShuaiCricketInfo> _1, List<TaiWuXiShuaiCricketInfo> _1)
	{
		StopPresentation();
		RestoreActiveFighters();
		m_replay = null;
		m_states.Clear();
		m_slotByRuntimeId.Clear();
		m_currentMatch = null;
		RefreshEnemyMaster(_1);
		m_battleTopCtrl?.ShowPrepare();
		HideBattleNotice();
		int num = (m_prepareEnemyDisplayIndex = _1.DisplayCricketIndex);
		m_prepareEnemyCrickets.Clear();
		if (_1 != null)
		{
			m_prepareEnemyCrickets.AddRange(_1);
		}
		m_enemyRoleGroupCtrl?.ShowPrepare(_1, num);
		RefreshPrepareLineup(_1);
	}

	public void RefreshPrepareLineup(List<TaiWuXiShuaiCricketInfo> _1)
	{
		m_prepareSelfCrickets.Clear();
		if (_1 != null)
		{
			m_prepareSelfCrickets.AddRange(_1);
		}
		m_selfRoleGroupCtrl?.ShowPrepare(_1, -1);
		StartPrepareCalling();
	}

	private void RefreshEnemyMaster(ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		m_enemyMasterNameText.text = _1.MasterName;
		if (_1.CharSpine <= 0)
		{
			m_enemyActorWrap?.ClearCachedRes();
		}
		else
		{
			m_enemyActorWrap?.SetActor(_1.CharSpine, EFlatActorRootType.DialogLarge, EFlatActorResourceType.Character, EFlatActorType.Spine);
		}
	}

	public void SetPrepareLineupInteractable(bool _1)
	{
		m_selfRoleGroupCtrl?.SetInteractable(_1);
		if (_1)
		{
			StartPrepareCalling();
		}
		else
		{
			StopPrepareCalling();
		}
	}

	public void ShowReplay(TaiWuXiShuaiBattleReplayResult _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1)
	{
		StopPresentation();
		RestoreActiveFighters();
		m_replay = _1;
		m_random = new System.Random(_1?.RandomSeed ?? 0);
		m_states.Clear();
		m_slotByRuntimeId.Clear();
		m_currentMatch = null;
		RefreshEnemyMaster(_1);
		m_battleTopCtrl?.ShowReplay();
		HideBattleNotice();
		m_selfRoleGroupCtrl?.ShowReplay(_1?.SelfCrickets, _1: false);
		m_enemyRoleGroupCtrl?.ShowReplay(_1?.EnemyCrickets, _1: false);
		RegisterReplaySlots(m_selfSlots);
		RegisterReplaySlots(m_enemySlots);
		m_fighterRoot.localRotation = Quaternion.identity;
		SetSpeed(1);
		RefreshCombatInfo();
	}

	public float PlayLog(TaiWuXiShuaiBattleLogInfo _1)
	{
		KillCurrentSequence();
		m_noticePanelState.SetToUIStateExtra("Close", false, false);
		HideBattleNoticeDetail();
		if (_1 == null)
		{
			return 0.1f;
		}
		return _1.LogType switch
		{
			TaiWuXiShuaiBattleLogType.CombatStart => PlayCombatStart(_1), 
			TaiWuXiShuaiBattleLogType.CheckWithoutFight => PlayWithoutFight(_1), 
			TaiWuXiShuaiBattleLogType.RoundStart => PlayRoundStart(_1), 
			TaiWuXiShuaiBattleLogType.Interlude => PlayInterlude(_1), 
			TaiWuXiShuaiBattleLogType.Damage => PlayDamage(_1), 
			TaiWuXiShuaiBattleLogType.Skill => PlaySkill(_1), 
			TaiWuXiShuaiBattleLogType.SkillPropertyModify => PlayPropertyModify(_1), 
			TaiWuXiShuaiBattleLogType.RoundEnd => PlayRoundEnd(_1), 
			TaiWuXiShuaiBattleLogType.CombatEnd => PlayCombatEnd(_1), 
			_ => 0.2f, 
		};
	}

	public void SetSpeed(int _1)
	{
		m_speed = Mathf.Clamp(_1, 1, 3);
		if (m_sequence != null && m_sequence.active)
		{
			m_sequence.timeScale = m_speed;
		}
		SetAllSpineSpeed(m_speed);
		RefreshStatusText();
	}

	public void StopPresentation()
	{
		StopPrepareCalling();
		DOTween.Kill(this);
		m_sequence = null;
		HideBattleNotice();
	}

	private void RegisterReplaySlots(TaiWuXiShuaiUICtrlBattleRoleUICtrl[] _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl in _1)
		{
			TaiWuXiShuaiBattleCricketSnapshot snapshot = taiWuXiShuaiUICtrlBattleRoleUICtrl.Snapshot;
			if (snapshot != null)
			{
				m_states.set_Item(snapshot.RuntimeId, new FighterState(snapshot));
				m_slotByRuntimeId.set_Item(snapshot.RuntimeId, taiWuXiShuaiUICtrlBattleRoleUICtrl);
			}
		}
	}

	private float PlayCombatStart(TaiWuXiShuaiBattleLogInfo _1)
	{
		if (!PrepareMatch(_1.MatchIndex))
		{
			return 0.2f;
		}
		m_activeSelf.Spine.PlayAnimation("jump");
		m_activeEnemy.Spine.PlayAnimation("jump");
		Sequence sequence = DOTween.Sequence();
		sequence.Append(m_activeSelf.SpineRect.DOAnchorPos(SelfBasePosition, 0.45f).SetEase(Ease.OutBack));
		sequence.Join(m_activeEnemy.SpineRect.DOAnchorPos(EnemyBasePosition, 0.45f).SetEase(Ease.OutBack));
		sequence.AppendCallback(() =>
		{
			SetStatus(StringTableId.StringTableId_TaiWuXiShuaiMsg3.GetString());
		});
		sequence.AppendInterval(2f);
		sequence.AppendCallback(() =>
		{
			SetStatus(StringTableId.StringTableId_TaiWuXiShuaiMsg4.GetString());
		});
		sequence.AppendInterval(2f);
		sequence.AppendCallback(() =>
		{
			m_activeSelf?.Spine.PlayIdle();
			m_activeEnemy?.Spine.PlayIdle();
		});
		sequence.AppendInterval(0.4f);
		return StartSequence(sequence, 4.9f);
	}

	private void StartPrepareCalling()
	{
		StopPrepareCalling();
		if (m_selfSlots == null || m_enemySlots == null)
		{
			return;
		}
		TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl = null;
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = null;
		if (m_prepareEnemyDisplayIndex >= 0 && m_prepareEnemyDisplayIndex < m_enemySlots.Length && m_prepareEnemyDisplayIndex < m_prepareEnemyCrickets.Count)
		{
			taiWuXiShuaiUICtrlBattleRoleUICtrl = m_enemySlots[m_prepareEnemyDisplayIndex];
			taiWuXiShuaiCricketInfo = m_prepareEnemyCrickets.get_Item(m_prepareEnemyDisplayIndex);
		}
		Sequence sequence = null;
		for (int i = 0; i < m_selfSlots.Length && i < m_prepareSelfCrickets.Count; i++)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo2 = m_prepareSelfCrickets.get_Item(i);
			if (taiWuXiShuaiCricketInfo2 != null)
			{
				if (sequence == null)
				{
					sequence = DOTween.Sequence();
				}
				AppendPrepareCalling(sequence, m_selfSlots[i], taiWuXiShuaiCricketInfo2);
				if (taiWuXiShuaiCricketInfo != null)
				{
					AppendPrepareCalling(sequence, taiWuXiShuaiUICtrlBattleRoleUICtrl, taiWuXiShuaiCricketInfo);
				}
			}
		}
		if (sequence == null && taiWuXiShuaiCricketInfo != null)
		{
			sequence = DOTween.Sequence();
			AppendPrepareCalling(sequence, taiWuXiShuaiUICtrlBattleRoleUICtrl, taiWuXiShuaiCricketInfo);
		}
		if (sequence != null)
		{
			sequence.SetLoops(-1, LoopType.Restart).SetId(this).SetUpdate(isIndependentUpdate: true);
			m_prepareCallingSequence = sequence;
		}
	}

	private void AppendPrepareCalling(Sequence _1, TaiWuXiShuaiUICtrlBattleRoleUICtrl _1, TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null || _1 == null || _1 == null)
		{
			return;
		}
		float callingEffectScale = GetCallingEffectScale(_1);
		_1.AppendCallback(() =>
		{
			if (!(_1.Spine == null))
			{
				m_prepareCallingSlot = _1;
				_1.Spine.PlayAnimation("idle2");
				PositionCallingEffect(m_circleEffectRect, _1);
				m_circleEffectRect.localScale = Vector3.zero;
				SetCircleEffectAlpha(1f);
				m_circleEffectRect.SetActiveSafely(_1: true);
				PlayCallingSound(_1, _1.Grade);
			}
		});
		_1.Append(m_circleEffectRect.DOScale(Vector3.one * callingEffectScale, 1.2f).SetEase(Ease.OutQuad));
		_1.Join(m_circleEffectImage.DOFade(0f, 0.6f).SetDelay(0.6f));
		_1.AppendCallback(() =>
		{
			StopCallingSound();
			HideCircleEffect();
			_1.Spine?.PlayIdle();
			if (m_prepareCallingSlot == _1)
			{
				m_prepareCallingSlot = null;
			}
		});
		_1.AppendInterval(0.15f);
	}

	private void PlayCallingSound(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1, int _1)
	{
		TaiWuXiShuaiUIUtility.RefreshUI3DAudioListener();
		m_callingSoundEmitter = GetCallingSoundEmitter(_1);
		AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", TaiWuXiShuaiUIUtility.CalcCricketCallingWwiseVolume(100, _1), m_callingSoundEmitter);
		AudioPlayUtility.Play3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", m_callingSoundEmitter);
	}

	private GameObject GetCallingSoundEmitter(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		if (!(_1?.Spine != null))
		{
			return gameObject;
		}
		return _1.Spine.gameObject;
	}

	private void StopCallingSound()
	{
		GameObject gameObject = ((m_callingSoundEmitter == null) ? base.gameObject : m_callingSoundEmitter);
		AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", 0f, gameObject);
		AudioPlayUtility.Stop3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject, 120);
		m_callingSoundEmitter = null;
	}

	private void StopPrepareCalling()
	{
		if (m_prepareCallingSequence != null && m_prepareCallingSequence.active)
		{
			m_prepareCallingSequence.Kill();
		}
		m_prepareCallingSequence = null;
		StopCallingSound();
		if (m_prepareCallingSlot?.Spine != null)
		{
			m_prepareCallingSlot.Spine.PlayIdle();
		}
		m_prepareCallingSlot = null;
		HideCircleEffect();
	}

	private float PlayWithoutFight(TaiWuXiShuaiBattleLogInfo _1)
	{
		if (_1.WithoutFightType == TaiWuXiShuaiBattleWithoutFightType.None)
		{
			return 0.35f;
		}
		TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl = (_1.IsSelfWin ? m_activeSelf : m_activeEnemy);
		TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl2 = (_1.IsSelfWin ? m_activeEnemy : m_activeSelf);
		taiWuXiShuaiUICtrlBattleRoleUICtrl?.Spine.PlayAnimation("idle2", _1: true);
		taiWuXiShuaiUICtrlBattleRoleUICtrl2?.Spine.PlayAnimation("die");
		return 0.9f;
	}

	private float PlayRoundStart(TaiWuXiShuaiBattleLogInfo _1)
	{
		if (m_activeSelf == null || m_activeEnemy == null)
		{
			return 0.3f;
		}
		m_activeSelf.Spine.PlayAnimation("jump");
		m_activeEnemy.Spine.PlayAnimation("jump");
		Sequence sequence = DOTween.Sequence();
		sequence.Append(m_activeSelf.SpineRect.DOAnchorPosY(SelfBasePosition.y + 28f, 0.18f).SetLoops(2, LoopType.Yoyo));
		sequence.Join(m_activeEnemy.SpineRect.DOAnchorPosY(EnemyBasePosition.y + 28f, 0.18f).SetLoops(2, LoopType.Yoyo));
		sequence.AppendCallback(() =>
		{
			m_activeSelf?.Spine.PlayIdle();
			m_activeEnemy?.Spine.PlayIdle();
		});
		return StartSequence(sequence, 0.4f);
	}

	private float PlayInterlude(TaiWuXiShuaiBattleLogInfo _1)
	{
		TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl = (_1.SelfFirst ? m_activeSelf : m_activeEnemy);
		if (taiWuXiShuaiUICtrlBattleRoleUICtrl == null)
		{
			return 0.3f;
		}
		Vector2 vector = (taiWuXiShuaiUICtrlBattleRoleUICtrl.IsSelf ? SelfBasePosition : EnemyBasePosition);
		float num = (taiWuXiShuaiUICtrlBattleRoleUICtrl.IsSelf ? 35f : (-35f));
		taiWuXiShuaiUICtrlBattleRoleUICtrl.Spine.PlayAnimation("jump");
		Sequence sequence = DOTween.Sequence();
		sequence.Append(taiWuXiShuaiUICtrlBattleRoleUICtrl.SpineRect.DOAnchorPosX(vector.x + num, 0.18f));
		sequence.Append(taiWuXiShuaiUICtrlBattleRoleUICtrl.SpineRect.DOAnchorPosX(vector.x, 0.18f));
		sequence.AppendCallback(taiWuXiShuaiUICtrlBattleRoleUICtrl.Spine.PlayIdle);
		return StartSequence(sequence, 0.4f);
	}

	private float PlayDamage(TaiWuXiShuaiBattleLogInfo _1)
	{
		TaiWuXiShuaiUICtrlBattleRoleUICtrl attacker = GetSlot(_1.AttackerRuntimeId);
		TaiWuXiShuaiUICtrlBattleRoleUICtrl defender = GetSlot(_1.DefenderRuntimeId);
		if (attacker == null || defender == null)
		{
			ApplyDamage(_1);
			RefreshCombatInfo();
			return 0.2f;
		}
		bool critical = HasAttackStatus(_1, TaiWuXiShuaiBattleAttackStatus.Critical);
		bool parry = HasAttackStatus(_1, TaiWuXiShuaiBattleAttackStatus.Parry);
		bool flag = HasAttackStatus(_1, TaiWuXiShuaiBattleAttackStatus.Counter);
		bool flag2 = _1.DamageType == TaiWuXiShuaiBattleDamageType.Strength || _1.DamageType == TaiWuXiShuaiBattleDamageType.Bite;
		bool num = flag2 && HasFollowingCounterDamage(_1);
		bool hasDamage = _1.Damage.Hp > 0 || _1.Damage.Sp > 0 || _1.Damage.Durability > 0;
		Vector2 endValue = (attacker.IsSelf ? SelfBasePosition : EnemyBasePosition);
		Vector2 endValue2 = (defender.IsSelf ? SelfBasePosition : EnemyBasePosition);
		Vector2 anchoredPosition = defender.SpineRect.anchoredPosition;
		anchoredPosition.x += (attacker.IsSelf ? (-90f) : 90f);
		string animation = default;
		ref string reference = ref animation;
		string text;
		if (flag)
		{
			text = "anti";
		}
		else
		{
			text = ((_1.DamageType == TaiWuXiShuaiBattleDamageType.Vigor) ? "attack2" : "attack");
		}
		reference = text;
		float num2 = GetCallingEffectScale(defender) * 0.55f;
		Sequence sequence = DOTween.Sequence();
		sequence.AppendCallback(() =>
		{
			attacker.Spine.PlayAnimation(animation);
			if (parry)
			{
				defender.Spine.PlayAnimation("def");
			}
			if (_1.DamageType != TaiWuXiShuaiBattleDamageType.Skill)
			{
				AudioPlayUtility.PlaySoundIndependently("UI_TWHJ_DQQ_MingZhong");
			}
		});
		if (_1.DamageType == TaiWuXiShuaiBattleDamageType.Vigor || _1.DamageType == TaiWuXiShuaiBattleDamageType.Skill)
		{
			sequence.Append(attacker.SpineRect.DOScale(attacker.BattleScale * 1.16f, 0.14f).SetLoops(2, LoopType.Yoyo));
		}
		else
		{
			sequence.Append(attacker.SpineRect.DOAnchorPos(anchoredPosition, 0.2f).SetEase(Ease.InQuad));
		}
		sequence.AppendCallback(() =>
		{
			ApplyDamage(_1);
			bool flag3 = IsDefeated(_1.DefenderRuntimeId);
			defender.Spine.PlayAnimation(flag3 ? "die" : (critical ? "criticalhit" : "hit"));
			ShowDamage(_1, critical);
			if (hasDamage)
			{
				BeginCallingEffect(defender);
			}
			RefreshCombatInfo();
		});
		if (hasDamage)
		{
			sequence.Append(defender.SpineRect.DOShakeAnchorPos(0.28f, DamageShakeStrength));
			sequence.Join(m_circleEffectRect.DOScale(Vector3.one * num2, 0.28f).SetEase(Ease.OutQuad));
			sequence.Join(m_circleEffectImage.DOFade(0f, 0.28f));
		}
		else
		{
			sequence.AppendInterval(0.28f);
		}
		sequence.AppendCallback(() =>
		{
			StopCallingSound();
			HideCircleEffect();
		});
		if (flag2)
		{
			sequence.Append(ShortcutExtensions.DOLocalRotate(endValue: new Vector3(0f, 0f, (float)(m_random.Next(3) - 1) * 30f), target: m_fighterRoot, duration: 0.25f, mode: RotateMode.LocalAxisAdd).SetEase(Ease.InOutSine));
		}
		if (num || !flag2)
		{
			sequence.AppendCallback(() =>
			{
				if (!IsDefeated(_1.AttackerRuntimeId))
				{
					attacker.Spine.PlayIdle();
				}
				if (!IsDefeated(_1.DefenderRuntimeId))
				{
					defender.Spine.PlayIdle();
				}
			});
			return StartSequence(sequence, 0.65f);
		}
		sequence.Join(attacker.SpineRect.DOAnchorPos(endValue, 0.25f).SetEase(Ease.OutQuad));
		sequence.Join(defender.SpineRect.DOAnchorPos(endValue2, 0.25f).SetEase(Ease.OutQuad));
		sequence.Join(attacker.SpineRect.DOScale(attacker.BattleScale, 0.2f));
		sequence.Join(defender.SpineRect.DOScale(defender.BattleScale, 0.2f));
		sequence.AppendCallback(() =>
		{
			if (!IsDefeated(_1.AttackerRuntimeId))
			{
				attacker.Spine.PlayIdle();
			}
			if (!IsDefeated(_1.DefenderRuntimeId))
			{
				defender.Spine.PlayIdle();
			}
		});
		return StartSequence(sequence, 0.7f);
	}

	private float PlaySkill(TaiWuXiShuaiBattleLogInfo _1)
	{
		TaiWuXiShuaiUICtrlBattleRoleUICtrl owner = GetSlot(_1.AttackerRuntimeId);
		if (owner == null)
		{
			return 0.4f;
		}
		ConfigDataTaiWuXiShuaiBattleSkillInfo configDataTaiWuXiShuaiBattleSkillInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleSkillInfo((int)_1.SkillType);
		float callingEffectScale = GetCallingEffectScale(owner);
		owner.Spine.PlayAnimation("idle2");
		m_skillText.text = ((configDataTaiWuXiShuaiBattleSkillInfo == null) ? StringTableId.StringTableId_TaiWuXiShuaiMsg11.GetString() : configDataTaiWuXiShuaiBattleSkillInfo.SkillName);
		PositionBattleNotice(m_skillState.transform, owner);
		m_skillState.SetToUIStateExtra("Show");
		BeginCallingEffect(owner);
		Sequence sequence = DOTween.Sequence();
		sequence.Append(owner.SpineRect.DOScale(owner.BattleScale * 1.18f, 0.18f).SetLoops(2, LoopType.Yoyo));
		sequence.Join(m_circleEffectRect.DOScale(Vector3.one * callingEffectScale, 1.2f).SetEase(Ease.OutQuad));
		sequence.Join(m_circleEffectImage.DOFade(0f, 0.6f).SetDelay(0.6f));
		sequence.AppendCallback(() =>
		{
			StopCallingSound();
			HideCircleEffect();
			owner.Spine.PlayIdle();
		});
		return StartSequence(sequence, 1.2f);
	}

	private float PlayPropertyModify(TaiWuXiShuaiBattleLogInfo _1)
	{
		TaiWuXiShuaiUICtrlBattleRoleUICtrl target = GetSlot(_1.DefenderRuntimeId);
		string text = ((_1.PropertyModifyValue > 0) ? "+" : string.Empty);
		string text2 = ((_1.PropertyModifyType == TaiWuXiShuaiBattlePropertyModifyType.Add) ? string.Empty : "%");
		string text3 = $"{GetPropertyName(_1.PropertyType)} {text}{_1.PropertyModifyValue}{text2}";
		if (target != null)
		{
			if (m_states.TryGetValue(_1.DefenderRuntimeId, out var value))
			{
				value.PropertyModifies.Add(new TaiWuXiShuaiBattlePropertyModify
				{
					LifeCycle = _1.PropertyModifyLifeCycle,
					PropertyType = _1.PropertyType,
					ModifyType = _1.PropertyModifyType,
					ModifyValue = _1.PropertyModifyValue
				});
			}
			RefreshCombatInfo();
			if (_1.PropertyType != TaiWuXiShuaiBattlePropertyType.Hp && _1.PropertyType != TaiWuXiShuaiBattlePropertyType.Sp && _1.PropertyType != TaiWuXiShuaiBattlePropertyType.Vigor && _1.PropertyType != TaiWuXiShuaiBattlePropertyType.Strength && _1.PropertyType != TaiWuXiShuaiBattlePropertyType.Bite)
			{
				return 0f;
			}
			target.Spine.PlayAnimation("idle2");
			PositionBattleNotice(m_propertyPanel, target);
			m_propertyPanel.SetActiveSafely(_1: true);
			m_property1State.SetToUIStateExtra("Show");
			m_property1Text.text = text3;
			BeginCallingEffect(target);
			float callingEffectScale = GetCallingEffectScale(target);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(m_circleEffectRect.DOScale(Vector3.one * callingEffectScale, 1.2f).SetEase(Ease.OutQuad));
			sequence.Join(m_circleEffectImage.DOFade(0f, 0.6f).SetDelay(0.6f));
			sequence.AppendCallback(() =>
			{
				StopCallingSound();
				HideCircleEffect();
				target.Spine.PlayIdle();
			});
			return StartSequence(sequence, 1.2f);
		}
		return 0.45f;
	}

	private float PlayRoundEnd(TaiWuXiShuaiBattleLogInfo _1)
	{
		ClearRoundPropertyModifies(m_activeSelf);
		ClearRoundPropertyModifies(m_activeEnemy);
		RefreshCombatInfo();
		if (m_activeSelf == null || m_activeEnemy == null)
		{
			return 0.25f;
		}
		Sequence sequence = DOTween.Sequence();
		sequence.Append(m_fighterRoot.DOLocalRotate(Vector3.zero, 0.25f));
		sequence.Join(m_activeSelf.SpineRect.DOAnchorPos(SelfBasePosition, 0.25f));
		sequence.Join(m_activeEnemy.SpineRect.DOAnchorPos(EnemyBasePosition, 0.25f));
		sequence.Join(m_activeSelf.SpineRect.DOScale(m_activeSelf.BattleScale, 0.25f));
		sequence.Join(m_activeEnemy.SpineRect.DOScale(m_activeEnemy.BattleScale, 0.25f));
		sequence.AppendCallback(() =>
		{
			if (!IsDefeated(m_activeSelf.Snapshot.RuntimeId))
			{
				m_activeSelf.Spine.PlayIdle();
			}
			if (!IsDefeated(m_activeEnemy.Snapshot.RuntimeId))
			{
				m_activeEnemy.Spine.PlayIdle();
			}
		});
		return StartSequence(sequence, 0.3f);
	}

	private float PlayCombatEnd(TaiWuXiShuaiBattleLogInfo _1)
	{
		ApplyFinalMatchState(_1.MatchIndex);
		TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl = (_1.IsSelfWin ? m_activeSelf : m_activeEnemy);
		TaiWuXiShuaiUICtrlBattleRoleUICtrl taiWuXiShuaiUICtrlBattleRoleUICtrl2 = (_1.IsSelfWin ? m_activeEnemy : m_activeSelf);
		m_battleTopCtrl?.AddScore(_1.IsSelfWin);
		SetStatus(_1.IsSelfWin ? StringTableId.StringTableId_TaiWuXiShuaiMsg14.GetString() : StringTableId.StringTableId_TaiWuXiShuaiMsg15.GetString());
		RefreshCombatInfo();
		taiWuXiShuaiUICtrlBattleRoleUICtrl?.Spine.PlayAnimation("idle2", _1: true);
		taiWuXiShuaiUICtrlBattleRoleUICtrl2?.Spine.PlayAnimation("die");
		Sequence sequence = DOTween.Sequence();
		sequence.AppendInterval(1.2f);
		sequence.Append(DOTween.To(() => 1f, (float alpha) =>
		{
			m_activeSelf?.Spine.SetAlpha(alpha);
			m_activeEnemy?.Spine.SetAlpha(alpha);
		}, 0f, 0.35f));
		sequence.AppendCallback(() =>
		{
			CompleteMatch(_1.IsSelfWin);
		});
		return StartSequence(sequence, 1.55f);
	}

	private bool PrepareMatch(int _1)
	{
		RestoreActiveFighters();
		RefreshCompletedMatchResults(_1);
		m_currentMatch = m_replay?.MatchResults?.Find((TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult) => taiWuXiShuaiBattleReplayMatchResult.MatchIndex == _1);
		if (m_currentMatch == null)
		{
			return false;
		}
		m_activeSelf = GetSlot(m_currentMatch.SelfRuntimeId);
		m_activeEnemy = GetSlot(m_currentMatch.EnemyRuntimeId);
		if (m_activeSelf == null || m_activeEnemy == null)
		{
			return false;
		}
		m_battleTopCtrl?.RefreshFighterNames(TaiWuXiShuaiUIUtility.GetCricketName(m_activeSelf.Snapshot), TaiWuXiShuaiUIUtility.GetCricketName(m_activeEnemy.Snapshot));
		m_fighterRoot.localRotation = Quaternion.identity;
		MoveSlotToBattle(m_activeSelf, new Vector2(-520f, SelfBasePosition.y), -90f);
		MoveSlotToBattle(m_activeEnemy, new Vector2(520f, EnemyBasePosition.y), 90f);
		RefreshCombatInfo();
		return true;
	}

	private void RefreshCompletedMatchResults(int _1)
	{
		if (m_replay?.MatchResults == null)
		{
			return;
		}
		foreach (TaiWuXiShuaiBattleReplayMatchResult matchResult in m_replay.MatchResults)
		{
			if (matchResult != null && matchResult.MatchIndex < _1)
			{
				SetSlotResult(GetSlot(matchResult.SelfRuntimeId), matchResult.IsSelfWin);
				SetSlotResult(GetSlot(matchResult.EnemyRuntimeId), !matchResult.IsSelfWin);
			}
		}
	}

	private void MoveSlotToBattle(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1, Vector2 _1, float _1)
	{
		_1.MoveToBattle(m_fighterRoot, _1, _1);
	}

	private void RestoreActiveFighters()
	{
		RestoreSlot(m_activeSelf);
		RestoreSlot(m_activeEnemy);
		m_activeSelf = null;
		m_activeEnemy = null;
	}

	private static void RestoreSlot(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		_1?.Restore();
	}

	private void CompleteMatch(bool _1)
	{
		TaiWuXiShuaiUICtrlBattleRoleUICtrl activeSelf = m_activeSelf;
		TaiWuXiShuaiUICtrlBattleRoleUICtrl activeEnemy = m_activeEnemy;
		RestoreActiveFighters();
		SetSlotResult(activeSelf, _1);
		SetSlotResult(activeEnemy, !_1);
		m_currentMatch = null;
		RefreshCombatInfo();
	}

	private static void SetSlotResult(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1, bool _1)
	{
		_1?.SetResult(_1);
	}

	private void ApplyDamage(TaiWuXiShuaiBattleLogInfo _1)
	{
		if (m_states.TryGetValue(_1.DefenderRuntimeId, out var value))
		{
			value.Hp = Math.Max(0, value.Hp - _1.Damage.Hp);
			value.Sp = Math.Max(0, value.Sp - _1.Damage.Sp);
			value.Durability = Math.Max(0, value.Durability - _1.Damage.Durability);
			value.VigorInjury += _1.Damage.Injury.Vigor;
			value.StrengthInjury += _1.Damage.Injury.Strength;
			value.BiteInjury += _1.Damage.Injury.Bite;
		}
	}

	private void ApplyFinalMatchState(int _1)
	{
		TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult = m_replay?.MatchResults?.Find((TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult2) => taiWuXiShuaiBattleReplayMatchResult2.MatchIndex == _1);
		if (taiWuXiShuaiBattleReplayMatchResult != null)
		{
			ApplyFinalState(taiWuXiShuaiBattleReplayMatchResult.SelfRuntimeId, taiWuXiShuaiBattleReplayMatchResult.SelfFinalState);
			ApplyFinalState(taiWuXiShuaiBattleReplayMatchResult.EnemyRuntimeId, taiWuXiShuaiBattleReplayMatchResult.EnemyFinalState);
		}
	}

	private void ApplyFinalState(long _1, TaiWuXiShuaiBattleCricketState _1)
	{
		if (_1 != null && m_states.TryGetValue(_1, out var value))
		{
			value.Hp = _1.Hp;
			value.Sp = _1.Sp;
			value.Durability = _1.Durability;
			value.VigorInjury = _1.Injury.Vigor;
			value.StrengthInjury = _1.Injury.Strength;
			value.BiteInjury = _1.Injury.Bite;
		}
	}

	private void RefreshCombatInfo()
	{
		RefreshFighterInfo(m_activeSelf, _1: true);
		RefreshFighterInfo(m_activeEnemy, _1: false);
	}

	private void RefreshFighterInfo(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1, bool _1)
	{
		if (_1 == null || !m_states.TryGetValue(_1.Snapshot.RuntimeId, out var value))
		{
			m_battleTopCtrl?.RefreshProcess(_1, 0, 0, 0, 0, 0, 0, 0);
		}
		else
		{
			m_battleTopCtrl?.RefreshProcess(_1, value.Hp, value.Snapshot.MaxHp, value.Sp, value.Snapshot.MaxSp, value.GetProperty(TaiWuXiShuaiBattlePropertyType.Vigor), value.GetProperty(TaiWuXiShuaiBattlePropertyType.Strength), value.GetProperty(TaiWuXiShuaiBattlePropertyType.Bite));
		}
	}

	private void ShowDamage(TaiWuXiShuaiBattleLogInfo _1, bool _1)
	{
		bool flag = _1 && _1.Damage.Hp > 0;
		bool flag2 = _1.Damage.Hp > 0 && !flag;
		bool flag3 = _1.Damage.Sp > 0;
		PositionBattleNotice(m_propertyPanel, GetSlot(_1.DefenderRuntimeId));
		m_valuePanel.SetActiveSafely(_1: false);
		m_propertyPanel.SetActiveSafely(flag2 | flag3 | flag);
		if (flag2)
		{
			m_property1State.SetToUIStateExtra("Show");
		}
		else
		{
			m_property1State.SetActiveSafely(_1: false);
		}
		if (flag3)
		{
			m_property2State.SetToUIStateExtra("Show");
		}
		else
		{
			m_property2State.SetActiveSafely(_1: false);
		}
		if (flag)
		{
			m_criticalHitState.SetToUIStateExtra("Show");
		}
		else
		{
			m_criticalHitState.SetActiveSafely(_1: false);
		}
		if (flag2)
		{
			m_property1Text.text = $"{StringTableId.StringTableId_TaiWuXiShuaiMsg16.GetString()}-{_1.Damage.Hp}";
		}
		if (flag3)
		{
			m_property2Text.text = $"{StringTableId.StringTableId_TaiWuXiShuaiMsg23.GetString()}-{_1.Damage.Sp}";
		}
		if (flag)
		{
			m_criticalHitValueText.text = $"-{_1.Damage.Hp}";
		}
	}

	private void ClearRoundPropertyModifies(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		if (!(_1 == null) && _1.Snapshot != null && m_states.TryGetValue(_1.Snapshot.RuntimeId, out var value))
		{
			value.PropertyModifies.RemoveAll((TaiWuXiShuaiBattlePropertyModify taiWuXiShuaiBattlePropertyModify) => taiWuXiShuaiBattlePropertyModify.LifeCycle == TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round);
		}
	}

	private float StartSequence(Sequence _1, float _1)
	{
		if (_1 == null)
		{
			return _1;
		}
		_1.SetId(this).SetUpdate(isIndependentUpdate: true);
		_1.timeScale = m_speed;
		m_sequence = _1;
		float b = _1.Duration(includeLoops: false);
		_1.OnComplete(() =>
		{
			if (m_sequence == _1)
			{
				m_sequence = null;
			}
		});
		return Mathf.Max(_1, b);
	}

	private void KillCurrentSequence()
	{
		if (m_sequence != null && m_sequence.active)
		{
			m_sequence.Kill(complete: true);
		}
		m_sequence = null;
	}

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl GetSlot(long _1)
	{
		m_slotByRuntimeId.TryGetValue(_1, out var value);
		return value;
	}

	private static void PositionBattleNotice(Transform _1, TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		RectTransform rectTransform = _1 as RectTransform;
		if (!(rectTransform == null) && !(_1?.SpineRect == null) && !(rectTransform.parent == null))
		{
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform.parent, _1.SpineRect);
			float num = rectTransform.rect.height * rectTransform.pivot.y + -10f;
			rectTransform.anchoredPosition = new Vector2(bounds.center.x, bounds.max.y + num);
		}
	}

	private static void PositionCallingEffect(Transform _1, TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		RectTransform rectTransform = _1 as RectTransform;
		if (!(rectTransform == null) && !(_1?.SpineRect == null) && !(rectTransform.parent == null))
		{
			rectTransform.anchoredPosition = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform.parent, _1.SpineRect).center;
		}
	}

	private void BeginCallingEffect(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		if (_1?.Snapshot != null && !(m_circleEffectRect == null) && !(m_circleEffectImage == null))
		{
			PositionCallingEffect(m_circleEffectRect, _1);
			m_circleEffectRect.localScale = Vector3.zero;
			SetCircleEffectAlpha(1f);
			m_circleEffectRect.SetActiveSafely(_1: true);
			PlayCallingSound(_1, _1.Snapshot.Grade);
		}
	}

	private static float GetCallingEffectScale(TaiWuXiShuaiUICtrlBattleRoleUICtrl _1)
	{
		return GetCallingEffectScale(TaiWuXiShuaiViewDataUtility.BuildDisplayCricketInfo(_1?.Snapshot));
	}

	private static float GetCallingEffectScale(TaiWuXiShuaiCricketInfo _1)
	{
		int num = 50;
		if (TaiWuXiShuaiUIUtility.TryGetSingParams(_1, out var _, out var _3))
		{
			num = _3;
		}
		return (0.3f + 0.7f * (float)num / 100f) * 2f;
	}

	private bool IsDefeated(long _1)
	{
		if (m_states.TryGetValue(_1, out var value))
		{
			if (value.Hp > 0 && value.Sp > 0)
			{
				return value.Durability <= 0;
			}
			return true;
		}
		return false;
	}

	private static bool HasAttackStatus(TaiWuXiShuaiBattleLogInfo _1, TaiWuXiShuaiBattleAttackStatus _1)
	{
		return (_1.AttackStatus & _1) != 0;
	}

	private bool HasFollowingCounterDamage(TaiWuXiShuaiBattleLogInfo _1)
	{
		List<TaiWuXiShuaiBattleLogInfo> list = m_replay?.Logs;
		if (list == null)
		{
			return false;
		}
		int num = list.IndexOf(_1);
		if (num < 0)
		{
			return false;
		}
		for (int i = num + 1; i < list.Count; i++)
		{
			TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo = list.get_Item(i);
			if (taiWuXiShuaiBattleLogInfo == null)
			{
				continue;
			}
			if (taiWuXiShuaiBattleLogInfo.LogType == TaiWuXiShuaiBattleLogType.Interlude || taiWuXiShuaiBattleLogInfo.LogType == TaiWuXiShuaiBattleLogType.RoundEnd || taiWuXiShuaiBattleLogInfo.LogType == TaiWuXiShuaiBattleLogType.CombatEnd)
			{
				return false;
			}
			if (taiWuXiShuaiBattleLogInfo.LogType == TaiWuXiShuaiBattleLogType.Damage && taiWuXiShuaiBattleLogInfo.DamageType != TaiWuXiShuaiBattleDamageType.Skill && taiWuXiShuaiBattleLogInfo.DamageType != TaiWuXiShuaiBattleDamageType.Vigor)
			{
				if (HasAttackStatus(taiWuXiShuaiBattleLogInfo, TaiWuXiShuaiBattleAttackStatus.Counter) && taiWuXiShuaiBattleLogInfo.AttackerRuntimeId == _1.DefenderRuntimeId)
				{
					return taiWuXiShuaiBattleLogInfo.DefenderRuntimeId == _1.AttackerRuntimeId;
				}
				return false;
			}
		}
		return false;
	}

	private static string GetPropertyName(TaiWuXiShuaiBattlePropertyType _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiBattlePropertyType.Hp => StringTableId.StringTableId_TaiWuXiShuaiMsg21.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Sp => StringTableId.StringTableId_TaiWuXiShuaiMsg23.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Vigor => StringTableId.StringTableId_TaiWuXiShuaiMsg22.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Strength => StringTableId.StringTableId_TaiWuXiShuaiMsg24.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Bite => StringTableId.StringTableId_TaiWuXiShuaiMsg25.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Deadliness => StringTableId.StringTableId_TaiWuXiShuaiMsg26.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Defense => StringTableId.StringTableId_TaiWuXiShuaiMsg27.GetString(), 
			TaiWuXiShuaiBattlePropertyType.Counter => StringTableId.StringTableId_TaiWuXiShuaiMsg28.GetString(), 
			_ => StringTableId.StringTableId_TaiWuXiShuaiMsg29.GetString(), 
		};
	}

	private void SetAllSpineSpeed(float _1)
	{
		SetSpineSpeed(m_selfSlots, _1);
		SetSpineSpeed(m_enemySlots, _1);
	}

	private static void SetSpineSpeed(TaiWuXiShuaiUICtrlBattleRoleUICtrl[] _1, float _1)
	{
		if (_1 != null)
		{
			for (int i = 0; i < _1.Length; i++)
			{
				_1[i].SetAnimationSpeed(_1);
			}
		}
	}

	private void SetStatus(string _1)
	{
		m_noticePanelState.SetToUIStateExtra("Show");
		m_noticeText.text = _1;
	}

	private void RefreshStatusText()
	{
		m_speedText.text = $"x{m_speed}";
	}

	private void OnSpeedButtonClick()
	{
		ActionOnSpeedChanged?.Invoke(m_speed % 3 + 1);
	}

	private void OnSpeedUpButtonClick()
	{
		ActionOnSpeedChanged?.Invoke(Mathf.Min(3, m_speed + 1));
	}

	private void OnSpeedDownButtonClick()
	{
		ActionOnSpeedChanged?.Invoke(Mathf.Max(1, m_speed - 1));
	}

	private void OnSlotButtonClick(int _1)
	{
		ActionOnSlotClick?.Invoke(_1);
	}

	private void OnBattleButtonClick()
	{
		ActionOnBattle?.Invoke();
	}

	private void OnBackButtonClick()
	{
		ActionOnExit?.Invoke();
	}

	private void HideBattleNotice()
	{
		m_noticePanelState.SetToUIStateExtra("Close", false, false);
		HideCircleEffect();
		HideBattleNoticeDetail();
	}

	private void HideBattleNoticeDetail()
	{
		m_propertyPanel.SetActiveSafely(_1: false);
		m_valuePanel.SetActiveSafely(_1: false);
		m_skillState.SetActiveSafely(_1: false);
		m_property1State.SetActiveSafely(_1: false);
		m_property2State.SetActiveSafely(_1: false);
		m_criticalHitState.SetActiveSafely(_1: false);
		m_value1State.SetActiveSafely(_1: false);
		m_value2State.SetActiveSafely(_1: false);
		HideCircleEffect();
	}

	private void SetCircleEffectAlpha(float _1)
	{
		if (!(m_circleEffectImage == null))
		{
			Color color = m_circleEffectImage.color;
			color.a = _1;
			m_circleEffectImage.color = color;
		}
	}

	private void HideCircleEffect()
	{
		if (!(m_circleEffectRect == null))
		{
			m_circleEffectRect.SetActiveSafely(_1: false);
			m_circleEffectRect.localScale = Vector3.one;
			SetCircleEffectAlpha(1f);
		}
	}
}
