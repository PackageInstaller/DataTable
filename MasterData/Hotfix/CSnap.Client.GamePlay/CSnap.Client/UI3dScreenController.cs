#define LOG_WARNING
using System;
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public abstract class UI3dScreenController : MonoBehaviour, IUI3dScreenController
{
	public uint TokenId;

	private Action<GameObject> OnHideCompleteCallback;

	protected SpriteRenderer[] _allSpriteRenderers;

	protected uint _ownerEntityId;

	private bool _isOpen;

	private bool _isShow;

	private bool _isVisible;

	private bool _isAni;

	private Animation _anim;

	[SerializeField]
	private string _animName_fadeIn;

	[SerializeField]
	private string _animName_fadeOut;

	public bool IsOpen => _isOpen;

	public bool IsShow => _isShow;

	public bool IsVisible => _isVisible;

	protected World OwnerWorld => MonoSingleton<UIViewManager>.Instance.GetWorld();

	protected Entity OwnerEntity
	{
		get
		{
			if (OwnerWorld == null)
			{
				Log.Warning($"[3DUI] {GetType()} OwnerWorld is null._ownerEntityId:{_ownerEntityId}");
				return null;
			}
			return OwnerWorld.GetEntity(_ownerEntityId);
		}
	}

	protected EntityActor OwnerEntityActor
	{
		get
		{
			if (OwnerEntity == null)
			{
				return null;
			}
			return OwnerEntity.GetEntityActor<EntityActor>();
		}
	}

	protected Animation Anim
	{
		get
		{
			if (_anim == null)
			{
				_anim = transform.GetComponent<Animation>();
			}
			return _anim;
		}
	}

	protected string AnimName_fadeIn
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_fadeIn))
			{
				_animName_fadeIn = $"Ani_{transform.name}_In";
			}
			return _animName_fadeIn;
		}
		set
		{
			_animName_fadeIn = value;
		}
	}

	protected string AnimName_fadeOut
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_fadeOut))
			{
				_animName_fadeOut = $"Ani_{transform.name}_Out";
			}
			return _animName_fadeOut;
		}
		set
		{
			_animName_fadeOut = value;
		}
	}

	public bool HasOpenAnim()
	{
		if (Anim == null)
		{
			return false;
		}
		AnimationState animationState = Anim.get_Item(AnimName_fadeIn);
		if (!(animationState == null))
		{
			return animationState.length > 0f;
		}
		return false;
	}

	public bool HasCloseAnim()
	{
		if (Anim == null)
		{
			return false;
		}
		AnimationState animationState = Anim.get_Item(AnimName_fadeOut);
		if (!(animationState == null))
		{
			return animationState.length > 0f;
		}
		return false;
	}

	private void DoAnimation(bool isPass, bool isFadeIn)
	{
		if (gameObject.activeInHierarchy && ((isFadeIn && HasOpenAnim()) || (!isFadeIn && HasCloseAnim())))
		{
			StopAllCoroutines();
			_isAni = false;
			if (isPass)
			{
				PassAnimation(isFadeIn);
			}
			else
			{
				StartCoroutine(PlayAnim(isFadeIn));
			}
		}
		else if (!isFadeIn)
		{
			OnHideCompleted();
		}
	}

	private void PassAnimation(bool isFadeIn)
	{
		string text = (isFadeIn ? AnimName_fadeIn : AnimName_fadeOut);
		AnimationState animationState = Anim.get_Item(text);
		animationState.enabled = true;
		animationState.time = animationState.length;
		Anim.Sample();
		Anim.Play();
		if (!isFadeIn)
		{
			OnHideCompleted();
		}
	}

	private IEnumerator PlayAnim(bool isFadeIn)
	{
		SetEnabled(isEnable: true);
		_isAni = true;
		string animation = (isFadeIn ? AnimName_fadeIn : AnimName_fadeOut);
		AnimationState state = Anim.get_Item(animation);
		if (state != null && Anim.Play(animation, PlayMode.StopAll))
		{
			state.enabled = true;
			state.time = 0f;
			Anim.Sample();
			state.enabled = false;
			yield return null;
			state.enabled = true;
			yield return new WaitForSeconds(state.length);
		}
		_isAni = false;
		if (!isFadeIn)
		{
			OnHideCompleted();
		}
	}

	private void Awake()
	{
		_isVisible = false;
		_allSpriteRenderers = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		OnInit();
	}

	private void OnDisable()
	{
		if (_isAni)
		{
			StopAllCoroutines();
			_isAni = false;
			OnHideCompleteCallback?.Invoke(gameObject);
			OnHideCompleteCallback = null;
		}
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
		_isAni = false;
		Close(null, immediately: true);
		_ownerEntityId = 0u;
		TokenId = 0u;
		OnRelease();
		_allSpriteRenderers = null;
	}

	public void Open(uint entityId, bool immediatley = false)
	{
		_isOpen = true;
		_ownerEntityId = entityId;
		int type = (int)GetType();
		UI3dCommonConfig uI3dCommonConfig = PbConfigManager.GetTables().TbUI3dCommonConfig.Get(type);
		if (uI3dCommonConfig != null)
		{
			Vector3 localPosition = ((uI3dCommonConfig.Position == null || uI3dCommonConfig.Position.Length != 3) ? Vector3.zero : new Vector3(uI3dCommonConfig.Position[0], uI3dCommonConfig.Position[1], uI3dCommonConfig.Position[2]));
			Vector3 localEulerAngles = ((uI3dCommonConfig.Rotation == null || uI3dCommonConfig.Rotation.Length != 3) ? Vector3.zero : new Vector3(uI3dCommonConfig.Rotation[0], uI3dCommonConfig.Rotation[1], uI3dCommonConfig.Rotation[2]));
			transform.localPosition = localPosition;
			transform.localEulerAngles = localEulerAngles;
			OnOpen();
			Show(immediatley);
		}
	}

	public void Close(Action<GameObject> closeCallback = null, bool immediately = false)
	{
		Hide(closeCallback, immediately);
		OnClose();
		_ownerEntityId = 0u;
		TokenId = 0u;
		_isOpen = false;
	}

	public void Show(bool immediatley = false)
	{
		SetEnabled(isEnable: true);
		if (!_isShow)
		{
			_isShow = true;
			OnHideCompleteCallback = null;
			OnShow();
			DoAnimation(immediatley, isFadeIn: true);
		}
	}

	public void Hide(Action<GameObject> closeCallback = null, bool immediatley = false)
	{
		OnHideCompleteCallback = closeCallback;
		if (!_isShow)
		{
			OnHideCompleted();
			return;
		}
		_isShow = false;
		OnHide();
		DoAnimation(immediatley, isFadeIn: false);
	}

	private void OnHideCompleted()
	{
		StopAllCoroutines();
		_isAni = false;
		SetEnabled(isEnable: false);
		OnHideCompleteCallback?.Invoke(gameObject);
		OnHideCompleteCallback = null;
	}

	public void SetEnabled(bool isEnable)
	{
		_isVisible = isEnable;
		if (_allSpriteRenderers != null)
		{
			for (int i = 0; i < _allSpriteRenderers.Length; i++)
			{
				_allSpriteRenderers[i].enabled = isEnable;
			}
		}
	}

	private void SetUITansform(Transform trans, int bindType, Vector3 position, Vector3 rotation)
	{
		trans.SetParent(((e3dUIBindType)bindType) switch
		{
			e3dUIBindType.Camera => Camera.main.transform, 
			e3dUIBindType.Dynamic => OwnerEntityActor.transform, 
			_ => OwnerEntityActor.transform, 
		});
		trans.localPosition = position;
		trans.localEulerAngles = rotation;
	}

	public new abstract e3dUIScreenId GetType();

	public uint GetTypeId()
	{
		return (uint)GetType();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnRelease()
	{
	}

	protected virtual void OnOpen()
	{
	}

	protected virtual void OnClose()
	{
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
	}
}
