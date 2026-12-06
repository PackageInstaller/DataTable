using UnityEngine;

namespace GF.DarKov.Nav;

public class RecastNavData : MonoBehaviour
{
	[Tooltip("RNAV 容器二进制(.bytes),烘焙/转换工具产出")]
	public TextAsset navmeshData;

	[Tooltip("数据内容 MD5,双端一致性握手用")]
	public string sourceHash;

	[Tooltip("烘焙时的原生库版本(Rcn.GetVersion),运行时不匹配会报错")]
	public int rcnVersion;

	[Tooltip("数据来源:RouteA=从UnityNavMesh转换(保底);RouteB=源几何烘焙(主线)")]
	public string bakeSource;

	[Tooltip("烘焙时间(诊断用)")]
	public string bakeTime;

	public RecastNavData()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
