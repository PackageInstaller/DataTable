using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class PBKLEJOJONF : MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class GGFJPABPEEA
	{
		public uint continuousAvgId;

		public PBKLEJOJONF _003C_003E4__this;

		public uint avgId;

		public uint partyId;

		public GGFJPABPEEA()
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

		internal void FFNAGMNHKMP()
		{
			BIMHIAPDNGO iGLGGKLFOHA = new BIMHIAPDNGO(continuousAvgId)
			{
				FOPAOAMGKIC = _003C_003E4__this.PEKDCAJAPGD(continuousAvgId)
			};
			AVG3DMainSystem.IMEHFOJFKKB.ALBHKINJFIK(iGLGGKLFOHA);
		}

		internal void EBOGFKDEMCN()
		{
			Dictionary<int, bool> dictionary = _003C_003E4__this.FGDDLFEGLNO(avgId);
			Singleton<NFEBLKDCHJI>.Instance.MCEJPKPAKCN(partyId, avgId, continuousAvgId, null, dictionary.Count == 0);
		}
	}

	private AVG3DCommand_ContinuousPlaySelection CGAEMKJLBNN;

	public AVG3DCommand_Selection.DGEEGGHFGMI NHMGDCAIBCG;

	public string LFMNMMKHFOL;

	public string LGHPKHNHKCM;

	public bool HDBJCOFKBNA;

	public string AJHNIDCJLCG;

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 99;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (!JGEJNDODHIP.FNGCCMMKDEK(LGHPKHNHKCM))
		{
			PNAPCHMKMPJ(KABEFJGNOMD);
		}
		List<BIMHIAPDNGO.CGOOJLLCNAG> mOLPLOFMBDG = DEGJIPCNGNN(KABEFJGNOMD.IBLHFEPPAHI.MetaData.BJHIGAPDGBP);
		KABEFJGNOMD.IBLHFEPPAHI.MetaData.MANDJJAKHKB(0u, mOLPLOFMBDG, NHMGDCAIBCG);
		if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.KeyChoice)
		{
			KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.HJLNLEADINB(HCLCAPMABPE: true);
			HEKHEAHDAFN.DKNAPGFFHBI.BDBOFIBPHPH(HEKHEAHDAFN.IBLHFEPPAHI.MetaData.NPFFJOHJHOD, HEKHEAHDAFN.IBLHFEPPAHI.MetaData.MDOBHPAOEME);
		}
		else
		{
			LoggerHelper.Error($"AVG3D AVG3DCommandContinuousPlaySelection AddSelection Error SelectionType: {NHMGDCAIBCG}");
		}
		if (KABEFJGNOMD.DKNAPGFFHBI.IMFMKLGPHBM > 0)
		{
			if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.KeyChoice)
			{
				KABEFJGNOMD.AKFBPHIKGDJ.OKJPIALLPEA();
				KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice);
			}
			else
			{
				LoggerHelper.Error($"AVG3D AVG3DCommandContinuousPlaySelection Show Error SelectionType: {NHMGDCAIBCG}");
			}
		}
		Singleton<NFEBLKDCHJI>.Instance.JLBCHPELHEA(KABEFJGNOMD.IBLHFEPPAHI.MetaData.BJHIGAPDGBP);
		KABEFJGNOMD.MGBOHCMHCOJ.PLEIGDECMKF();
		KABEFJGNOMD.BOMPOBOAJCD();
		KABEFJGNOMD.AKCBLNDDJFG();
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.IALHMNPFKPP(this);
	}

	private string PEKDCAJAPGD(uint EKEPICJBCFC)
	{
		INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
		if (iNFPEFNEJMB != null && iNFPEFNEJMB.MJBLFKOOPJB != 0)
		{
			return $"LobbyPartyAVG3D_{iNFPEFNEJMB.MJBLFKOOPJB}_{EKEPICJBCFC}";
		}
		return "EmptyKeyword";
	}

	private Dictionary<int, bool> FGDDLFEGLNO(uint KANBFHACCCK)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ != null)
		{
			uint num = 0u;
			INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
			if (iNFPEFNEJMB != null)
			{
				num = iNFPEFNEJMB.MJBLFKOOPJB;
			}
			if (num != 0)
			{
				CFOGLNCPGHF cFOGLNCPGHF = Singleton<NFEBLKDCHJI>.Instance.EHCCFMPBLHH(num, KANBFHACCCK);
				if (cFOGLNCPGHF.BNGMEMKFBKJ != -1)
				{
					dictionary.set_Item(cFOGLNCPGHF.BNGMEMKFBKJ, true);
				}
			}
		}
		return dictionary;
	}

	private string JOPDLANNJHK(OJDEJMLFBJN DLCPCDPHCKK, int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => DLCPCDPHCKK.NLJEEHNANGG.EFBNCCHMFCE, 
			1 => DLCPCDPHCKK.COCNGDAPMIE.EFBNCCHMFCE, 
			2 => DLCPCDPHCKK.MPBFONEHHAM.EFBNCCHMFCE, 
			_ => "EmptyName", 
		};
	}

	public PBKLEJOJONF(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			CGAEMKJLBNN = KILDIENPFIK as AVG3DCommand_ContinuousPlaySelection;
			NHMGDCAIBCG = CGAEMKJLBNN.selectionType;
			LFMNMMKHFOL = CGAEMKJLBNN.keyChoiceQuestionTextId;
			LGHPKHNHKCM = CGAEMKJLBNN.lastTimelineName;
			HDBJCOFKBNA = CGAEMKJLBNN.lastTimelineLoop;
			AJHNIDCJLCG = CGAEMKJLBNN.lastTimelineModelName;
		}
	}

	private List<BIMHIAPDNGO.CGOOJLLCNAG> DEGJIPCNGNN(uint KANBFHACCCK)
	{
		List<BIMHIAPDNGO.CGOOJLLCNAG> list = new List<BIMHIAPDNGO.CGOOJLLCNAG>();
		OJDEJMLFBJN dataById = LKPKEOCIFAI.OMFGPANNOFJ.GetDataById(KANBFHACCCK);
		Dictionary<int, bool> dictionary = FGDDLFEGLNO(KANBFHACCCK);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.HDDDFMNPHDD.Count; i++)
			{
				uint num = dataById.HDDDFMNPHDD[i];
				string gKLHMFMBJBG = JOPDLANNJHK(dataById, i);
				Action hEDDKEGPEPF = MECLNCGCGHP(i, KANBFHACCCK, num);
				bool jGOFOKFGDKI = dictionary.ContainsKey((int)num);
				LFMNMMKHFOL = dataById.HACGLEBJOAL.EFBNCCHMFCE;
				list.Add(new BIMHIAPDNGO.CGOOJLLCNAG(gKLHMFMBJBG, hEDDKEGPEPF, null, (uint)i, LFMNMMKHFOL, jGOFOKFGDKI));
			}
		}
		else if (AVG3DMainSystem.IMEHFOJFKKB.DKHLPPHHOFF())
		{
			List<uint> continuousIdEditor = AVG3DMainSystem.IMEHFOJFKKB.ContinuousIdEditor;
			List<string> continuousNameEditor = AVG3DMainSystem.IMEHFOJFKKB.ContinuousNameEditor;
			for (int j = 0; j < continuousIdEditor.Count; j++)
			{
				uint eKEPICJBCFC = continuousIdEditor.get_Item(j);
				string gKLHMFMBJBG2 = continuousNameEditor.get_Item(j);
				Action hEDDKEGPEPF2 = MECLNCGCGHP(j, KANBFHACCCK, eKEPICJBCFC);
				list.Add(new BIMHIAPDNGO.CGOOJLLCNAG(gKLHMFMBJBG2, hEDDKEGPEPF2, null, (uint)j, LFMNMMKHFOL));
			}
		}
		return list;
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Not a type handle*/;
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	public void PNAPCHMKMPJ(AVG3DEngine KABEFJGNOMD)
	{
		if (!JGEJNDODHIP.FNGCCMMKDEK(LGHPKHNHKCM) && KABEFJGNOMD.MIAELJHKMCK.AFPHECIBJDD(LGHPKHNHKCM))
		{
			KABEFJGNOMD.MIAELJHKMCK.IJKDIPFBFPP();
		}
	}

	public override bool PIPFPHLHFGG()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private Action MECLNCGCGHP(int JPDJAPDBEJB, uint KANBFHACCCK, uint EKEPICJBCFC)
	{
		GGFJPABPEEA CS_0024_003C_003E8__locals14 = new GGFJPABPEEA();
		CS_0024_003C_003E8__locals14.continuousAvgId = EKEPICJBCFC;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.avgId = KANBFHACCCK;
		CS_0024_003C_003E8__locals14.partyId = 0u;
		INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
		if (iNFPEFNEJMB != null)
		{
			CS_0024_003C_003E8__locals14.partyId = iNFPEFNEJMB.MJBLFKOOPJB;
		}
		Action action = () =>
		{
			BIMHIAPDNGO iGLGGKLFOHA = new BIMHIAPDNGO(CS_0024_003C_003E8__locals14.continuousAvgId)
			{
				FOPAOAMGKIC = CS_0024_003C_003E8__locals14._003C_003E4__this.PEKDCAJAPGD(CS_0024_003C_003E8__locals14.continuousAvgId)
			};
			AVG3DMainSystem.IMEHFOJFKKB.ALBHKINJFIK(iGLGGKLFOHA);
		};
		if (CS_0024_003C_003E8__locals14.partyId != 0)
		{
			action = (Action)Delegate.Combine(action, (Action)(() =>
			{
				Dictionary<int, bool> dictionary = CS_0024_003C_003E8__locals14._003C_003E4__this.FGDDLFEGLNO(CS_0024_003C_003E8__locals14.avgId);
				Singleton<NFEBLKDCHJI>.Instance.MCEJPKPAKCN(CS_0024_003C_003E8__locals14.partyId, CS_0024_003C_003E8__locals14.avgId, CS_0024_003C_003E8__locals14.continuousAvgId, null, dictionary.Count == 0);
			}));
		}
		return action;
	}
}
