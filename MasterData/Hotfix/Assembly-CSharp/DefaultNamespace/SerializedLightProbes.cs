using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace DefaultNamespace;

public class SerializedLightProbes : MonoBehaviour
{
	public LightProbes lightProbes;

	private void OnEnable()
	{
		if (!(null == lightProbes))
		{
			KNHCFMMCAAJ();
		}
	}

	private void Update()
	{
		if (LightmapSettings.lightProbes != null && LightmapSettings.lightProbes.count == 0)
		{
			KNHCFMMCAAJ();
		}
	}

	public void BBEBLHDCPCN(OPAIOHOAACK IHDOLLGDFEG)
	{
		Singleton<GGMNGOPDEGJ>.Instance.HIBNLGCCOFA(IHDOLLGDFEG, this);
	}

	public SerializedLightProbes()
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

	public void KNHCFMMCAAJ()
	{
		if (!(null == lightProbes))
		{
			LightmapSettings.lightProbes = lightProbes;
			LightProbes.TetrahedralizeAsync();
			LoggerHelper.Info("场景探针已加载: " + lightProbes.name);
		}
	}
}
