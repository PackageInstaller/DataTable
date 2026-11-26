using System;
using System.Threading;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DefaultAvatarEntity : AliveEntity
{
	[NonSerialized]
	public new DefaultAvatarData data;

	[NonSerialized]
	public new AliveHandler handler;

	public override string className => "DefaultAvatarEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = (DefaultAvatarData)data;
		if (handler != null)
		{
			this.handler = handler as HeroHandler;
		}
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		state?.Initialize(bindHandle);
		data.SetCorpseTime(0);
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		int modelId = EntityManager.AVATAR_OBJ_MODEL_INDEX;
		data.SetConfigModelId(modelId);
		model = await ModelManager.Get(modelId, null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		if (model == null)
		{
			MJLog.LogError("模型未加载到，模型ID为：{0}", modelId, ELogModule.Entity);
		}
		data.transform.Initialize(model.gameObject);
		TransformUtility.SetLayerRecursively(model.transform, LayerMask.NameToLayer("Character"));
		useUnityRootMotion = false;
		model.transform.localPosition = Vector3.zero;
		model.transform.localRotation = Quaternion.identity;
		await base.InitCom(_token);
		(model?.Get<BiologyAvatar>())?.UsePreviewLevel();
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<AvatarSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
	}

	public override void OnReset()
	{
		if (state != null)
		{
			ClassManager.Free(state);
			state = null;
		}
		base.OnReset();
	}
}
