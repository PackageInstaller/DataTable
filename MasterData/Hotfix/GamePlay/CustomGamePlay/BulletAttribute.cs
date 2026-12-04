using System.Collections.Generic;

namespace CustomGamePlay;

public class BulletAttribute
{
	public List<int> BulletTags = new List<int>();

	public List<int> DamageTags = new List<int>();

	public List<FBulletDistanceAttenuationCoefficient> DistanceAttenuationCoefficients = new List<FBulletDistanceAttenuationCoefficient>();
}
