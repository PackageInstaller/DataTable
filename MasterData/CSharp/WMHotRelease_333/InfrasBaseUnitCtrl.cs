using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Spine;
using Spine.Unity;
using UnityEngine;

public class InfrasBaseUnitCtrl : HotBehaviour
{
	protected Transform _spineTs;

	protected BoxCollider _collider;

	private SkeletonMecanim _skeletonMecanim;

	private float _yOffsetOfSpine;

	protected Transform _center;

	protected Transform _headAnchor;

	public UnitAnchors unitAnchors;

	private UnitAnimCtrl _animCtrl;

	protected Animator _animator;

	private AnimatorOverrideController overrideAnimCtrl;

	protected Transform _content;

	protected Transform _contentParent;

	private string _defaultSkin = "default";

	private static Dictionary<AnimState, string> _dicStateToString = new Dictionary<AnimState, string>();

	private Dictionary<string, float> _clipLengthRecord = new Dictionary<string, float>();

	private int _index;

	private Building _building;

	private GameObject _shadow;

	public bool _isAppend;

	private InfrasUnitTalkTipCtrl _talkTip;

	private bool isEnter;

	private Dictionary<AnimCtrollerType, RuntimeAnimatorController> _animCtrlsCache = new Dictionary<AnimCtrollerType, RuntimeAnimatorController>();

	private static Dictionary<string, AnimationClip> _clipLoadCache = new Dictionary<string, AnimationClip>();

	private float _lastFadeDuration;

	private int _lastFadeTick;

	protected Renderer _spineRenderer;

	private float _shadowLifht = 0.5f;

	private float _normalLifht = 1f;

	public CardBaseModel model { get; protected set; }

	public int cardId { get; protected set; }

	public SkinInfo skinInfo { get; protected set; }

