using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class CPOIJOJMMMB
{
	public struct OBMOOLMGKFD
	{
		public int GKAJGGPDEPI;

		public int CIHOBLAFLGL;

		public int CBLHHMLLKCE;

		public int HEKKBCOIMIN;

		public uint[] NFOIPBNJLMB;

		public bool PIHGKBAKNOL;

		public int ANJBNMOBFAM;

		public OBMOOLMGKFD(BMIFEJENMDL JMEDLOPNPPD)
		{
			uint[] array = null;
			if (JMEDLOPNPPD.MLIFPOFBLAD != null)
			{
				array = new uint[JMEDLOPNPPD.MLIFPOFBLAD.Length];
				JMEDLOPNPPD.MLIFPOFBLAD.CopyTo(array, 0);
			}
			GKAJGGPDEPI = JMEDLOPNPPD.NJGPLMENHPN[0];
			CIHOBLAFLGL = JMEDLOPNPPD.NJGPLMENHPN[1];
			CBLHHMLLKCE = (int)JMEDLOPNPPD.IHCHOJFOAAJ;
			HEKKBCOIMIN = JMEDLOPNPPD.CFFCLJAAJAF;
			NFOIPBNJLMB = array;
			PIHGKBAKNOL = JMEDLOPNPPD.GPJCENAOHPN == 1;
			ANJBNMOBFAM = (int)JMEDLOPNPPD.HHBMAJEDPNP;
		}
	}

	[CompilerGenerated]
	private sealed class DCADCCFBCAF
	{
		public OBMOOLMGKFD vigilantLevelData;

		public CPOIJOJMMMB _003C_003E4__this;

		internal void FNMEBBPKOEL(object obj)
		{
			ECFMPNHKMBF.GIDEHOJLNNB(1000076u, null, vigilantLevelData.HEKKBCOIMIN);
			_003C_003E4__this.IGGJIGCDGHA = null;
		}

		public DCADCCFBCAF()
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
	}

	[CompilerGenerated]
	private int MIDPCEKIIDB__BackingField = int.MinValue;

	[CompilerGenerated]
	private int DKOBJKHPGDK__BackingField = int.MinValue;

	[CompilerGenerated]
	private int FDMNDOOKHCC__BackingField = int.MinValue;

	[CompilerGenerated]
	private bool GECMJOFCKEB__BackingField;

	[CompilerGenerated]
	private List<string> IPPOLCHBMII__BackingField;

	[CompilerGenerated]
	private float KKBMPJDMACF__BackingField;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private List<OBMOOLMGKFD> HDBJFBIFAFI;

	[CompilerGenerated]
	private int IOGBNFHLIOH__BackingField;

	private DNJBEJGCEKM OPPLLHMPKEK;

	private bool CBFJBGANBKE = true;

	public int IMBDBDFDNLH
	{
		[CompilerGenerated]
		get
		{
			return MIDPCEKIIDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MIDPCEKIIDB__BackingField = value;
		}
	}

	public int JJDBINEHHEK
	{
		[CompilerGenerated]
		get
		{
			return DKOBJKHPGDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKOBJKHPGDK__BackingField = value;
		}
	}

	public int ILDEBEKHMED
	{
		[CompilerGenerated]
		get
		{
			return FDMNDOOKHCC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDMNDOOKHCC__BackingField = value;
		}
	}

	public bool HHGLNNCELCO
	{
		[CompilerGenerated]
		get
		{
			return GECMJOFCKEB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GECMJOFCKEB__BackingField = value;
		}
	}

	public List<string> CMAFBENCDFE
	{
		[CompilerGenerated]
		get
		{
			return IPPOLCHBMII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IPPOLCHBMII__BackingField = value;
		}
	}

	public float EFPCLGMFOGF
	{
		[CompilerGenerated]
		get
		{
			return KKBMPJDMACF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKBMPJDMACF__BackingField = value;
		}
	}

	public int NNAKIADJJGC
	{
		[CompilerGenerated]
		get
		{
			return IOGBNFHLIOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOGBNFHLIOH__BackingField = value;
		}
	}

	private void DCCOILAANKO(int JJDBINEHHEK, List<string> FNOANOHPPKB)
	{
		FNOANOHPPKB.Clear();
		OBMOOLMGKFD oBMOOLMGKFD = HDBJFBIFAFI.get_Item(JJDBINEHHEK - 1);
		if (oBMOOLMGKFD.NFOIPBNJLMB != null)
		{
			uint[] nFOIPBNJLMB = oBMOOLMGKFD.NFOIPBNJLMB;
			foreach (uint iPHIGCPAMGO in nFOIPBNJLMB)
			{
				FNOANOHPPKB.Add(HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO));
			}
		}
	}

	public int IOLHCFJHNDE()
	{
		return HDBJFBIFAFI.Count;
	}

	private void AAOOAHBFJGD(int JJDBINEHHEK)
	{
		NNAKIADJJGC = HDBJFBIFAFI.get_Item(JJDBINEHHEK - 1).ANJBNMOBFAM;
	}

	public void BGEOHDGJPOC()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
	}

	private int IIJHMEKGING(float IMBDBDFDNLH)
	{
		for (int num = HDBJFBIFAFI.Count - 1; num >= 0; num--)
		{
			OBMOOLMGKFD oBMOOLMGKFD = HDBJFBIFAFI.get_Item(num);
			if (!(IMBDBDFDNLH < (float)oBMOOLMGKFD.GKAJGGPDEPI) && !(IMBDBDFDNLH > (float)oBMOOLMGKFD.CIHOBLAFLGL))
			{
				return oBMOOLMGKFD.CBLHHMLLKCE;
			}
		}
		return 1;
	}

	public CPOIJOJMMMB(int CBEKBCPKGHA)
	{
		OPPLLHMPKEK = new DNJBEJGCEKM(1000035u, this);
		LKPKEOCIFAI.GPMKENEBHPG.ForcePreLoadAll();
		int num = (int)LKPKEOCIFAI.GPMKENEBHPG.Count;
		if (num == 0)
		{
			LoggerHelper.Error("没有加载到全局警戒值相关数据，请检查DarkzoneSentinelLevel表");
			return;
		}
		HDBJFBIFAFI = new List<OBMOOLMGKFD>();
		for (int i = 1; i <= num; i++)
		{
			BMIFEJENMDL dataById = LKPKEOCIFAI.GPMKENEBHPG.GetDataById(i);
			OBMOOLMGKFD item = new OBMOOLMGKFD(dataById);
			if (i == 1)
			{
				ILDEBEKHMED = dataById.NJGPLMENHPN[1];
			}
			HDBJFBIFAFI.Add(item);
		}
		CMAFBENCDFE = new List<string>();
		HEFNMPNECFI(CBEKBCPKGHA, DMABLCDMCFL: false);
	}

	public bool OOHGMFEFKBB(int MHEBINFNFDH = 50)
	{
		return HDBJFBIFAFI.get_Item(JJDBINEHHEK - 1).PIHGKBAKNOL;
	}

	public void HEFNMPNECFI(int OHIONKIABCO, bool DMABLCDMCFL = true)
	{
		DCADCCFBCAF CS_0024_003C_003E8__locals7 = new DCADCCFBCAF();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (HDBJFBIFAFI == null || IMBDBDFDNLH == OHIONKIABCO)
		{
			return;
		}
		IMBDBDFDNLH = OHIONKIABCO;
		int num = IIJHMEKGING(OHIONKIABCO);
		CS_0024_003C_003E8__locals7.vigilantLevelData = HDBJFBIFAFI.get_Item(num - 1);
		int num2 = JJDBINEHHEK;
		HHGLNNCELCO = JJDBINEHHEK != num;
		JJDBINEHHEK = num;
		float num3 = 1f / (float)HDBJFBIFAFI.Count;
		EFPCLGMFOGF = num3 * (float)(HDBJFBIFAFI.Count - JJDBINEHHEK) + num3 * (float)(IMBDBDFDNLH - CS_0024_003C_003E8__locals7.vigilantLevelData.GKAJGGPDEPI) / (float)(CS_0024_003C_003E8__locals7.vigilantLevelData.CIHOBLAFLGL - CS_0024_003C_003E8__locals7.vigilantLevelData.GKAJGGPDEPI);
		bool flag = false;
		if (CBFJBGANBKE & DMABLCDMCFL)
		{
			CBFJBGANBKE = false;
			bool flag2 = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
			bool flag3 = (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as IIOGOAAHIJH)?.JAJMEIBNDNP.HGBBGCEMIAB ?? false;
			flag = !flag2 && !flag3;
		}
		if (!HHGLNNCELCO)
		{
			return;
		}
		IGGJIGCDGHA?.OFCHJEBIIKP();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object obj) =>
		{
			ECFMPNHKMBF.GIDEHOJLNNB(1000076u, null, CS_0024_003C_003E8__locals7.vigilantLevelData.HEKKBCOIMIN);
			CS_0024_003C_003E8__locals7._003C_003E4__this.IGGJIGCDGHA = null;
		});
		AAOOAHBFJGD(JJDBINEHHEK);
		DCCOILAANKO(JJDBINEHHEK, CMAFBENCDFE);
		if (DMABLCDMCFL & flag)
		{
			if (JJDBINEHHEK < num2)
			{
				CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
				cHJKJFJFAFM.DMLAAAJAFLL = new object[2]
				{
					IDNKDAHDCBA.GlobalVigilantLevelChange,
					903536
				};
				CHJKJFJFAFM fCMKJABEDAA = cHJKJFJFAFM;
				DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
			}
			else
			{
				CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
				cHJKJFJFAFM.DMLAAAJAFLL = new object[2]
				{
					IDNKDAHDCBA.GlobalVigilantLevelChange,
					903537
				};
				CHJKJFJFAFM fCMKJABEDAA2 = cHJKJFJFAFM;
				DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA2);
			}
		}
	}

	public void BPIJHEJIFIL()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000053u, this);
	}

	public void KNKPFKLKGFE()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(OPPLLHMPKEK);
	}
}
