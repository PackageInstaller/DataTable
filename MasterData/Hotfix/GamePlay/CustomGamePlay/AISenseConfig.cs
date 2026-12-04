using System;

namespace CustomGamePlay;

[Serializable]
public class AISenseConfig
{
	public float MaxAge = 1f;

	public Type AISenseClass;

	public bool DigestPropertyDirty;

	public AISenseAffiliationFilter DetectionByAffiliation = new AISenseAffiliationFilter
	{
		DetectedEnemies = 1
	};

	public PerceptionSourceType SourceType { get; protected set; }

	public virtual bool CloneTo(AISenseConfig to)
	{
		if (!to.MaxAge.Equals(MaxAge))
		{
			to.MaxAge = MaxAge;
			to.DigestPropertyDirty = true;
		}
		if (!to.DetectionByAffiliation.Equals(DetectionByAffiliation))
		{
			to.DetectionByAffiliation = DetectionByAffiliation;
			to.DigestPropertyDirty = true;
		}
		return to.DigestPropertyDirty;
	}
}
