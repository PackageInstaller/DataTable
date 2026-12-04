using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using LFloatMath.Math;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class UnitViewComponent : TComponent
{
	public struct UnitViewRes
	{
		public int entityType;

		public string resName;

		public string resPath;

		public string widgetPath;

		public override bool Equals(object obj)
		{
			if (obj is UnitViewRes unitViewRes && unitViewRes.resName == resName && unitViewRes.entityType == entityType && unitViewRes.resPath == resPath)
			{
				return unitViewRes.widgetPath == widgetPath;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(entityType, resName, resPath, widgetPath);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UnitViewComponent _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UnitViewComponent unitViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					if (unitViewComponent.resLoader != null)
					{
						ResLoader resLoader = unitViewComponent.resLoader;
						unitViewComponent.resLoader = null;
						resLoader.Put2Pool();
					}
					unitViewComponent.resLoader = ResLoader.Create();
					unitViewComponent._resList.Add(new UnitViewRes
					{
						resPath = unitViewComponent.unit.resPath,
						resName = unitViewComponent.unit.roleName,
						entityType = unitViewComponent.unit.entityType,
						widgetPath = unitViewComponent.unit.widgetPath
					});
					awaiter = unitViewComponent.RefreshGameObject().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				unitViewComponent.active = false;
				result = unitViewComponent.entity != null;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public UnitView unit;

	private List<UnitViewRes> _resList = new List<UnitViewRes>();

	private BattleUnitEntityView _entity;

	public ResLoader resLoader;

	private BattleUnitEntityView _widget;

	private uint _comboEffect;

	private bool _active;

	private bool _widgetActive;

	private bool _enabled;

	private bool _refreshingGameObject;

	private bool _inSyncPos;

	private bool _widgetMoving;

	private bool _widgetRoting;

	private UILightDialog _dialogWindow;

	private UINLightDialogItem _lightDialogItem;

	private object _dialogRequest;

	private BattleSceneEntityView _inCtrlEffect;

	public UnitViewRes curRes { get; private set; }

	private BattleUnitEntityView entity
	{
		get
		{
			return _entity;
		}
		set
		{
			if (_entity != null)
			{
				BattleUnitEntityView battleUnitEntityView = _entity;
				_entity = null;
				battleUnitEntityView.Put();
			}
			if (_entity != value)
			{
				driver = null;
			}
			_entity = value;
		}
	}

	private BattleUnitEntityView widget
	{
		get
		{
			return _widget;
		}
		set
		{
			if (_widget != null)
			{
				BattleUnitEntityView battleUnitEntityView = _widget;
				_widget = null;
				battleUnitEntityView.Put();
			}
			_widget = value;
		}
	}

	public GameObject gameObject { get; private set; }

	private GameObject widgetGameObject { get; set; }

	public GameObject model { get; private set; }

	private GameObject widgetModel { get; set; }

	public Transform transform { get; private set; }

	public EntityDriver driver { get; private set; }

	public Animator animator { get; private set; }

	public PlayableDirector playableDirector { get; private set; }

	public ExSignalReceiverBinding signalReceiver { get; private set; }

	public CharacterController characterCtrl { get; private set; }

	public BehaviorFeatureComp behaviorFeatureComp { get; private set; }

	public CharacterToneShading toneShading { get; private set; }

	public Vector3 position
	{
		get
		{
			if (!transform)
			{
				return Vector3.zero;
			}
			return transform.localPosition;
		}
	}

	public Quaternion rotation
	{
		get
		{
			if (!transform)
			{
				return Quaternion.identity;
			}
			return transform.localRotation;
		}
	}

	public Vector3 forward
	{
		get
		{
			if (!transform)
			{
				return Vector3.zero;
			}
			return transform.forward;
		}
	}

	public bool active
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
			if ((bool)widgetModel)
			{
				widgetModel.SetActive(_widgetActive && active);
			}
			MsgDispatcher.Broadcast(MsgEventType.BattleView_UnitActive, unit, _active);
			if (_active)
			{
				entity?.Show();
			}
			else
			{
				entity?.Hide();
			}
		}
	}

	public bool widgetActive
	{
		get
		{
			return _widgetActive;
		}
		set
		{
			_widgetActive = value;
			if ((bool)widgetModel)
			{
				widgetModel.SetActive(_widgetActive && active);
			}
		}
	}

	public bool enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
			if ((bool)gameObject)
			{
				gameObject.SetActive(_enabled);
			}
			active = enabled;
		}
	}

	private BattleSceneEntityView inCtrlEffect
	{
		get
		{
			return _inCtrlEffect;
		}
		set
		{
			if (_inCtrlEffect != null)
			{
				BattleSceneEntityView battleSceneEntityView = _inCtrlEffect;
				_inCtrlEffect = null;
				battleSceneEntityView.Put();
			}
			_inCtrlEffect = value;
		}
	}

	protected override void OnDispose()
	{
		HideBubble();
		if ((bool)characterCtrl)
		{
			Singleton<BattleManager>.Instance.ctrl.collisionCtrl.RemoveCharacter(characterCtrl);
		}
		if ((bool)driver)
		{
			Singleton<BattleManager>.Instance.ctrl?.data.RemoveDriverUnitPair(driver);
		}
		widget = null;
		entity = null;
		inCtrlEffect = null;
		if (this.resLoader != null)
		{
			ResLoader resLoader = this.resLoader;
			this.resLoader = null;
			resLoader.Put2Pool();
		}
		_inSyncPos = false;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_inSyncPos)
		{
			Vector3 vector = unit.pos.ToVector3XZ();
			transform.localPosition = Vector3.Lerp(position, vector, 0.3f);
			Quaternion b = Quaternion.LookRotation(unit.forward.ToVector3XZ());
			transform.rotation = Quaternion.Lerp(rotation, b, 0.3f);
			if ((position - vector).sqrMagnitude <= 0.01f && (rotation.eulerAngles - b.eulerAngles).sqrMagnitude <= 4f)
			{
				transform.localPosition = vector;
				transform.rotation = b;
				_inSyncPos = false;
			}
		}
		RefreshComboEffect();
		if (!widgetGameObject)
		{
			return;
		}
		float sqrMagnitude = (position - widgetGameObject.transform.position).sqrMagnitude;
		if (!_widgetMoving)
		{
			_widgetMoving = sqrMagnitude > 0.1f;
		}
		Vector3 eulerAngles = rotation.eulerAngles;
		Vector3 eulerAngles2 = widgetGameObject.transform.rotation.eulerAngles;
		if (eulerAngles.y > eulerAngles2.y)
		{
			eulerAngles.y -= 360f;
		}
		float num = eulerAngles2.y - eulerAngles.y;
		if (num > 180f)
		{
			num = Math.Abs(num - 360f);
		}
		if (!_widgetRoting)
		{
			_widgetRoting = num > 30f;
		}
		if (_widgetMoving)
		{
			_widgetMoving = sqrMagnitude > 0.01f;
			widgetGameObject.transform.position = (_widgetMoving ? Vector3.Lerp(widgetGameObject.transform.position, transform.position, 0.1f) : transform.position);
		}
		if (_widgetRoting)
		{
			_widgetRoting = num > 1f;
			if (_widgetRoting)
			{
				Vector3 euler = new Vector3(y: (!(eulerAngles2.y - eulerAngles.y > 20f)) ? Mathf.Lerp(eulerAngles2.y, eulerAngles.y, 0.1f) : (eulerAngles2.y - 5f), x: eulerAngles2.x, z: eulerAngles2.z);
				widgetGameObject.transform.rotation = Quaternion.Euler(euler);
			}
			else
			{
				widgetGameObject.transform.rotation = transform.rotation;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__92))]
	public UniTask<bool> Initialize()
	{
		_003CInitialize_003Ed__92 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask RefreshGameObject()
	{
		List<UnitViewRes> resList = _resList;
		int index = resList.Count - 1;
		UnitViewRes rResPath = resList.get_Item(index);
		if (!curRes.Equals(rResPath))
		{
			string resPath = rResPath.resPath;
			entity = null;
			BattleUnitEntityView rEntity = (entity = ManagerCenter.Entity.Get(resPath, 4) as BattleUnitEntityView);
			if (await rEntity.Load() == EntityLoadState.Error || entity == null || rEntity != entity)
			{
				return;
			}
			if (_active)
			{
				rEntity.Show();
			}
			else
			{
				rEntity.Hide();
			}
			if (!string.IsNullOrEmpty(rResPath.widgetPath))
			{
				BattleUnitEntityView rWidgetEntity = (widget = ManagerCenter.Entity.Get(rResPath.widgetPath, 4) as BattleUnitEntityView);
				if (await rWidgetEntity.Load() == EntityLoadState.Error || rWidgetEntity != widget)
				{
					return;
				}
			}
			if (rEntity != entity)
			{
				return;
			}
			gameObject = entity.gameObject;
			this.transform = entity.transform;
			widgetGameObject = widget?.gameObject;
		}
		if (!this.transform)
		{
			return;
		}
		curRes = rResPath;
		if (Singleton<BattleManager>.Instance.ctrl != null)
		{
			this.transform.SetParent(Singleton<BattleManager>.Instance.ctrl.sceneCtrl.roleRoot);
		}
		this.transform.localPosition = unit.pos.ToVector3XZ();
		this.transform.rotation = Quaternion.LookRotation(unit.forward.ToVector3XZ());
		BattleRenderCollisionController battleRenderCollisionController = Singleton<BattleManager>.Instance.ctrl?.collisionCtrl;
		if (characterCtrl != null)
		{
			battleRenderCollisionController?.RemoveCharacter(characterCtrl);
		}
		characterCtrl = gameObject.GetOrAddComponent<CharacterController>();
		battleRenderCollisionController?.AddCharacter(characterCtrl);
		if (driver != null)
		{
			BattleClientUtil.SetEntityDriverToUnitView(driver, unit);
		}
		driver = gameObject.GetComponent<EntityDriver>();
		BattleClientUtil.SetEntityDriverToUnitView(driver, unit);
		behaviorFeatureComp = gameObject.GetComponent<BehaviorFeatureComp>();
		toneShading = gameObject.GetComponent<CharacterToneShading>();
		characterCtrl.radius = unit.radius;
		Transform transform = this.transform.Find("model");
		if (transform == null)
		{
			LogGame.LogError(this.transform.name + "不符合角色资源规则，未找到model节点");
			return;
		}
		model = transform.gameObject;
		animator = model.GetComponent<Animator>();
		playableDirector = gameObject.GetComponent<PlayableDirector>();
		signalReceiver = gameObject.GetComponent<ExSignalReceiverBinding>();
		if ((bool)widgetGameObject)
		{
			widgetModel = widgetGameObject.transform.Find("model").gameObject;
			widgetGameObject.transform.position = this.transform.position;
			widgetGameObject.transform.rotation = this.transform.rotation;
			widgetActive = true;
		}
		unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent).Refresh();
		CollisionViewComponent component = unit.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent);
		EnableViewCollision(component.active);
		if (behaviorFeatureComp != null)
		{
			TimelineAsset playableAsset = await resLoader.LoadABAssetAwait<TimelineAsset>("Res/22_Render/Timeline/GlobalCharacterEffectTimeline.playable");
			if (resLoader != null)
			{
				behaviorFeatureComp.SetPlayableAsset(playableAsset);
			}
		}
	}

	public void Enable()
	{
		if (!active)
		{
			active = true;
			unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).Enable(born: true);
		}
	}

	public async UniTask SyncPos(bool startSync = true)
	{
		_inSyncPos = startSync;
		while (_inSyncPos)
		{
			await UniTask.Yield();
		}
	}

	public void Die()
	{
		BattleTimelineComponent component = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		component?.Stop();
		if (string.IsNullOrEmpty(unit.property.deadTimeline))
		{
			unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).SetTrigger(AnimationConst.Param_Die);
		}
		else
		{
			component?.PlayTimeline(unit.property.deadTimeline).Forget();
		}
	}

	public void Relive()
	{
		if (!enabled)
		{
			enabled = true;
		}
		unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent)?.Relive();
	}

	public async UniTask Morph(string resName, int resType)
	{
		resName = UnitViewSkinFactory.GetSkin(unit.skinID, resName);
		string entityLoadPath = GetEntityLoadPath(resType, resName);
		_resList.Add(new UnitViewRes
		{
			resName = resName,
			resPath = entityLoadPath,
			entityType = resType,
			widgetPath = unit.widgetPath
		});
		await RefreshGameObject();
	}

	public async UniTask RemoveMorph(string resName)
	{
		resName = UnitViewSkinFactory.GetSkin(unit.skinID, resName);
		int num = _resList.FindIndex((UnitViewRes x) => x.resName == resName);
		if (num != -1)
		{
			_resList.RemoveAt(num);
			await RefreshGameObject();
		}
	}

	public void OnHit()
	{
		if (unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).curState == BattleTimelineComponent.ETimelineState.Idle && (bool)behaviorFeatureComp)
		{
			behaviorFeatureComp.PlayGroup("选中闪红");
		}
		if (unit.GetComponent<DeadViewComponent>(ETComponentType.DeadViewComponent) == null)
		{
			ChargeViewComponent component = unit.GetComponent<ChargeViewComponent>(ETComponentType.ChargeViewComponent);
			if (component == null || !component.inCharge)
			{
				unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent)?.PlayAnime(AnimationConst.Name_Hit);
			}
		}
	}

	public void OnSkillSelected()
	{
		MsgDispatcher.Broadcast(MsgEventType.BattleView_UnitSelected, unit.guid, arg2: true);
	}

	public void OnStopSkillSelected()
	{
		if (unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).curState == BattleTimelineComponent.ETimelineState.Idle && (bool)behaviorFeatureComp)
		{
			behaviorFeatureComp.StopAndRestore();
		}
		MsgDispatcher.Broadcast(MsgEventType.BattleView_UnitSelected, unit.guid, arg2: false);
	}

	private void RefreshComboEffect()
	{
		if (unit.unitType != EUnitType.Hero || unit.teamIndex != 0)
		{
			return;
		}
		EMoveType moveType = unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).moveType;
		if (moveType != EMoveType.Input && moveType != EMoveType.AI)
		{
			return;
		}
		LFloat lFloat = new LFloat(isUseRawVal: true, TableCenter.global.MaxComboRange * 100);
		LFloat lFloat2 = lFloat * lFloat;
		CustomPropertyViewComponent component = unit.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
		bool flag = false;
		if (component.GetProperty<int>(ECustomProperty.ForbidSkill) <= 0)
		{
			List<UnitView> units = Singleton<BattleManager>.Instance.ctrl.data.teams.get_Item(unit.teamIndex).units;
			for (int i = 0; i < units.Count; i++)
			{
				UnitView unitView = units.get_Item(i);
				if (unitView != unit)
				{
					CustomPropertyViewComponent component2 = unitView.GetComponent<CustomPropertyViewComponent>(ETComponentType.CustomPropertyViewComponent);
					if (unitView.GetUnitType() == EUnitType.Hero && !flag && !unitView.IsDead() && unitView.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).hasComboSkill && component2.GetProperty<int>(ECustomProperty.ForbidSkill) <= 0 && (transform.position.ToLVector2XZ() - unitView.GetPos()).sqrMagnitude <= lFloat2)
					{
						flag = true;
						unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).ShowComboEffect();
					}
					else
					{
						unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).HideComboEffect();
					}
				}
			}
		}
		if (flag)
		{
			ShowComboEffect();
		}
		else
		{
			HideComboEffect();
		}
	}

	private void ShowComboEffect()
	{
		if (_comboEffect == 0)
		{
			EffectComponent component = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
			BattleViewBindPointComponent component2 = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
			EffectInitParam rInitParam = new EffectInitParam("Res/03_Prefabs/Effect/Common_Effect/FX_combo_range.prefab", component2.GetBindPoint(2), Vector3.zero, Quaternion.identity, null, 1f, isLoop: true, EVFXSpace.LocalPosition);
			_comboEffect = component.AddEffect(rInitParam);
		}
	}

	public void HideComboEffect()
	{
		if (_comboEffect != 0)
		{
			unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent).RemoveEffect(_comboEffect);
			_comboEffect = 0u;
		}
	}

	public void ShowOrderSelected()
	{
	}

	public void HideOrderSelected()
	{
		if (unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).curState == BattleTimelineComponent.ETimelineState.Idle && (bool)behaviorFeatureComp)
		{
			behaviorFeatureComp.StopAndRestore();
		}
	}

	public async UniTask InControl()
	{
		BattleViewBindPointComponent component = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		Transform rRootTrans = component.GetBindPoint(1);
		BattleSceneEntityView rInCtrlEffect = (inCtrlEffect = ManagerCenter.Entity.Get(PathConstant.GetBattleCommonPrefabPath("InControl"), 5) as BattleSceneEntityView);
		if (await rInCtrlEffect.Load() != EntityLoadState.Error && inCtrlEffect != null && inCtrlEffect == rInCtrlEffect)
		{
			ExCircleRegion component2 = rInCtrlEffect.gameObject.GetComponent<ExCircleRegion>();
			if ((bool)component2)
			{
				component2.Radius = unit.radius;
			}
			inCtrlEffect.transform.SetParent(rRootTrans);
			inCtrlEffect.transform.localPosition = Vector3.zero;
			await unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).SetInputMove(unit.pos.ToVector3XZ());
		}
	}

	public void OutControl()
	{
		if (Singleton<BattleManager>.Instance.ctrl != null)
		{
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.ShowInput(isShow: false);
			inCtrlEffect = null;
			unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent)?.OutInput();
		}
	}

	public void ShowBubble(int cid, float duration = 3f)
	{
		CfgBattleBubble cfgBattleBubble = TableCenter.battleBubble.Get(cid);
		if (!string.IsNullOrEmpty(cfgBattleBubble.Desc))
		{
			ShowHeadLightDialog(cfgBattleBubble.Desc, cfgBattleBubble.DisplaySpeed, duration).Forget();
		}
		if (cfgBattleBubble.AudioID > 0)
		{
			ManagerCenter.Audio.PlayAudioById(cfgBattleBubble.AudioID);
		}
	}

	private async UniTask ShowHeadLightDialog(string text, float typeWriterSpeed, float lifeTime)
	{
		if (entity == null)
		{
			return;
		}
		if (_lightDialogItem != null && _lightDialogItem.isDisposed)
		{
			HideBubble();
		}
		if (_lightDialogItem == null)
		{
			_dialogWindow = ManagerCenter.UI.GetEntityUI<UILightDialog>();
			if (_dialogWindow == null)
			{
				return;
			}
			_lightDialogItem = _dialogWindow.CreateBattleDialogItem();
		}
		object request = (_dialogRequest = new object());
		UINLightDialogItem lightDialogItem = _lightDialogItem;
		try
		{
			lightDialogItem.SetFllowTarget(entity.transform, APIBattle.DialogWorldOffset, APIBattle.DialogSceneOffset);
			await lightDialogItem.StartTextDialog(null, text, typeWriterSpeed, lifeTime);
		}
		finally
		{
			if (_dialogRequest == request)
			{
				HideBubble();
			}
		}
	}

	private void HideBubble()
	{
		UINLightDialogItem lightDialogItem = _lightDialogItem;
		UILightDialog dialogWindow = _dialogWindow;
		_dialogRequest = null;
		_lightDialogItem = null;
		_dialogWindow = null;
		if (lightDialogItem != null && !lightDialogItem.isDisposed)
		{
			dialogWindow?.PutPoolBattleDialogItem(lightDialogItem);
		}
	}

	private string GetEntityLoadPath(int entityType, string resName)
	{
		if (entityType == 0)
		{
			return PathConstant.GetCharacterBattlePrefabPath(resName);
		}
		return PathConstant.GetMonsterBattlePrefabPath(resName);
	}

	public void EnableViewCollision(bool enable)
	{
		if ((bool)characterCtrl)
		{
			Singleton<BattleManager>.Instance.ctrl?.collisionCtrl?.IgnoreCharacter(characterCtrl, !enable);
		}
	}
}