	public SkeletonDataAsset skeletonDataAsset
	{
		[CompilerGenerated]
		get
		{
			return (!(_skeletonMecanim == null)) ? _skeletonMecanim.skeletonDataAsset : null;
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

	public UnitAnimCtrl animCtrl
	{
		[CompilerGenerated]
		get
		{
			return _animCtrl;
		}
	}

	public AnimState state { get; private set; }

	public void Init(Transform parent, CardBaseModel model, Vector3 pos, int index)
	{
		_isAppend = false;
		_index = index;
		Common.Assert(parent != null);
		transform.SetParent(parent);
		transform.localPosition = pos;
		this.model = model;
		skinInfo = model.SkinInfo;
		cardId = model.CardId;
		GameAudioManger.Inst.LoadCharInfrasSound(this.model);
		ResetGameObjectName();
		ShowModel();
	}

	public void InitAppend(Transform parent, int cardId, SkinInfo skinInfo, Vector3 pos, int index)
	{
		_isAppend = true;
		_index = index;
		Common.Assert(parent != null);
		transform.SetParent(parent);
		transform.localPosition = pos;
		this.cardId = cardId;
		this.skinInfo = skinInfo;
		ShowModel();
	}

	private void ShowModel()
	{
		_normalLifht = 1f;
		_building = ConstructScenceCtrl.inst.GetBuilding();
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
		_collider = gameObject.GetComponentInChildren<BoxCollider>();
		if (_collider == null)
		{
			Debug.LogError("no collider: " + cardId);
			_collider = gameObject.AddComponent<BoxCollider>();
		}
		_collider.size = new Vector3(1f, 1.5f, 1f);
		_collider.center = new Vector3(0f, 0.75f, 0f);
		_spineTs = gameObject.transform.Find("content/Spine");
		if (_spineTs != null)
		{
			Vector3 localPosition = _spineTs.localPosition;
			localPosition.z += GetZOffset();
			_yOffsetOfSpine = localPosition.y;
			_spineTs.localPosition = localPosition;
			_spineTs.localEulerAngles = new Vector3(0f, 0f, 0f);
		}
		unitAnchors = new UnitAnchors(null, (!_spineTs) ? base.transform : _spineTs);
		_center = unitAnchors.GetAnchor("centre");
		SetUnitLayer(base.transform, 0);
		_animator = gameObject.GetComponentInChildren<Animator>();
		if (_dicStateToString.Count == 0)
		{
			Array values = Enum.GetValues(typeof(AnimState));
			for (int i = 0; i < values.Length; i++)
			{
				AnimState key = (AnimState)values.GetValue(i);
				_dicStateToString.set_Item(key, key.ToString().ToLower());
			}
		}
		_clipLengthRecord.Clear();
		SetAnimController(AnimCtrollerType.Normal);
		PlayAnim(AnimState.b_idle);
		if (_skeletonMecanim != null)
		{
			_spineRenderer = _skeletonMecanim.GetComponent<MeshRenderer>();
		}
		Transform transform = base.transform.Find("content/shadow");
		if (transform != null)
		{
			Collider component = transform.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = false;
			}
			_shadow = transform.gameObject;
			_shadow.transform.localPosition = new Vector3(0f, 0.08f, 0.01f);
			_shadow.transform.localScale = new Vector3(1f, 0.2f, 1f);
			_shadow.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			_shadow.GetComponent<Renderer>().material.renderQueue = 3000;
		}
		RevertColor();
	}

	public override void Update()
	{
		bool flag = false;
		for (int i = 0; i < _building.ShadowBox.Length; i++)
		{
			Vector3 vector = _building.ShadowBox[i].center + _building.ShadowBox[i].transform.position;
			Vector3 size = _building.ShadowBox[i].size;
			Collider[] array = Physics.OverlapBox(vector, size * 0.5f, _building.ShadowBox[i].transform.rotation);
			Collider[] array2 = array;
			foreach (Collider collider in array2)
			{
				if (collider.gameObject == gameObject)
				{
					flag = true;
					break;
				}
			}
			if (isEnter && !flag)
			{
				isEnter = false;
				RevertColor();
			}
			else if (!isEnter && flag)
			{
				isEnter = true;
				SetColor();
			}
		}
	}

	public void SetAnimController(AnimCtrollerType type)
	{
		if (_animCtrlsCache.ContainsKey(type))
		{
			_animator.runtimeAnimatorController = _animCtrlsCache.get_Item(type);
			return;
		}
		overrideAnimCtrl = UnityEngine.Object.Instantiate(WMResources.Load<AnimatorOverrideController>("Battle/AnimatorController/common_infras_anim_controller_override.overrideController"));
		_animCtrlsCache.Add(type, overrideAnimCtrl);
		UseOwnAnimClipIfExist(overrideAnimCtrl);
		_animator.runtimeAnimatorController = overrideAnimCtrl;
	}

	private void UseOwnAnimClipIfExist(AnimatorOverrideController overrideAnimCtrl)
	{
		SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(quiet: true);
		string text = skinInfo.InfrasModelPath.Replace(Define.ModelPathRoot, string.Empty);
		string text2 = "Battle/UnitSpine/" + text + "/AnimationClip/";
		foreach (Spine.Animation animation in skeletonData.Animations)
		{
			string name = animation.Name;
			string clipFullPath = text2 + name + ".asset";
			AnimationClip animationClip = GetAnimationClip(clipFullPath, notCacheToLoad: true);
			Timeline[] items = animation.Timelines.Items;
			for (int i = 0; i < items.Length; i++)
			{
				if (!(items[i] is EventTimeline { Frames: var frames } eventTimeline))
				{
					continue;
				}
				for (int j = 0; j < frames.Length; j++)
				{
					Spine.Event obj = eventTimeline.Events[j];
					string name2 = obj.Data.Name;
					if (UnitAudioForAnimator.AudioEvents.Contains(name2))
					{
						AddEventFunc(animationClip, frames[j], name2, obj.Data.String);
					}
				}
			}
			if (animationClip != null)
			{
				overrideAnimCtrl.set_Item(name, animationClip);
				_clipLengthRecord.set_Item(name, animationClip.length);
			}
		}
	}

	private AnimationClip GetAnimationClip(string clipFullPath, bool notCacheToLoad)
	{
		if (_clipLoadCache.ContainsKey(clipFullPath))
		{
			return _clipLoadCache.get_Item(clipFullPath);
		}
		if (notCacheToLoad)
		{
			AnimationClip animationClip = WMResources.Load<AnimationClip>(clipFullPath);
			_clipLoadCache.set_Item(clipFullPath, animationClip);
			return animationClip;
		}
		return null;
	}

	private void AddEventFunc(AnimationClip animClip, float evtTime, string evtFunc, string eventParam = "")
	{
		string empty = string.Empty;
		GameObject eventTarget = gameObject;
		bool allowRepeat = true;
		HotBehaviourAnimEvent.CreateClipEvent(_animator, animClip, cardId + string.Empty, eventParam, empty, evtTime, evtFunc, eventTarget, allowRepeat);
	}

	public void PlayAnim(AnimState state, float crossDuration = 0f, bool forceReplay = false, float speedRatio = 1f, bool checkAnimGroup = true)
	{
		if (state == AnimState.idle && IsPlaying(AnimState.idle))
		{
			return;
		}
		if (!forceReplay && this.state == state)
		{
			_animator.speed = speedRatio;
			return;
		}
		this.state = state;
		_lastFadeDuration = crossDuration;
		if (crossDuration == 0f)
		{
			_animator.Play(GetClipNameByState(state), 0, 0f);
		}
		else
		{
			_lastFadeTick = WMUtils.Tick;
			_animator.CrossFade(GetClipNameByState(state), crossDuration, 0, 0f);
		}
		_animator.Update(0f);
		_animator.speed = speedRatio;
	}

	public bool IsPlaying(AnimState state)
	{
		if (this.state == state && _lastFadeDuration > 0f)
		{
			float num = (float)(WMUtils.Tick - _lastFadeTick) / 1000f;
			if (num <= GetAnimDuration(state) + _lastFadeDuration)
			{
				return true;
			}
		}
		if (_animator == null)
		{
			return true;
		}
		return _animator.GetCurrentAnimatorStateInfo(0).IsName(_dicStateToString.get_Item(state));
	}

	private string GetClipNameByState(AnimState state)
	{
		return _dicStateToString.get_Item(state);
	}

	public float GetAnimDuration(AnimState state)
	{
		string clipNameByState = GetClipNameByState(state);
		if (_clipLengthRecord.ContainsKey(clipNameByState))
		{
			return _clipLengthRecord.get_Item(clipNameByState);
		}
		return 3f;
	}

	protected void ResetGameObjectName()
	{
		if (WMUtilPlatform.IsEditor)
		{
			GameObject gameObject = base.gameObject;
			string name = gameObject.name;
			gameObject.name = name + "_" + model.NumberNormal + "_" + model.CardId;
		}
	}

	private float GetZOffset()
	{
		return 1.0000001E-06f * (float)cardId;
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

	public void ChangeFaceTo(FaceTo faceTo)
	{
		if (_skeletonMecanim != null && _skeletonMecanim.skeleton != null)
		{
			FaceTo faceTo2 = ((_skeletonMecanim.skeleton.ScaleX != 1f) ? FaceTo.Left : FaceTo.Right);
			if (faceTo2 != faceTo)
			{
				_skeletonMecanim.skeleton.ScaleX = ((faceTo == FaceTo.Right) ? 1 : (-1));
			}
		}
	}

	public int GetModelIndex()
	{
		return _index;
	}

	public void DestroySelf()
	{
		_clipLoadCache.Clear();
		UnityEngine.Object.Destroy(gameObject);
	}

	public void SetColor()
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetFloat(ShaderPropertyToID._MinLight, _shadowLifht);
		_spineRenderer.SetPropertyBlock(materialPropertyBlock);
	}

	public void RevertColor()
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetFloat(ShaderPropertyToID._MinLight, _normalLifht);
		_spineRenderer.SetPropertyBlock(materialPropertyBlock);
	}

	public void ChangeNormalLight(float light = 1f)
	{
		_normalLifht = light;
		if (!isEnter)
		{
			RevertColor();
		}
	}
}
