namespace CustomGamePlay;

public class AISenseDamageConfig : AISenseConfig
{
	public float UnDamagedTimeLimit = 5f;

	public bool EnableThreatValueDecrease;

	public float ThreatDecreaseRate = 10f;

	public float ThreatDecreaseIntervalLimit = 1f;

	public float InCrosshairRadiusAdd;

	public float OriginMulti;

	public bool OverrideThreatValueWhenDamaged = true;

	public AISenseDamageConfig()
	{
		SourceType = PerceptionSourceType.kSenseDamage;
		AISenseClass = typeof(AISenseDamage);
	}

	public override bool CloneTo(AISenseConfig to)
	{
		base.CloneTo(to);
		AISenseDamageConfig aISenseDamageConfig = (AISenseDamageConfig)to;
		if (!aISenseDamageConfig.OriginMulti.Equals(OriginMulti))
		{
			aISenseDamageConfig.OriginMulti = OriginMulti;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		if (!aISenseDamageConfig.ThreatDecreaseRate.Equals(ThreatDecreaseRate))
		{
			aISenseDamageConfig.ThreatDecreaseRate = ThreatDecreaseRate;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		if (!aISenseDamageConfig.EnableThreatValueDecrease.Equals(EnableThreatValueDecrease))
		{
			aISenseDamageConfig.EnableThreatValueDecrease = EnableThreatValueDecrease;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		if (!aISenseDamageConfig.InCrosshairRadiusAdd.Equals(InCrosshairRadiusAdd))
		{
			aISenseDamageConfig.InCrosshairRadiusAdd = InCrosshairRadiusAdd;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		if (!aISenseDamageConfig.ThreatDecreaseIntervalLimit.Equals(ThreatDecreaseIntervalLimit))
		{
			aISenseDamageConfig.ThreatDecreaseIntervalLimit = ThreatDecreaseIntervalLimit;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		if (!aISenseDamageConfig.UnDamagedTimeLimit.Equals(UnDamagedTimeLimit))
		{
			aISenseDamageConfig.UnDamagedTimeLimit = UnDamagedTimeLimit;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		if (!aISenseDamageConfig.OverrideThreatValueWhenDamaged.Equals(OverrideThreatValueWhenDamaged))
		{
			aISenseDamageConfig.OverrideThreatValueWhenDamaged = OverrideThreatValueWhenDamaged;
			aISenseDamageConfig.DigestPropertyDirty = true;
		}
		return aISenseDamageConfig.DigestPropertyDirty;
	}
}
