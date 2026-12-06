using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class CDMCAFHLLCG
{
	[CompilerGenerated]
	private sealed class KOOEHJGOIMI
	{
		public int id;

		public CDMCAFHLLCG _003C_003E4__this;

		public KOOEHJGOIMI()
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

		internal void CPNDNLOENBC(float ptc)
		{
			_003C_003E4__this.HEHNKBEFMME(id, (int)ptc);
		}
	}

	private Dictionary<MIPGMOJKKFA.HAGPMOOPKPH, int> HGCEKLCOPCD;

	private readonly DFOIFJAPJLD JPFCMHEDDEJ;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>();

	private Dictionary<MIPGMOJKKFA.HAGPMOOPKPH, int> NLMDMAGKOCE
	{
		get
		{
			if (HGCEKLCOPCD == null)
			{
				HGCEKLCOPCD = new Dictionary<MIPGMOJKKFA.HAGPMOOPKPH, int>();
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.All, 222001);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.StoryBattle, 222002);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.DeepSearch, 222006);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.ArmamentAnalysis, 222007);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.DecisionArchitecture, 222008);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.TargetedResearch, 222009);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.StandardHomology, 222010);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.MentalSurvey, 222011);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.GroupDailyTask, 222012);
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.GroupSmokeFrontline, 222013);
				if (!Singleton<LCHCJLPEHJI>.Instance.DCLLBKHHCDG())
				{
					HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.DarkzoneStage, 540003);
					if (PNOCAGFGFKB.GLINGIBLADB())
					{
						HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.DarkzoneEthnicStage, 540004);
					}
				}
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.RogueStage, 222017);
				if (Singleton<LMKIDGKIIJK>.Instance.BIJEDLEMBHF())
				{
					HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.MythicHardStage, 222018);
				}
				HGCEKLCOPCD.Add(MIPGMOJKKFA.HAGPMOOPKPH.NrtpvpStage, 900010);
			}
			return HGCEKLCOPCD;
		}
	}

	public void PCPEGGNLDLG()
	{
		bool flag = MIPGMOJKKFA.MJDJJDKKKCH(MIPGMOJKKFA.HAGPMOOPKPH.All);
		for (int i = 0; i < AFNGPMOHCIG.Count; i++)
		{
			AMNFKBNDFOA aMNFKBNDFOA = AFNGPMOHCIG.get_Item(i);
			if (aMNFKBNDFOA.JMMIOGKNOAD != null)
			{
				aMNFKBNDFOA.JMMIOGKNOAD.IMBDBDFDNLH = ((flag || MIPGMOJKKFA.MJDJJDKKKCH(aMNFKBNDFOA.BJHIGAPDGBP)) ? 1 : 0);
				aMNFKBNDFOA.IKIPLOOJEAF = aMNFKBNDFOA.BJHIGAPDGBP == 1 || !flag;
			}
		}
	}

	private void HEHNKBEFMME(int IHCHOJFOAAJ, int IMBDBDFDNLH)
	{
		bool nMBFAHLNFFF = IMBDBDFDNLH == 1;
		MIPGMOJKKFA.NEHGGOACPEE(IHCHOJFOAAJ, nMBFAHLNFFF);
		if (IHCHOJFOAAJ == 1)
		{
			PCPEGGNLDLG();
			JPFCMHEDDEJ.LHJOGKCFBBF();
		}
	}

	public CDMCAFHLLCG(DFOIFJAPJLD JPFCMHEDDEJ)
	{
		this.JPFCMHEDDEJ = JPFCMHEDDEJ;
	}

	public void LCDPGLOIAGK(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DONIJOKCEHD)
	{
		AFNGPMOHCIG.Clear();
		PIDKCNDGKEF.Add(AMNFKBNDFOA.LFCAACDEBMK(HOMJKCMHFCE.OEFJKLGKDEC(222014), DONIJOKCEHD));
		bool flag = MIPGMOJKKFA.MJDJJDKKKCH(MIPGMOJKKFA.HAGPMOOPKPH.All);
		for (MIPGMOJKKFA.HAGPMOOPKPH hAGPMOOPKPH = MIPGMOJKKFA.HAGPMOOPKPH.All; hAGPMOOPKPH < MIPGMOJKKFA.HAGPMOOPKPH.End; hAGPMOOPKPH++)
		{
			KOOEHJGOIMI CS_0024_003C_003E8__locals7 = new KOOEHJGOIMI();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.id = (int)hAGPMOOPKPH;
			if (NLMDMAGKOCE.ContainsKey(hAGPMOOPKPH))
			{
				AMNFKBNDFOA item = AMNFKBNDFOA.CMBOBBAAMAE(new MIPGMOJKKFA.GJLHJGOCJNJ
				{
					IHCHOJFOAAJ = CS_0024_003C_003E8__locals7.id,
					PAPJDGEPNMB = 2,
					FGNENDIPBHM = (float ptc) =>
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.HEHNKBEFMME(CS_0024_003C_003E8__locals7.id, (int)ptc);
					},
					JPFCMHEDDEJ = new List<string>
					{
						HOMJKCMHFCE.OEFJKLGKDEC(80390),
						HOMJKCMHFCE.OEFJKLGKDEC(80389)
					},
					IMBDBDFDNLH = ((flag || MIPGMOJKKFA.MJDJJDKKKCH(hAGPMOOPKPH)) ? 1 : 0),
					LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(NLMDMAGKOCE.get_Item((MIPGMOJKKFA.HAGPMOOPKPH)CS_0024_003C_003E8__locals7.id))
				}, hAGPMOOPKPH > MIPGMOJKKFA.HAGPMOOPKPH.All, CS_0024_003C_003E8__locals7.id == 1 || !flag);
				AFNGPMOHCIG.Add(item);
				PIDKCNDGKEF.Add(item);
			}
		}
	}
}
