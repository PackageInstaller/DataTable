using Azur.Gameplay.STP;

namespace Azur.Gameplay.Units.World;

public class STPPreBookComponent : AzurUnitComponent, IWorldUnitViewLifeCycle, IWorldUnitSwitchViewType
{
	private STPPreBookHandle m_Current;

	public STPPreBookHandle Current => m_Current;

	public bool HasPreBook => m_Current.IsValid;

	protected override void OnCreate()
	{
		m_Current = default;
	}

	public bool TryPreBook(STPUnit target, out STPPreBookHandle handle)
	{
		ReleaseCurrent(STPPreBookReleaseReason.Replaced);
		handle = default;
		if (target == null || !(m_Target is WorldNpc worldNpc))
		{
			return false;
		}
		int num = ((!worldNpc.IsVATNPC) ? worldNpc.TryGetEntityId() : 0);
		if (!worldNpc.IsVATNPC && num == 0)
		{
			return false;
		}
		if (!target.TryPreBook(this, num, (num == 0) ? worldNpc.id : 0, out handle))
		{
			return false;
		}
		m_Current = handle;
		return true;
	}

	public void ReleaseCurrent(STPPreBookReleaseReason reason)
	{
		Release(m_Current, reason);
	}

	public void Release(STPPreBookHandle handle, STPPreBookReleaseReason reason)
	{
		if (m_Current.Matches(in handle))
		{
			m_Current = default;
			handle.Target.ReleasePreBook(in handle, reason);
		}
	}

	internal void OnPreBookReleased(in STPPreBookHandle handle)
	{
		if (m_Current.Matches(in handle))
		{
			m_Current = default;
		}
	}

	protected override void OnDispose()
	{
		ReleaseCurrent(STPPreBookReleaseReason.OwnerDestroyed);
	}

	public void OnPreWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewDestroy()
	{
	}

	public void OnPreWorldUnitViewDestroy()
	{
		ReleaseCurrent(STPPreBookReleaseReason.OwnerDestroyed);
	}

	public void OnSwitchViewType(EWorldNpcInstanceType instanceType)
	{
		if (instanceType == EWorldNpcInstanceType.None || (m_Current.EntityId != 0 && m_Target is WorldNpc worldNpc && worldNpc.TryGetEntityId() != m_Current.EntityId))
		{
			ReleaseCurrent(STPPreBookReleaseReason.OwnerDestroyed);
		}
	}
}
