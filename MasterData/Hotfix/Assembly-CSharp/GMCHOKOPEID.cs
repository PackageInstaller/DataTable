using System.Runtime.CompilerServices;
using System.Text;
using LogEngine;

public class GMCHOKOPEID
{
	[CompilerGenerated]
	private bool MHCGLNIGOIP__BackingField;

	[CompilerGenerated]
	private bool GFKJKGLHOLN__BackingField;

	private NBNDPGPJCPA DPNHCEGEBJP = new NBNDPGPJCPA();

	[CompilerGenerated]
	private BPDMJCEPANF FJHFHMLALJP__BackingField;

	public bool JMPMDLNJKKJ
	{
		[CompilerGenerated]
		get
		{
			return MHCGLNIGOIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHCGLNIGOIP__BackingField = value;
		}
	}

	public bool CFMOLPEIGBJ
	{
		[CompilerGenerated]
		get
		{
			return GFKJKGLHOLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFKJKGLHOLN__BackingField = value;
		}
	}

	public BPDMJCEPANF NLJHCANPAJO
	{
		[CompilerGenerated]
		get
		{
			return FJHFHMLALJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FJHFHMLALJP__BackingField = value;
		}
	}

	public void GGMBBFPLMHH()
	{
		if (NLJHCANPAJO != null)
		{
			NLJHCANPAJO.DEOLKPJOOIJ();
			NLJHCANPAJO = null;
		}
	}

	public void PIBAGGFGAMD()
	{
		if (JMPMDLNJKKJ && NLJHCANPAJO == null && DPNHCEGEBJP.PLOJGEPEHHL != 0)
		{
			NLJHCANPAJO = DPNHCEGEBJP.ABAGPCLKKKO();
			if (!NLJHCANPAJO.EJDNGDNKGOK())
			{
				NLJHCANPAJO.DGFCIHCNDKP();
			}
			if (NLJHCANPAJO.EJDNGDNKGOK())
			{
				HOBJOPKIAIN();
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		NLJHCANPAJO = null;
		DPNHCEGEBJP.NIJCKENBIHJ();
	}

	public void AHNFMFJOCDD(bool EJFEMFMGODJ)
	{
		CFMOLPEIGBJ = EJFEMFMGODJ;
	}

	public void HJHPGPOBCNK(BPDMJCEPANF BOPHBKDDLNI)
	{
		if (DPNHCEGEBJP.KGCAKNEOCGF(BOPHBKDDLNI))
		{
			PIBAGGFGAMD();
		}
	}

	private void HOBJOPKIAIN()
	{
		DPNHCEGEBJP.KMDEGGEEDPL();
		NLJHCANPAJO = null;
		PIBAGGFGAMD();
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		JMPMDLNJKKJ = ECACABAAFDJ;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (JMPMDLNJKKJ && NLJHCANPAJO != null)
		{
			if (NLJHCANPAJO.EJDNGDNKGOK())
			{
				HOBJOPKIAIN();
			}
			else
			{
				NLJHCANPAJO.Update(PHLIBECGKMO);
			}
		}
	}

	public void MGJHMHJCICJ(StringBuilder NLPHAFMBOPM)
	{
		NLPHAFMBOPM.AppendLine($"IsActive:{JMPMDLNJKKJ},Count:{DPNHCEGEBJP.PLOJGEPEHHL}");
		DPNHCEGEBJP.MGJHMHJCICJ(NLPHAFMBOPM);
		LoggerHelper.Info(NLPHAFMBOPM.ToString());
	}

	public bool DCBPLBMBEOG()
	{
		if (NLJHCANPAJO == null)
		{
			return DPNHCEGEBJP.PLOJGEPEHHL > 0;
		}
		return true;
	}
}
