using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HKJKMLNDGMF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DPBIMIMJIJI
	{
		[CompilerGenerated]
		private uint LDJFAEKGMKO__BackingField;

		[CompilerGenerated]
		private int LCEGIEOJIAJ__BackingField;

		[CompilerGenerated]
		private uint GFCOBKJGGLL__BackingField;

		public uint OPDLOFANENP
		{
			[CompilerGenerated]
			get
			{
				return LDJFAEKGMKO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LDJFAEKGMKO__BackingField = value;
			}
		}

		public int JGHGDIKNMMP
		{
			[CompilerGenerated]
			get
			{
				return LCEGIEOJIAJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LCEGIEOJIAJ__BackingField = value;
			}
		}

		public uint PFINJNBFBFG
		{
			[CompilerGenerated]
			get
			{
				return GFCOBKJGGLL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GFCOBKJGGLL__BackingField = value;
			}
		}

		public DPBIMIMJIJI(uint BOMMPOGHGMC, uint OAENJCJJELG)
		{
			OPDLOFANENP = BOMMPOGHGMC;
			JGHGDIKNMMP = -1;
			PFINJNBFBFG = OAENJCJJELG;
		}

		public DPBIMIMJIJI(uint BOMMPOGHGMC, int JFGJBOGNEBB)
		{
			OPDLOFANENP = BOMMPOGHGMC;
			JGHGDIKNMMP = JFGJBOGNEBB;
		}
	}

	public class NJECEDPCJLJ : NMLFELCLBME
	{
		private Text DCLHIBHKHKB;

		private RectTransform HCCCMKBBEIF;

		private Animator EOBHELMIIEL;

		private Image CKGMOEGALKN;

		[CompilerGenerated]
		private uint LEEMPJNJNPO__BackingField;

		[CompilerGenerated]
		private List<MMNCHLHLLID> FGKFAJHGAEH__BackingField;

		public uint LKOFFGEAJNJ
		{
			[CompilerGenerated]
			get
			{
				return LEEMPJNJNPO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LEEMPJNJNPO__BackingField = value;
			}
		}

		public List<MMNCHLHLLID> CNDPJHFKPMO
		{
			[CompilerGenerated]
			get
			{
				return FGKFAJHGAEH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FGKFAJHGAEH__BackingField = value;
			}
		}

		protected override void IBFLLHDMMKE()
		{
			UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
		}

		public void MAIFJPCNBGP()
		{
			foreach (MMNCHLHLLID item in CNDPJHFKPMO)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item.IHCHOJFOAAJ);
				bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item.IHCHOJFOAAJ);
				if (!(!flag | flag2))
				{
					HCCCMKBBEIF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					return;
				}
			}
			HCCCMKBBEIF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		}

		public bool IAGAECGAJEH()
		{
			foreach (MMNCHLHLLID item in CNDPJHFKPMO)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item.IHCHOJFOAAJ);
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item.IHCHOJFOAAJ) & flag)
				{
					return true;
				}
			}
			return false;
		}

		public unsafe override void LJIFGCCBABD(bool NGADOECMJMP)
		{
			//IL_0005: Expected I8, but got I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(long*)(nint)/*Error near IL_0005: Stack underflow*/ = 80L;
			if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}

		public void PKBKGFGNFBL(KeyValuePair<uint, List<MMNCHLHLLID>> BKFGKEJGOOM)
		{
			LKOFFGEAJNJ = BKFGKEJGOOM.Key;
			CNDPJHFKPMO = BKFGKEJGOOM.Value;
		}

		public override void OOBMAFNFHCM()
		{
			MMNCHLHLLID mMNCHLHLLID = CNDPJHFKPMO.get_Item(0);
			DCLHIBHKHKB.text = mMNCHLHLLID.BDIIAODMIIM.EFBNCCHMFCE;
			MAIFJPCNBGP();
			CKGMOEGALKN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		}

		public NJECEDPCJLJ(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
			HCCCMKBBEIF = component.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			CKGMOEGALKN = component.GMBACJEEACH<Image>("mImage_Icon");
		}
	}

	public class BKFKLKLPMNI : CJCEPDJHODG
	{
		private class MBNAIKKKFOC : global::IEHFMHJIOKH<MMNCHLHLLID>
		{
			[CompilerGenerated]
			private sealed class AMNJHFLFINC
			{
				public MBNAIKKKFOC _003C_003E4__this;

				public uint prevId;

				internal void ECIOPNNHCOH()
				{
					_003C_003E4__this.IIDBKIDFILH?.Invoke(prevId);
				}

				public AMNJHFLFINC()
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

			private Text ACHMCPDFFNM;

			private Text ALECGJNLLNK;

			private Text EGGFMCMCMOK;

			private Button NMLEDDFACCG;

			private Button NIBLGLHHJDN;

			private RectTransform GMJGMENDLDL;

			private RectTransform KKMMGECEJFO;

			private Image EOAAGAGMPAC;

			private ScrollListChild FAALMOIFKAC;

			private SmoothMask JIOGBBNINNP;

			private Action<MMNCHLHLLID> BKBDCGCKCFD;

			private Action<uint> IIDBKIDFILH;

			private readonly List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

			private uint OAENJCJJELG;

			public ulong NCJEBBJBGDG => JPCDKDEOKMG?.IHCHOJFOAAJ ?? 0;

			private async void MJOIPNPBIKH(GameObject PJIBLJBPEAO)
			{
				AMNJHFLFINC CS_0024_003C_003E8__locals4 = new AMNJHFLFINC();
				CS_0024_003C_003E8__locals4._003C_003E4__this = this;
				if (Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(OAENJCJJELG, () =>
				{
					_ = 5;
					/*Error near IL_0001: Unknown opcode: 0xE6*/;
				}))
				{
					return;
				}
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, JPCDKDEOKMG.IHCHOJFOAAJ);
				bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, JPCDKDEOKMG.IHCHOJFOAAJ);
				if (!(!flag | flag2) && (await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, JPCDKDEOKMG.IHCHOJFOAAJ, CancellationToken.None)).Item2.PDGJBGCPCDD())
				{
					CS_0024_003C_003E8__locals4.prevId = JPCDKDEOKMG.IHCHOJFOAAJ;
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
					{
						CS_0024_003C_003E8__locals4._003C_003E4__this.IIDBKIDFILH?.Invoke(CS_0024_003C_003E8__locals4.prevId);
					}, EGNEOBEKBEO: true);
					await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
					BKBDCGCKCFD?.Invoke(JPCDKDEOKMG);
				}
			}

			private void HJOFMIKCLFL(GameObject PJIBLJBPEAO)
			{
				if (!Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(OAENJCJJELG, () =>
				{
					_ = 5;
					/*Error near IL_0001: Unknown opcode: 0xE6*/;
				}) && int.TryParse(JPCDKDEOKMG.HDJGHIGNODI, out var result))
				{
					Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(result);
				}
			}

			public void JCBBKKIPJJP(Action<uint> JJKNCOLEFOO)
			{
				IIDBKIDFILH = JJKNCOLEFOO;
			}

			public override void OOBMAFNFHCM()
			{
				ACHMCPDFFNM.text = JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.LOFOELMBDBM);
				EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.BFMLOLHOLPC);
				uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, JPCDKDEOKMG.IHCHOJFOAAJ);
				uint num2 = JPCDKDEOKMG.HBKAGACFDJP;
				ALECGJNLLNK.text = NLNGPFOFACK(num, num2);
				JIOGBBNINNP.FillAmount = (float)num / (float)num2;
				CNMMCKAONNL();
				IBPIDKMAADA();
			}

			public void BECFOEEKJNI()
			{
				Animation component = GMJGMENDLDL.GetComponent<Animation>();
				if ((bool)component)
				{
					component.Play();
				}
			}

			protected override void IBFLLHDMMKE()
			{
				foreach (MJHJCPICCOD item in OEBGDILGMMH)
				{
					item.MHEEICBDOEE();
				}
				base.IBFLLHDMMKE();
			}

			private string NLNGPFOFACK(uint IDAHIFJIBNO, uint JDDJFLGAFHK)
			{
				if (IDAHIFJIBNO >= JDDJFLGAFHK)
				{
					IDAHIFJIBNO = JDDJFLGAFHK;
					return $"<color=#d67849>{IDAHIFJIBNO}/{JDDJFLGAFHK}</color>";
				}
				return $"<color=#d67849>{IDAHIFJIBNO}</color>/<color=#5C4940>{JDDJFLGAFHK}</color>";
			}

			private void CNMMCKAONNL()
			{
				foreach (MJHJCPICCOD item2 in OEBGDILGMMH)
				{
					item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
				}
				int num = JPCDKDEOKMG.EMPMEEGDDMO.OMLJOLDNBOE.Count - OEBGDILGMMH.Count;
				for (int i = 0; i < num; i++)
				{
					MJHJCPICCOD item = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD().GetComponent<RectTransform>());
					OEBGDILGMMH.Add(item);
				}
				for (int j = 0; j < JPCDKDEOKMG.EMPMEEGDDMO.OMLJOLDNBOE.Count; j++)
				{
					MJHJCPICCOD mJHJCPICCOD = OEBGDILGMMH.get_Item(j);
					uint num2 = JPCDKDEOKMG.EMPMEEGDDMO.OMLJOLDNBOE[j];
					uint iNBEPFFJIJG = JPCDKDEOKMG.EMPMEEGDDMO.DNKINNAGKKE[j];
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
					mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
					mJHJCPICCOD.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				}
			}

			public void BLCMAEFDKNB(Action<MMNCHLHLLID> JJKNCOLEFOO)
			{
				BKBDCGCKCFD = JJKNCOLEFOO;
			}

			private void IBPIDKMAADA()
			{
				KKMMGECEJFO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				GMJGMENDLDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				NMLEDDFACCG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				NIBLGLHHJDN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, JPCDKDEOKMG.IHCHOJFOAAJ);
				if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, JPCDKDEOKMG.IHCHOJFOAAJ))
				{
					GMJGMENDLDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
				else if (flag)
				{
					NMLEDDFACCG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
				else if (JPCDKDEOKMG.HDJGHIGNODI.Length > 0)
				{
					NIBLGLHHJDN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
				else
				{
					KKMMGECEJFO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				}
			}

			public MBNAIKKKFOC(RectTransform IIHMKDNGOAA, uint OAENJCJJELG)
				: base(IIHMKDNGOAA)
			{
				this.OAENJCJJELG = OAENJCJJELG;
				LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
				ACHMCPDFFNM = component.GMBACJEEACH<Text>("mText_Tittle");
				ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
				EGGFMCMCMOK = component.GMBACJEEACH<Text>("mText_Content");
				NMLEDDFACCG = component.GMBACJEEACH<Button>("mBtn_BtnReceive");
				NIBLGLHHJDN = component.GMBACJEEACH<Button>("mBtn_BtnGoOn");
				GMJGMENDLDL = component.GMBACJEEACH<RectTransform>("mTrans_Finished");
				KKMMGECEJFO = component.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
				FAALMOIFKAC = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
				EOAAGAGMPAC = component.GMBACJEEACH<Image>("mImage_Progress");
				JIOGBBNINNP = component.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
				MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = MJOIPNPBIKH;
				MHCKECCEIAH.DCCGIKDBLPO(NIBLGLHHJDN).onClick = HJOFMIKCLFL;
			}
		}

		private readonly SuperGridScrollerController PKBMAOHMBNC;

		private readonly List<MMNCHLHLLID> EKDANFLEAJF = new List<MMNCHLHLLID>();

		private uint OAENJCJJELG;

		protected override void IBFLLHDMMKE()
		{
			PKBMAOHMBNC.NBMOCKPCHGI();
			EKDANFLEAJF.Clear();
		}

		protected override void NIMKNBBCKNB()
		{
			NFDNMIABNJA();
			PKBMAOHMBNC.OOBMAFNFHCM();
			if (EKDANFLEAJF.Count > 0)
			{
				PKBMAOHMBNC.CHMBEHKCGJE(0);
			}
			PKBMAOHMBNC.HCGEOCMKBIB();
		}

		protected override UniTask HAPIHHEIADM()
		{
			SuperGridScrollerController pKBMAOHMBNC = PKBMAOHMBNC;
			pKBMAOHMBNC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(pKBMAOHMBNC.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
			SuperGridScrollerController pKBMAOHMBNC2 = PKBMAOHMBNC;
			pKBMAOHMBNC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(pKBMAOHMBNC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
			return base.HAPIHHEIADM();
		}

		private void PMBFFBINJBJ(uint HNPMAKOFEGO)
		{
			NFDNMIABNJA();
			PKBMAOHMBNC.OOBMAFNFHCM();
			if (EKDANFLEAJF.Count > 0)
			{
				PKBMAOHMBNC.CHMBEHKCGJE(0);
			}
			PKBMAOHMBNC.CHHMMJAGMHA();
			foreach (LoopGridViewItem item in PKBMAOHMBNC.MPMPDFCPKKC())
			{
				if (item.DMLAAAJAFLL is MBNAIKKKFOC mBNAIKKKFOC && mBNAIKKKFOC.NCJEBBJBGDG == HNPMAKOFEGO)
				{
					mBNAIKKKFOC.BECFOEEKJNI();
				}
			}
		}

		private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
		{
			MBNAIKKKFOC mBNAIKKKFOC = new MBNAIKKKFOC(OIAPNLFMIFI.HEBBAPGFALO, OAENJCJJELG);
			mBNAIKKKFOC.BLCMAEFDKNB(ENFMHMAMMGL);
			mBNAIKKKFOC.JCBBKKIPJJP(PMBFFBINJBJ);
			OIAPNLFMIFI.DMLAAAJAFLL = mBNAIKKKFOC;
		}

		public void HCGEOCMKBIB()
		{
			PKBMAOHMBNC.HCGEOCMKBIB();
		}

		private void ENFMHMAMMGL(MMNCHLHLLID JPJGJLAFKGL)
		{
		}

		protected override void FLIIGJBBNIH()
		{
			OOBMAFNFHCM();
		}

		public bool IAGAECGAJEH()
		{
			foreach (MMNCHLHLLID item in EKDANFLEAJF)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item.IHCHOJFOAAJ);
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item.IHCHOJFOAAJ) & flag)
				{
					return true;
				}
			}
			return false;
		}

		private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
		{
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < EKDANFLEAJF.Count && OIAPNLFMIFI.DMLAAAJAFLL is MBNAIKKKFOC mBNAIKKKFOC)
			{
				MMNCHLHLLID mMNCHLHLLID = EKDANFLEAJF.get_Item(JFDBEBMJNEE);
				if (mMNCHLHLLID != null)
				{
					mBNAIKKKFOC.PKBKGFGNFBL(mMNCHLHLLID);
					mBNAIKKKFOC.OOBMAFNFHCM();
				}
			}
		}

		private void NFDNMIABNJA()
		{
			EKDANFLEAJF.Sort((MMNCHLHLLID l, MMNCHLHLLID r) =>
			{
				MOFNJMHMBDL.FEOPNALCPEM fEOPNALCPEM = MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, l.IHCHOJFOAAJ);
				MOFNJMHMBDL.FEOPNALCPEM fEOPNALCPEM2 = MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, r.IHCHOJFOAAJ);
				if (fEOPNALCPEM > fEOPNALCPEM2)
				{
					return 1;
				}
				return (fEOPNALCPEM == fEOPNALCPEM2) ? ((int)(l.IHCHOJFOAAJ - r.IHCHOJFOAAJ)) : (-1);
			});
		}

		public BKFKLKLPMNI(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE, uint JIHAHEADMBM, List<MMNCHLHLLID> EKDANFLEAJF, uint OAENJCJJELG)
			: base(IIHMKDNGOAA, NMMILDIJDLE, JIHAHEADMBM)
		{
			this.OAENJCJJELG = OAENJCJJELG;
			LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
			PKBMAOHMBNC = component.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerControllerGrpList");
			this.EKDANFLEAJF.AddRange(EKDANFLEAJF);
		}

		public override void OOBMAFNFHCM()
		{
			NFDNMIABNJA();
			PKBMAOHMBNC.FHFAPLPACHG(EKDANFLEAJF.Count);
			PKBMAOHMBNC.OOBMAFNFHCM();
		}

		protected override UniTask ABFGFMNBKDO()
		{
			SuperGridScrollerController pKBMAOHMBNC = PKBMAOHMBNC;
			pKBMAOHMBNC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(pKBMAOHMBNC.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
			SuperGridScrollerController pKBMAOHMBNC2 = PKBMAOHMBNC;
			pKBMAOHMBNC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(pKBMAOHMBNC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
			OOBMAFNFHCM();
			if (EKDANFLEAJF.Count > 0)
			{
				PKBMAOHMBNC.CHMBEHKCGJE(0);
			}
			PKBMAOHMBNC.HCGEOCMKBIB();
			return base.ABFGFMNBKDO();
		}
	}

	private FIIHKPPPKLA LLKBPDMLDIB;

	private readonly List<NJECEDPCJLJ> GBLGNOBFEOG = new List<NJECEDPCJLJ>();

	private readonly Dictionary<uint, BKFKLKLPMNI> NBFAOCNCIHC = new Dictionary<uint, BKFKLKLPMNI>();

	private int NOJFJBHLKJJ = -1;

	private int MPCJCJHCFDP = -1;

	private static readonly int NIALDPJJEFC = Animator.StringToHash("Tab_FadeIn");

	private DPBIMIMJIJI ADDKIFNONCJ;

	private bool FFKFONAMEED;

	private float BILAIJGNGMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button NMLEDDFACCG;

	private ScrollListChild GJAKECGOPBM;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController IJFNIOFAOLH;

	private RectTransform OHKMBHIGNEL;

	private Animator EOBHELMIIEL;

	private BKFKLKLPMNI PGJLKFMEOEN()
	{
		if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < GBLGNOBFEOG.Count)
		{
			NJECEDPCJLJ nJECEDPCJLJ = GBLGNOBFEOG.get_Item(MPCJCJHCFDP);
			foreach (BKFKLKLPMNI value in NBFAOCNCIHC.Values)
			{
				if (value != null && nJECEDPCJLJ.LKOFFGEAJNJ == value.LKOFFGEAJNJ)
				{
					return value;
				}
			}
		}
		return null;
	}

	private NJECEDPCJLJ EONHCIPILME()
	{
		if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < GBLGNOBFEOG.Count)
		{
			return GBLGNOBFEOG.get_Item(MPCJCJHCFDP);
		}
		return null;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PGJLKFMEOEN()?.HEKGDJBHLCE();
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
		CKGMOFFJJEG();
	}

	private bool IHCCBBPKKLG()
	{
		return Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(ADDKIFNONCJ.PFINJNBFBFG, () =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private bool AFBFEMPAPAM()
	{
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			foreach (MMNCHLHLLID item2 in item.CNDPJHFKPMO)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item2.IHCHOJFOAAJ);
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item2.IHCHOJFOAAJ) & flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private async void LEJHHDNCMEE(GameObject PJIBLJBPEAO)
	{
		if (IHCCBBPKKLG())
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			foreach (MMNCHLHLLID item2 in item.CNDPJHFKPMO)
			{
				bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item2.IHCHOJFOAAJ);
				if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, item2.IHCHOJFOAAJ) & flag)
				{
					list.Add(item2.IHCHOJFOAAJ);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		(DAABGJAHEON, OOBABDMOAKP) tuple = await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.YunTuChess, list, CancellationToken.None);
		DLODMMBEMDK(NGADOECMJMP: true);
		if (tuple.Item2 == OOBABDMOAKP.Success)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				CGECMKLPJAO();
				PGJLKFMEOEN()?.HCGEOCMKBIB();
			}, EGNEOBEKBEO: true);
			await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
		}
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private Dictionary<uint, List<MMNCHLHLLID>> HCLJNIBFKHP(uint BOMMPOGHGMC)
	{
		FPNOGMKNFMJ dataById = LKPKEOCIFAI.GAPLGDCDMJE.GetDataById(BOMMPOGHGMC);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			LoggerHelper.Error($"没有找到任务组Id为{BOMMPOGHGMC}的任务数据!");
			return null;
		}
		Dictionary<uint, List<MMNCHLHLLID>> dictionary = new Dictionary<uint, List<MMNCHLHLLID>>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			MMNCHLHLLID dataById2 = LKPKEOCIFAI.JKOHJOMHNDH.GetDataById(item);
			if (dataById2 == null)
			{
				LoggerHelper.Error($"没有找到任务Id为{item}的任务数据!");
				continue;
			}
			if (!dictionary.ContainsKey(dataById2.OBMPCABEPHF))
			{
				dictionary.set_Item(dataById2.OBMPCABEPHF, new List<MMNCHLHLLID>());
			}
			dictionary.get_Item(dataById2.OBMPCABEPHF).Add(dataById2);
		}
		return dictionary;
	}

	private void BMFCNNGCNIO(NMLFELCLBME LGIKPHFEPON)
	{
		int oFIODIIEEBC = GBLGNOBFEOG.IndexOf(LGIKPHFEPON as NJECEDPCJLJ);
		BMFCNNGCNIO(oFIODIIEEBC);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPACMFJFKLL();
		ADDKIFNONCJ = MMCIMBBDCPD.CEGOMBCLFEM as DPBIMIMJIJI;
		if (ADDKIFNONCJ == null)
		{
			return;
		}
		uint bOMMPOGHGMC = ADDKIFNONCJ.OPDLOFANENP;
		if (ADDKIFNONCJ.PFINJNBFBFG != 0)
		{
			LLKBPDMLDIB = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(ADDKIFNONCJ.PFINJNBFBFG);
		}
		Dictionary<uint, List<MMNCHLHLLID>> dictionary = HCLJNIBFKHP(bOMMPOGHGMC);
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, List<MMNCHLHLLID>> item in dictionary)
		{
			NJECEDPCJLJ nJECEDPCJLJ = new NJECEDPCJLJ(GJAKECGOPBM.AGKMMNILDEP());
			nJECEDPCJLJ.FCHGPGONDMM(KGLHBNLBMMA: true);
			nJECEDPCJLJ.PKBKGFGNFBL(item);
			nJECEDPCJLJ.KFEHMMKEJLO(BMFCNNGCNIO);
			nJECEDPCJLJ.OOBMAFNFHCM();
			GBLGNOBFEOG.Add(nJECEDPCJLJ);
		}
	}

	private void CKGMOFFJJEG()
	{
		bool eCACABAAFDJ = AFBFEMPAPAM();
		NMLEDDFACCG.transform.parent.parent.gameObject.BOCNBCKMHOI(eCACABAAFDJ);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		GJAKECGOPBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLeftTabList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IJFNIOFAOLH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Achievement");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = AEEILKBIADE;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = LEJHHDNCMEE;
		MLMKNPCIAIB(6009u, ICPEJHOIGPA);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		PGJLKFMEOEN()?.OOBMAFNFHCM();
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
		CKGMOFFJJEG();
	}

	private BKFKLKLPMNI FADMJPNILCO(uint JIHAHEADMBM)
	{
		NJECEDPCJLJ nJECEDPCJLJ = EONHCIPILME();
		return new BKFKLKLPMNI(OHKMBHIGNEL, this, JIHAHEADMBM, nJECEDPCJLJ.CNDPJHFKPMO, ADDKIFNONCJ.PFINJNBFBFG);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is DPBIMIMJIJI dPBIMIMJIJI))
		{
			return;
		}
		if (dPBIMIMJIJI.JGHGDIKNMMP <= 0)
		{
			for (int i = 0; i < GBLGNOBFEOG.Count; i++)
			{
				if (GBLGNOBFEOG.get_Item(i).IAGAECGAJEH())
				{
					HGDMGHEDPJO(GBLGNOBFEOG.get_Item(i).LKOFFGEAJNJ);
					break;
				}
			}
			if (MPCJCJHCFDP == -1)
			{
				BMFCNNGCNIO(0);
			}
		}
		else
		{
			HGDMGHEDPJO(dPBIMIMJIJI.OPDLOFANENP);
		}
		CKGMOFFJJEG();
	}

	private void ICPEJHOIGPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private void EHEOPLEONKE()
	{
		EOBHELMIIEL.SetTrigger(NIALDPJJEFC);
		MGPDMFFONFD();
		CKGMOFFJJEG();
	}

	[CompilerGenerated]
	private void JBGIOBFIJNJ()
	{
		CGECMKLPJAO();
		PGJLKFMEOEN()?.HCGEOCMKBIB();
	}

	private void KEBGBDJEGAA()
	{
		if (LLKBPDMLDIB != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if ((num < LLKBPDMLDIB.EFEEKGFGNAF() || num >= LLKBPDMLDIB.COCEFBFAFOA()) && !FFKFONAMEED)
			{
				FFKFONAMEED = true;
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			}
		}
	}

	private void HGDMGHEDPJO(uint BOMMPOGHGMC)
	{
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			if (item.LKOFFGEAJNJ == BOMMPOGHGMC)
			{
				BMFCNNGCNIO(item);
				return;
			}
		}
		BMFCNNGCNIO(0);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		PGJLKFMEOEN()?.Update();
		if (!(Time.time - BILAIJGNGMJ < 1f))
		{
			BILAIJGNGMJ = Time.time;
			KEBGBDJEGAA();
		}
	}

	private void BMFCNNGCNIO(int OFIODIIEEBC)
	{
		if (IHCCBBPKKLG())
		{
			return;
		}
		if (MPCJCJHCFDP == OFIODIIEEBC)
		{
			LoggerHelper.Error("尝试选中已选中的Tab!!");
		}
		else if (OFIODIIEEBC >= 0 && OFIODIIEEBC < GBLGNOBFEOG.Count)
		{
			NOJFJBHLKJJ = MPCJCJHCFDP;
			MPCJCJHCFDP = OFIODIIEEBC;
			if (0 <= NOJFJBHLKJJ && NOJFJBHLKJJ < GBLGNOBFEOG.Count)
			{
				GBLGNOBFEOG.get_Item(NOJFJBHLKJJ)?.LJIFGCCBABD(NGADOECMJMP: true);
			}
			GBLGNOBFEOG.get_Item(MPCJCJHCFDP)?.LJIFGCCBABD(NGADOECMJMP: false);
			EHEOPLEONKE();
		}
	}

	public HKJKMLNDGMF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private async void MGPDMFFONFD()
	{
		if (0 <= NOJFJBHLKJJ && NOJFJBHLKJJ < GBLGNOBFEOG.Count)
		{
			uint num = GBLGNOBFEOG.get_Item(NOJFJBHLKJJ).LKOFFGEAJNJ;
			if (!NBFAOCNCIHC.ContainsKey(num))
			{
				NBFAOCNCIHC.set_Item(num, FADMJPNILCO(num));
			}
			BKFKLKLPMNI bKFKLKLPMNI = NBFAOCNCIHC.get_Item(num);
			if (bKFKLKLPMNI != null)
			{
				await bKFKLKLPMNI.BNMIMODLHDJ();
			}
		}
		if (0 <= MPCJCJHCFDP && MPCJCJHCFDP < GBLGNOBFEOG.Count)
		{
			uint num2 = GBLGNOBFEOG.get_Item(MPCJCJHCFDP).LKOFFGEAJNJ;
			if (!NBFAOCNCIHC.ContainsKey(num2))
			{
				NBFAOCNCIHC.set_Item(num2, FADMJPNILCO(num2));
			}
			BKFKLKLPMNI bKFKLKLPMNI2 = NBFAOCNCIHC.get_Item(num2);
			if (bKFKLKLPMNI2 != null)
			{
				await bKFKLKLPMNI2.FJCKNDEFDKB();
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PGJLKFMEOEN()?.CADMIGPKNIM();
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			item.OOBMAFNFHCM();
		}
		CKGMOFFJJEG();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NOJFJBHLKJJ = -1;
		MPCJCJHCFDP = -1;
		foreach (NJECEDPCJLJ item in GBLGNOBFEOG)
		{
			item?.GCOIBHGFMOC();
		}
		GBLGNOBFEOG.Clear();
		foreach (BKFKLKLPMNI value in NBFAOCNCIHC.Values)
		{
			value?.BNMIMODLHDJ();
		}
		base.FALCDMCOLAO();
		foreach (BKFKLKLPMNI value2 in NBFAOCNCIHC.Values)
		{
			value2?.GCOIBHGFMOC();
		}
		NBFAOCNCIHC.Clear();
	}
}
