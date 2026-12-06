using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class MKPOPBHHBGH : KJHCBGLKHPJ, HJMBKBNJAML, IAOOPEPOJDO
{
	private const string GIOHHOIANPA = "ModelTransformAdjust";

	private bool MKEMAJFGGCH;

	private GameObject BPNAMLNEDMJ;

	[CompilerGenerated]
	private Vector3 BCMNNKIHNIF__BackingField;

	private Vector3 CGCDEOAOIAO;

	private Vector3 NLEPJEHDPIN;

	public Vector3 HIBJHKBGELE
	{
		[CompilerGenerated]
		get
		{
			return BCMNNKIHNIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BCMNNKIHNIF__BackingField = value;
		}
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		IMKMEEMFBJP.MPLBMOBPADA(out BPNAMLNEDMJ);
		MINICGCBGGB();
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if (!(BPNAMLNEDMJ == null))
		{
			GameObject gameObject = BPNAMLNEDMJ.LMJLCJPLEBA("ModelTransformAdjust");
			BPNAMLNEDMJ = null;
			if (!(gameObject == null))
			{
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
			}
		}
	}

	public override void Init()
	{
	}

	public MKPOPBHHBGH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	private void MINICGCBGGB()
	{
		if (!(BPNAMLNEDMJ == null) && MKEMAJFGGCH)
		{
			GameObject gameObject = BPNAMLNEDMJ.LMJLCJPLEBA("ModelTransformAdjust");
			if (!(gameObject == null))
			{
				gameObject.transform.localPosition = HIBJHKBGELE;
				gameObject.transform.localRotation = Quaternion.Euler(CGCDEOAOIAO);
				gameObject.transform.localScale = NLEPJEHDPIN;
			}
		}
	}

	private void GGIGJGFFMEG(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.ChildOffsetSet:
			MKEMAJFGGCH = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			break;
		case GNGCBBDALLC.ChildPosSet:
			HIBJHKBGELE = fixV3.NHLIFFEIEPA(IPGDKGJKDNO.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB).DABFGEAIMIC();
			break;
		case GNGCBBDALLC.ChildRotateSet:
			CGCDEOAOIAO = IPGDKGJKDNO.NMDAOPHMADH().DABFGEAIMIC();
			break;
		case GNGCBBDALLC.ChildScaleSet:
			NLEPJEHDPIN = IPGDKGJKDNO.NMDAOPHMADH().DABFGEAIMIC();
			break;
		}
		MINICGCBGGB();
	}

	void IAOOPEPOJDO.PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GGIGJGFFMEG
		this.GGIGJGFFMEG(ref IPGDKGJKDNO);
	}
}
