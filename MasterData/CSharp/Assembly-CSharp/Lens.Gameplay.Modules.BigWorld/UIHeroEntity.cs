using System;
using System.Threading;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class UIHeroEntity : AliveEntity
{
	public UIHeroEntityData uiHeroEntityData;

	public GameObject gameObject;

	public override string className => "PhotoHeroEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
		uiHeroEntityData = data as UIHeroEntityData;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		ChangeEffectIgnorePauseArgs changeEffectIgnorePauseArgs = ClassManager.Get<ChangeEffectIgnorePauseArgs>();
		changeEffectIgnorePauseArgs.isIgnore = true;
		Transmit(ETransmitType.EffectIgnorePause, changeEffectIgnorePauseArgs);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		int unitId = uiHeroEntityData.unitId;
		model = await ModelManager.Get(uiHeroEntityData.modelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token, isHighPriority: true);
		if (model == null)
		{
			throw new Exception($"[UIHeroEntity] InitCom failed, model is null. unitId:{unitId} modelPath:{uiHeroEntityData.modelPath} heroConfigId:{uiHeroEntityData.heroConfigId}");
		}
		gameObject = model.gameObject;
		data.transform.Initialize(model.gameObject);
		useUnityRootMotion = false;
		if (uiHeroEntityData.playerId != 0L)
		{
			AvatarData avatarData = uiHeroEntityData.avatarData;
			if (avatarData == null)
			{
				AvatarData avatarData2 = ((uiHeroEntityData.playerId != AzurWorld.playerMgr.myPlayerId) ? (await AzurWorld.avatarMgr.GetOtherData(uiHeroEntityData.playerId, _token.Value)) : AzurWorld.avatarMgr.GetSelfData());
				avatarData = avatarData2;
			}
			if (uiHeroEntityData.entityEntranceType == EUIEntityEntranceType.PetDuel)
			{
				int sexByHeroId = (int)GameUtil.GetSexByHeroId(uiHeroEntityData.heroConfigId);
				if (avatarData == null || avatarData.Sex != sexByHeroId)
				{
					avatarData = AzurWorld.avatarMgr.GetDefaultData(sexByHeroId);
				}
			}
			if (avatarData != null)
			{
				if (uiHeroEntityData.animatorControllerType == AnimatorControllerType.UIPreview)
				{
					AzurWorld.avatarMgr.SetAvatarUIPreviewWithLoadStateNames(model, avatarData, uiHeroEntityData.heroConfigId, new string[2] { "FormationIdle", "FormationAdmission" });
				}
				else
				{
					AzurWorld.avatarMgr.SetAvatar(model, avatarData, uiHeroEntityData.heroConfigId, uiHeroEntityData.animatorControllerType);
				}
			}
		}
		await base.InitCom(_token);
		avatarBehaviour.renderBev.ApplyLayerIndex(7, ERenderLayer.UIHeroEntity);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		biologyAvatar?.UsePreviewLevel(EntityManager.GetUIEntityLodLevel(uiHeroEntityData.entityEntranceType));
		if (uiHeroEntityData.entityEntranceType == EUIEntityEntranceType.Situation && (bool)biologyAvatar)
		{
			biologyAvatar.magicaClothActive = false;
		}
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		if (uiHeroEntityData.playerId == 0L)
		{
			data.animator.SetOverrideTypeId(101);
			return;
		}
		biologyAvatar?.avatarController?.RefreshModAnimatorController(uiHeroEntityData.animatorControllerType);
		data.animator.defaultAnimatorController = null;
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

	public void SetUIHeroActive(bool a)
	{
		gameObject?.SetActive(a);
		SetActive(a, EntityVisibleData.EEntityVisibleSourceType.PhotoPlayManager);
	}

	public override void OnReset()
	{
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if (biologyAvatar != null)
		{
			biologyAvatar.CancelPreviewLevel();
			biologyAvatar.magicaClothActive = true;
		}
		base.OnReset();
	}
}
