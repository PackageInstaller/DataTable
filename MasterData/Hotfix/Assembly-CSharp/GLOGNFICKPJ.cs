using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace.Timeline.DarkSpace;
using GF2.Message;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Timeline;

public class GLOGNFICKPJ : FMKCEJCOOJM
{
	public const string HPIDPODEGME = "OwnerAbsDarkUnit";

	public const string PCDECMJEMDH = "TargetAbsDarkUnit";

	public const string JIKINKLPIDB = "ActCmdPerformSkill";

	[CompilerGenerated]
	private bool EPIGEOEJJOJ__BackingField;

	private Dictionary<string, object> FLMHLMIJBFF = new Dictionary<string, object>();

	private Action<int, int> EJIDHPNDKCB;

	private Action<int, int> ILNEINPIMCE;

	private int JPLGACAJHNJ;

	private int MGDDBOKIDKD;

	private readonly Dictionary<long, MHBCEFDFAKJ> NABNAEAKJAP = new Dictionary<long, MHBCEFDFAKJ>();

	private BOKIHGAIAGG ILCEBMFJHEB;

	private AJKNCHEJGEA JJBCIIAPIDP;

	private bool PDBOOLLDFHF;

	public bool GPKKCAIKPMN
	{
		[CompilerGenerated]
		get
		{
			return EPIGEOEJJOJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPIGEOEJJOJ__BackingField = value;
		}
	}

