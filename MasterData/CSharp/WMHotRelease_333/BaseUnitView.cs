using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Game.Render.skill;
using Spine;
using Spine.Unity;
using UnityEngine;

public class BaseUnitView : HotBehaviour, IDarkAndLit, ILitIntensity, IUndo
{
	private SkeletonMecanim _skeletonMecanim;

	private GameObject _shadow;

	private bool _needShadow;

	protected MeshRenderer _spineMesh;

	private bool _hasSpine;

	protected Transform _spineTs;

	private float _yOffsetOfSpine;

	protected Transform _center;

	protected Transform _headAnchor;

	private bool _hasMoveHead;

	public UnitAnchors unitAnchors;

	private UnitAnimCtrl _animCtrl;

	public UnitBottomBarCtrl bottomBar;

	private bool _onMove;

	protected BoxCollider _collider;

	protected Vector2Int _size;

	protected Transform _content;

	protected Vector3 _originContentPos;

	protected Transform _contentParent;

	protected Animator _animator;

	private AnimCtrollerType _curAnimCtrlType;

	private CallbackVoid _onMoveCompleted;

	private GridVector _movePosEnd;

	public bool showPathIndicator;

	private const float JUMP_FINISH_TIME = 0.3f;

	private CallbackVoid _playAnimFinished;

	private WMTimer _playAnimTimer;

	private AnimState _defaultState = AnimState.idle;

	private Vector3 _bloodOriginPos;

	private static Vector3 BLOOD_BAR_OFFSET = new Vector3(0.45f, 0f, 0f);

	private bool _hideContent;

	private bool _deadDontWaitTimeline;

	private bool _isDead;

	protected Renderer _spineRenderer;

	protected MaterialPropertyBlock _mpb;

	private float _flashInterval = 0.8f;

	private Color _greenAddFlash = new Color(0f, 0.3f, 0f);

	private Color _redAddFlash = new Color(0.3f, 0f, 0f);

	private bool _flashing;

	private float _flashColorTick;

	private bool _flashColorAdd;

	private Color _flashColor = Color.black;

	private Color _flashEndColor = Color.black;

	private const float durationToGray = 0.3f;

	private bool _isGray;

	private Tweener _grayTweener;

	private const float UNSELECTED_LIT = 0.5f;

	private const float SELECTED_LIT = 1f;

	private const float NORMAL_LIT = 1f;

	private const float UNSELECTED_LIGHT_SCALE = 1f;

	private const float SELECTED_LIGHT_SCALE = 0.4f;

	private const float NORMAL_LIGHT_SCALE = 0.4f;

	private bool _ignoreAreadyActed;

	private const float yOffsetChangePoint = 70f;

	private float _lastAngle = -1f;

	private float _lastViewZ = float.MaxValue;

	public float specialOffsetWhenLookDown;

	private Material _mat;

	private GameObject _attackSign;

	private GameObject _skillSign;

	private GameObject _skillSignGreen;

	private GameObject _selectCubeTip;

	private Transform _selectCubeTipTS;

	private GameObject _selectCubeTipGreen;

	private Transform _selectCubeTipGreenTS;

	private bool _attackSignActive;

	private Vector3 _tempOffset = default;

	private Vector3 _zeroPos = new Vector3(0f, 0.01f, 0f);

	private const float DEAD_EFFECT_DELAY = 0.5f;

	private GameObject _weaknessEff;

	private List<GameObject> _buffEffects = new List<GameObject>();

	private GameObject _alwaysEffectOnFoot;

	private GameObject _alwaysEffect;

	private string _alwaysEffectName;

	private bool _switchAlways2Effect;

	private WMTimer _yazhiGlithTimer;

	private WMTimer _coverGlithTimer;

	private int _needShowCoverBuffCount;

	private GameObject _noActionSign;

	private Transform _noActionSignTS;

	private Transform _noActionSignContentTS;

	private string noActionSignPath = "UIPrefabsInMap/SelectGrid/SelectGrid_NoActionSign.prefab";

	private string noActionSignPath_red = "UIPrefabsInMap/SelectGrid/SelectGrid_NoActionSign_red.prefab";

	private bool _noActionSignActive;

	private GameObject _skillTL;

	private Vector3 _originSpinePos;

	private MeshRenderer _timelineSpineRenderer;

	private bool _hasTimelineSpine;

	private Transform _timelineEffectPosTS;

	private Dictionary<GameObject, Transform> _alwaysEffectAnchorMap = new Dictionary<GameObject, Transform>();

	private Vector3 _originLocalPosOfHeadAnchor;

	private bool _recordLocalPosOfHeadAnchor;

	public const string SKIN_DEFAULT = "default";

	public const string SKIN_2 = "skin2";

	private string _curSkin;

	private string _lastSkin = "default";

	private string _defaultSkin = "default";

	private string _lastSpineModel;

	private Transform _boneTs;

	private Vector3 _boneLastPos;

	private Vector3 _bonePosOnSkillBegin;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	private bool _undoDead;

	private bool _hideAllWhenDead;

	public BaseUnitCtrl ctrl { get; protected set; }

	public BaseUnitModel model { get; protected set; }

	public Transform bloodAnchor { get; protected set; }

	public ShieldCtrl shieldCtrl { get; protected set; }

	public Vector3 transformPos
	{
		[CompilerGenerated]
		get
		{
			return transform.position;
		}
	}

	public SkeletonDataAsset skeletonDataAsset
	{
		[CompilerGenerated]
		get
		{
			return (!(_skeletonMecanim == null)) ? _skeletonMecanim.skeletonDataAsset : null;
		}
	}

	public GameObject spine
	{
		get
		{
			if (_spineTs != null)
			{
				return _spineTs.gameObject;
			}
			return gameObject;
		}
	}

	public Transform center
	{
		[CompilerGenerated]
		get
		{
			return _center;
		}
	}

	public Transform headAnchor
	{
		[CompilerGenerated]
		get
		{
			return _headAnchor;
		}
	}

	public UnitAnimCtrl animCtrl
	{
		[CompilerGenerated]
		get
		{
			return _animCtrl;
		}
	}

	public Vector2Int size
	{
		[CompilerGenerated]
		get
		{
			return _size;
		}
	}

	public AnimCtrollerType curAnimCtrlType
	{
		[CompilerGenerated]
		get
		{
			return _curAnimCtrlType;
		}
	}

	private int NeedShowCoverBuffCount
	{
		get
		{
			return _needShowCoverBuffCount;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			_needShowCoverBuffCount = value;
		}
	}

	public GameObject skillTL
	{
		[CompilerGenerated]
		get
		{
			return _skillTL;
		}
	}

	public bool hasTimelineSpine
	{
		[CompilerGenerated]
		get
		{
			return _hasTimelineSpine;
		}
	}

	public string lastSkin
	{
		[CompilerGenerated]
		get
		{
			return _lastSkin;
		}
	}

	public Vector3 cutInOffset
	{
		[CompilerGenerated]
		get
		{
			return _bonePosOnSkillBegin - _boneLastPos;
		}
	}

