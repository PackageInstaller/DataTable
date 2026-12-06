using FogOfWarRenderer;
using LogEngine;
using UnityEngine;

public class FogofWarFollowTarget : MonoBehaviour
{
	private FogOfWarExplorer HFHOPKGNEEP;

	private Transform HFNJILKBMED;

	private Transform AGNLCJEJBEJ;

	public void DAFOBJKFBJG(bool IMBDBDFDNLH)
	{
		DMAIBPDOCDD.JABHGLLEGHF.DAFOBJKFBJG(IMBDBDFDNLH);
	}

	public bool OMENMOBFAGC()
	{
		return DMAIBPDOCDD.JABHGLLEGHF.OMENMOBFAGC();
	}

	public void HCCDCOBLCHG(Vector3 OPADFCOKLIM)
	{
		AGNLCJEJBEJ.position = OPADFCOKLIM;
	}

	private void Awake()
	{
		AGNLCJEJBEJ = gameObject.transform;
		HFHOPKGNEEP = gameObject.GGIKAPJFCNL<FogOfWarExplorer>();
		DMAIBPDOCDD.AOMCEGAEPMB.AOHAPJHFNNB(HFHOPKGNEEP);
	}

	private void Update()
	{
		if (!(HFNJILKBMED == null) && !(AGNLCJEJBEJ == null))
		{
			AGNLCJEJBEJ.position = HFNJILKBMED.position;
			AGNLCJEJBEJ.rotation = HFNJILKBMED.rotation;
		}
	}

	public void MEPDEAMHDIB(bool IMBDBDFDNLH)
	{
		DMAIBPDOCDD.JABHGLLEGHF.MEPDEAMHDIB(IMBDBDFDNLH);
	}

	public FogofWarFollowTarget()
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

	public void FEFCMDCNIAL(float GMEHEHENMOF)
	{
		if (!(HFHOPKGNEEP == null))
		{
			HFHOPKGNEEP.INJEPMGBMBH(GMEHEHENMOF);
			LoggerHelper.Info($"[B_LOG] 设置迷雾大小. raduis:[{GMEHEHENMOF}]");
			HFHOPKGNEEP.DOFGHLOGLEB(ABGIDPCIHHI: true);
		}
	}

	public void HCCDCOBLCHG(Transform OFMMBJAKPIN)
	{
		HFNJILKBMED = OFMMBJAKPIN;
	}
}
