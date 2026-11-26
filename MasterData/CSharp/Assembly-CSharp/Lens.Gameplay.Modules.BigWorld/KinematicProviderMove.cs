using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KinematicProviderMove : KinematicBase
{
	private IKinematicProvider m_Provider;

	public override void Init()
	{
	}

	public void SetProvider(IKinematicProvider provider)
	{
		m_Provider = provider;
	}

	public override void BeforeUpdate()
	{
		if (m_Provider != null)
		{
			Vector3 displacement = m_Provider.GetDisplacement();
			Quaternion rotation = m_Provider.GetRotation();
			Vector3 pos = ApplyPosModify(displacement);
			Quaternion qua = ApplyRotModify(rotation);
			UpdatePosition(pos);
			UpdateRotation(qua);
		}
	}

	protected virtual Vector3 ApplyPosModify(Vector3 deltaPos)
	{
		return p_rigidbody.position + deltaPos;
	}

	protected virtual Quaternion ApplyRotModify(Quaternion deltaRot)
	{
		return deltaRot * p_rigidbody.rotation;
	}
}
