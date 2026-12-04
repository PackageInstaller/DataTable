using System.Collections.Generic;

namespace CustomGamePlay;

public class BDDamageRaiseCollection
{
	public Dictionary<uint, BDDamageRaiseInfo> BDIdDamagePair = new Dictionary<uint, BDDamageRaiseInfo>();

	public List<BDDamageRaiseInfo> BdDamageRaiseInfos = new List<BDDamageRaiseInfo>();

	public void Reset()
	{
		BdDamageRaiseInfos.Clear();
		BDIdDamagePair.Clear();
	}
}
