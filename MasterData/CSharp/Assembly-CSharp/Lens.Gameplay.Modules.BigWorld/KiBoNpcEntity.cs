using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoNpcEntity : AliveEntity
{
	public new NpcData data;

	public new AliveHandler handler;

	private List<long> m_tempAiPathList;

	public override string className => "KiBoNpcEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as NpcData;
		this.handler = (AliveHandler)handler;
		m_tempAiPathList = new List<long>();
		base.Ctor(data, handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.model[0].GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		model.transform.SetParent(transform.GetRawTransform());
		model.transform.localPosition = Vector3.zero;
		model.transform.localRotation = Quaternion.identity;
		await base.InitCom(_token);
		data.SetCollisionType(1024);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoNpcBehaviorSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoNpcContorlSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldAnimationSystem>(), _token);
		if (Macro.IsKiboRingSimulator)
		{
			await AddSystem(ClassManager.Get<AIUpdateSystem>(), _token);
		}
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
	}

	public void AddTempAiPath(long hashCode)
	{
		if (!m_tempAiPathList.Contains(hashCode))
		{
			m_tempAiPathList.Add(hashCode);
		}
	}

	public List<long> GetTempAiPathList()
	{
		return m_tempAiPathList;
	}

	public override void OnReset()
	{
		if (m_tempAiPathList != null)
		{
			foreach (long tempAiPath in m_tempAiPathList)
			{
				GraphManager.UnmarkReference(tempAiPath, data.entityId);
			}
		}
		base.OnReset();
	}
}
