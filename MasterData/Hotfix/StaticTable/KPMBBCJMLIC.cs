using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KPMBBCJMLIC
{
	public enum GMLEMBKJDJC
	{
		Transfer2EnemyGroup = 1002,
		Transfer2Identity = 1003,
		Transfer2CounterModifier = 1004,
		ReplaceEnemyStcId = 3001,
		Transfer2God = 4001
	}

	public class LJJLELENIPL
	{
		public int[] CBIHJIBCDHI;

		public KDEJAMJKKIE ECHKNOGBIHJ;
	}

	public class POGJLFKNFMC
	{
		public int[] BJDKFKMNPNN;

		public KDEJAMJKKIE ECHKNOGBIHJ;
	}

	public class HCPDADOMHIG
	{
		public int CGFICOELOGI;

		public int DNKINNAGKKE;
	}

	public class BCBOEJHGIHM
	{
		public Dictionary<int, int> BEEPCJMFPJN = new Dictionary<int, int>();
	}

	public class LDGHMKAHBLA
	{
		public List<IFIOEJAAPCI> CEGODOBGBEH = new List<IFIOEJAAPCI>();
	}

	public class IFIOEJAAPCI
	{
		public int IONEBDDAIKA;

		public int[] PJOFGPJCPND;
	}

	[CompilerGenerated]
	private GMLEMBKJDJC GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private int KBEMLGOGKDN__BackingField;

	[CompilerGenerated]
	private LJJLELENIPL MPHOKFFGNHL__BackingField;

	[CompilerGenerated]
	private POGJLFKNFMC OPOHLICLDPI__BackingField;

	[CompilerGenerated]
	private HCPDADOMHIG OLHLPFCEBLF__BackingField;

	[CompilerGenerated]
	private BCBOEJHGIHM FEIGIIGBDKP__BackingField;

	[CompilerGenerated]
	private LDGHMKAHBLA GCFKHHNDKIL__BackingField;

	public GMLEMBKJDJC NLCEOGLCJCH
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

	public int JGGCNPGJKMD
	{
		[CompilerGenerated]
		get
		{
			return KBEMLGOGKDN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBEMLGOGKDN__BackingField = value;
		}
	}

	public LJJLELENIPL MDCLOOEMMDH
	{
		[CompilerGenerated]
		get
		{
			return MPHOKFFGNHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MPHOKFFGNHL__BackingField = value;
		}
	}

	public POGJLFKNFMC JEAKIKJNOOK
	{
		[CompilerGenerated]
		get
		{
			return OPOHLICLDPI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPOHLICLDPI__BackingField = value;
		}
	}

	public HCPDADOMHIG KEEGPBKDDMI
	{
		[CompilerGenerated]
		get
		{
			return OLHLPFCEBLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLHLPFCEBLF__BackingField = value;
		}
	}

	public BCBOEJHGIHM KNOGJKGBDKF
	{
		[CompilerGenerated]
		get
		{
			return FEIGIIGBDKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FEIGIIGBDKP__BackingField = value;
		}
	}

	public LDGHMKAHBLA OABHCIDLFDB
	{
		[CompilerGenerated]
		get
		{
			return GCFKHHNDKIL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCFKHHNDKIL__BackingField = value;
		}
	}

	public bool FANANDOPDPC(int FHPEIBHNCNJ)
	{
		if (JGGCNPGJKMD == -1)
		{
			return true;
		}
		return (JGGCNPGJKMD & (1 << FHPEIBHNCNJ)) != 0;
	}

	private KDEJAMJKKIE PAAOBABKEGG(string OEHBJHOIKDN)
	{
		string[] array = OEHBJHOIKDN.DJBJBDBOEHC(FOLNGIKNDAM.JCPGMGCIBNJ);
		int result;
		int result2;
		if (array.Length > 1)
		{
			return new KDEJAMJKKIE
			{
				MCECGOJNAPA = (int.TryParse(array[0], out result) ? result : 0),
				NJJJDBMOLJG = (int.TryParse(array[1], out result2) ? result2 : 0)
			};
		}
		return null;
	}

	private void MCJIKJFDIIN(string IEELGIJIDAL, string OEHBJHOIKDN)
	{
		switch (NLCEOGLCJCH)
		{
		case GMLEMBKJDJC.Transfer2EnemyGroup:
			MDCLOOEMMDH = new LJJLELENIPL();
			MDCLOOEMMDH.CBIHJIBCDHI = IEELGIJIDAL.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
			MDCLOOEMMDH.ECHKNOGBIHJ = PAAOBABKEGG(OEHBJHOIKDN);
			break;
		case GMLEMBKJDJC.Transfer2Identity:
			JEAKIKJNOOK = new POGJLFKNFMC();
			JEAKIKJNOOK.BJDKFKMNPNN = IEELGIJIDAL.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
			JEAKIKJNOOK.ECHKNOGBIHJ = PAAOBABKEGG(OEHBJHOIKDN);
			break;
		case GMLEMBKJDJC.Transfer2CounterModifier:
		{
			KEEGPBKDDMI = new HCPDADOMHIG();
			KEEGPBKDDMI.CGFICOELOGI = (int.TryParse(IEELGIJIDAL, out var result) ? result : 0);
			KEEGPBKDDMI.DNKINNAGKKE = (int.TryParse(OEHBJHOIKDN, out var result2) ? result2 : 0);
			break;
		}
		case GMLEMBKJDJC.ReplaceEnemyStcId:
		{
			KNOGJKGBDKF = new BCBOEJHGIHM();
			string[] array4 = OEHBJHOIKDN.DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			foreach (string text in array4)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int[] array5 = text.MNPKAMFPDKC(FOLNGIKNDAM.JCPGMGCIBNJ);
					if (array5.Length > 1)
					{
						KNOGJKGBDKF.BEEPCJMFPJN.Add(array5[0], array5[1]);
					}
				}
			}
			break;
		}
		case GMLEMBKJDJC.Transfer2God:
		{
			int[] array = IEELGIJIDAL.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
			string[] array2 = OEHBJHOIKDN.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
			if (array.Length != array2.Length)
			{
				break;
			}
			OABHCIDLFDB = new LDGHMKAHBLA();
			for (int i = 0; i < array.Length; i++)
			{
				IFIOEJAAPCI iFIOEJAAPCI = new IFIOEJAAPCI();
				iFIOEJAAPCI.IONEBDDAIKA = array[i];
				int[] array3 = array2[i].MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
				iFIOEJAAPCI.PJOFGPJCPND = new int[array3.Length];
				for (int j = 0; j < array3.Length; j++)
				{
					iFIOEJAAPCI.PJOFGPJCPND[j] = array3[j];
				}
				OABHCIDLFDB.CEGODOBGBEH.Add(iFIOEJAAPCI);
			}
			break;
		}
		}
	}

	public void LPGHBBNLIFA(GMLEMBKJDJC PAPJDGEPNMB, string IEELGIJIDAL, string OEHBJHOIKDN, int GMEMGAJAENC)
	{
		NLCEOGLCJCH = PAPJDGEPNMB;
		JGGCNPGJKMD = GMEMGAJAENC;
		MCJIKJFDIIN(IEELGIJIDAL, OEHBJHOIKDN);
	}
}
