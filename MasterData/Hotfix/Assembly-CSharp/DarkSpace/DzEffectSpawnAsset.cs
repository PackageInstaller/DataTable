using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/特效生成")]
public class DzEffectSpawnAsset : DzPlayableAssetBase
{
	[SerializeField]
	private MCCBGDBKIFM spawnType;

	[SerializeField]
	private DzEffectConfig _dzEffectConfig;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "特效生成";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		CNDPCNDCKFN cNDPCNDCKFN = JIIDFEPFEID.HKMIGCJLPHO<CNDPCNDCKFN>(this);
		cNDPCNDCKFN.HMHOHAGNKGE = spawnType;
		cNDPCNDCKFN.FHMJHNFDKFH = _dzEffectConfig;
		return cNDPCNDCKFN;
	}
}
