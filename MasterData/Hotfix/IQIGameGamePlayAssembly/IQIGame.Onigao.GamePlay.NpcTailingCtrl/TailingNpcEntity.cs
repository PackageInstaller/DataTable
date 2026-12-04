using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.NpcTailingCtrl.Component;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingNpcEntity : TViewEntity, IReusableClass
{
	public TransformAgent myTransform;

	public Transform modelTransform;

	public AnimatorAgent animatorAgent;

	public float _defaultMeterSpeed;

	public int _viewRange;

	public int _viewAngle;

	private float unityViewRange;

	public bool isTrackingTarget;

	private bool _isWarning;

	public List<Vector3> navPath;

	protected int _currentPathIndex = -1;

	private bool _isInSight;

	private float _alertValue;

	private UILightDialog _dialogWindow;

	private UIAlertItem _uiAlertItem;

	private UINLightDialogItem _lightDialogItem;

	private bool _isCheck;

	private TailingNpcAutoNavigationComponent _tailingNpcAutoNavigation;

	private TailingNpcMoveComponent _moveComponent;

	public bool isWarning => _isWarning;

	public int CurrentSavePathIndex => Math.Max(_currentPathIndex - 1, 0);

	public override int id { get; }

	public override int mcid { get; }

	public override int mapUIEntityCid { get; }

	public override TransformAgent transform => myTransform;

	public override string name { get; }

	public override int viewRange => _viewRange;

	public override int viewAngle => _viewAngle;

	public override int bodyBlockRadius { get; }

	public override float defaultMeterSpeed => _defaultMeterSpeed;

	public override Vector3 unityPosOfData { get; }

	public override Quaternion unityRotationOfData { get; }

	public override CfgPhysicalEntity cfgEntity { get; }

	public override TNavigationController navigationCtrl { get; }

	public override IReadOnlyList<int> offeredQuests { get; }

	public override bool hasBuildinInteract { get; }

	public override bool isMoving { get; }

	public override bool isPlayerAvatarEntity { get; }

	public override bool isAvailable { get; }

	public uint MaxStore => 20u;

	public static TailingNpcEntity Create()
	{
		return ClassPool<TailingNpcEntity>.Get();
	}

	public void Init(TailingNpcMono mono)
	{
		myTransform = ClassPool<NullableTransformAgent>.Get();
		myTransform.Value = mono.transform;
		modelTransform = mono.transform.Find("model");
		_defaultMeterSpeed = mono.defaultMeterSpeed;
		_viewRange = mono.viewRange;
		unityViewRange = (float)mono.viewRange / 100f;
		_viewAngle = mono.viewAngle;
		isTrackingTarget = mono.isTrackingTarget;
		animatorAgent = GetAnimator();
		GenerateNavPath(mono.pathGroup);
		_moveComponent = AddComponent<TailingNpcMoveComponent>(ETComponentType.TailingNpcMoveComponent);
		_tailingNpcAutoNavigation = AddComponent<TailingNpcAutoNavigationComponent>(ETComponentType.TailingNpcAutoNavigationComponent);
		AddComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint).OnComponentEvent(TComponentEvent.OnEntityObjectLoaded, EntityLoadState.CompleteByLoad);
	}

	private void GenerateNavPath(Transform pathGroup)
	{
		navPath = new List<Vector3>();
		foreach (Transform item in pathGroup)
		{
			navPath.Add(item.position);
		}
		_currentPathIndex = 0;
	}

	public void CheckEntityInSight(MiniGamePlayerAvatarEntity target, float deltaTime)
	{
		if (Mathf.Abs(target.unityPosOfData.y - myTransform.position.y) > 1.5f)
		{
			ShowAlertView(isShow: false).Forget();
			_isInSight = false;
			return;
		}
		Vector3 vector = target.unityPosOfData - myTransform.position;
		float sqrMagnitude = vector.sqrMagnitude;
		if (_isInSight)
		{
			if (sqrMagnitude < unityViewRange * unityViewRange)
			{
				int num = 50;
				float val = (float)Math.Sqrt(sqrMagnitude);
				float minResult = 5f * deltaTime;
				float maxResult = (float)num * deltaTime;
				_alertValue += ShareLevelMathUtil.PlummetCurve(Math.Max(val, 0f), Math.Max(viewRange, 50), minResult, maxResult);
				_alertValue = Math.Min(100f, _alertValue);
			}
			else
			{
				_alertValue -= 100f * deltaTime;
				_alertValue = ((_alertValue < 0f) ? 0f : _alertValue);
			}
			_uiAlertItem.SetAlert((int)_alertValue);
			if (_alertValue <= 0f)
			{
				ShowAlertView(isShow: false).Forget();
				_moveComponent.StopLookAtEntity();
				_tailingNpcAutoNavigation.PauseMove(isPause: false);
				_isInSight = false;
			}
			else if (_alertValue >= 100f)
			{
				MsgDispatcher.Broadcast(MsgEventType.TailingGameEnd, arg1: false);
			}
		}
		else if (sqrMagnitude < unityViewRange * unityViewRange)
		{
			float num2 = Vector3.Dot(vector.normalized, myTransform.forward);
			if (LgMathUtil.FastCos(viewAngle / 2, out var cosValue) && num2 >= cosValue && !_isInSight)
			{
				_tailingNpcAutoNavigation.PauseMove(isPause: true);
				_moveComponent.StartLookAtTarget(target.transform);
				ShowAlertView(isShow: true).Forget();
				_isInSight = true;
			}
		}
		_uiAlertItem?.RefreshPosition();
	}

	private async UniTask ShowAlertView(bool isShow)
	{
		if (isShow)
		{
			if (_uiAlertItem == null)
			{
				_dialogWindow = ManagerCenter.UI.GetEntityUI<UILightDialog>();
				if (_dialogWindow != null)
				{
					_uiAlertItem = _dialogWindow.CreateAlertItem();
					_uiAlertItem.SetFllowTarget(this, Vector3.up, Vector2.zero);
				}
			}
			else if (_uiAlertItem.isHiding)
			{
				_uiAlertItem.CancelHide();
			}
		}
		else
		{
			if (_uiAlertItem == null || _uiAlertItem.isHiding)
			{
				return;
			}
			UIAlertItem item = _uiAlertItem;
			bool flag = await item.TweenHide();
			if (_uiAlertItem == item && (flag || !item.isActive || item.isDisposed))
			{
				_uiAlertItem = null;
				if (!item.isDisposed)
				{
					_dialogWindow.PutPoolAlertItem(item);
				}
			}
		}
	}

	private void HideAlert()
	{
		if (_dialogWindow != null && _uiAlertItem != null)
		{
			UIAlertItem uiAlertItem = _uiAlertItem;
			_uiAlertItem = null;
			_alertValue = 0f;
			_dialogWindow.PutPoolAlertItem(uiAlertItem);
		}
	}

	public void ShowBubble(int cid, float duration = 3f)
	{
		CfgTailingBubble cfgTailingBubble = TableCenter.tailingBubble.Get(cid);
		if (!string.IsNullOrEmpty(cfgTailingBubble.Desc))
		{
			ShowHeadLightDialog(cfgTailingBubble.Desc, cfgTailingBubble.DisplaySpeed, duration).Forget();
		}
	}

	private async UniTask ShowHeadLightDialog(string text, float typeWriterSpeed, float lifeTime)
	{
		HideBubble();
		UILightDialog dialogWindow = ManagerCenter.UI.GetEntityUI<UILightDialog>();
		if (dialogWindow == null)
		{
			return;
		}
		_dialogWindow = dialogWindow;
		UINLightDialogItem item = (_lightDialogItem = dialogWindow.CreateDialogItem());
		item.SetFllowTarget(myTransform, NpcTailingConst.DialogWorldOffset, NpcTailingConst.DialogSceneOffset);
		try
		{
			await item.StartTextDialog(null, text, typeWriterSpeed, lifeTime);
		}
		finally
		{
			if (_lightDialogItem == item)
			{
				_lightDialogItem = null;
				dialogWindow.PutPoolDialogItem(item);
			}
		}
	}

	private void HideBubble()
	{
		if (_lightDialogItem != null)
		{
			UINLightDialogItem lightDialogItem = _lightDialogItem;
			_lightDialogItem = null;
			_dialogWindow?.PutPoolDialogItem(lightDialogItem);
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_currentPathIndex == -1 || _tailingNpcAutoNavigation.isNavigating)
		{
			return;
		}
		if (_currentPathIndex >= navPath.Count)
		{
			if (isTrackingTarget)
			{
				_currentPathIndex = -1;
				MsgDispatcher.Broadcast(MsgEventType.TailingGameEnd, arg1: true);
			}
			else
			{
				_currentPathIndex = 0;
			}
		}
		else if (_tailingNpcAutoNavigation.NavigateTo(navPath.get_Item(_currentPathIndex), defaultMeterSpeed))
		{
			_currentPathIndex++;
		}
	}

	public override AnimatorAgent GetAnimator()
	{
		if (animatorAgent != null)
		{
			return animatorAgent;
		}
		animatorAgent = ClassPool<EventAnimator>.Get();
		Animator component = modelTransform.GetComponent<Animator>();
		if (component != null)
		{
			animatorAgent.animator = component;
		}
		return animatorAgent;
	}

	public override void UpdatePosToData(Vector3 position)
	{
	}

	public void SetWarnState(bool isWarn)
	{
		if (!_isCheck)
		{
			_isWarning = isWarn;
			_tailingNpcAutoNavigation.PauseMove(isWarn);
			if (isWarn)
			{
				GetAnimator().CrossFade(AnimationConst.Name_Survey, 0f);
			}
		}
	}

	public void SetCheckState(bool isCheck)
	{
		_isCheck = isCheck;
		_tailingNpcAutoNavigation.PauseMove(isCheck);
	}

	public void ResetAll()
	{
		myTransform.gameObject.SetActive(value: false);
		_isInSight = false;
		_tailingNpcAutoNavigation.StopNavigate(force: true, breakNavPath: true);
		_moveComponent.StopMove(stopAnimationNow: true);
		_moveComponent.StopLookAtEntity();
		_alertValue = 0f;
		HideAlert();
		HideBubble();
	}

	public void ReStart(int pathIndex = 0)
	{
		myTransform.gameObject.SetActive(value: true);
		myTransform.position = navPath.get_Item(pathIndex);
		_currentPathIndex = Math.Min(navPath.Count - 1, pathIndex + 1);
	}

	protected override void OnDispose()
	{
	}

	public void OnReset()
	{
		DisposeComponents();
		HideAlert();
		HideBubble();
		modelTransform = null;
		navPath.Clear();
		navPath = null;
		_isInSight = false;
		_isInSight = false;
		_defaultMeterSpeed = 0f;
		_viewRange = 0;
		_viewAngle = 0;
		unityViewRange = 0f;
		isTrackingTarget = false;
		_isWarning = false;
		_isCheck = false;
		_currentPathIndex = -1;
		_alertValue = 0f;
		_dialogWindow = null;
		_lightDialogItem = null;
		_tailingNpcAutoNavigation = null;
		_moveComponent = null;
		ClassPool.PutAutoType(myTransform);
		myTransform = null;
		animatorAgent = null;
	}
}
