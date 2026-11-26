using System.Threading;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PhotoEntity : WorldEntity
{
	private GameObject flashObj;

	private const float PhotoWaterProbePadding = 0.02f;

	public override string className => "PhotoEntity";

	public PhotoEntityData photoEntityData { get; private set; }

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
		photoEntityData = data as PhotoEntityData;
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.GetModelPath(photoEntityData.SpecialParam, photoEntityData.SkinId).GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		data.controlProperty.SetAllowMoveType(ControlProperty.EMoveType.Ground);
		for (int i = 0; i < photoEntityData.petConfig.moveType.Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)photoEntityData.petConfig.moveType.get_Item(i));
		}
		await base.InitCom(_token);
		BiologyAvatar obj = model?.Get<BiologyAvatar>();
		obj?.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(photoEntityData.entityEntranceType));
		obj?.SetStarColor(photoEntityData.StarColorId);
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Normal;
		data.animator.SetOverrideTypeId(101);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		if (!photoEntityData.flashParam)
		{
			return;
		}
		if (photoEntityData.isSituation)
		{
			if (flashObj != null)
			{
				Object.Destroy(flashObj);
				flashObj = null;
			}
			flashObj = AzurWorld.petMgr.InitFlashEffectSync(model.gameObject);
			flashObj.transform.SetParent(model.gameObject.transform);
		}
		else
		{
			MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_MUTE").value, _bindHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		if (!photoEntityData.isSituation)
		{
			AddFsmSystemCtor(fsmSystem);
			await AddSystem(ClassManager.Get<DoMoveSystem>(), _token);
			AddCharacterMovement();
		}
		else
		{
			data.animator.lockState = true;
		}
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		if (!photoEntityData.isSituation)
		{
			await AddSystemInit(fsmSystem, _token);
		}
		_token?.ThrowIfCancellationRequested();
		await base.InitSystem(_token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		if (!photoEntityData.isSituation)
		{
			AddSystemUpdate(fsmSystem);
		}
		data.SetCollisionType(1024);
	}

	private void AddCharacterMovement()
	{
		SetCharacterMovement(data.transform.gameObject.AddComponent<Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement>());
		data.characterControlProperty.characterMovement = characterMovement;
		characterMovement.useCharacterCollision = false;
		characterMovement.entityId = data.entityId;
		characterMovement.OPEN_3C_SMART = true;
		characterMovement.Reset();
		characterMovement.rootTransform = ((rootMotionController != null) ? rootMotionController.transform : model.transform);
		data.characterControlProperty.characterControlSo = CharacterControlConfigManager.Get(data.unitConfig.characterControl[0]);
		characterMovement.slopeLimit = data.characterControlProperty.slopeLimit;
		characterMovement.stepOffset = data.characterControlProperty.stepOffset;
		characterMovement.perchOffset = data.characterControlProperty.perchOffset;
		characterMovement.slideMaxDisplacementWithUnit = data.characterControlProperty.slideMaxDisplacementWithUnit;
		characterMovement.slideMaxDisplacementWithWall = data.characterControlProperty.slideMaxDisplacementWithWall;
		characterMovement.OnValidate();
		data.characterControlProperty.useRootMotion = false;
		characterMovement.collisionLayers = 5633;
	}

	public bool CheckIsOnGround()
	{
		return characterMovement.isOnGround;
	}

	public bool IsInWater()
	{
		if (!_bindHandle.IsValid())
		{
			return false;
		}
		Vector3 position = GetTransform().position;
		if (PathFinder.QueryWater(position, out var surface, out var _))
		{
			return position.y + 0.02f < surface;
		}
		return false;
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override void OnReset()
	{
		data.animator.speed = 1f;
		data.animator.lockState = false;
		if (!photoEntityData.isSituation)
		{
			AzurWorld.InteractMgr.RemoveInteractByConfigId(BindHandle, 114);
		}
		if (flashObj != null)
		{
			Object.Destroy(flashObj);
			flashObj = null;
		}
		base.OnReset();
	}
}
