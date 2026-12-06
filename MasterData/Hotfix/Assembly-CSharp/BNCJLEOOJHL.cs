using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace.AVG;
using UnityEngine;

public class BNCJLEOOJHL : NNADPDJJFJG
{
	public enum JELBPNCNKBL
	{
		Default,
		SavePoint,
		Disable
	}

	[CompilerGenerated]
	private JELBPNCNKBL GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private bool ODAOBCPIMPI__BackingField;

	[CompilerGenerated]
	private bool FBPHEAFGOEJ__BackingField;

	protected DzAdvSaveData KOCGPLPMDIG;

	protected DzAdvSaveData JFMLHFGMEDA;

	[CompilerGenerated]
	private DzAdvSaveData AENBGHOHAEP__BackingField;

	[CompilerGenerated]
	private List<DzAdvSaveData> PEPFHMBCOKI__BackingField;

	public virtual JELBPNCNKBL NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public virtual bool MBGJMBFLBEA
	{
		[CompilerGenerated]
		get
		{
			return ODAOBCPIMPI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODAOBCPIMPI__BackingField = value;
		}
	}

	protected virtual int AEINMAKNGOB => 1;

	public bool IKEABAAGKLA
	{
		[CompilerGenerated]
		get
		{
			return FBPHEAFGOEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FBPHEAFGOEJ__BackingField = value;
		}
	}

	public virtual DzAdvSaveData ENCNOBLIPAB => KOCGPLPMDIG;

	public virtual DzAdvSaveData FPHOKNNJMGM => JFMLHFGMEDA;

	public virtual DzAdvSaveData FCKDHGJAKMC
	{
		[CompilerGenerated]
		get
		{
			return AENBGHOHAEP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AENBGHOHAEP__BackingField = value;
		}
	}

	public virtual List<DzAdvSaveData> EOBPHAELCDO
	{
		[CompilerGenerated]
		get
		{
			return PEPFHMBCOKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEPFHMBCOKI__BackingField = value;
		}
	}

	public virtual void EJIMHALMPBD(KFLHJODDAMO KABEFJGNOMD)
	{
	}

	public virtual bool BGLFPJKOIAN()
	{
		if (!MBGJMBFLBEA)
		{
			return false;
		}
		return OLHPLHLGNLK(ENCNOBLIPAB);
	}

	public virtual bool CBEIDMEGBAO()
	{
		return OLHPLHLGNLK(FCKDHGJAKMC);
	}

	public virtual void FFOKKANPIND()
	{
		IHFNCLDMGGN(ENCNOBLIPAB);
		IHFNCLDMGGN(FCKDHGJAKMC);
		foreach (DzAdvSaveData item in EOBPHAELCDO)
		{
			IHFNCLDMGGN(item);
		}
	}

	public virtual void LPGHBBNLIFA()
	{
		KOCGPLPMDIG = new DzAdvSaveData(DzAdvSaveData.BLLIEEGNKPF.Auto);
		JFMLHFGMEDA = new DzAdvSaveData(DzAdvSaveData.BLLIEEGNKPF.Auto);
		FCKDHGJAKMC = new DzAdvSaveData(DzAdvSaveData.BLLIEEGNKPF.Quick);
		EOBPHAELCDO = new List<DzAdvSaveData>();
		for (int i = 0; i < AEINMAKNGOB; i++)
		{
			DzAdvSaveData item = new DzAdvSaveData(DzAdvSaveData.BLLIEEGNKPF.Default);
			EOBPHAELCDO.Add(item);
		}
	}

	public virtual void IHFNCLDMGGN(DzAdvSaveData EBOIAHKFCNG)
	{
		EBOIAHKFCNG.NIJCKENBIHJ();
	}

	protected virtual void OMGHGIHLNEA()
	{
		FFOKKANPIND();
		MBGJMBFLBEA = false;
	}

	protected virtual bool OLHPLHLGNLK(DzAdvSaveData EBOIAHKFCNG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
	}

	protected virtual void FJLLINDMFFE()
	{
		IKMHJFKNMEF();
	}

	protected virtual void IKMHJFKNMEF()
	{
		if (MBGJMBFLBEA && FPHOKNNJMGM != null)
		{
			_ = FPHOKNNJMGM.IsSaved;
		}
	}

	public virtual void JGBDEKLEAHM()
	{
		BGLFPJKOIAN();
		CBEIDMEGBAO();
		foreach (DzAdvSaveData item in EOBPHAELCDO)
		{
			OLHPLHLGNLK(item);
		}
	}

	public BNCJLEOOJHL()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (0 - /*Error near IL_0003: Stack underflow*/>= /*Error near IL_0003: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void EOHPEANDFGF(KFLHJODDAMO KABEFJGNOMD, DzAdvSaveData EBOIAHKFCNG)
	{
		if (!FPHOKNNJMGM.IsSaved)
		{
			Debug.LogError("SaveData is Disabled");
		}
	}

	protected virtual void MKIBMFGPFHB(bool BADKBOIFAAO)
	{
		if (BADKBOIFAAO)
		{
			IKMHJFKNMEF();
		}
	}
}
