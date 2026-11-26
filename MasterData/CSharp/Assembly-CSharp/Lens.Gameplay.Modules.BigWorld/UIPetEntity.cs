using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class UIPetEntity : AliveEntity
{
	public UIPetEntityData uiPetEntityData;

	public GameObject gameObject;

	private readonly Dictionary<Renderer, bool> _deferredRendererStates = new Dictionary<Renderer, bool>();

	public override string className => "UIPetEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
		uiPetEntityData = data as UIPetEntityData;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		ChangeEffectIgnorePauseArgs changeEffectIgnorePauseArgs = ClassManager.Get<ChangeEffectIgnorePauseArgs>();
		changeEffectIgnorePauseArgs.isIgnore = true;
		Transmit(ETransmitType.EffectIgnorePause, changeEffectIgnorePauseArgs);
		if (uiPetEntityData.flashParam)
		{
			MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_MUTE").value, bindHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(uiPetEntityData.modelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity, !uiPetEntityData.deferPreviewDisplay, _token);
		_token?.ThrowIfCancellationRequested();
		gameObject = model.gameObject;
		if (uiPetEntityData.deferPreviewDisplay)
		{
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				_deferredRendererStates.Add(renderer, renderer.forceRenderingOff);
				renderer.forceRenderingOff = true;
			}
			gameObject.SetActive(value: true);
		}
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		await base.InitCom(_token);
		BiologyAvatar obj = model?.Get<BiologyAvatar>();
		obj?.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(uiPetEntityData.entityEntranceType));
		obj?.SetStarColor(uiPetEntityData.starColorId);
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.SetOverrideTypeId(101);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		_token?.ThrowIfCancellationRequested();
		await base.InitSystem(_token);
	}

	public void SetUIPetActive(bool active)
	{
		gameObject?.SetActive(active);
		SetActive(active, EntityVisibleData.EEntityVisibleSourceType.PhotoPlayManager);
	}

	public void ShowPreviewModel()
	{
		if (uiPetEntityData.deferPreviewDisplay)
		{
			RestorePreviewRenderers();
			uiPetEntityData.deferPreviewDisplay = false;
		}
	}

	private void RestorePreviewRenderers()
	{
		foreach (KeyValuePair<Renderer, bool> deferredRendererState in _deferredRendererStates)
		{
			if (deferredRendererState.Key != null)
			{
				deferredRendererState.Key.forceRenderingOff = deferredRendererState.Value;
			}
		}
		_deferredRendererStates.Clear();
	}

	public override void OnReset()
	{
		RestorePreviewRenderers();
		base.OnReset();
	}
}