	public void Init(BaseUnitCtrl ctrl, BaseUnitModel model)
	{
		UndoCtrl.inst.Add(this, UndoPriority.High);
		this.ctrl = ctrl;
		this.model = model;
		_content = base.transform.Find("content");
		if (_content == null)
		{
			_content = base.transform;
		}
		_contentParent = _content.parent;
		_skeletonMecanim = gameObject.GetComponentInChildren<SkeletonMecanim>();
		if (!string.IsNullOrEmpty(_skeletonMecanim.initialSkinName))
		{
			_defaultSkin = _skeletonMecanim.initialSkinName;
		}
		InitUnitRenderer();
		_mpb = new MaterialPropertyBlock();
		_collider = gameObject.GetComponentInChildren<BoxCollider>();
		if (_collider == null)
		{
			Debug.LogError("no collider: " + model.dynamicId);
			_collider = gameObject.AddComponent<BoxCollider>();
		}
		Vector3 colliderSize = _collider.size;
		_size = new Vector2Int(Mathf.RoundToInt(colliderSize.x), Mathf.RoundToInt(colliderSize.z));
		model.InitOccupyGrids(_size);
		ProcessBoxcollider(_collider, colliderSize);
		CalcBloodAnchorPos();
		_spineTs = gameObject.transform.Find("content/Spine");
		if (_spineTs != null)
		{
			Vector3 localPosition = _spineTs.localPosition;
			localPosition.z += GetZOffset();
			_yOffsetOfSpine = localPosition.y;
			_spineTs.localPosition = localPosition;
			_spineMesh = _spineTs.GetComponent<MeshRenderer>();
			_mat = _spineTs.GetComponent<MeshRenderer>().sharedMaterial;
			_hasSpine = true;
		}
		unitAnchors = new UnitAnchors(this, (!_spineTs) ? base.transform : _spineTs);
		_center = unitAnchors.GetAnchor("centre");
		if (_center == null)
		{
			_center = bloodAnchor;
		}
		CreateHeadAnchor();
		SetUnitLayer(base.transform, LayerDefine.LayerUnit);
		_animator = gameObject.GetComponentInChildren<Animator>();
		if (_animator != null)
		{
			AnimCtrollerType animCtrlType = AnimCtrollerType.Normal;
			if (model.ArmySoldier == ArmySoldier.LandSelfGun || AIHelper.IsSpecialFlakCannon(model))
			{
				animCtrlType = ((model.cardId != 1023) ? AnimCtrollerType.SFG_Move : AnimCtrollerType.SFG_Attack);
			}
			else if (model.ArmySoldier == ArmySoldier.AirBomber)
			{
				animCtrlType = AnimCtrollerType.Airbomber;
			}
			else if (BigCrabAnimGroup.IsInBigCrabGroup(this))
			{
				animCtrlType = AnimCtrollerType.Big_Crab_Boss;
			}
			_animCtrl = new UnitAnimCtrl(this, model.dynamicId, _animator, animCtrlType);
			_boneTs = _spineTs.FindChildRecursive("bone");
		}
		base.transform.position = MapCtrl.ToWorldPos(model.OriginPos - model.corePos);
		SetHeight();
		_originContentPos = _content.localPosition;
		Transform transform = base.transform.Find("content/shadow");
		if (transform != null)
		{
			Collider component = transform.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = false;
			}
			_shadow = transform.gameObject;
		}
		_needShadow = MapCtrl.inst.mapData.needShadow;
		SetShadowState(show: true);
		InitNoActionSign();
		SetNormalMatParam();
		ShowOutline(Define.DefaultOutlineColor);
		shieldCtrl = new ShieldCtrl(this);
		if (BigCrabAnimGroup.IsInBigCrabGroup(this))
		{
			if (BaseBattleScene.inst.unitAnimGroup == null)
			{
				BaseBattleScene.inst.unitAnimGroup = new BigCrabAnimGroup();
			}
			BaseBattleScene.inst.unitAnimGroup.AddUnit(this);
		}
		if (model.IsDead && _collider != null)
		{
			_collider.enabled = false;
		}
	}

	protected virtual void CreateHeadAnchor()
	{
		_headAnchor = unitAnchors.GetAnchor("top head");
		if (_headAnchor == null)
		{
			Debug.LogError("此Spine没有[top head]挂接点，需要更新Spine：" + model.ModelName, _spineTs);
			_headAnchor = base.transform;
		}
		GameObject gameObject = new GameObject("TopHead");
		Transform transform = gameObject.transform;
		transform.SetParent(_headAnchor);
		transform.localPosition = Vector3.zero;
		_headAnchor = transform;
	}

	protected virtual void InitUnitRenderer()
	{
		if (_skeletonMecanim != null)
		{
			_spineRenderer = _skeletonMecanim.GetComponent<MeshRenderer>();
		}
	}

	protected virtual void ProcessBoxcollider(BoxCollider collider, Vector3 colliderSize)
	{
	}

	public GridVector GetViewPos()
	{
		FaceTo virtualFaceTo = GetVirtualFaceTo();
		GridVector gridVector = MapGridLayout.inst.ToGridPos(transform.position);
		if (virtualFaceTo == FaceTo.Left)
		{
			return gridVector;
		}
		gridVector.x += _size.x - 1;
		return gridVector;
	}

	protected virtual GridVector GetViewCenterPos()
	{
		GridVector viewPos = GetViewPos();
		if (_size.x == 1 && _size.y == 1)
		{
			return viewPos;
		}
		if (_size.x == 9 && _size.y == 4)
		{
			return model.pos;
		}
		FaceTo virtualFaceTo = GetVirtualFaceTo();
		if (virtualFaceTo == FaceTo.Left)
		{
			return viewPos + new GridVector(_size.x / 2, -_size.y / 2);
		}
		return viewPos + new GridVector(-_size.x / 2, -_size.y / 2);
	}

	public void SwitchAnimCtrl(AnimCtrollerType type, bool immediately = false, CallbackVoid finishBack = null)
	{
		if (model.IsDead)
		{
			SwitchAnimCtrlInternal(type);
			finishBack?.Invoke();
			return;
		}
		CallbackVoid animFinishBack = finishBack;
		FinishPlayAnimCallback();
		if (immediately)
		{
			SwitchAnimCtrlInternal(type);
		}
		else if (_curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill01 || _curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill02)
		{
			PlayAnim(AnimState.assistc, () =>
			{
				SwitchAnimCtrlInternal(type);
			});
		}
		else if (_curAnimCtrlType == AnimCtrollerType.B4_Warning)
		{
			PlayAnim(AnimState.skill02_erect_c, () =>
			{
				SwitchAnimCtrlInternal(type);
			});
		}
		else if (_curAnimCtrlType == AnimCtrollerType.Skill01_Ready)
		{
			PlayAnim(AnimState.skill01c, () =>
			{
				SwitchAnimCtrlInternal(type);
			});
		}
		else if (_curAnimCtrlType == AnimCtrollerType.Common_Warn || _curAnimCtrlType == AnimCtrollerType.Common_Stun)
		{
			PlayAnim(AnimState.reset, () =>
			{
				SwitchAnimCtrlInternal(type);
				animFinishBack?.Invoke();
				if (type == AnimCtrollerType.SFG_Attack)
				{
					PlayAnim(AnimState.idle);
				}
			});
		}
		else
		{
			SwitchAnimCtrlInternal(type);
		}
	}

	private void SwitchAnimCtrlInternal(AnimCtrollerType type)
	{
		_curAnimCtrlType = type;
		try
		{
			_animCtrl.SetAnimController(type);
		}
		catch
		{
		}
	}

	public bool IsInWarinningFieldState()
	{
		return _curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill01 || _curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill02 || _curAnimCtrlType == AnimCtrollerType.Common_Warn;
	}

	public bool IsInWarning01()
	{
		return _curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill01;
	}

	public bool IsInWarning02()
	{
		return _curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill02;
	}

	public void MoveToPos(CallbackVoid onCompleted, GridVector endPos)
	{
		_movePosEnd = endPos;
		_onMoveCompleted = onCompleted;
		if (BattleUI.inst.IsSpeedUp())
		{
			UpdatePosition(MapCtrl.ToWorldPosWithHeight(endPos - model.corePos));
			if (_onMoveCompleted != null)
			{
				_onMoveCompleted();
			}
			_onMoveCompleted = null;
		}
		else
		{
			StartMove();
		}
	}

	public void MoveToPosVirtual(GridVector moveToPos, CallbackVoid onCompleted)
	{
		_movePosEnd = moveToPos;
		_onMoveCompleted = onCompleted;
		if (BattleUI.inst.IsSpeedUp())
		{
			UpdatePosition(MapCtrl.ToWorldPosWithHeight(model.pos - model.corePos));
			if (_onMoveCompleted != null)
			{
				_onMoveCompleted();
			}
			_onMoveCompleted = null;
		}
		else
		{
			StartMove();
		}
	}

	public override void Update()
	{
		if (_flashing)
		{
			Flash();
		}
		if (_hasSpine)
		{
			UpdateAngle();
		}
		if (_onMove)
		{
			UpdateNormalMoveForGrid();
			if (showPathIndicator)
			{
				PathIndicator.inst.Refresh();
			}
		}
	}

	private void StartMove()
	{
		if (model.moveTypeIsJump)
		{
			BeginJump(() =>
			{
				_onMove = true;
			});
		}
		else
		{
			_onMove = true;
			_animCtrl.PlayAnim(AnimState.run);
		}
	}

	private void StopMove()
	{
		if (model.moveTypeIsJump)
		{
			_animCtrl.PlayAnim(AnimState.runb);
			float delay = PlayAnimReturnDuration(AnimState.runb);
			WMTimer.Delay(delay, StopMoveInternal);
		}
		else
		{
			StopMoveInternal();
		}
	}

	private void StopMoveInternal()
	{
		if (!model.unitForcesData.CanOperate)
		{
			PlayAnim(AnimState.idle);
		}
		_onMove = false;
		GridVector movePosEnd = _movePosEnd;
		try
		{
			if (_onMoveCompleted != null)
			{
				_onMoveCompleted();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
		if (movePosEnd == _movePosEnd)
		{
			_onMoveCompleted = null;
		}
	}

	private void UpdateNormalMoveForGrid()
	{
		float deltaTime = Time.deltaTime;
		float num = 454f * deltaTime;
		GridVector movePosEnd = _movePosEnd;
		if (!_onMove || !(num > 0f))
		{
			return;
		}
		try
		{
			Vector3 vector = MapCtrl.ToWorldPosWithHeight(ctrl.CurPathGrid - model.corePos);
			Vector3 moveForward = vector - transformPos;
			if (!ctrl.CurGridIsFirstPathGrid())
			{
				int num2 = ctrl.CurPathGrid.x - ctrl.LastPathGrid.x;
				if (num2 > 0)
				{
					ChangeFaceTo(FaceTo.Right);
				}
				else if (num2 < 0)
				{
					ChangeFaceTo(FaceTo.Left);
				}
			}
			Vector3 moveStep = GetMoveStep(moveForward, num, deltaTime);
			if (moveStep.magnitude >= moveForward.magnitude || moveForward.magnitude <= 0.01f)
			{
				if (ctrl.CurPathGrid == movePosEnd)
				{
					UpdatePosition(MapCtrl.ToWorldPosWithHeight(movePosEnd - model.corePos));
					DispathViewMoveEvent(movePosEnd, ctrl, stay: true);
					StopMove();
				}
				else
				{
					ctrl.NextPathGrid();
					UpdatePosition(vector);
				}
			}
			else
			{
				Vector3 vector2 = transformPos + moveStep;
				UpdatePosition(vector2);
				DispathViewMoveEvent(MapGridLayout.inst.ToGridPos(vector2), ctrl, stay: false);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("移动出错, 错误信息: " + ex.ToString());
			UpdatePosition(MapCtrl.ToWorldPosWithHeight(movePosEnd - model.corePos));
			StopMove();
		}
		CheckContentVisible();
	}

	private void DispathViewMoveEvent(GridVector pos, BaseUnitCtrl unit, bool stay)
	{
		BattleEventParam.UnitViewMoveParam.pos = pos;
		BattleEventParam.UnitViewMoveParam.unit = unit;
		BattleEventParam.UnitViewMoveParam.isStay = stay;
		BattleEventSystem.Inst.DispatchEvent(106, BattleEventParam.UnitViewMoveParam);
	}

	public void BeginJump(Action finish)
	{
		_animCtrl.PlayAnim(AnimState.run_no_loop);
		WMTimer.Delay(0.3f, finish);
	}

	public float PlayAnimReturnDuration(AnimState state, bool forcePlay = false)
	{
		if (_animCtrl != null)
		{
			_animCtrl.PlayAnim(state, 0f, forcePlay);
			return _animCtrl.GetAnimDuration(state);
		}
		return 0f;
	}

	public void PlayAnim(AnimState state, bool forcePlay = false, bool checkAnimGroup = true)
	{
		if (_animCtrl != null)
		{
			_animCtrl.PlayAnim(state, 0f, forcePlay, 1f, checkAnimGroup);
		}
	}

	public void PlayAnim(AnimState state, CallbackVoid finished)
	{
		if (_animCtrl == null)
		{
			return;
		}
		PlayAnim(state, forcePlay: true);
		if (finished != null)
		{
			_playAnimFinished = finished;
			_playAnimTimer = WMTimer.Delay(_animCtrl.GetAnimDuration(state), () =>
			{
				_playAnimFinished = null;
				finished();
			});
		}
	}

	private void FinishPlayAnimCallback()
	{
		WMTimer.Cancel(_playAnimTimer);
		_playAnimTimer = null;
		if (_playAnimFinished != null)
		{
			_playAnimFinished();
		}
		_playAnimFinished = null;
	}

	public void PlayDefaultAnim()
	{
		if (ctrl.UnitAI is ISPGMode)
		{
			_defaultState = AnimState.idle;
		}
		else if (_curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill01)
		{
			_defaultState = AnimState.assista;
		}
		else if (_curAnimCtrlType == AnimCtrollerType.Normal_Ready_Skill02)
		{
			_defaultState = AnimState.assista;
		}
		else
		{
			_defaultState = AnimState.idle;
		}
		PlayAnim(_defaultState);
	}

	public void SetDefaultAnim(AnimState defaultState)
	{
		_defaultState = defaultState;
	}

	public void PlayHit()
	{
		if (model.canPlayHit)
		{
			PlayAnim(AnimState.hit);
		}
		if ((int)model.Armor > 0)
		{
			WMTimer.Delay(0.1f, () =>
			{
				BaseBattleScene.inst.UnitShadowEffect.DoShake(_spineTs.gameObject, !UnitForcesManager.Inst.IsPlayerFriend(model.unitForce));
			});
		}
	}

	public float PlayReady(BaseUnitCtrl target)
	{
		if (target == null)
		{
			Debug.LogWarning("播放准备动作时,当前target == null?");
			return PlayAttack01Ready();
		}
		if (!target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return PlayAttack01Ready();
		}
		return PlayAttack02Ready();
	}

	public void PlayTreat()
	{
		if (Define.CardIdIsSelf(model.cardId))
		{
			PlayAnim(AnimState.treat);
		}
	}

	public float PlayAttack01Ready()
	{
		PlayAnim(AnimState.att01_ready01);
		return _animCtrl.GetAnimDuration(AnimState.att01_ready01);
	}

	private float PlayAttack02Ready()
	{
		if (model.ArmySoldier == ArmySoldier.LandSelfGun)
		{
			PlayAnim(AnimState.att02_ready02, forcePlay: true);
			return 0f;
		}
		PlayAnim(AnimState.att02_ready01);
		return _animCtrl.GetAnimDuration(AnimState.att02_ready01);
	}

	public void PlaySkillReadyAction(SkillInfo skillInfo)
	{
		string readyAction = skillInfo.skBase.readyAction;
		if (string.IsNullOrEmpty(readyAction))
		{
			Debug.LogError("t_skill_new配置表未配置ready_action技能准备动作, 技能Id:" + skillInfo.ID);
			return;
		}
		try
		{
			AnimState state = (AnimState)Enum.Parse(typeof(AnimState), readyAction);
			_animCtrl.PlayAnim(state);
		}
		catch
		{
			Debug.LogError("t_skill_new配置表配置ready_action技能准备动作名错误, 技能Id:" + skillInfo.ID + "  动作:" + readyAction);
		}
	}

	public void ReplaceAnim(AnimState newAnim, AnimState oldAnim)
	{
		_animCtrl.ReplaceAnim(newAnim, oldAnim);
	}

	public void RevertAnim(AnimState animState)
	{
		_animCtrl.RevertAnim(animState);
	}

	public void UpdatePosition(Vector3 targetPos)
	{
		transform.position = targetPos;
	}

	public Vector3 GetMoveStep(Vector3 moveForward, float moveSpeed, float deltaTime)
	{
		return moveForward.normalized * moveSpeed * deltaTime;
	}

	protected virtual void CalcBloodAnchorPos()
	{
		List<GridVector> gridsPosOffset = GridVectorHelper.GetGridsPosOffset(_collider, transform.localEulerAngles.y / 90f % 2f == 1f);
		bloodAnchor = transform.Find("content/BloodAnchor");
		if (bloodAnchor == null)
		{
			bloodAnchor = new GameObject("BloodAnchor").transform;
			bloodAnchor.parent = transform;
		}
		float x = gameObject.transform.localScale.x;
		if (gridsPosOffset.Count > 1)
		{
			RectInt rectBoundary = GridVectorHelper.GetRectBoundary(gridsPosOffset);
			bloodAnchor.localPosition = new Vector3(0f, 0.1f, (float)(-rectBoundary.height) / 2f / x);
		}
		else
		{
			bloodAnchor.localPosition = new Vector3(0f, 0.1f, -0.5f / x);
		}
		_bloodOriginPos = bloodAnchor.localPosition;
	}

	public void OffsetBloodBar()
	{
		bloodAnchor.localPosition = _bloodOriginPos + BLOOD_BAR_OFFSET;
	}

	public void RevertBloolBar()
	{
		bloodAnchor.localPosition = _bloodOriginPos;
	}

	public void InitBloodBar(bool hide)
	{
		if (!model.isBlock)
		{
			bottomBar = UnitBottomBarCtrl.Create(BaseBattleScene.inst.GetUIAnchor(), ctrl);
			if (hide)
			{
				SetBottomBarState(show: false);
			}
		}
	}

	public void RefreshOnModifyUnitForces()
	{
		DestroyBloodBar();
		InitBloodBar(hide: false);
		HotBehaviour.Destroy(_noActionSign);
		InitNoActionSign();
	}

	public void DestroyBloodBar()
	{
		if (bottomBar != null)
		{
			UnityEngine.Object.Destroy(bottomBar.gameObject);
			bottomBar = null;
		}
	}

	public void RefreshHpBarWithoutNum()
	{
		if (!(bottomBar == null))
		{
			float hpRatio = (float)(int)model.Hp / (float)(int)model.MaxHp;
			bottomBar.SetHpRatio(hpRatio);
		}
	}

	public void RefreshHpBar(float ratio)
	{
		if (!(bottomBar == null))
		{
			bottomBar.SetHpRatio(ratio);
		}
	}

	public void SetBottomBarState(bool show)
	{
		if (_hideContent)
		{
			show = false;
		}
		if ((object)bottomBar != null)
		{
			bottomBar.SetContentState(show);
		}
	}

	public bool GetBottomBarState()
	{
		if (bottomBar == null)
		{
			return false;
		}
		return bottomBar.GetContentState();
	}

	public void RefreshArmorWithoutNum()
	{
		if (!(bottomBar == null))
		{
			float armorRatio = 0f;
			if ((int)model.MaxArmor > 0)
			{
				armorRatio = (float)(int)model.Armor / (float)(int)model.MaxArmor;
			}
			bottomBar.SetArmorRatio(armorRatio);
		}
	}

	public void RefreshArmorBar(float ratio)
	{
		if (!(bottomBar == null))
		{
			bottomBar.SetArmorRatio(ratio);
		}
	}

	public void ShowVirtualHpBar(float ratio, bool isRepair)
	{
		if (!(bottomBar == null))
		{
			bottomBar.ShowHpAnimation(ratio, isRepair);
		}
	}

	public void ShowVirtualArmorBar(float ratio, bool isRepair)
	{
		if (!(bottomBar == null))
		{
			bottomBar.ShowArmorAnimation(ratio, isRepair);
		}
	}

	public void HideVirtualBloodBar()
	{
		if (!(bottomBar == null))
		{
			bottomBar.HideVirtualAnimation();
		}
	}

	public void OnViewHide(Action fadeoutComplete, bool destroy)
	{
		if (destroy)
		{
			DestroyBloodBar();
		}
		else if ((object)bottomBar != null)
		{
			bottomBar.OnDead();
		}
		HideContent();
		fadeoutComplete?.Invoke();
	}

	public virtual void HideContent()
	{
		_hideContent = true;
		if (_collider != null)
		{
			_collider.enabled = false;
		}
		HideSpine();
		ShowAlwaysEffect(show: false);
		SetBottomBarState(show: false);
	}

	public bool CurrentContentActive()
	{
		if (_spineMesh != null)
		{
			return _spineMesh.enabled;
		}
		return true;
	}

	public void CheckContentVisible()
	{
		if (MapCtrl.inst.hasFOW && !UnitForcesManager.Inst.IsPlayerFriend(model.unitForce))
		{
			if (BattleFogOfWarLogic.inst.IsUnitVisible(model) && !_isDead)
			{
				ShowContent(showSpine: true, showAlwaysEffect: true);
				return;
			}
			HideContent();
			ShowAlwaysEffect(show: false);
		}
	}

	public void ShowContent(bool showSpine, bool showAlwaysEffect)
	{
		_hideContent = false;
		_content.localPosition = _originContentPos;
		if (_collider != null && !model.IsDead)
		{
			_collider.enabled = true;
		}
		if (showSpine)
		{
			ShowSpine();
		}
		if (showAlwaysEffect)
		{
			ShowAlwaysEffect(show: true);
		}
	}

	public bool ProcessTopAnchorInFOW()
	{
		if (!_hasMoveHead)
		{
			ShowContent(showSpine: true, showAlwaysEffect: false);
			_hideContent = true;
			_content.localPosition = Define.HIDE_POS;
			WMTimer.Delay(3f, () =>
			{
				_hasMoveHead = true;
				CheckRecordHeadAnchorPos();
				_content.localPosition = _originContentPos;
				if (_hideContent)
				{
					HideContent();
				}
			});
			return true;
		}
		return false;
	}

	public void ShowSpine()
	{
		if (_spineMesh != null)
		{
			_spineMesh.enabled = true;
		}
		if (!_hasMoveHead)
		{
			WMTimer.Delay(3f, () =>
			{
				CheckRecordHeadAnchorPos();
			});
			_hasMoveHead = true;
		}
		SetShadowState(show: true);
	}

	public void SetShadowState(bool show)
	{
		if (!(_shadow == null))
		{
			if (_needShadow)
			{
				_shadow.SetActive(show);
			}
			else
			{
				_shadow.SetActive(value: false);
			}
		}
	}

	public void HideSpine()
	{
		if (_spineMesh != null)
		{
			_spineMesh.enabled = false;
		}
		SetShadowState(show: false);
	}

	protected void DispathDeadFinishEvent()
	{
		UnitDeadEventParam unitDeadEventParam = new UnitDeadEventParam();
		unitDeadEventParam.ActorId = model.dynamicId;
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.UnitDeadFinish, unitDeadEventParam);
	}

	public virtual void OnDead()
	{
		ctrl.MarkDead();
		StartCoroutine(Dead());
	}

	public void DeadDontWaitTimeline()
	{
		_deadDontWaitTimeline = true;
	}

	private IEnumerator Dead()
	{
		_undoDead = false;
		_isDead = true;
		yield return 0;
		while (_hasTimelineSpine && !_deadDontWaitTimeline)
		{
			yield return 0;
		}
		_collider.enabled = false;
		if ((object)bottomBar != null)
		{
			bottomBar.OnDead();
		}
		HideNoActionSign();
		if (_animCtrl != null)
		{
			_animCtrl.OnDead();
			PlayAnim(AnimState.die, DispathDeadFinishEvent);
		}
		else
		{
			DispathDeadFinishEvent();
		}
		if (!_hasTimelineSpine)
		{
			ShowDeadEffect();
		}
		WMTimer.Delay(0.5f, () =>
		{
			if (!_undoDead)
			{
				ShowAlwaysEffect(show: false);
				SetShadowState(show: false);
			}
		});
		WMTimer.Delay(2.5f, () =>
		{
			if (!_undoDead)
			{
				HideAllWhenDeadDelay();
			}
		});
		if (!model.dontClear)
		{
			model.RemovePosRecordOnMap();
		}
		GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.Defeat, (int)model.unitForce);
	}

	private void HideAllWhenDeadDelay()
	{
		if (_deadDontWaitTimeline && _hasTimelineSpine)
		{
			ForceTimelineAllFinish();
		}
		if (!model.dontClear)
		{
			HideContent();
		}
		ctrl.Remove();
		_hideAllWhenDead = true;
	}

	public void HideAll()
	{
		ShowAlwaysEffect(show: false);
		SetShadowState(show: false);
		if (!model.dontClear)
		{
			HideContent();
		}
	}

	public void OnViewBeAttacked(BaseUnitCtrl caster, int damageHp)
	{
		if (damageHp == 0 && _animCtrl != null)
		{
			_animCtrl.PlayAnim(AnimState.dodge);
		}
	}

	public void ChangeFaceTo(FaceTo faceTo)
	{
		if (UnitAnimGroup.inst != null && UnitAnimGroup.inst.IsInGroup(this))
		{
			return;
		}
		if (_skeletonMecanim != null && _skeletonMecanim.skeleton != null)
		{
			FaceTo faceTo2 = ((_skeletonMecanim.skeleton.ScaleX != 1f) ? FaceTo.Left : FaceTo.Right);
			if (faceTo2 != faceTo)
			{
				if (shieldCtrl != null)
				{
					shieldCtrl.MoveOut();
				}
				_skeletonMecanim.skeleton.ScaleX = ((faceTo == FaceTo.Right) ? 1 : (-1));
				UpdateEffectPosAndAngle(faceTo);
				WMTimer.WaitForSeveralFrame(2, () =>
				{
					if (shieldCtrl != null)
					{
						shieldCtrl.MoveIn();
					}
				});
			}
		}
		if (!_hasTimelineSpine || !(_timelineSpineRenderer != null))
		{
			return;
		}
		SkeletonAnimation component = _timelineSpineRenderer.GetComponent<SkeletonAnimation>();
		if (!(component != null))
		{
			return;
		}
		FaceTo faceTo3 = ((component.skeleton.ScaleX != 1f) ? FaceTo.Left : FaceTo.Right);
		if (faceTo3 != faceTo)
		{
			component.skeleton.ScaleX = ((faceTo == FaceTo.Right) ? 1 : (-1));
			if (_timelineEffectPosTS != null)
			{
				Vector3 localScale = _timelineEffectPosTS.localScale;
				localScale.x *= -1f;
				_timelineEffectPosTS.localScale = localScale;
			}
		}
	}

	public void FaceToTarget(BaseUnitCtrl temp)
	{
		FaceToTarget(temp.model.pos);
	}

	public void FaceToTarget(GridVector pos)
	{
		if (pos.x > model.pos.x)
		{
			model.ChangeFaceTo(FaceTo.Right);
			ChangeFaceTo(FaceTo.Right);
		}
		else if (pos.x < model.pos.x)
		{
			model.ChangeFaceTo(FaceTo.Left);
			ChangeFaceTo(FaceTo.Left);
		}
	}

	public FaceTo GetVirtualFaceTo()
	{
		return (!(_skeletonMecanim == null) && _skeletonMecanim.skeleton != null && _skeletonMecanim.skeleton.ScaleX != 1f) ? FaceTo.Left : FaceTo.Right;
	}

	public void SetDefaultIndicatorDir()
	{
		IndicatorDir specialDir = UnitHelper.GetSpecialDir(model.cardId);
		if (specialDir == IndicatorDir.None)
		{
			if (GetVirtualFaceTo() == FaceTo.Right)
			{
				model.ChangeIndicatorDir(IndicatorDir.Right);
			}
			else
			{
				model.ChangeIndicatorDir(IndicatorDir.Left);
			}
		}
		else
		{
			model.ChangeIndicatorDir(specialDir);
		}
	}

	public virtual void SetColor(UnitSpineColorType color, bool force = false)
	{
		EndFlash();
		if (force)
		{
			IgnoreAreadyActed(ignore: true);
		}
		switch (color)
		{
		case UnitSpineColorType.Gray:
			SmoothToGray();
			break;
		case UnitSpineColorType.Red:
			SetFlashColor(Color.black, _redAddFlash);
			break;
		case UnitSpineColorType.Green:
			SetFlashColor(Color.black, _greenAddFlash);
			break;
		default:
			if (_isGray)
			{
				SmoothBackGray();
			}
			break;
		}
		_spineRenderer.SetPropertyBlock(_mpb);
		if (_hasTimelineSpine)
		{
			_timelineSpineRenderer.SetPropertyBlock(_mpb);
		}
		if (force)
		{
			IgnoreAreadyActed(ignore: false);
		}
	}

	public void RevertColor()
	{
		if (IsShowOriginColor())
		{
			SetColor(UnitSpineColorType.Origin);
		}
		else
		{
			SetColor(UnitSpineColorType.Gray);
		}
	}

	private void EndFlash()
	{
		if (_flashing)
		{
			FlashColorSet(Color.black);
			_flashing = false;
		}
	}

	public virtual void SetFlashColor(Color startColor, Color endColor)
	{
		_flashColor = startColor;
		_flashEndColor = endColor;
		_flashing = true;
	}

	private void Flash()
	{
		_flashing = true;
		if (_flashColorAdd)
		{
			_flashColorTick += Time.deltaTime;
			if (_flashColorTick >= _flashInterval)
			{
				_flashColorTick = _flashInterval;
				_flashColorAdd = false;
			}
		}
		else
		{
			_flashColorTick -= Time.deltaTime;
			if (_flashColorTick <= 0f)
			{
				_flashColorTick = 0f;
				_flashColorAdd = true;
			}
		}
		FlashColorSet(Color.Lerp(_flashEndColor, _flashColor, _flashColorTick / _flashInterval));
	}

	private void FlashColorSet(Color flashColor)
	{
		_mpb.SetColor(ShaderPropertyToID._AddColor, flashColor);
		_spineRenderer.SetPropertyBlock(_mpb);
	}

	private void SmoothToGray()
	{
		if (!_isGray)
		{
			if (_grayTweener != null)
			{
				_grayTweener.Kill();
				_mpb.SetFloat(ShaderPropertyToID._Gray, 0f);
				_spineRenderer.SetPropertyBlock(_mpb);
			}
			float gray = 0f;
			_grayTweener = DOTween.To(() => gray, (float c) =>
			{
				_isGray = true;
				gray = c;
				_mpb.SetFloat(ShaderPropertyToID._Gray, c);
				_spineRenderer.SetPropertyBlock(_mpb);
			}, 1f, 0.3f);
		}
	}

	private void SmoothBackGray()
	{
		if (_isGray)
		{
			if (_grayTweener != null)
			{
				_grayTweener.Kill();
				_mpb.SetFloat(ShaderPropertyToID._Gray, 1f);
				_spineRenderer.SetPropertyBlock(_mpb);
			}
			float gray = 1f;
			_grayTweener = DOTween.To(() => gray, (float c) =>
			{
				_isGray = false;
				gray = c;
				_mpb.SetFloat(ShaderPropertyToID._Gray, c);
				_spineRenderer.SetPropertyBlock(_mpb);
			}, 0f, 0.3f);
		}
	}

	public virtual void ShowOutline(Color outlineColor, float width = 0.98f)
	{
		_mpb.SetColor(ShaderPropertyToID._LineColor, outlineColor);
		width = Mathf.Clamp(0f, 0.98f, width);
		_mpb.SetFloat(ShaderPropertyToID._LineOn, 1f);
		_spineRenderer.SetPropertyBlock(_mpb);
	}

	public virtual void HideOutline()
	{
		_mpb.SetFloat(ShaderPropertyToID._LineOn, 1f);
		_mpb.SetColor(ShaderPropertyToID._LineColor, Define.DefaultOutlineColor);
		_spineRenderer.SetPropertyBlock(_mpb);
	}

	public virtual void Dark(MaterialPropertyBlock prop)
	{
		if (!ctrl.model.IsDead)
		{
			_mpb.SetFloat(ShaderPropertyToID._MinLight, 0.5f);
			_mpb.SetFloat(ShaderPropertyToID._LightScale, 1f);
			if (ctrl.UnitAI.AlreadyActed)
			{
				SetColor(UnitSpineColorType.Gray);
			}
			else
			{
				SetColor(UnitSpineColorType.Origin);
			}
			_spineRenderer.SetPropertyBlock(_mpb);
		}
	}

	public virtual void Lit(MaterialPropertyBlock prop)
	{
		if (!ctrl.model.IsDead)
		{
			if (IsShowOriginColor())
			{
				SetNormalMatParam();
				return;
			}
			_mpb.SetFloat(ShaderPropertyToID._MinLight, 1f);
			_mpb.SetFloat(ShaderPropertyToID._LightScale, 0.4f);
			SetColor(UnitSpineColorType.Gray);
			_spineRenderer.SetPropertyBlock(_mpb);
		}
	}

	public virtual void ShowSelectLit()
	{
		_mpb.SetFloat(ShaderPropertyToID._MinLight, 1f);
		_mpb.SetFloat(ShaderPropertyToID._LightScale, 0.4f);
		SetColor(UnitSpineColorType.Origin);
		_spineRenderer.SetPropertyBlock(_mpb);
	}

	public void IgnoreAreadyActed(bool ignore)
	{
		_ignoreAreadyActed = ignore;
	}

	private bool IsShowOriginColor()
	{
		if (_ignoreAreadyActed)
		{
			return true;
		}
		return !ctrl.UnitAI.AlreadyActed || RoundManager.inst.CurCorpsTurn != model.unitForcesData;
	}

	public void LitIntensity(float percent)
	{
		_mpb.SetFloat(ShaderPropertyToID._Intensity, BattleLitIntensity.inst.ColorIntensityByPercent(percent));
		if (_spineRenderer != null)
		{
			_spineRenderer.SetPropertyBlock(_mpb);
		}
	}

	public void Revert()
	{
		_mpb.SetFloat(ShaderPropertyToID._Intensity, BattleLitIntensity.ORIGIN_COLOR_INTENSITY);
		if (_spineRenderer != null)
		{
			_spineRenderer.SetPropertyBlock(_mpb);
		}
	}

	public void UpdateAngle()
	{
		float x = GameCamera.inst.camera3D.transform.localEulerAngles.x;
		if (_lastAngle != x)
		{
			UpdateAngleInternal(x);
			_lastAngle = x;
		}
		Vector3 localPosition = _spineTs.localPosition;
		if (x > 70f)
		{
			float z = transform.localPosition.z;
			if (z != _lastViewZ)
			{
				_lastViewZ = z;
				int y = MapGridLayout.inst.gridData.rightTopPos.y;
				int y2 = model.pos.y;
				_spineTs.localPosition = new Vector3(localPosition.x, 0.011f * (float)(y - y2 + 1) + _yOffsetOfSpine + specialOffsetWhenLookDown, localPosition.z);
			}
		}
	}

	private float GetZOffset()
	{
		return (float)(model.dynamicId % 10) * 0.001f;
	}

	private void UpdateAngleInternal(float angle)
	{
		_spineTs.localEulerAngles = new Vector3(angle, 0f, 0f);
		if (_hasTimelineSpine)
		{
			_skillTL.transform.localEulerAngles = new Vector3(angle, 0f, 0f);
		}
		if (_mat == null)
		{
			Debug.LogError("Spine出错：" + gameObject.name);
			return;
		}
		Vector3 localPosition = _spineTs.localPosition;
		if (specialOffsetWhenLookDown > 0.01f)
		{
			Vector3 localPosition2 = new Vector3(localPosition.x, 0f, localPosition.z);
			int y = MapGridLayout.inst.gridData.rightTopPos.y;
			int y2 = model.pos.y;
			float t = (angle - 65f) / 25f;
			localPosition2.y = Mathf.Lerp(0.01f + _yOffsetOfSpine, 0.011f * (float)(y - y2 + 1) + _yOffsetOfSpine + specialOffsetWhenLookDown, t);
			_spineTs.localPosition = localPosition2;
		}
		else if (_lastAngle < 70f && angle > 70f)
		{
			_lastViewZ = float.MaxValue;
			_spineTs.localPosition = new Vector3(localPosition.x, 0.01f + _yOffsetOfSpine, localPosition.z);
			_mpb.SetFloat(ShaderPropertyToID._DepthAngle, 0f);
			_mat.SetFloat(ShaderPropertyToID._ZTEST, 0f);
			_spineRenderer.SetPropertyBlock(_mpb);
			if (_hasTimelineSpine)
			{
				_timelineSpineRenderer.SetPropertyBlock(_mpb);
			}
		}
		else if (angle < 70f)
		{
			_spineTs.localPosition = new Vector3(localPosition.x, _yOffsetOfSpine, localPosition.z);
			if (model.isBigUnit)
			{
				angle = 0f;
			}
			_mpb.SetFloat(ShaderPropertyToID._DepthAngle, 0f - angle);
			_mat.SetFloat(ShaderPropertyToID._ZTEST, 2f);
			_spineRenderer.SetPropertyBlock(_mpb);
			if (_hasTimelineSpine)
			{
				_timelineSpineRenderer.SetPropertyBlock(_mpb);
			}
		}
	}

	public virtual void OnEnterBattle(CallBackVoid onEnterFinished)
	{
		UnitAudioForAnimator unitAudioForAnimator = gameObject.RequireHotComponent<UnitAudioForAnimator>();
		unitAudioForAnimator.Init(ctrl);
		if (UnitForcesManager.Inst.IsPlayerFriend(model.unitForce))
		{
			ShowBirthEffect();
			ShowContent(showSpine: false, showAlwaysEffect: false);
			ShowSpine();
			PlayAnim(AnimState.start);
			WMTimer.Delay(0.6f, () =>
			{
				onEnterFinished?.Invoke();
				CreateAlwaysEffect();
				CreateAlwaysEffectOnFoot();
			});
			BattleFogOfWarLogic.inst?.AddUnitFOW(ctrl);
		}
		else if (!MapCtrl.inst.hasFOW)
		{
			ShowBirthEffect();
			ShowContent(showSpine: false, showAlwaysEffect: false);
			WMTimer.Delay(0.35f, () =>
			{
				ShowSpine();
				PlayAnim(AnimState.start);
				onEnterFinished?.Invoke();
				CreateAlwaysEffect();
				CreateAlwaysEffectOnFoot();
			});
		}
		else
		{
			WMTimer.Delay(0.35f, () =>
			{
				onEnterFinished?.Invoke();
				CreateAlwaysEffect();
				CreateAlwaysEffectOnFoot();
				CheckContentVisible();
			});
		}
	}

	protected virtual void SetNormalMatParam()
	{
		_mpb.SetFloat(ShaderPropertyToID._MinLight, 1f);
		_mpb.SetFloat(ShaderPropertyToID._LightScale, 0.4f);
		SetColor(UnitSpineColorType.Origin);
		_spineRenderer.SetPropertyBlock(_mpb);
	}

	public void EntryRest()
	{
		SetColor(UnitSpineColorType.Gray);
		SetAISelectSign(isSelect: false);
		CheckContentVisible();
	}

	public void EntryNewRound()
	{
		SetColor(UnitSpineColorType.Origin);
	}

	public void CannotBeAttacked()
	{
		if (MapCtrl.inst.IsGridVisible(model) && (object)bottomBar != null)
		{
			bottomBar.ShowCannotBeAttackedSign();
		}
	}

	public void CancelCannotBeAttacked()
	{
		if ((object)bottomBar != null)
		{
			bottomBar.HideCannotBeAttackedSign();
		}
	}

	public void CanBeAttackedRightNow(ArmySoldier attackerType)
	{
		if (!MapCtrl.inst.IsGridVisible(model))
		{
			return;
		}
		if (attackerType == ArmySoldier.RepairVehicle || attackerType == ArmySoldier.AirTransport)
		{
			SetColor(UnitSpineColorType.Green);
			ShowOutline(Define.OutlineGreenColor);
			return;
		}
		if (_attackSign == null)
		{
			_attackSign = EffectDefine.GetAttackableSignBySize(_size).gameObject;
			Common.SetParent(_attackSign.transform, GetSignAnchor());
			_attackSign.transform.localPosition = new Vector3(0f, 0.01f, 0f);
		}
		_attackSign.SetActive(value: true);
		SetColor(UnitSpineColorType.Red);
		ShowOutline(Color.red);
	}

	public void CanBeSkillSelected(SkillType skillType)
	{
		if (!MapCtrl.inst.IsGridVisible(model))
		{
			return;
		}
		bool flag = skillType == SkillType.Recover;
		SetColor((!flag) ? UnitSpineColorType.Red : UnitSpineColorType.Green);
		if (flag)
		{
			if (_skillSignGreen == null)
			{
				_skillSignGreen = EffectDefine.GetSelectCubeGreenEffBySize(_size).gameObject;
				Common.SetParent(_skillSignGreen.transform, GetSignAnchor());
				_skillSignGreen.transform.localPosition = new Vector3(0f, 0.01f, 0f);
			}
			_skillSignGreen.SetActive(value: true);
		}
		else
		{
			if (_skillSign == null)
			{
				_skillSign = EffectDefine.GetSkillSelectSignBySize(_size).gameObject;
				Common.SetParent(_skillSign.transform, GetSignAnchor());
				_skillSign.transform.localPosition = new Vector3(0f, 0.01f, 0f);
			}
			_skillSign.SetActive(value: true);
		}
	}

	public void CancelCanBeAttaked()
	{
		HideOutline();
		if ((object)bottomBar != null)
		{
			bottomBar.HideAttackSign();
		}
		HideAttackSign();
		if (model.isSupBigUnit)
		{
			HideWeaknessEff();
		}
		RevertColor();
	}

	public void CancelCanBeAttackedRightNow()
	{
		if ((object)bottomBar != null)
		{
			bottomBar.HideAttackSign();
		}
		HideAttackSign();
		RevertColor();
	}

	public void CancelCanBeSkillSelected()
	{
		if ((object)bottomBar != null)
		{
			bottomBar.ShowSelfSkillSign(show: false);
		}
		Select(isSelect: false, isAttack: false, null, null, attackBack: false, GridVector.zero);
		RevertColor();
		if ((object)_skillSign != null)
		{
			_skillSign.SetActive(value: false);
		}
		if ((object)_skillSignGreen != null)
		{
			_skillSignGreen.SetActive(value: false);
		}
	}

	private void HideAttackSign()
	{
		if (_attackSign != null)
		{
			_attackSign.SetActive(value: false);
		}
	}

	protected virtual Transform GetSignAnchor()
	{
		return _content;
	}

	public void Select(bool isSelect, bool isAttack, BaseUnitCtrl attacker, SkillInfo skillInfo, bool attackBack, GridVector hitPos)
	{
		bool flag = UnitForcesManager.Inst.IsFriend(RoundManager.inst.CurCorpsTurn.forces, model.unitForce);
		if (attackBack)
		{
			flag = !flag;
		}
		if (isSelect)
		{
			if (flag)
			{
				ShowOutline(Define.OutlineGreenColor);
				SetColor(UnitSpineColorType.Green);
			}
			else
			{
				ShowOutline(Color.red);
			}
		}
		else
		{
			HideOutline();
		}
		Vector3 vector = ShowSelectCubeTip(isSelect, flag, hitPos);
		if (isSelect)
		{
			if (_attackSign != null)
			{
				_attackSignActive = _attackSign.activeInHierarchy;
				if (_attackSign.activeInHierarchy)
				{
					HideAttackSign();
				}
			}
		}
		else if (UnitSignCtrl.inst.CanbeAttackRightNow(ctrl) && _attackSignActive)
		{
			_attackSign.SetActive(value: true);
			_attackSignActive = false;
		}
		if (isSelect)
		{
			if (attacker != null)
			{
				GameCamera.inst.LookAtSmooth((vector + attacker.transform.position) / 2f);
			}
			else
			{
				GameCamera.inst.LookAtSmooth(vector);
			}
		}
		if (isAttack)
		{
			if (isSelect)
			{
				if ((object)bottomBar != null)
				{
					bottomBar.ShowAttackSign(flag, vector);
				}
			}
			else if ((object)bottomBar != null)
			{
				bottomBar.HideAttackSign();
			}
		}
		else if (skillInfo != null && skillInfo.skBase.SkillTargets.ContainsKey(SkillTargets.Self))
		{
			if ((object)bottomBar != null)
			{
				bottomBar.ShowSelfSkillSign(isSelect);
			}
		}
		else if (isSelect)
		{
			if ((object)bottomBar != null)
			{
				bottomBar.ShowAttackSign(flag, vector);
			}
		}
		else if ((object)bottomBar != null)
		{
			bottomBar.HideAttackSign();
		}
	}

	private Vector3 ShowSelectCubeTip(bool show, bool isFriendTurn, GridVector hitPos)
	{
		if (hitPos == null || hitPos.IsInvalid)
		{
			_tempOffset = _zeroPos;
		}
		else
		{
			GridVector viewCenterPos = GetViewCenterPos();
			float num = 0f;
			if (_size.y % 2 == 0)
			{
				num = -0.5f;
			}
			float num2 = 0f;
			if (_size.x % 2 == 0)
			{
				num2 = -0.5f;
			}
			_tempOffset.x = (float)(hitPos.x - viewCenterPos.x) + num2;
			_tempOffset.y = 0.01f;
			_tempOffset.z = (float)(hitPos.y - viewCenterPos.y) + num;
		}
		if (isFriendTurn)
		{
			if (_selectCubeTipGreen == null)
			{
				_selectCubeTipGreen = EffectDefine.GetSelectCubeGreenEffBySize(_size).gameObject;
				_selectCubeTipGreenTS = _selectCubeTipGreen.transform;
				Common.SetParent(_selectCubeTipGreenTS, GetSignAnchor());
			}
			_selectCubeTipGreen.SetActive(show);
			_selectCubeTipGreenTS.localPosition = _tempOffset;
			return _selectCubeTipGreenTS.position;
		}
		if (_selectCubeTip == null)
		{
			_selectCubeTip = EffectDefine.GetSelectCubeEffBySize(_size).gameObject;
			_selectCubeTipTS = _selectCubeTip.transform;
			Common.SetParent(_selectCubeTipTS, GetSignAnchor());
		}
		_selectCubeTip.SetActive(show);
		_selectCubeTipTS.localPosition = _tempOffset;
		return _selectCubeTipTS.position;
	}

	public void SetAISelectSign(bool isSelect)
	{
		if (isSelect)
		{
			bool flag = UnitForcesManager.Inst.IsPlayerFriend(model.unitForce);
			ShowOutline((!flag) ? Color.red : Color.green);
		}
		else
		{
			HideOutline();
		}
	}

	public void SetHeight()
	{
		if (model.isBigUnit && !model.isBlock)
		{
			List<GridVector> occupyGrids = model.GetOccupyGrids();
			float num = 0f;
			for (int i = 0; i < occupyGrids.Count; i++)
			{
				float a = MapCtrl.inst.gridCtrl.GetByPos(occupyGrids.get_Item(i))?.height ?? 0f;
				num = Mathf.Max(a, num);
			}
			Vector3 localPosition = transform.localPosition;
			transform.localPosition = new Vector3(localPosition.x, num, localPosition.z);
		}
		else
		{
			float y = MapCtrl.inst.gridCtrl.GetByPos(model.OriginPos)?.height ?? 0f;
			Vector3 localPosition2 = transform.localPosition;
			transform.localPosition = new Vector3(localPosition2.x, y, localPosition2.z);
		}
	}

	public string ShowEffect(EffectDefine.EffectType type)
	{
		string effectNameByType = GetEffectNameByType(type);
		ShowEffect(effectNameByType, ignoreDead: false, 5f, attackerOnTheRight: true, type);
		return effectNameByType;
	}

	public string GetEffectNameByType(EffectDefine.EffectType type)
	{
		string key = model.cardId + "_" + model.ModelName;
		if (LogicCache.DicCardEffect.ContainsKey(key))
		{
			return LogicCache.DicCardEffect.get_Item(key).get_Item(EffectDefine.GetExcelColumnName(type));
		}
		return string.Empty;
	}

	public void ShowEffectWithAudio(string effectName, BaseUnitCtrl attacker, GameObject anchor)
	{
		GameObject gameObject = ShowOneEffect(effectName);
		if ((bool)gameObject)
		{
			EffectAudioHot effectAudioHot = gameObject.RequireHotComponent<EffectAudioHot>();
			string cardId = ((!(attacker == null)) ? attacker.model.cardId.ToString() : "0");
			effectAudioHot.SetKeyForAudio(effectName, cardId);
			if ((bool)anchor)
			{
				Common.SetParent(gameObject.transform, anchor.transform);
			}
		}
	}

	public void ShowMoveEffect()
	{
		int subTypeB = (int)((model.ArmySoldier != ArmySoldier.Humanoid) ? model.ArmySoldier : ArmySoldier.Commander);
		GameAudioManger.Inst.PlayBattleSoundEffectByTwoSubType(BattleSoundEffectType.Move, (int)model.ArmySpecify, subTypeB);
		string effectNameByType = GetEffectNameByType(EffectDefine.EffectType.Move);
		if (string.IsNullOrEmpty(effectNameByType))
		{
			if (model.ArmyTypes.Contains(ArmyType.Air))
			{
				ShowEffect("VFX_airDash");
			}
			else
			{
				ShowEffect("VFX_Dust01");
			}
		}
		else
		{
			ShowEffect(effectNameByType);
		}
	}

	public void ShowBirthEffect()
	{
		ShowEffect(EffectDefine.EffectType.Start);
	}

	public float ShowDeadEffect()
	{
		string deadEffName = GetEffectNameByType(EffectDefine.EffectType.Dead);
		WMTimer.Delay(0.5f, () =>
		{
			GameObject gameObject = CreateEffect(deadEffName, 5f, attackerOnTheRight: true, EffectDefine.EffectType.Dead);
			gameObject.transform.SetParent(_spineTs);
		});
		return 0.5f;
	}

	public void ShowWeaknessEff()
	{
		_weaknessEff = ShowEffect("VFX_weakness", ignoreDead: false, 0f);
	}

	public void HideWeaknessEff()
	{
		RecycleBuffEffect(_weaknessEff);
	}

	public virtual GameObject ShowOneEffect(string effectName, float duration = 5f)
	{
		if (string.IsNullOrEmpty(effectName))
		{
			return null;
		}
		return ShowEffect(effectName, ignoreDead: false, duration);
	}

	public GameObject ShowBuffEffect(string effectName, float duration = float.MaxValue)
	{
		if (_hasTimelineSpine)
		{
			RoleEffectPool.inst.ShowEffect(GetVirtualFaceTo(), model.ModelName, effectName, _timelineSpineRenderer.transform, duration, attackerRight: true, EffectDefine.EffectType.Other);
		}
		GameObject gameObject = CreateEffect(effectName, duration);
		if (!_buffEffects.Contains(gameObject))
		{
			_buffEffects.Add(gameObject);
		}
		return gameObject;
	}

	public void RecycleBuffEffect(GameObject eff)
	{
		RoleEffectPool.Recycle(eff);
		_buffEffects.Remove(eff);
		eff = null;
	}

	private void CreateAlwaysEffectOnFoot()
	{
		if (!(_alwaysEffectOnFoot != null))
		{
			string effectNameByType = GetEffectNameByType(EffectDefine.EffectType.AlwaysOnFoot);
			if (!string.IsNullOrEmpty(effectNameByType))
			{
				_alwaysEffectOnFoot = CreateEffect(effectNameByType, 2.1474836E+09f);
			}
		}
	}

	private void CreateAlwaysEffect()
	{
		if (_alwaysEffect != null)
		{
			if (!_switchAlways2Effect)
			{
				return;
			}
			HotBehaviour.Destroy(_alwaysEffect);
		}
		_alwaysEffectName = GetEffectNameByType(EffectDefine.EffectType.Always);
		if (!string.IsNullOrEmpty(_alwaysEffectName))
		{
			_switchAlways2Effect = false;
			_alwaysEffect = CreateEffect(_alwaysEffectName, 2.1474836E+09f);
		}
	}

	private bool CreateAlways2Effect()
	{
		string effectNameByType = GetEffectNameByType(EffectDefine.EffectType.Always2);
		if (string.IsNullOrEmpty(effectNameByType))
		{
			return false;
		}
		if (_alwaysEffect != null)
		{
			HotBehaviour.Destroy(_alwaysEffect);
		}
		_alwaysEffectName = effectNameByType;
		_switchAlways2Effect = true;
		_alwaysEffect = CreateEffect(effectNameByType, 2.1474836E+09f);
		return true;
	}

	public void ShowAlwaysEffect(bool show)
	{
		if (_alwaysEffect != null)
		{
			_alwaysEffect.SetActive(show);
		}
		if (show && _alwaysEffect == null)
		{
			CreateAlwaysEffect();
		}
		if (_alwaysEffectOnFoot != null)
		{
			_alwaysEffectOnFoot.SetActive(show);
		}
		if (show && _alwaysEffectOnFoot == null)
		{
			CreateAlwaysEffectOnFoot();
		}
	}

	private void UpdateEffectPosAndAngle(FaceTo faceTo)
	{
		if ((bool)_alwaysEffect)
		{
			RoleEffectPool.inst.UpdatePosAndAngle(_alwaysEffect, faceTo, attackerRight: true);
		}
		if ((bool)_alwaysEffectOnFoot)
		{
			RoleEffectPool.inst.UpdatePosAndAngle(_alwaysEffectOnFoot, faceTo, attackerRight: true);
		}
	}

	private GameObject ShowEffect(string effectName, bool ignoreDead = false, float duration = 5f, bool attackerOnTheRight = true, EffectDefine.EffectType effectType = EffectDefine.EffectType.Other)
	{
		return CreateEffect(effectName, duration, attackerOnTheRight, effectType);
	}

	private GameObject CreateEffect(string effectName, float duration, bool attackerOnTheRight = true, EffectDefine.EffectType effectType = EffectDefine.EffectType.Other)
	{
		if (effectName == "0" || !MapCtrl.inst.IsGridVisible(model))
		{
			return null;
		}
		return RoleEffectPool.inst.ShowEffect(GetVirtualFaceTo(), model.ModelName, effectName, _spineTs, duration, attackerOnTheRight, effectType);
	}

	public void ShowSuppressionEff()
	{
		if (_yazhiGlithTimer != null || !_spineTs)
		{
			return;
		}
		_yazhiGlithTimer = WMTimer.Loop(3f, null, (IParam param) =>
		{
			if (MapCtrl.inst.IsGridVisible(model))
			{
				BaseBattleScene.inst.UnitShadowGlitch.DoGlitch(_spineTs.gameObject, Define.SuppressionGlithColor);
			}
		});
	}

	public void HideSuppressionEff()
	{
		WMTimer.Cancel(_yazhiGlithTimer);
		_yazhiGlithTimer = null;
	}

	public void ShowCoverEff()
	{
		NeedShowCoverBuffCount++;
		ShowCoverEffInternal();
	}

	private void ShowCoverEffInternal()
	{
		if (_coverGlithTimer != null || !_spineTs)
		{
			return;
		}
		_coverGlithTimer = WMTimer.Loop(3f, null, (IParam param) =>
		{
			if (MapCtrl.inst.IsGridVisible(model))
			{
				BaseBattleScene.inst.UnitShadowGlitch.DoGlitch(_spineTs.gameObject, Define.CoverGlithColor);
			}
		});
	}

	public void HideCoverEff()
	{
		NeedShowCoverBuffCount--;
		if (NeedShowCoverBuffCount == 0)
		{
			HideCoverEffInternal();
		}
	}

	private void HideCoverEffInternal()
	{
		WMTimer.Cancel(_coverGlithTimer);
		_coverGlithTimer = null;
	}

	public void ShowHitEffect(string hitEffectName, BaseUnitCtrl attacker, GameObject anchor)
	{
		string text = ((!(attacker == null)) ? attacker.model.cardId.ToString() : "0");
		if ((int)model.Armor <= 0)
		{
			GameObject gameObject = ShowOneEffect(hitEffectName);
			if ((bool)gameObject)
			{
				EffectAudioHot effectAudioHot = gameObject.RequireHotComponent<EffectAudioHot>();
				effectAudioHot.SetKeyForAudio(hitEffectName, text);
				if ((bool)anchor)
				{
					Common.SetParent(gameObject.transform, anchor.transform);
				}
			}
		}
		else if (shieldCtrl != null)
		{
			bool attackerOnTheRight = CheckAttackerOnTheRight(attacker);
			bool attackerOnTheTop = CheckAttackerIsOnTop(attacker);
			string shieldHitEffectName = EffectDefine.GetShieldHitEffectName(hitEffectName);
			shieldCtrl.ShowShieldEffect(attackerOnTheRight, attackerOnTheTop, shieldHitEffectName, hitEffectName, text);
		}
	}

	private bool CheckAttackerOnTheRight(BaseUnitCtrl attacker)
	{
		if (attacker == null)
		{
			return true;
		}
		if (attacker.model.pos.x > model.pos.x)
		{
			return true;
		}
		if (attacker.model.pos.x == model.pos.x && attacker.model.faceTo == FaceTo.Left)
		{
			return true;
		}
		return false;
	}

	private bool CheckAttackerIsOnTop(BaseUnitCtrl attacker)
	{
		if (attacker == null)
		{
			return false;
		}
		if (attacker.model.ArmyTypes.Contains(ArmyType.Air) && !model.ArmyTypes.Contains(ArmyType.Air))
		{
			return true;
		}
		return false;
	}

	private void InitNoActionSign()
	{
		if (UnitForcesManager.Inst.IsPlayerFriend(model.unitForce))
		{
			_noActionSign = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(noActionSignPath));
		}
		else
		{
			_noActionSign = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(noActionSignPath_red));
		}
		_noActionSignTS = _noActionSign.transform;
		_noActionSignContentTS = _noActionSignTS.Find("content");
		_noActionSignTS.parent = transform;
		_noActionSignTS.localScale = new Vector3(_size.x, 1f, _size.y);
		_noActionSignTS.localPosition = new Vector3((float)_size.x / 2f - 0.5f, 0.01f, 0.5f - (float)_size.y / 2f);
		HideNoActionSign();
	}

	public void ShowNoActionSign()
	{
		if (CurrentContentActive())
		{
			_noActionSignActive = true;
			_noActionSign.SetActive(value: true);
			if (!model.isBigUnit)
			{
				BaseSelectGrid.GridProcessWithSlope(MapGridLayout.inst.GetByPos(model.pos).data, _noActionSignContentTS, needAnim: false);
			}
		}
	}

	public void HideNoActionSign()
	{
		_noActionSignActive = false;
		if (!(_noActionSignContentTS == null))
		{
			_noActionSignContentTS.localPosition = Vector3.zero;
			_noActionSignContentTS.localEulerAngles = Vector3.zero;
			_noActionSignContentTS.localScale = Vector3.one;
			_noActionSign.SetActive(value: false);
		}
	}

	public void AddSkillTimeline(GameObject skillTL, bool alphaChange = false)
	{
		if (_skillTL != null)
		{
			TimelineEnd();
		}
		_skillTL = skillTL;
		Transform transform = skillTL.transform;
		_timelineEffectPosTS = transform.Find("EffectPos");
		transform.parent = _content;
		Vector3 localPosition = _spineTs.localPosition;
		transform.localPosition = localPosition;
		transform.localEulerAngles = _spineTs.localEulerAngles;
		transform.localScale = _spineTs.localScale;
		transform.parent = _contentParent;
		Transform transform2 = skillTL.transform.Find("Spine");
		_timelineSpineRenderer = transform2.gameObject.GetComponent<MeshRenderer>();
		CheckSkinOfTimelineSpine(_timelineSpineRenderer.GetComponent<SkeletonAnimation>().skeleton);
		_lastAngle = -1f;
		if (!_hasTimelineSpine)
		{
			_originSpinePos = _spineTs.localPosition;
			MoveHeadAnchorToTimeline();
			_spineTs.localPosition = Define.HIDE_POS;
			MoveEffectToTimeline();
			PlayDefaultAnim();
		}
		_hasTimelineSpine = true;
		if (!alphaChange)
		{
			return;
		}
		SpineAlphaListener.AddListener(transform2.gameObject, (float f) =>
		{
			foreach (KeyValuePair<GameObject, Transform> item in _alwaysEffectAnchorMap)
			{
				GameObject key = item.Key;
				Renderer[] componentsInChildren = key.GetComponentsInChildren<Renderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Material material = componentsInChildren[i].material;
					if (material.HasProperty(ShaderPropertyToID._MainColor))
					{
						Color color = material.GetColor(ShaderPropertyToID._MainColor);
						color.a = f;
						material.SetColor(ShaderPropertyToID._MainColor, color);
					}
				}
			}
		});
	}

	private void MoveEffectToTimeline()
	{
		if (_skillTL == null)
		{
			return;
		}
		_alwaysEffectAnchorMap.Clear();
		if ((bool)_alwaysEffect)
		{
			_alwaysEffectAnchorMap.Add(_alwaysEffect, _alwaysEffect.transform.parent);
		}
		for (int i = 0; i < _buffEffects.Count; i++)
		{
			GameObject gameObject = _buffEffects.get_Item(i);
			if (!(gameObject == null))
			{
				_alwaysEffectAnchorMap.Add(gameObject, gameObject.transform.parent);
			}
		}
		Transform spineTs = _skillTL.transform.Find("Spine");
		foreach (KeyValuePair<GameObject, Transform> item in _alwaysEffectAnchorMap)
		{
			Transform curTs = item.Key.transform;
			if (item.Value == null)
			{
				continue;
			}
			Transform anchorByName = EffectAnchorUtils.GetAnchorByName(item.Value.name, spineTs);
			curTs.SetParent(anchorByName);
			if (!(anchorByName.name != "Spine"))
			{
				continue;
			}
			curTs.localScale = Vector3.one;
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				if (curTs != null)
				{
					curTs.localPosition = Vector3.zero;
				}
			});
		}
	}

	private void RevertEffectFromTimeline()
	{
		foreach (KeyValuePair<GameObject, Transform> item in _alwaysEffectAnchorMap)
		{
			GameObject key = item.Key;
			if (!(key == null))
			{
				Transform transform = key.transform;
				transform.SetParent(item.Value);
				transform.localPosition = Vector3.zero;
				transform.localEulerAngles = Vector3.zero;
			}
		}
	}

	private void CheckRecordHeadAnchorPos()
	{
		if (!_recordLocalPosOfHeadAnchor && _headAnchor != null)
		{
			_headAnchor.SetParent(_spineTs);
			_originLocalPosOfHeadAnchor = _headAnchor.localPosition;
			_recordLocalPosOfHeadAnchor = true;
		}
	}

	private void MoveHeadAnchorToTimeline()
	{
		CheckRecordHeadAnchorPos();
		_headAnchor.SetParent(_skillTL.transform);
	}

	private void RevertHeadAnchorFromTimeline()
	{
		_headAnchor.SetParent(_spineTs);
		_headAnchor.localPosition = _originLocalPosOfHeadAnchor;
	}

	public void ForceTimelineAllFinish()
	{
		if (_hasTimelineSpine)
		{
			SkillRender component = skillTL.GetComponent<SkillRender>();
			component.ForceAllFinish();
		}
	}

	public void SkillTimelineEnd()
	{
		TimelineEnd();
	}

	private void TimelineEnd()
	{
		if (_hasTimelineSpine)
		{
			_spineTs.localPosition = _originSpinePos;
			RevertEffectFromTimeline();
			RevertHeadAnchorFromTimeline();
			if (model.IsDead)
			{
				MapLightCtrl.inst.LightOffForRole(quickly: true);
			}
			if (_skillTL != null)
			{
				HotBehaviour.Destroy(_skillTL);
				_skillTL = null;
				_timelineSpineRenderer = null;
			}
			_hasTimelineSpine = false;
		}
	}

	public string GetSputteringEffect()
	{
		if (_skillTL == null)
		{
			return string.Empty;
		}
		SkillRender component = _skillTL.GetComponent<SkillRender>();
		Dictionary<string, PhaseData> phaseDatas = component.GetPhaseDatas();
		foreach (KeyValuePair<string, PhaseData> item in phaseDatas)
		{
			List<EventRecord> events = item.Value.events;
			for (int i = 0; i < events.Count; i++)
			{
				if (events.get_Item(i).eventType == "hit")
				{
					return events.get_Item(i).eventParam;
				}
			}
		}
		return string.Empty;
	}

	public void ChangeSkinForPreview(string skin, bool withTimeline = true)
	{
		Skeleton skeleton = _skeletonMecanim.skeleton;
		if (skeleton.HasSkin(skin))
		{
			_curSkin = skin;
			skeleton.SetSkin(skin);
			skeleton.SetSlotsToSetupPose();
			if (_hasTimelineSpine && withTimeline)
			{
				Skeleton skeleton2 = _timelineSpineRenderer.GetComponent<SkeletonAnimation>().skeleton;
				skeleton2.SetSkin(skin);
				skeleton2.SetSlotsToSetupPose();
			}
			if (skin == "skin2")
			{
				CreateAlways2Effect();
			}
			else
			{
				CreateAlwaysEffect();
			}
		}
	}

	public void RevertSkin()
	{
		ChangeSkinForPreview(_lastSkin);
	}

	public void SetDefaultSkin()
	{
		ChangeSkin(_defaultSkin);
	}

	public void ChangeSkin(string skin, bool withTimeline = true)
	{
		_lastSkin = skin;
		ChangeSkinForPreview(skin, withTimeline);
	}

	private void CheckSkinOfTimelineSpine(Skeleton timelineSpineST)
	{
		if (!string.IsNullOrEmpty(_curSkin) && !(_curSkin == "default"))
		{
			timelineSpineST.SetSkin(_curSkin);
			timelineSpineST.SetSlotsToSetupPose();
		}
	}

	public void RevertSpineMode()
	{
		ChangeSpineMode(_lastSpineModel);
	}

	public void ChangeSpineMode(string modelName)
	{
		_lastSpineModel = model.ModelName;
		model.ModelName = modelName;
		SkeletonUtility component = _spineMesh.GetComponent<SkeletonUtility>();
		List<string> list = new List<string>();
		for (int i = 0; i < _buffEffects.Count; i++)
		{
			if (!(_buffEffects.get_Item(i) == null))
			{
				list.Add(_buffEffects.get_Item(i).transform.parent.name);
				_buffEffects.get_Item(i).transform.SetParent(_spineTs);
			}
		}
		UnityEngine.Object.DestroyImmediate(component.boneRoot.gameObject);
		string path = "Battle/UnitSpine/" + modelName + "/" + modelName + "_SkeletonData.asset";
		SkeletonDataAsset skeletonDataAsset = WMResources.Load<SkeletonDataAsset>(path);
		_skeletonMecanim.skeletonDataAsset = skeletonDataAsset;
		_skeletonMecanim.Initialize(overwrite: true);
		component.SpawnHierarchy(SkeletonUtilityBone.Mode.Follow, pos: true, rot: true, sca: true);
		for (int j = 0; j < _buffEffects.Count; j++)
		{
			if (!(_buffEffects.get_Item(j) == null))
			{
				Transform anchorByName = EffectAnchorUtils.GetAnchorByName(list.get_Item(j), _spineTs);
				Common.SetParent(_buffEffects.get_Item(j).transform, anchorByName);
			}
		}
	}

	public string GetCurSkinNameBeforeTiemlinePlay()
	{
		if (_skeletonMecanim != null)
		{
			return _skeletonMecanim.initialSkinName;
		}
		return string.Empty;
	}

	public void RecordBonePosOnSkillClick()
	{
		if (_boneTs != null)
		{
			_boneLastPos = GetBonePos();
		}
	}

	public void RecordBonePosOnSkillTrigger()
	{
		if (_boneTs != null)
		{
			_bonePosOnSkillBegin = GetBonePos();
		}
	}

	private Vector3 GetBonePos()
	{
		if (_boneTs != null)
		{
			return _boneTs.position;
		}
		return Vector3.zero;
	}

	protected virtual void SetUnitLayer(Transform ts, int layer)
	{
		ts.gameObject.layer = layer;
		int childCount = ts.childCount;
		for (int i = 0; i < childCount; i++)
		{
			SetUnitLayer(ts.GetChild(i), layer);
		}
	}

	public void SetLayer(int layer)
	{
		SetUnitLayer(transform, layer);
	}

	private void OnDestroy()
	{
		unitAnchors.Clear();
		HideCoverEff();
	}

	public virtual void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		UpdatePosition(Common.StringToVector3(dictionary.get_Item("pos").ToString()));
		bool flag = dictionary.get_Item("noActionSign").ToString() == "1";
		if (_noActionSignActive != flag)
		{
			if (flag)
			{
				ShowNoActionSign();
			}
			else
			{
				HideNoActionSign();
			}
		}
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			if ((object)bottomBar != null)
			{
				bottomBar.RefreshArmorAndHpBar();
			}
		});
		int num = int.Parse(dictionary.get_Item("yinni").ToString());
		if (num > 0 && _needShowCoverBuffCount <= 0)
		{
			_needShowCoverBuffCount = num;
			ShowCoverEffInternal();
		}
		else if (num <= 0 && _needShowCoverBuffCount > 0)
		{
			_needShowCoverBuffCount = num;
			HideCoverEffInternal();
		}
	}

	public virtual void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("pos", Common.Vector3ToString(transform.position));
		dictionary.Add("noActionSign", _noActionSignActive ? 1 : 0);
		dictionary.Add("yinni", _needShowCoverBuffCount);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
	}

	public virtual void UndoDead()
	{
		_undoDead = true;
		_isDead = false;
		if (!_hideAllWhenDead)
		{
			HideAllWhenDeadDelay();
		}
		_hideAllWhenDead = false;
		ShowContent(showSpine: true, showAlwaysEffect: true);
		if (_animCtrl != null)
		{
			_animCtrl.UndoDead();
		}
		PlayDefaultAnim();
		if ((object)bottomBar != null)
		{
			bottomBar.UndoDead();
		}
		HideOutline();
	}
}
