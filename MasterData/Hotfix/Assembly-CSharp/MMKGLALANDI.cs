using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MMKGLALANDI
{
	[CompilerGenerated]
	private sealed class MCDDJPMACJH
	{
		public MMKGLALANDI _003C_003E4__this;

		public LJBKNBMELKH dataManager;

		public MCDDJPMACJH()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void LJFBNJBDKEG(ACBGLJFICDH command)
		{
			string[] array = command.MCBFNEKNPOA();
			if (array != null)
			{
				string[] array2 = array;
				foreach (string gCIJEDLMMLL in array2)
				{
					_003C_003E4__this.HOEDKPBFLIK.Add(dataManager.HIMKIFNNACK(gCIJEDLMMLL));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class IBNNJPGLHIC
	{
		public MMKGLALANDI _003C_003E4__this;

		public LJBKNBMELKH dataManager;

		public IBNNJPGLHIC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void APCABOKMDBA(ACBGLJFICDH command)
		{
			string[] array = command.MCBFNEKNPOA();
			if (array != null && (command is GAHPFNKLPOF || command is GEENOCGMKJE || command is MBNNDMFEHAC || command is MCPEMAJAFBB))
			{
				string[] array2 = array;
				foreach (string gCIJEDLMMLL in array2)
				{
					_003C_003E4__this.NPMELFCDOEA.Add(dataManager.HIMKIFNNACK(gCIJEDLMMLL));
				}
			}
		}
	}

	[CompilerGenerated]
	private List<ACBGLJFICDH> PLEKMNOAHOA__BackingField;

	[CompilerGenerated]
	private List<DNKOJFNKIIL> KBODPALLLOM__BackingField;

	[CompilerGenerated]
	private GLHPMIEFPGK NBIIPHGPCNG__BackingField;

	[CompilerGenerated]
	private List<GLHPMIEFPGK> GLAACNJJHGO__BackingField;

	[CompilerGenerated]
	private List<GLHPMIEFPGK> EHHOBFOBOOP__BackingField;

	[CompilerGenerated]
	private int JECOBPHHOID__BackingField;

	[CompilerGenerated]
	private string KNKLGNEKLBF__BackingField;

	[CompilerGenerated]
	private int LHNODPKDFPD__BackingField;

	[CompilerGenerated]
	private bool EMICPPCHDDA__BackingField;

	public List<ACBGLJFICDH> FEDBILGJCIE
	{
		[CompilerGenerated]
		get
		{
			return PLEKMNOAHOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLEKMNOAHOA__BackingField = value;
		}
	}

	public List<DNKOJFNKIIL> AHIAHKDMJLF
	{
		[CompilerGenerated]
		get
		{
			return KBODPALLLOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBODPALLLOM__BackingField = value;
		}
	}

	public GLHPMIEFPGK NAMJIOACIPK
	{
		[CompilerGenerated]
		get
		{
			return NBIIPHGPCNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NBIIPHGPCNG__BackingField = value;
		}
	}

	private List<GLHPMIEFPGK> HOEDKPBFLIK
	{
		[CompilerGenerated]
		get
		{
			return GLAACNJJHGO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GLAACNJJHGO__BackingField = value;
		}
	}

	private List<GLHPMIEFPGK> NPMELFCDOEA
	{
		[CompilerGenerated]
		get
		{
			return EHHOBFOBOOP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EHHOBFOBOOP__BackingField = value;
		}
	}

	public int PHNLHPGCGAO
	{
		[CompilerGenerated]
		get
		{
			return JECOBPHHOID__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JECOBPHHOID__BackingField = value;
		}
	}

	public string HNKAOIJFNPJ
	{
		[CompilerGenerated]
		get
		{
			return KNKLGNEKLBF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KNKLGNEKLBF__BackingField = value;
		}
	}

	internal int GNHAFDCPGJI
	{
		[CompilerGenerated]
		get
		{
			return LHNODPKDFPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LHNODPKDFPD__BackingField = value;
		}
	}

	internal bool NMMMCJHDPAK
	{
		[CompilerGenerated]
		get
		{
			return EMICPPCHDDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EMICPPCHDDA__BackingField = value;
		}
	}

	public bool POGACDCHMBF => AHIAHKDMJLF.Count <= 0;

	public bool DBNPNODONAA()
	{
		foreach (ACBGLJFICDH item in FEDBILGJCIE)
		{
			if (item is DNKOJFNKIIL)
			{
				return false;
			}
			if (item is ELJJJOBCDNJ)
			{
				return true;
			}
		}
		return false;
	}

	internal void OJFJACNBIDD(DNKOJFNKIIL IPGDKGJKDNO)
	{
		AHIAHKDMJLF.Add(IPGDKGJKDNO);
	}

	public ACBGLJFICDH OJANPENPPFK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= FEDBILGJCIE.Count)
		{
			return null;
		}
		return FEDBILGJCIE.get_Item(JFDBEBMJNEE);
	}

	public List<GLHPMIEFPGK> DPEKCOKFPCK(LJBKNBMELKH IFNGOABFEID)
	{
		MCDDJPMACJH CS_0024_003C_003E8__locals4 = new MCDDJPMACJH();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.dataManager = IFNGOABFEID;
		if (HOEDKPBFLIK != null)
		{
			return HOEDKPBFLIK;
		}
		HOEDKPBFLIK = new List<GLHPMIEFPGK>();
		FEDBILGJCIE.ForEach((ACBGLJFICDH command) =>
		{
			string[] array = command.MCBFNEKNPOA();
			if (array != null)
			{
				string[] array2 = array;
				foreach (string gCIJEDLMMLL in array2)
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.HOEDKPBFLIK.Add(CS_0024_003C_003E8__locals4.dataManager.HIMKIFNNACK(gCIJEDLMMLL));
				}
			}
		});
		return HOEDKPBFLIK;
	}

	internal List<GLHPMIEFPGK> CKOICODIFHD(LJBKNBMELKH IFNGOABFEID)
	{
		IBNNJPGLHIC CS_0024_003C_003E8__locals4 = new IBNNJPGLHIC();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.dataManager = IFNGOABFEID;
		if (NPMELFCDOEA != null)
		{
			return NPMELFCDOEA;
		}
		NPMELFCDOEA = new List<GLHPMIEFPGK>();
		FEDBILGJCIE.ForEach((ACBGLJFICDH command) =>
		{
			string[] array = command.MCBFNEKNPOA();
			if (array != null && (command is GAHPFNKLPOF || command is GEENOCGMKJE || command is MBNNDMFEHAC || command is MCPEMAJAFBB))
			{
				string[] array2 = array;
				foreach (string gCIJEDLMMLL in array2)
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.NPMELFCDOEA.Add(CS_0024_003C_003E8__locals4.dataManager.HIMKIFNNACK(gCIJEDLMMLL));
				}
			}
		});
		return NPMELFCDOEA;
	}

	public MMKGLALANDI(GLHPMIEFPGK ABIIOAJFHKM, int GJDMACJFPDD, List<ACBGLJFICDH> FLJNDKADJAK)
	{
		AHIAHKDMJLF = new List<DNKOJFNKIIL>();
		NAMJIOACIPK = ABIIOAJFHKM;
		PHNLHPGCGAO = GJDMACJFPDD;
		FEDBILGJCIE = FLJNDKADJAK;
	}

	internal int PLIJECPEEAH(int JFDBEBMJNEE)
	{
		for (int i = JFDBEBMJNEE; i < FEDBILGJCIE.Count; i++)
		{
			ACBGLJFICDH aCBGLJFICDH = FEDBILGJCIE.get_Item(i);
			if (!aCBGLJFICDH.LNHIEFHGECJ)
			{
				continue;
			}
			if (aCBGLJFICDH.GetType() == typeof(CIFFOGMMLJL))
			{
				return JFDBEBMJNEE;
			}
			for (int j = JFDBEBMJNEE + 1; j < FEDBILGJCIE.Count; j++)
			{
				if (FEDBILGJCIE.get_Item(j).GetType() == typeof(BFDMCEDMGCB))
				{
					return j;
				}
			}
		}
		return JFDBEBMJNEE;
	}

	internal void IMLLBMHACAH(int JFDBEBMJNEE, DNKOJFNKIIL DKCCIKDMMLJ)
	{
		if (AHIAHKDMJLF.Count < JFDBEBMJNEE)
		{
			Debug.LogError("  Index error On CreateEntity ");
		}
		else
		{
			AHIAHKDMJLF.set_Item(JFDBEBMJNEE, DKCCIKDMMLJ);
		}
	}

	internal bool MGDNKFCHAHO(ACBGLJFICDH IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO == null)
		{
			return false;
		}
		if (!NMMMCJHDPAK)
		{
			return false;
		}
		if (IPGDKGJKDNO == OJANPENPPFK(0))
		{
			return false;
		}
		return IPGDKGJKDNO == FEDBILGJCIE.get_Item(GNHAFDCPGJI);
	}

	internal void LPGHBBNLIFA()
	{
		FEDBILGJCIE.ForEach((ACBGLJFICDH IPGDKGJKDNO) =>
		{
			IPGDKGJKDNO.IOBOFNIBBHM(this);
		});
		NMMMCJHDPAK = true;
		for (int num = 0; num < FEDBILGJCIE.Count; num++)
		{
			if (FEDBILGJCIE.get_Item(num).CCECLCNFIIJ())
			{
				GNHAFDCPGJI = num;
				break;
			}
		}
	}

	[CompilerGenerated]
	private void HOGDIILFFII(ACBGLJFICDH IPGDKGJKDNO)
	{
		IPGDKGJKDNO.IOBOFNIBBHM(this);
	}

	internal void BMAHFCFBKPA(ACBGLJFICDH IPGDKGJKDNO, string CPKMCCNFKBP)
	{
		if (!string.IsNullOrEmpty(CPKMCCNFKBP))
		{
			if (string.IsNullOrEmpty(HNKAOIJFNPJ))
			{
				HNKAOIJFNPJ = CPKMCCNFKBP;
			}
			else if (HNKAOIJFNPJ != CPKMCCNFKBP)
			{
				HNKAOIJFNPJ = CPKMCCNFKBP;
			}
		}
	}
}
