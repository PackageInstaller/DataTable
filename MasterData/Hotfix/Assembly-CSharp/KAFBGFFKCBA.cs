using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KAFBGFFKCBA
{
	private Transform JKGCGJEILDL;

	private AODFIJKINIM PEFBLMOIBCG;

	private uint OCODPHLKJOP;

	private uint GMBLMOGDJGI;

	private uint JEAKDCPGLCO;

	private CLOCNNANHPN KFFIJKFKKIH;

	private StcTableDataMap<JEDEKMJOHBA> MAFPAJKKCMN;

	private List<uint> LLIHIMDHCOL = new List<uint>();

	private List<uint> OFKLGMGAACF = new List<uint>();

	private int OKHJCBGOPHC;

	private AJKNCHEJGEA AGADDMOAIFI;

	private bool JDKGLMFJCLJ;

	public AODFIJKINIM AMGPAOMPLHG => PEFBLMOIBCG;

	public uint ODOOGKNMLHD => OCODPHLKJOP;

	public uint OGBHEEJGMBK => GMBLMOGDJGI;

	public uint JMPIDLEGGNB => JEAKDCPGLCO;

	public CLOCNNANHPN INEEANLOGDM => KFFIJKFKKIH;

	public Vector3 JOAJJJMMHIC()
	{
		if (KFFIJKFKKIH != null)
		{
			return KFFIJKFKKIH.MPBNLKINNMC().position;
		}
		return Vector3.zero;
	}

	private void HCHNHEEMHEN()
	{
		if (OCODPHLKJOP != 0)
		{
			KFFIJKFKKIH = new CLOCNNANHPN(OCODPHLKJOP);
			KFFIJKFKKIH.EFGBOBEHCGC = MFACDEPEBID.MOAPPNEMJEO;
			KFFIJKFKKIH.CDGBJPIFIIN(JKGCGJEILDL);
			KFFIJKFKKIH.MMLKGEJFGGL();
			KFFIJKFKKIH.JDLBFOOIJEC(NMBFAHLNFFF: true);
			KFFIJKFKKIH.ACJOBJIEFBO = false;
			OKHJCBGOPHC = 0;
		}
	}

	public void KODLAMEIPEG()
	{
		JDKGLMFJCLJ = false;
		APBHBAGHJCD aPBHBAGHJCD = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.LOHIBMKGICM(OCODPHLKJOP);
		if (aPBHBAGHJCD != null && (aPBHBAGHJCD.IHNJPCIMJAN != 4 || FDNLGHNFDLP()))
		{
			JDKGLMFJCLJ = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.LoadModelUI, this, aPBHBAGHJCD);
		}
	}

	public void GCOMOJDHOPL(bool OCIDBBHAIGP)
	{
		if (KFFIJKFKKIH != null)
		{
			KFFIJKFKKIH.GCOMOJDHOPL(OCIDBBHAIGP);
		}
	}

	public void DBONFOLFCIL(uint MJLLEPHPENL, uint IEHCKDJIKOF)
	{
		LLIHIMDHCOL.Clear();
		OKHJCBGOPHC = 0;
		GMBLMOGDJGI = MJLLEPHPENL;
		JEAKDCPGLCO = IEHCKDJIKOF;
		if (IEHCKDJIKOF == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in MAFPAJKKCMN.GetDataById(IEHCKDJIKOF).FKLGFNEJOPK)
		{
			LLIHIMDHCOL.Add(item.Key);
			OFKLGMGAACF.Add(item.Value);
		}
	}

	public bool FDNLGHNFDLP()
	{
		if (OCODPHLKJOP != 0 && KFFIJKFKKIH != null)
		{
			return KFFIJKFKKIH.JHPBPHNNDNB;
		}
		return false;
	}

	public void GCOIBHGFMOC()
	{
		OKHJCBGOPHC = 0;
		if (AGADDMOAIFI != null)
		{
			AGADDMOAIFI.OFCHJEBIIKP();
			AGADDMOAIFI = null;
		}
		if (KFFIJKFKKIH != null)
		{
			KFFIJKFKKIH.GCOIBHGFMOC();
		}
		KFFIJKFKKIH = null;
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.DestroyModelUI, this, null);
	}

	public void BODIFNDGEAL(bool JMIBAFKJDJF)
	{
		if (KFFIJKFKKIH == null)
		{
			return;
		}
		KFFIJKFKKIH.ABDJHMBFMBN(JMIBAFKJDJF);
		if (JMIBAFKJDJF)
		{
			OKHJCBGOPHC = 0;
			ABLKJMMOLCJ();
			return;
		}
		if (AGADDMOAIFI != null)
		{
			AGADDMOAIFI.OFCHJEBIIKP();
			AGADDMOAIFI = null;
		}
		LLIHIMDHCOL.Clear();
		OKHJCBGOPHC = 0;
	}

	public virtual bool AJAFILEEGBP()
	{
		return JDKGLMFJCLJ;
	}

	public void AGBEMIJEJDB(bool NMBFAHLNFFF)
	{
		if (KFFIJKFKKIH != null)
		{
			KFFIJKFKKIH.JDLBFOOIJEC(NMBFAHLNFFF);
		}
	}

	public float MMNGABHAKBD()
	{
		if (KFFIJKFKKIH == null)
		{
			return 999f;
		}
		return KFFIJKFKKIH.PJJNEDBFLAF();
	}

	public KAFBGFFKCBA(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
	}

	[CompilerGenerated]
	private void LFCJBMBAEAM(object BPHHALPPCME)
	{
		OKHJCBGOPHC = (OKHJCBGOPHC + 1) % LLIHIMDHCOL.Count;
		ABLKJMMOLCJ();
	}

	public void DFLNNKMJFGI(AODFIJKINIM KAKAJIGLLGO)
	{
		MAFPAJKKCMN = LKPKEOCIFAI.DIBEPFNKOJI;
		PEFBLMOIBCG = KAKAJIGLLGO;
		if (PEFBLMOIBCG != null)
		{
			OCODPHLKJOP = PEFBLMOIBCG.ODOOGKNMLHD;
		}
		else
		{
			OCODPHLKJOP = 0u;
		}
		HCHNHEEMHEN();
	}

	private void ABLKJMMOLCJ()
	{
		if (AGADDMOAIFI != null)
		{
			AGADDMOAIFI.OFCHJEBIIKP();
			AGADDMOAIFI = null;
		}
		if (LLIHIMDHCOL.Count != 0 && KFFIJKFKKIH != null)
		{
			string lNIBCLPDDKN = LKPKEOCIFAI.LMENBJFBJKL.GetDataById(LLIHIMDHCOL.get_Item(OKHJCBGOPHC)).ODJIGFLBPAH;
			float num = KFFIJKFKKIH.LDLIOMMPMLA(lNIBCLPDDKN);
			float num2 = OFKLGMGAACF.get_Item(OKHJCBGOPHC);
			if (num2 <= num)
			{
				num2 = num;
			}
			KFFIJKFKKIH.HIMPGBGDHKP(lNIBCLPDDKN);
			AGADDMOAIFI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2, (object BPHHALPPCME) =>
			{
				OKHJCBGOPHC = (OKHJCBGOPHC + 1) % LLIHIMDHCOL.Count;
				ABLKJMMOLCJ();
			});
		}
	}
}
