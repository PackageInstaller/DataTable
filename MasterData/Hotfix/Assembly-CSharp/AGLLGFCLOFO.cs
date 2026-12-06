using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGLLGFCLOFO
{
	public enum FLFCCGFLKHP
	{
		All,
		Main,
		Side,
		FamousGun,
		Weekly,
		HunterRating
	}

	[CompilerGenerated]
	private sealed class BOGKHFIAFDG
	{
		public AGLLGFCLOFO _003C_003E4__this;

		public uint trackedQuestGroupId;

		public BOGKHFIAFDG()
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

		internal bool HGAKDGCFKDJ(GHCJGELIJML q)
		{
			return q.NIGNAOPNOIE == trackedQuestGroupId;
		}

		internal bool CFICGLOCDBP(GHCJGELIJML q)
		{
			return q.NIGNAOPNOIE == _003C_003E4__this.FFEBCCKOENP;
		}
	}

	[CompilerGenerated]
	private sealed class FPKLFGEDDGH
	{
		public KLHLNPFLBCH questType;

		public FPKLFGEDDGH()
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

		internal bool CCLBOFEEDPC(GHCJGELIJML q)
		{
			return q.NLCEOGLCJCH == questType;
		}
	}

	private readonly List<HELEEJHPNFM> GCPOGBNCOOE = new List<HELEEJHPNFM>();

	private readonly List<GHCJGELIJML> HHJLGLJGEBC = new List<GHCJGELIJML>();

	private readonly List<LHPOEDBDFEK> BCDGACKJOJK = new List<LHPOEDBDFEK>();

	private KNGILLLFPDN GALLFMIGHIH;

	private FLFCCGFLKHP PFMIBNPBGFC;

	private uint FFEBCCKOENP;

	private bool DCKGHEJIKMA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MKHKFEPPOHC;

	private ScrollListChild BJMPPGHEMLC;

	private ScrollListChild FBLNPIMGLAI;

	private ScrollListChild PFBDBFGCCNL;

	private Text FJEAONFIMDO;

	private Animator KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
		NCFJALPEPEG();
		GALLFMIGHIH?.MHEEICBDOEE();
		MKHKFEPPOHC.PNIJEOPHBEE();
		BJMPPGHEMLC.PNIJEOPHBEE();
		FBLNPIMGLAI.PNIJEOPHBEE();
		GCPOGBNCOOE.Clear();
		HHJLGLJGEBC.Clear();
		GALLFMIGHIH = null;
	}

	private static GHCJGELIJML KCLLAFFCMKK(IEnumerable<GHCJGELIJML> DMIPNMCOHFF)
	{
		return (from q in DMIPNMCOHFF
			orderby JLMMBKBOCMB.ANLECJJBPMN(q.NLCEOGLCJCH), q.NIGNAOPNOIE
			select q).FirstOrDefault();
	}

	private void KKBMJLPBJEN()
	{
		HHJLGLJGEBC.Clear();
		List<GHCJGELIJML> list = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF?.CELHLAAMEDA();
		if (list != null)
		{
			HHJLGLJGEBC.AddRange(list.Where(MKAOMDHLNED).OrderBy(LHPOEDBDFEK.NADEMIILKHC).ThenBy((GHCJGELIJML q) => q.NIGNAOPNOIE));
		}
		LLIBJNBNMNK();
	}

	[CompilerGenerated]
	private bool NBLMPDIHPEE(GHCJGELIJML HFPNIAIPPMH)
	{
		return HFPNIAIPPMH.NIGNAOPNOIE == FFEBCCKOENP;
	}

	private void LPDEKKCGLHO()
	{
		foreach (HELEEJHPNFM item in GCPOGBNCOOE)
		{
			item.OCJHPGDFPFE(item.BPBAOJFOMAG == PFMIBNPBGFC);
		}
		foreach (LHPOEDBDFEK item2 in BCDGACKJOJK)
		{
			OMCCFPGGHNH(item2);
		}
	}

	private void NCFJALPEPEG()
	{
		foreach (LHPOEDBDFEK item in BCDGACKJOJK)
		{
			item.MHEEICBDOEE();
		}
		BCDGACKJOJK.Clear();
	}

	private void EAFNIFFOLNM()
	{
		if (JLMMBKBOCMB.BGFHOEFAPMH())
		{
			PFMIBNPBGFC = FLFCCGFLKHP.HunterRating;
		}
		else if (PFMIBNPBGFC == FLFCCGFLKHP.HunterRating)
		{
			PFMIBNPBGFC = FLFCCGFLKHP.All;
		}
	}

	private void BFNKCCALBJO()
	{
		MKHKFEPPOHC.PNIJEOPHBEE();
		GCPOGBNCOOE.Clear();
		if (JLMMBKBOCMB.BGFHOEFAPMH())
		{
			IPKFLPDAJJD(FLFCCGFLKHP.HunterRating);
			return;
		}
		IPKFLPDAJJD(FLFCCGFLKHP.All);
		IPKFLPDAJJD(FLFCCGFLKHP.Main);
		IPKFLPDAJJD(FLFCCGFLKHP.Side);
		IPKFLPDAJJD(FLFCCGFLKHP.FamousGun);
		IPKFLPDAJJD(FLFCCGFLKHP.Weekly);
	}

	private void LLIBJNBNMNK()
	{
		BOGKHFIAFDG CS_0024_003C_003E8__locals6 = new BOGKHFIAFDG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		List<GHCJGELIJML> list = BHHAHMDONNC(PFMIBNPBGFC);
		if (FFEBCCKOENP == 0 || !list.Any((GHCJGELIJML q) => q.NIGNAOPNOIE == CS_0024_003C_003E8__locals6._003C_003E4__this.FFEBCCKOENP))
		{
			CS_0024_003C_003E8__locals6.trackedQuestGroupId = JCFBEKBMEJI.DALEECININJ?.HGDPGLJBLDN().DBOHNGAAECE ?? 0;
			if (CS_0024_003C_003E8__locals6.trackedQuestGroupId != 0 && list.Any((GHCJGELIJML q) => q.NIGNAOPNOIE == CS_0024_003C_003E8__locals6.trackedQuestGroupId))
			{
				FFEBCCKOENP = CS_0024_003C_003E8__locals6.trackedQuestGroupId;
			}
			else
			{
				FFEBCCKOENP = KCLLAFFCMKK(list)?.NIGNAOPNOIE ?? 0;
			}
		}
	}

	private void FLELHAJDPMC(HELEEJHPNFM OIAPNLFMIFI)
	{
		foreach (HELEEJHPNFM item in GCPOGBNCOOE)
		{
			item.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		PFMIBNPBGFC = OIAPNLFMIFI.BPBAOJFOMAG;
		List<GHCJGELIJML> list = BHHAHMDONNC(PFMIBNPBGFC);
		if (!list.Any((GHCJGELIJML HFPNIAIPPMH) => HFPNIAIPPMH.NIGNAOPNOIE == FFEBCCKOENP))
		{
			FFEBCCKOENP = KCLLAFFCMKK(list)?.NIGNAOPNOIE ?? 0;
		}
		JBDBPMBIBFC();
		EJOLFMIOJFB();
	}

	[CompilerGenerated]
	private bool PNPFMNPJJBP(GHCJGELIJML HFPNIAIPPMH)
	{
		return HFPNIAIPPMH.NIGNAOPNOIE == FFEBCCKOENP;
	}

	private void OMCCFPGGHNH(LHPOEDBDFEK DPIHLKPJEIH)
	{
		if (DPIHLKPJEIH?.NILJEPNPIEM != null)
		{
			int num = DPIHLKPJEIH.NILJEPNPIEM.FindIndex((GHCJGELIJML HFPNIAIPPMH) => HFPNIAIPPMH.NIGNAOPNOIE == FFEBCCKOENP);
			if (num >= 0)
			{
				DPIHLKPJEIH.LHGFPOCOEIL(num);
			}
		}
	}

	private void JIOLADONKHN(KNGILLLFPDN OIAPNLFMIFI)
	{
		OOBMAFNFHCM();
	}

	public void OOBMAFNFHCM()
	{
		EAFNIFFOLNM();
		GLMDOLJJHNB();
		KKBMJLPBJEN();
		BFNKCCALBJO();
		JBDBPMBIBFC();
		EJOLFMIOJFB();
	}

	private void JBDBPMBIBFC()
	{
		NCFJALPEPEG();
		BJMPPGHEMLC.PNIJEOPHBEE();
		bool flag = BHHAHMDONNC(PFMIBNPBGFC).Count == 0;
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.enabled = !flag;
		}
		FJEAONFIMDO.KJKHOEOBEPE(flag);
		FBLNPIMGLAI.KJKHOEOBEPE(!flag);
		foreach (KLHLNPFLBCH item in JLMMBKBOCMB.IEBNBHEKILO())
		{
			if (GJHOKJAJAHO(item))
			{
				List<GHCJGELIJML> list = BHHAHMDONNC(item);
				if (list.Count > 0)
				{
					LHPOEDBDFEK lHPOEDBDFEK = new LHPOEDBDFEK(BJMPPGHEMLC.DADLGCOOECC());
					lHPOEDBDFEK.JBDBPMBIBFC(item, list, BBNFIADJJMN);
					BCDGACKJOJK.Add(lHPOEDBDFEK);
				}
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private GHCJGELIJML DLCNIMCEOOJ()
	{
		return BHHAHMDONNC(PFMIBNPBGFC).FirstOrDefault((GHCJGELIJML HFPNIAIPPMH) => HFPNIAIPPMH.NIGNAOPNOIE == FFEBCCKOENP);
	}

	private void BBNFIADJJMN(KLALALBIPIB OIAPNLFMIFI)
	{
		foreach (LHPOEDBDFEK item in BCDGACKJOJK)
		{
			item.IFDOLALENLD();
		}
		FFEBCCKOENP = OIAPNLFMIFI.LDAEOACEHHM.NIGNAOPNOIE;
		GALLFMIGHIH.IIEIPHMBIND();
		EJOLFMIOJFB();
	}

	private void IPKFLPDAJJD(FLFCCGFLKHP MGINGGGGGKF)
	{
		HELEEJHPNFM hELEEJHPNFM = new HELEEJHPNFM(MKHKFEPPOHC.DADLGCOOECC());
		hELEEJHPNFM.PKBKGFGNFBL(MGINGGGGGKF, BHHAHMDONNC(MGINGGGGGKF).Count, FLELHAJDPMC);
		hELEEJHPNFM.OCJHPGDFPFE(MGINGGGGGKF == PFMIBNPBGFC);
		GCPOGBNCOOE.Add(hELEEJHPNFM);
	}

	private void EJOLFMIOJFB()
	{
		GHCJGELIJML gHCJGELIJML = DLCNIMCEOOJ();
		GALLFMIGHIH.IOAHPGBIFOF();
		GALLFMIGHIH.AGHHMENBCAK(gHCJGELIJML != null);
		FBLNPIMGLAI.KJKHOEOBEPE(gHCJGELIJML != null);
		LPDEKKCGLHO();
		if (gHCJGELIJML != null)
		{
			GALLFMIGHIH.BIKFKNAMNIA(gHCJGELIJML);
		}
	}

	private bool GJHOKJAJAHO(KLHLNPFLBCH JDHFDOCGBMJ)
	{
		if (PFMIBNPBGFC == FLFCCGFLKHP.All)
		{
			return true;
		}
		return PFMIBNPBGFC switch
		{
			FLFCCGFLKHP.Main => JDHFDOCGBMJ == KLHLNPFLBCH.Main, 
			FLFCCGFLKHP.Side => JDHFDOCGBMJ == KLHLNPFLBCH.Side, 
			FLFCCGFLKHP.FamousGun => JDHFDOCGBMJ == KLHLNPFLBCH.FamousGun, 
			FLFCCGFLKHP.Weekly => JDHFDOCGBMJ == KLHLNPFLBCH.Weekly, 
			FLFCCGFLKHP.HunterRating => JDHFDOCGBMJ == KLHLNPFLBCH.HunterRating, 
			_ => false, 
		};
	}

	[CompilerGenerated]
	private bool IOPKIJLJBJA(GHCJGELIJML HFPNIAIPPMH)
	{
		return HFPNIAIPPMH.NIGNAOPNOIE == FFEBCCKOENP;
	}

	private List<GHCJGELIJML> BHHAHMDONNC(KLHLNPFLBCH JDHFDOCGBMJ)
	{
		FPKLFGEDDGH CS_0024_003C_003E8__locals2 = new FPKLFGEDDGH();
		CS_0024_003C_003E8__locals2.questType = JDHFDOCGBMJ;
		return HHJLGLJGEBC.Where((GHCJGELIJML q) => q.NLCEOGLCJCH == CS_0024_003C_003E8__locals2.questType).ToList();
	}

	private List<GHCJGELIJML> BHHAHMDONNC(FLFCCGFLKHP MGINGGGGGKF)
	{
		return MGINGGGGGKF switch
		{
			FLFCCGFLKHP.Main => BHHAHMDONNC(KLHLNPFLBCH.Main), 
			FLFCCGFLKHP.Side => BHHAHMDONNC(KLHLNPFLBCH.Side), 
			FLFCCGFLKHP.FamousGun => BHHAHMDONNC(KLHLNPFLBCH.FamousGun), 
			FLFCCGFLKHP.Weekly => BHHAHMDONNC(KLHLNPFLBCH.Weekly), 
			FLFCCGFLKHP.HunterRating => BHHAHMDONNC(KLHLNPFLBCH.HunterRating), 
			_ => HHJLGLJGEBC.ToList(), 
		};
	}

	private bool MKAOMDHLNED(GHCJGELIJML JBMFNALODFH)
	{
		if (JBMFNALODFH != null && JLMMBKBOCMB.DLJNOJJPKNA(JBMFNALODFH.NLCEOGLCJCH) && JLMMBKBOCMB.BBCLHECGAKJ(JBMFNALODFH.NLCEOGLCJCH))
		{
			if (JBMFNALODFH.BFNMHCFDELN != PABGMDOBDPM.Doing)
			{
				return JBMFNALODFH.BFNMHCFDELN == PABGMDOBDPM.CanFinish;
			}
			return true;
		}
		return false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MKHKFEPPOHC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_QuestType");
		BJMPPGHEMLC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_QuestList");
		FBLNPIMGLAI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQuestDetail");
		PFBDBFGCCNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ItemDetail");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public AGLLGFCLOFO(Transform IIHMKDNGOAA, bool JFCODFBLHFI = false)
	{
		DCKGHEJIKMA = JFCODFBLHFI;
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void GLMDOLJJHNB()
	{
		if (GALLFMIGHIH == null)
		{
			GALLFMIGHIH = new KNGILLLFPDN(FBLNPIMGLAI.JBJILGPFMHJ(), IIOABMACGMK, DCKGHEJIKMA, PFBDBFGCCNL);
			GALLFMIGHIH.EPGAGJDEGAD(JIOLADONKHN);
			ANKHKMGHHOB.INOHKOKCDFB(IIOABMACGMK, ANKHKMGHHOB.JJPPFNCJNIA.Quest, null);
		}
	}
}
