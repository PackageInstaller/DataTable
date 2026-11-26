using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Service;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class IndependentEntity : AliveEntity
{
	public override string className => "IndependentEntity";

	[BlackList]
	public CustomBattleVerifyInfo customBattleVerifyInfo { get; private set; }

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
	}

	public void SetCustomBattleVerifyInfo(CustomBattleVerifyInfo customBattleVerifyInfo)
	{
		this.customBattleVerifyInfo = customBattleVerifyInfo;
	}

	protected override void AddService()
	{
		List<INetwork> aliveNetworks = m_aliveNetworks;
		SkillNetwork item = (base.skillNetwork = new SkillNetwork());
		aliveNetworks.Add(item);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		data.banishProperty.SetCanBeSelected(b: false);
		data.SetCanBeCollisionChecked(b: false);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<EntitySoundSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>());
		await AddSkillSystem();
		await AddSystem(ClassManager.Get<EffectSystem>());
		await AddSystem(ClassManager.Get<AliveSearchSystem>());
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (data.skillSyncInfo != null && data.skillSyncInfo.skillState == ESkillStateType.None)
		{
			if (data.isMainControl)
			{
				ServiceProxy.Instance.Get<SummonService>().SendRemoveSummon(data.UUID, 0);
			}
			EntityManager.RemoveEntityWithEntityId(data.entityId);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
