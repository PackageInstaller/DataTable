using CustomGamePlay;

namespace CSnap.Client;

public class HUDGroupTurret : HUDGroupAIItemView
{
	public override bool CullingGroupVisible
	{
		get
		{
			return _cullingGroupVisible;
		}
		set
		{
			_cullingGroupVisible = value;
		}
	}

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Turret;
	}

	protected override void RefreshHUDState(float deltaTime)
	{
	}

	public override void OnAimed()
	{
	}

	protected override void OnTakenDamage(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
	}
}