	public override void GMCLLBHDDGA(GDEKFHEBPLB OODGHJHLMFL)
	{
		JJBCIIAPIDP?.CMDIPCEEPHO();
		Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(JJBCIIAPIDP);
		JJBCIIAPIDP = null;
		if (EJIDHPNDKCB != null)
		{
			EJIDHPNDKCB(JPLGACAJHNJ, JPLGACAJHNJ);
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.DzSlgTimelinePlay);
			Singleton<MessageSystemEx>.Instance.SendMessage(1110006u, null);
			EJIDHPNDKCB = null;
		}
		BDMBBEEBBJP bDMBBEEBBJP = GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit");
		HBEDBKCMDME JHANAKEJDOP = HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.ResetAttackTrigger);
		bDMBBEEBBJP.DIMLPEDMIBI.KEKHHLLMHOM.DBFNAPFGDDE(in JHANAKEJDOP);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
	}

	public override void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<long, MHBCEFDFAKJ> item in NABNAEAKJAP)
		{
			GameObject gameObject = item.Value.GBNCDMBLKMC();
			if (gameObject != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			}
		}
		NABNAEAKJAP.Clear();
		FLMHLMIJBFF.Clear();
		if (EJIDHPNDKCB != null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("非正常逻辑,release 没有触发攻击回调");
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.DzSlgTimelinePlay);
			Singleton<MessageSystemEx>.Instance.SendMessage(1110006u, null);
		}
		EJIDHPNDKCB = null;
		ILNEINPIMCE = null;
		JPLGACAJHNJ = 0;
		MGDDBOKIDKD = 0;
		ILCEBMFJHEB = null;
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.DzSlgTimelinePlay);
		JJBCIIAPIDP?.CMDIPCEEPHO();
		JJBCIIAPIDP = null;
		DebugCenter.Instance.MLOELOEPCIB(1f);
	}

	public void MCNAEHFDGCF(Action<int, int> EJCEKCMJFFG)
	{
		EJIDHPNDKCB = EJCEKCMJFFG;
	}

	public T GMBACJEEACH<T>(string JJHIEGJDPCP) where T : class
	{
		if (FLMHLMIJBFF.ContainsKey(JJHIEGJDPCP))
		{
			return FLMHLMIJBFF.get_Item(JJHIEGJDPCP) as T;
		}
		return null;
	}

	public override NCNLJOAEJGK EFNOKNLJFLE(uint ADGAEJOCILH)
	{
		return DMAIBPDOCDD.JOFCDBFLMNO.NLFNBAOCONH.EFNOKNLJFLE(ADGAEJOCILH);
	}

	private void FOOHADGGANG()
	{
		GPKKCAIKPMN = true;
		EJIDHPNDKCB = null;
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.DzSlgTimelinePlay);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110006u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(2000073u, null);
		MMNMIOEPOME();
	}

	private void IFCDGBLIJGD()
	{
	}

	private bool DNLOIHBKIKP()
	{
		foreach (TrackAsset outputTrack in ILCEBMFJHEB.KPOLCAJCBNO.GetOutputTracks())
		{
			if (outputTrack is CameraLoadTrack)
			{
				if (outputTrack.GetMarkers().OfType<DzSlgPerformControlMaker>().Any())
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	public void GKBCDKLBJNL()
	{
		if (ILCEBMFJHEB == null)
		{
			return;
		}
		ILCEBMFJHEB.EPMGGJIIBHF.Pause();
		foreach (KeyValuePair<long, MHBCEFDFAKJ> item in NABNAEAKJAP)
		{
			item.Value.PHJDPDEMCAM();
		}
	}

	public void PHLBIKECKBH()
	{
		if (ILCEBMFJHEB == null)
		{
			return;
		}
		ILCEBMFJHEB.EPMGGJIIBHF.Resume();
		foreach (KeyValuePair<long, MHBCEFDFAKJ> item in NABNAEAKJAP)
		{
			item.Value.LNMMLILOIBA(DBAFOIJIEJH: false);
		}
	}

	public override void EDEHFJHNFAJ(EKMJIGDKJOE OBLLEGMKPOF, BOKIHGAIAGG ENHHDNEJIAF, bool GPNOLHAILDI = false, bool PGMEGOBINBD = false, float NLEPJEHDPIN = -1f)
	{
		base.EDEHFJHNFAJ(OBLLEGMKPOF, ENHHDNEJIAF, GPNOLHAILDI);
		MGDDBOKIDKD++;
		ICGIBJMKKJL.JDBICMFCDPD($"[DzSlg Shot] 收到伤害回调 第{MGDDBOKIDKD}次 一共{JPLGACAJHNJ}次");
		EAHJFOGDFML(JPLGACAJHNJ, MGDDBOKIDKD);
		BDMBBEEBBJP bDMBBEEBBJP = GMBACJEEACH<BDMBBEEBBJP>("TargetAbsDarkUnit");
		Transform hNECBOIFOCO = GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit").DIMLPEDMIBI.FMFKPIGFEJD;
		bDMBBEEBBJP.MOMHFPHDGEO?.BHMFPGBDHBB();
		bDMBBEEBBJP.DIMLPEDMIBI?.GDILGDJLAPC?.IADKACKLPGM(hNECBOIFOCO);
	}

	public override string CAGEDEEIJKO(IReadOnlyList<int> EKBAFBDLKFM, string IAAHBOJGJKI, GDEKFHEBPLB OODGHJHLMFL)
	{
		return IAAHBOJGJKI;
	}

	public override void FBNNLJAGOHF(DzAnimEventMarkerBase GKDMIBHGCOH)
	{
		GKDMIBHGCOH.DGFCIHCNDKP(this);
	}

	public void MMNMIOEPOME()
	{
		if (PDBOOLLDFHF)
		{
			PDBOOLLDFHF = false;
			BDMBBEEBBJP bDMBBEEBBJP = GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit");
			HHJDAHGOEAP hHJDAHGOEAP = bDMBBEEBBJP.KFBECIBMOEF.JILALONNJLE.ACPDBHOHOEF;
			hHJDAHGOEAP.JAGENCAIHDA();
			hHJDAHGOEAP.JLDODGDMNFG(0f, KOIOGLNOFPH: true, 0f);
			if (bDMBBEEBBJP.EOOGFICNNAN != CCPAMCMKACC.Monster)
			{
				GMBACJEEACH<EAAGEMAGBLA>("ActCmdPerformSkill")?.HOBJOPKIAIN(JEOCDBIGPGD: true);
				HBEDBKCMDME jHANAKEJDOP = HBEDBKCMDME.HBMECHLLBFD(PLPFJHHHODC.IBGNNHOOPDC(bDMBBEEBBJP.EJNJEKKMDMC) ? JLLMKKJGKJF.DzFireEnd : JLLMKKJGKJF.DzAoeFireEnd, "Idle");
				bDMBBEEBBJP.KFBECIBMOEF.LBLJLJPFHBO.PMGDPILBKOB(new NOMJMHHEKPD(bDMBBEEBBJP.KFBECIBMOEF, jHANAKEJDOP, null, IJNHFHMLGKG: true));
			}
		}
	}

	[CompilerGenerated]
	private void NLKONBMAPNF(object BPHHALPPCME)
	{
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.DzSlgTimelinePlay);
		JJBCIIAPIDP = null;
	}

	private void DAGHDLIBBJE(BDMBBEEBBJP NDAJIJLLPDN, BDMBBEEBBJP JFOOMIGHDBP)
	{
		HHJDAHGOEAP hHJDAHGOEAP = NDAJIJLLPDN.KFBECIBMOEF.JILALONNJLE.ACPDBHOHOEF;
		if (JFOOMIGHDBP.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE))
		{
			hHJDAHGOEAP.JAEFFHNAMFF(DBJOIDADKOE.position - DCKLMGPOEDG.BBADOHEPMDO, KOIOGLNOFPH: true);
			hHJDAHGOEAP.JLDODGDMNFG(1f, KOIOGLNOFPH: true);
		}
		else
		{
			hHJDAHGOEAP.JAEFFHNAMFF(JFOOMIGHDBP.DIMLPEDMIBI.EKJFIIHOJHE() - DCKLMGPOEDG.BBADOHEPMDO, KOIOGLNOFPH: true);
			hHJDAHGOEAP.JLDODGDMNFG(1f, KOIOGLNOFPH: true);
		}
	}

	public void FEFCMDCNIAL(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (FLMHLMIJBFF.ContainsKey(JJHIEGJDPCP))
		{
			FLMHLMIJBFF.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
		}
		else
		{
			FLMHLMIJBFF.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		}
	}

	private void EAHJFOGDFML(int PCIAFNPCPDA, int IABNFFCPJNA)
	{
		EJIDHPNDKCB?.Invoke(PCIAFNPCPDA, IABNFFCPJNA);
		if (PCIAFNPCPDA == IABNFFCPJNA && !DNLOIHBKIKP())
		{
			FOOHADGGANG();
		}
	}

	public void BFOHLINEAHC()
	{
		if (MGDDBOKIDKD <= JPLGACAJHNJ)
		{
			EJIDHPNDKCB?.Invoke(JPLGACAJHNJ, JPLGACAJHNJ);
		}
		FOOHADGGANG();
	}

	public override void PBABPKDMMDF(BOKIHGAIAGG BJNGHCLFJAL)
	{
		base.PBABPKDMMDF(BJNGHCLFJAL);
		PDBOOLLDFHF = true;
		GPKKCAIKPMN = false;
		BDMBBEEBBJP bDMBBEEBBJP = GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit");
		BDMBBEEBBJP jFOOMIGHDBP = GMBACJEEACH<BDMBBEEBBJP>("TargetAbsDarkUnit");
		ILCEBMFJHEB = BJNGHCLFJAL;
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.DzSlgTimelinePlay);
		JJBCIIAPIDP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(10f, (object BPHHALPPCME) =>
		{
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.DzSlgTimelinePlay);
			JJBCIIAPIDP = null;
		});
		SkillTimelineBehaviour component = BJNGHCLFJAL.MEEDMDMIPFM.GetComponent<SkillTimelineBehaviour>();
		if (component != null && component.IsIk)
		{
			DAGHDLIBBJE(bDMBBEEBBJP, jFOOMIGHDBP);
		}
		foreach (NIAEJFHAPLL item in BJNGHCLFJAL.MBNAMDEHCGB)
		{
			if (item is BDOGBKFKIHD bDOGBKFKIHD)
			{
				bDOGBKFKIHD.JNEBBBIFBPC(new IKCHAJCEOOO(BJNGHCLFJAL.HMCIPCHCCCH.MEPGNAHLAMK, BJNGHCLFJAL.HMCIPCHCCCH.MFEOIDBFDDN.EKOGLCCPAPK));
				bDOGBKFKIHD.EIFBGCJNDIM();
			}
			int num = 0;
			foreach (BFMOFAPDGPC item2 in item.IIEHALINBPN)
			{
				if (item2.DGOPIJBKFHA)
				{
					num++;
				}
			}
			if (num > 0)
			{
				JPLGACAJHNJ += num;
			}
		}
		JPLGACAJHNJ = ((JPLGACAJHNJ <= 0) ? 1 : JPLGACAJHNJ);
		MGDDBOKIDKD = 0;
		if (bDMBBEEBBJP.EOOGFICNNAN != CCPAMCMKACC.Monster)
		{
			bDMBBEEBBJP.KFBECIBMOEF?.MDEJFEFODNH(PLPFJHHHODC.IBGNNHOOPDC((uint)bDMBBEEBBJP.KFBECIBMOEF.GPNEDNDNELJ) ? HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.DzFire) : HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.DzAoeFire));
			return;
		}
		bDMBBEEBBJP.MOMHFPHDGEO?.BHMFPGBDHBB();
		IEDPHCGHNPO.CFHEFPABOGO("DzAttack", 0, 0f);
	}

	public override void JEOFAEMDEHA(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		base.JEOFAEMDEHA(OEHBJHOIKDN);
		if (OEHBJHOIKDN != null)
		{
			int num = OEHBJHOIKDN.LLOINAJPGOF();
			if (!NABNAEAKJAP.ContainsKey(num))
			{
				NABNAEAKJAP.Add(num, OEHBJHOIKDN);
			}
		}
	}
}
