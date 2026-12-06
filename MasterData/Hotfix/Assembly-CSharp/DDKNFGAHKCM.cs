using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DDKNFGAHKCM : CJCEPDJHODG
{
	private class CNAGJNCGOMP : global::IEHFMHJIOKH<KBNGIGGAEGA>
	{
		[CompilerGenerated]
		private sealed class IHFHCOLGFFL
		{
			public CNAGJNCGOMP _003C_003E4__this;

			public uint prevId;

			public IHFHCOLGFFL()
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

			internal void ECIOPNNHCOH()
			{
				_003C_003E4__this.IIDBKIDFILH?.Invoke(prevId);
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

		private Action<KBNGIGGAEGA> BKBDCGCKCFD;

		private Action<uint> IIDBKIDFILH;

		private readonly List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

		private uint OAENJCJJELG;

		public ulong NCJEBBJBGDG => JPCDKDEOKMG?.IHCHOJFOAAJ ?? 0;

		public void BECFOEEKJNI()
		{
			Animation component = GMJGMENDLDL.GetComponent<Animation>();
			if ((bool)component)
			{
				component.Play();
			}
		}

		public void JCBBKKIPJJP(Action<uint> JJKNCOLEFOO)
		{
			IIDBKIDFILH = JJKNCOLEFOO;
		}

		public void BLCMAEFDKNB(Action<KBNGIGGAEGA> JJKNCOLEFOO)
		{
			BKBDCGCKCFD = JJKNCOLEFOO;
		}

		protected override void IBFLLHDMMKE()
		{
			foreach (MJHJCPICCOD item in OEBGDILGMMH)
			{
				item.MHEEICBDOEE();
			}
			base.IBFLLHDMMKE();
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

		private void IBPIDKMAADA()
		{
			KKMMGECEJFO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			GMJGMENDLDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			NMLEDDFACCG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			NIBLGLHHJDN.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, JPCDKDEOKMG.IHCHOJFOAAJ);
			if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, JPCDKDEOKMG.IHCHOJFOAAJ))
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

		public override void OOBMAFNFHCM()
		{
			ACHMCPDFFNM.text = JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.LOFOELMBDBM);
			EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.BFMLOLHOLPC);
			uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, JPCDKDEOKMG.IHCHOJFOAAJ);
			uint num2 = JPCDKDEOKMG.HBKAGACFDJP;
			ALECGJNLLNK.text = NLNGPFOFACK(num, num2);
			EOAAGAGMPAC.fillAmount = (float)num / (float)num2;
			CNMMCKAONNL();
			IBPIDKMAADA();
		}

		private async void MJOIPNPBIKH(GameObject PJIBLJBPEAO)
		{
			IHFHCOLGFFL CS_0024_003C_003E8__locals4 = new IHFHCOLGFFL();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			if (Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(OAENJCJJELG, () =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xE3*/;
			}))
			{
				return;
			}
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, JPCDKDEOKMG.IHCHOJFOAAJ);
			bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, JPCDKDEOKMG.IHCHOJFOAAJ);
			if (!(!flag | flag2) && (await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, JPCDKDEOKMG.IHCHOJFOAAJ, CancellationToken.None)).Item2.PDGJBGCPCDD())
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

		private string NLNGPFOFACK(uint IDAHIFJIBNO, uint JDDJFLGAFHK)
		{
			if (IDAHIFJIBNO >= JDDJFLGAFHK)
			{
				IDAHIFJIBNO = JDDJFLGAFHK;
				return $"<color=#d67849>{IDAHIFJIBNO}/{JDDJFLGAFHK}</color>";
			}
			return $"<color=#d67849>{IDAHIFJIBNO}</color>/<color=#5C4940>{JDDJFLGAFHK}</color>";
		}

		public CNAGJNCGOMP(RectTransform IIHMKDNGOAA, uint OAENJCJJELG)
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
			MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = MJOIPNPBIKH;
			MHCKECCEIAH.DCCGIKDBLPO(NIBLGLHHJDN).onClick = HJOFMIKCLFL;
		}

		private void HJOFMIKCLFL(GameObject PJIBLJBPEAO)
		{
			if (!Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(OAENJCJJELG, () =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xE3*/;
			}) && int.TryParse(JPCDKDEOKMG.HDJGHIGNODI, out var result))
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(result);
			}
		}
	}

	private readonly SuperGridScrollerController PKBMAOHMBNC;

	private readonly List<KBNGIGGAEGA> EKDANFLEAJF = new List<KBNGIGGAEGA>();

	private uint OAENJCJJELG;

	protected override UniTask HAPIHHEIADM()
	{
		SuperGridScrollerController pKBMAOHMBNC = PKBMAOHMBNC;
		pKBMAOHMBNC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(pKBMAOHMBNC.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController pKBMAOHMBNC2 = PKBMAOHMBNC;
		pKBMAOHMBNC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(pKBMAOHMBNC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		return base.HAPIHHEIADM();
	}

	public bool IAGAECGAJEH()
	{
		foreach (KBNGIGGAEGA item in EKDANFLEAJF)
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item.IHCHOJFOAAJ);
			if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item.IHCHOJFOAAJ) & flag)
			{
				return true;
			}
		}
		return false;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < EKDANFLEAJF.Count && OIAPNLFMIFI.DMLAAAJAFLL is CNAGJNCGOMP cNAGJNCGOMP)
		{
			KBNGIGGAEGA kBNGIGGAEGA = EKDANFLEAJF.get_Item(JFDBEBMJNEE);
			if (kBNGIGGAEGA != null)
			{
				cNAGJNCGOMP.PKBKGFGNFBL(kBNGIGGAEGA);
				cNAGJNCGOMP.OOBMAFNFHCM();
			}
		}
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

	protected override void FLIIGJBBNIH()
	{
		OOBMAFNFHCM();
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
			if (item.DMLAAAJAFLL is CNAGJNCGOMP cNAGJNCGOMP && cNAGJNCGOMP.NCJEBBJBGDG == HNPMAKOFEGO)
			{
				cNAGJNCGOMP.BECFOEEKJNI();
			}
		}
	}

	public DDKNFGAHKCM(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE, uint JIHAHEADMBM, List<KBNGIGGAEGA> EKDANFLEAJF, uint OAENJCJJELG)
		: base(IIHMKDNGOAA, NMMILDIJDLE, JIHAHEADMBM)
	{
		this.OAENJCJJELG = OAENJCJJELG;
		LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
		PKBMAOHMBNC = component.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerControllerGrpList");
		this.EKDANFLEAJF.AddRange(EKDANFLEAJF);
	}

	private void ENFMHMAMMGL(KBNGIGGAEGA JPJGJLAFKGL)
	{
	}

	protected override void IBFLLHDMMKE()
	{
		PKBMAOHMBNC.NBMOCKPCHGI();
		EKDANFLEAJF.Clear();
	}

	public void HCGEOCMKBIB()
	{
		PKBMAOHMBNC.HCGEOCMKBIB();
	}

	private void NFDNMIABNJA()
	{
		EKDANFLEAJF.Sort((KBNGIGGAEGA l, KBNGIGGAEGA r) =>
		{
			MOFNJMHMBDL.FEOPNALCPEM fEOPNALCPEM = MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, l.IHCHOJFOAAJ);
			MOFNJMHMBDL.FEOPNALCPEM fEOPNALCPEM2 = MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, r.IHCHOJFOAAJ);
			if (fEOPNALCPEM > fEOPNALCPEM2)
			{
				return 1;
			}
			return (fEOPNALCPEM == fEOPNALCPEM2) ? ((int)(l.IHCHOJFOAAJ - r.IHCHOJFOAAJ)) : (-1);
		});
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		CNAGJNCGOMP cNAGJNCGOMP = new CNAGJNCGOMP(OIAPNLFMIFI.HEBBAPGFALO, OAENJCJJELG);
		cNAGJNCGOMP.BLCMAEFDKNB(ENFMHMAMMGL);
		cNAGJNCGOMP.JCBBKKIPJJP(PMBFFBINJBJ);
		OIAPNLFMIFI.DMLAAAJAFLL = cNAGJNCGOMP;
	}

	public override void OOBMAFNFHCM()
	{
		NFDNMIABNJA();
		PKBMAOHMBNC.FHFAPLPACHG(EKDANFLEAJF.Count);
		PKBMAOHMBNC.OOBMAFNFHCM();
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
}
