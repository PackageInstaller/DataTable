using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/子弹生成")]
public class DzBulletSpawnAsset : DzPlayableAssetBase
{
	[SerializeField]
	private BulletConfig bulletConfig;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "子弹生成";

	public BulletConfig BulletConfig => bulletConfig;

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		return JIIDFEPFEID.HKMIGCJLPHO<PCPPHDBPHHP>(this);
	}
}
