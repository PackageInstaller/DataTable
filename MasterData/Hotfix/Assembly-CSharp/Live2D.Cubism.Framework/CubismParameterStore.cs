using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework;

public class CubismParameterStore : MonoBehaviour, KKAGGKILCDO
{
	[CompilerGenerated]
	private CubismParameter[] OHFGOFKPAMA__BackingField;

	[CompilerGenerated]
	private CubismPart[] FGEKOEBDCFC__BackingField;

	private float[] HMIOCCKEFAN;

	private float[] IADKAJHBBBC;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private CubismParameter[] CEPMBBMECNE
	{
		[CompilerGenerated]
		get
		{
			return OHFGOFKPAMA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OHFGOFKPAMA__BackingField = value;
		}
	}

	private CubismPart[] LNHMDAHNLLH
	{
		[CompilerGenerated]
		get
		{
			return FGEKOEBDCFC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FGEKOEBDCFC__BackingField = value;
		}
	}

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public int FHLFFMNNOAP => GLLHDGPCJGC.ALBKPLBDEAB;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void IFEOEGOLKAI()
	{
		if (PFPLDNCNEGB)
		{
			JEMHFIELHBP();
		}
	}

	public void JEMHFIELHBP()
	{
		if (!enabled)
		{
			return;
		}
		if (CEPMBBMECNE != null && HMIOCCKEFAN == null)
		{
			HMIOCCKEFAN = new float[CEPMBBMECNE.Length];
		}
		if (HMIOCCKEFAN != null)
		{
			for (int i = 0; i < HMIOCCKEFAN.Length; i++)
			{
				HMIOCCKEFAN[i] = CEPMBBMECNE[i].Value;
			}
		}
		if (LNHMDAHNLLH != null && IADKAJHBBBC == null)
		{
			IADKAJHBBBC = new float[LNHMDAHNLLH.Length];
		}
		if (IADKAJHBBBC != null)
		{
			for (int j = 0; j < IADKAJHBBBC.Length; j++)
			{
				IADKAJHBBBC[j] = LNHMDAHNLLH[j].Opacity;
			}
		}
	}

	private void OnEnable()
	{
		OOBMAFNFHCM();
	}

	public void OOBMAFNFHCM()
	{
		if (CEPMBBMECNE == null)
		{
			CEPMBBMECNE = this.EJMBEPBDDBH().BJMDHBMDEPI;
		}
		if (LNHMDAHNLLH == null)
		{
			LNHMDAHNLLH = this.EJMBEPBDDBH().PCKGGIMNNOC;
		}
		PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
		JEMHFIELHBP();
	}

	public CubismParameterStore()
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

	public void GIPHDGJIDEC()
	{
		if (!enabled)
		{
			return;
		}
		if (HMIOCCKEFAN != null)
		{
			for (int i = 0; i < HMIOCCKEFAN.Length; i++)
			{
				CEPMBBMECNE[i].Value = HMIOCCKEFAN[i];
			}
		}
		if (IADKAJHBBBC != null)
		{
			for (int j = 0; j < IADKAJHBBBC.Length; j++)
			{
				LNHMDAHNLLH[j].Opacity = IADKAJHBBBC[j];
			}
		}
	}
}
