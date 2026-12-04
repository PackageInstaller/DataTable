using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandNpcEntity : THomeLandReusableEntity
{
	private HomeLandNpcPresentationEntity _npcPresentationEntity;

	public float defaultMeterSpeed;

	private Vector3 _currentPhysicalPos;

	private HomeLandNpcMoveComponent _moveComponent;

	private HomeLandAutoNavigationComponent _autoNavigationComponent;

	private UILightDialog _dialogWindow;

	private UINLightDialogItem _lightDialogItem;

	private int npcId;

	public const string CharacterPath = "Res/03_Prefabs/Entity/Lead_suit_SH/m_Lead_suit_SH.prefab";

	private float _moveSpeed = 1f;

	public HomeLandNpcData npcData;

	public bool isDrag;

	private float _workTime;

	private const float WORK_TIME = 3f;

	private HomeLandNpcState state;

	private ResLoader _aiLoader;

	private object _aiRequest;

	public override uint MaxStore => 20u;

	public override int Height { get; }

	public override int Floor => npcData.floor;

	public override HomeLandEntityDirection Direction { get; }

	public override HomeLandTransformAgent transform => _npcPresentationEntity?.Transform;

	public GameObject gameObject => _npcPresentationEntity?.GameObject;

	public bool isSuccessfullyLoaded => _npcPresentationEntity?.IsLoaded ?? false;

	public override int id => npcId;

	public override int mcid { get; }

	public override string name { get; }

	public override Vector3 unityPosOfData => HomeLandUtils.GridToWorld(currentMeshPos);

	public Vector2Int currentMeshPos
	{
		get
		{
			return npcData.position;
		}
		set
		{
			npcData.position = value;
		}
	}

	public Vector3 currentPhysicalPos
	{
		get
		{
			return _currentPhysicalPos;
		}
		set
		{
			_currentPhysicalPos = value;
		}
	}

	public BaseHomeLandEntity TargetEntity { get; private set; }

	public HomeLandNpcState State => state;

	public int power
	{
		get
		{
			return npcData.power;
		}
		set
		{
			if (value <= 0)
			{
				state |= HomeLandNpcState.Exhausted;
			}
			else
			{
				state &= ~HomeLandNpcState.Exhausted;
			}
			npcData.power = value;
		}
	}

	public int satiety
	{
		get
		{
			return npcData.satiety;
		}
		set
		{
			if (value <= 0)
			{
				state |= HomeLandNpcState.Hungry;
			}
			else
			{
				state &= ~HomeLandNpcState.Hungry;
			}
			npcData.satiety = value;
		}
	}

	public int happiness
	{
		get
		{
			return npcData.happiness;
		}
		set
		{
			if (value <= 0)
			{
				state |= HomeLandNpcState.UnHappy;
			}
			else
			{
				state &= ~HomeLandNpcState.UnHappy;
			}
			_ = 80;
			npcData.happiness = value;
		}
	}

	public HomeLandInteractType workType
	{
		get
		{
			return npcData.workType;
		}
		private set
		{
			npcData.workType = value;
		}
	}

	public override string GetEntityLoadPath()
	{
		return "Res/03_Prefabs/Entity/Lead_suit_SH/m_Lead_suit_SH.prefab";
	}

	public override EntityPoolGroupType GetGroupType()
	{
		return EntityPoolGroupType.HomeLandNpc;
	}

	public static HomeLandNpcEntity Create(HomeLandNpcData npcData)
	{
		HomeLandNpcEntity homeLandNpcEntity = ClassPool<HomeLandNpcEntity>.Get();
		homeLandNpcEntity.Init(npcData);
		homeLandNpcEntity.OnEntityCreate();
		return homeLandNpcEntity;
	}

	protected virtual void OnEntityCreate()
	{
		EntityAddComponents();
		_npcPresentationEntity = ClassPool.Get<HomeLandNpcPresentationEntity>();
		_npcPresentationEntity.Init(this);
		currentPhysicalPos = HomeLandUtils.GridToWorld(npcData.position);
		currentMeshPos = HomeLandUtils.WorldToGrid(currentPhysicalPos);
	}

	public virtual async UniTask LoadAndInstantiate(Transform holder)
	{
		if (_npcPresentationEntity == null)
		{
			_npcPresentationEntity = ClassPool.Get<HomeLandNpcPresentationEntity>();
			_npcPresentationEntity.Init(this);
		}
		if (_moveComponent == null || _autoNavigationComponent == null)
		{
			EntityAddComponents();
		}
		HomeLandNpcPresentationEntity presentationEntity = _npcPresentationEntity;
		await presentationEntity.LoadAndInstantiate(holder, broadcastEvent: false);
		if (_npcPresentationEntity != presentationEntity || !presentationEntity.IsLoaded)
		{
			return;
		}
		GameObject gameObject = presentationEntity.GameObject;
		if (!(gameObject == null))
		{
			if (gameObject.GetComponent<CapsuleCollider>() == null)
			{
				gameObject.AddComponent<CapsuleCollider>().center = new Vector3(0f, 0.5f, 0f);
			}
			gameObject.layer = 10;
			if (currentPhysicalPos != Vector3.zero)
			{
				_npcPresentationEntity.Transform.position = currentPhysicalPos;
			}
			else
			{
				currentPhysicalPos = _npcPresentationEntity.Transform.position;
			}
			_npcPresentationEntity.BroadcastEntityLoadedEvent();
		}
	}

	public override void OnPoolReset()
	{
		CancelAILoad();
		HideBubble();
		HideNpcPresentation();
		ExitInteractTarget(resumeBehaviorTree: false);
		DragInterruptManager.ClearDragState(id);
		if (npcData != null)
		{
			ClassPool.PutAutoType(npcData);
			npcData = null;
		}
		state = HomeLandNpcState.Normal;
		defaultMeterSpeed = 0f;
		_currentPhysicalPos = Vector3.zero;
		_moveComponent = null;
		_autoNavigationComponent = null;
		npcId = 0;
		_dialogWindow = null;
		isDrag = false;
		_workTime = 0f;
		_lightDialogItem = null;
	}

	public override void Free()
	{
		CancelAILoad();
		Singleton<NpcBehaviorTreeManager>.Instance.UnregisterNpc(this);
		HideNpcPresentation();
		base.Free();
	}

	public virtual void EntityAddComponents()
	{
		_moveComponent = AddComponent<HomeLandNpcMoveComponent>(ETComponentType.HomeLandNpcMoveComponent);
		_autoNavigationComponent = AddComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent);
	}

	public void HideEntity()
	{
		HideNpcPresentation();
		HideBubble();
	}

	public virtual async UniTask ShowEntity()
	{
		if (!isSuccessfullyLoaded)
		{
			await LoadAndInstantiate(Singleton<HomeLandModule>.Instance.homeLandController.npcCtrl.npcRoot);
		}
	}

	public AnimatorAgent GetAnimator()
	{
		return _npcPresentationEntity?.AnimatorAgent;
	}

	private void PlayWorkAnim()
	{
		GetAnimator()?.CrossFade(AnimationConst.Name_Attact, 0f);
	}

	private async UniTask InteractAnim(BaseHomeLandEntity targetEntity)
	{
		if (_moveComponent != null && targetEntity != null)
		{
			Vector3 lookAtPosition = ((targetEntity.transform != null) ? targetEntity.transform.position : targetEntity.unityPosOfData);
			_moveComponent.StopMove();
			await _moveComponent.RotateWithAnimation(lookAtPosition, 0.5f);
			PlayWorkAnim();
		}
	}

	public void EditStart()
	{
		if (!isDrag)
		{
			if (_npcPresentationEntity?.Transform != null)
			{
				_npcPresentationEntity.Transform.position = new Vector3(_npcPresentationEntity.Transform.position.x, 1f, _npcPresentationEntity.Transform.position.z);
			}
			StopNavigate();
			ExitInteractTarget();
			DragInterruptManager.StartDrag(this);
			isDrag = true;
		}
	}

	public void EditEnd(Vector3 targetPos)
	{
		if (!isDrag)
		{
			return;
		}
		if (_npcPresentationEntity?.Transform != null)
		{
			_npcPresentationEntity.Transform.position = new Vector3(_npcPresentationEntity.Transform.position.x, 0f, _npcPresentationEntity.Transform.position.z);
		}
		Vector2Int vector2Int = HomeLandUtils.WorldToGrid(targetPos);
		BaseHomeLandEntity interactNpcEntityByPos = Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl.GetInteractNpcEntityByPos(Floor, vector2Int);
		if (interactNpcEntityByPos != null)
		{
			HomeLandInteractComponent component = interactNpcEntityByPos.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
			if (component != null && component.Interact(this, vector2Int))
			{
				StopNavigate();
				StartWork(interactNpcEntityByPos, component.interactType).Forget();
			}
		}
		else
		{
			DragInterruptManager.EndDrag(this);
		}
		isDrag = false;
	}

	public void ShowBubble(int cid, float duration = 3f)
	{
		ShowHeadLightDialog("嘿嘿嘿嘿嘿", 1f, duration).Forget();
	}

	private async UniTask ShowHeadLightDialog(string text, float typeWriterSpeed, float lifeTime)
	{
		HideBubble();
		UILightDialog dialogWindow = ManagerCenter.UI.GetEntityUI<UILightDialog>();
		if (dialogWindow == null)
		{
			return;
		}
		UINLightDialogItem dialogItem = dialogWindow.CreateDialogItem();
		if (dialogItem == null)
		{
			return;
		}
		if (transform == null)
		{
			dialogWindow.PutPoolDialogItem(dialogItem);
			return;
		}
		_dialogWindow = dialogWindow;
		_lightDialogItem = dialogItem;
		dialogItem.SetFllowTarget(transform, HomelandConstant.DialogWorldOffset, HomelandConstant.DialogSceneOffset);
		try
		{
			await dialogItem.StartTextDialog(null, text, typeWriterSpeed, lifeTime);
		}
		finally
		{
			if (_lightDialogItem == dialogItem)
			{
				_lightDialogItem = null;
				_dialogWindow = null;
			}
			dialogWindow.PutPoolDialogItem(dialogItem);
		}
	}

	private void HideBubble()
	{
		if (_lightDialogItem != null)
		{
			_lightDialogItem.gameObject.SetActive(value: false);
			_lightDialogItem = null;
		}
		_dialogWindow = null;
	}

	private void HideNpcPresentation()
	{
		if (_npcPresentationEntity != null)
		{
			ClassPool.PutAutoType(_npcPresentationEntity);
			_npcPresentationEntity = null;
		}
	}

	public override Vector3 GetCenterPos()
	{
		return currentPhysicalPos;
	}

	private void Init(HomeLandNpcData npcData)
	{
		this.npcData = npcData;
		npcId = this.npcData.id;
		power = npcData.power;
		satiety = npcData.satiety;
		happiness = npcData.happiness;
		defaultMeterSpeed = 1f;
	}

	public async UniTask StartWork(BaseHomeLandEntity targetEntity, HomeLandInteractType workType = HomeLandInteractType.Interaction)
	{
		TargetEntity = targetEntity;
		HomeLandInteractComponent component = TargetEntity.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
		if (component != null && component.GetTriggerLogicPosById(id) != HomelandConstant.CantTriggerPos)
		{
			this.workType = workType;
			await InteractAnim(TargetEntity);
		}
	}

	public async UniTask StartAI()
	{
		CancelAILoad();
		if (npcData == null)
		{
			return;
		}
		object request = (_aiRequest = new object());
		ResLoader resLoader = (_aiLoader = ResLoader.Create());
		string btConfigPath = PathConstant.GetHomeLandBtConfigPath("test");
		try
		{
			TextAsset textAsset = await resLoader.LoadABAssetAwait<TextAsset>(btConfigPath);
			if (_aiRequest == request)
			{
				if (textAsset == null)
				{
					throw new InvalidOperationException("加载家园NPC行为树配置失败: " + btConfigPath);
				}
				BehaviorTreeNode behaviorTreeRoot = HomeLandBehaviorTreeUtils.BuildBehaviorTreeFromConfig(new ByteBuf(textAsset.bytes).DeSerializeObject<BehaviorTreeNodeConfig>());
				Singleton<NpcBehaviorTreeManager>.Instance.RegisterInterruptibleNpc(this, behaviorTreeRoot);
			}
		}
		catch (Exception)
		{
			LogGame.LogError("解析家园NPC行为树配置文件失败");
			throw;
		}
		finally
		{
			if (_aiRequest == request)
			{
				_aiRequest = null;
				_aiLoader = null;
				resLoader.Put2Pool();
			}
		}
	}

	private void CancelAILoad()
	{
		ResLoader aiLoader = _aiLoader;
		_aiRequest = null;
		_aiLoader = null;
		aiLoader?.Put2Pool();
	}

	public bool NavigateTo(Vector2Int meshPos, Action onArrive = null)
	{
		return _autoNavigationComponent.NavigateTo(meshPos, onArrive, defaultMeterSpeed);
	}

	public void StopNavigate()
	{
		_autoNavigationComponent.StopNavigate(force: true, breakNavPath: true);
	}

	public void ExitInteractTarget(bool resumeBehaviorTree = true)
	{
		TargetEntity?.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent)?.ExitInteract(this);
		TargetEntity = null;
		workType = HomeLandInteractType.None;
		if (resumeBehaviorTree)
		{
			DragInterruptManager.EndDrag(this);
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		switch (workType)
		{
		case HomeLandInteractType.Interaction:
			_workTime += deltaTime;
			if (_workTime >= 3f)
			{
				_workTime = 0f;
				ExitInteractTarget();
			}
			break;
		case HomeLandInteractType.Sleeping:
		case HomeLandInteractType.Eating:
		case HomeLandInteractType.Working:
			break;
		}
	}
}
