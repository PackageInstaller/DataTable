using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class LinkBulletEntity : BulletEntity
{
	private LinkBulletData m_linkBulletData;

	private float m_curDelayTime;

	public new LinkBulletData data => m_linkBulletData;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		m_linkBulletData = (LinkBulletData)data;
		base.Ctor(data, handler);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<LinkBulletSystem>());
		await AddSystem((ISystem)(m_logicSystem = ClassManager.Get<BulletLogicSystem>()));
	}

	public override void OnDead()
	{
		base.OnDead();
		SwitchBulletToDead();
	}

	private void SwitchBulletToDead()
	{
		if (data.delayDestroyTime > 0)
		{
			data.SetBulletState(EBulletState.DelayDead);
			data.SetAliveState(EEntityAliveState.Dying);
		}
		else
		{
			data.SetBulletState(EBulletState.Dead);
			data.SetAliveState(EEntityAliveState.Dead);
		}
	}

	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (data.curBulletState == EBulletState.DelayDead)
		{
			m_curDelayTime += deltaTime * 1000f;
			if (m_curDelayTime >= (float)data.delayDestroyTime)
			{
				data.SetBulletState(EBulletState.Dead);
				data.SetAliveState(EEntityAliveState.Dead);
			}
		}
		if (data.curBulletState == EBulletState.Dead)
		{
			handler.onDeadHandler?.Invoke(BindHandle);
			data.SetBulletState(EBulletState.None);
			OnRemove();
		}
	}
}
