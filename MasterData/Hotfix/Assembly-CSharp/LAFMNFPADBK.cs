using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using LogEngine;
using MiniGames.Chess;
using UnityEngine;

public class LAFMNFPADBK : MDOOOEFIHNC, DCGFONBNBAC
{
	public uint IMMJDDPMPDO;

	public DOHBFCKFJLD BFNMHCFDELN;

	public MIDCHPOCOAJ FOGGPDJOKBP;

	private MIDCHPOCOAJ DBIJHAGHLNH;

	public Vector3 MPDLHEOGIBK = Vector3.zero;

	public HashSet<LDFCDLCBJGF> HMOAPHHHALK;

	public uint BBDOHCJJNOP;

	public const float PKCCDKKPIIK = 0.2f;

	private HashSet<MIDCHPOCOAJ> BCGBOGNCDKB = new HashSet<MIDCHPOCOAJ>();

	private NFNODCKDKAH JGKCHEHGBBI;

	private float JCGNCIJIMFN;

	private AKJAHNFLLBL LPONKFFKDIJ;

	private Vector3 OMHNGODABEC;

	public KLPKBMNKEDI ECOEIALADGN
	{
		get
		{
			PFKPKOFAJKD pFKPKOFAJKD = INPCDELNIBI();
			double num = DLPLGNHPJKE.OBMBLPHCNOB(FOGGPDJOKBP, null, pFKPKOFAJKD.CPJMFGEGKHN);
			if (ChessDebug.DBGPrintBullet)
			{
				LoggerHelper.Info($"[ChessBullet] {OKNPJEMAEGG} 子弹类型: [{num}]({(KLPKBMNKEDI)num})");
			}
			return (KLPKBMNKEDI)num;
		}
	}

	private void ILJGOEHKPFH(float LDFDKFBCNIF = 0f)
	{
		BFNMHCFDELN = DOHBFCKFJLD.Exploding;
		JGKCHEHGBBI.GHLECOCMHFL();
		BFNMHCFDELN = DOHBFCKFJLD.Die;
		JCGNCIJIMFN = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + LDFDKFBCNIF;
	}

	public override void EEOPEAFLOCC()
	{
		KDKIIMDDIBM<PLHIPBONIGG>();
		KDKIIMDDIBM<NFNODCKDKAH>();
		JGKCHEHGBBI = HFDJAMHIMAA<NFNODCKDKAH>();
	}

	public override void PPDFDNHBAIB()
	{
	}

	public void MLCBIPNBJLE(MDOOOEFIHNC IEELGIJIDAL)
	{
		if (IEELGIJIDAL is MIDCHPOCOAJ dBIJHAGHLNH)
		{
			DBIJHAGHLNH = dBIJHAGHLNH;
			LPONKFFKDIJ = DBIJHAGHLNH.GKHFIMHFEOP;
		}
		else
		{
			DBIJHAGHLNH = null;
			LPONKFFKDIJ = (AKJAHNFLLBL)IEELGIJIDAL;
		}
		switch (ECOEIALADGN)
		{
		case KLPKBMNKEDI.Homing:
			JGKCHEHGBBI.MLCBIPNBJLE(DBIJHAGHLNH);
			break;
		case KLPKBMNKEDI.AimingTile:
			JGKCHEHGBBI.MLCBIPNBJLE(LPONKFFKDIJ);
			break;
		}
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		if (BFNMHCFDELN == DOHBFCKFJLD.Die)
		{
			if (Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK >= JCGNCIJIMFN)
			{
				Singleton<CCIBFPNNJGO>.Instance.GOMOEJOBOPC(this);
			}
		}
		else
		{
			if (BFNMHCFDELN != DOHBFCKFJLD.Move)
			{
				return;
			}
			if (FOGGPDJOKBP == null)
			{
				if (ChessDebug.DBGPrintBullet)
				{
					LoggerHelper.Info($"[ChessBullet-ERROR] 没有发射源 Source, EntityId={OKNPJEMAEGG}");
				}
				return;
			}
			if (DBIJHAGHLNH == null && MPDLHEOGIBK == Vector3.zero)
			{
				if (ChessDebug.DBGPrintBullet)
				{
					LoggerHelper.Info($"[ChessBullet-ERROR] 发射目标/方向缺失, EntityId={OKNPJEMAEGG}");
				}
				return;
			}
			Vector3 oMHNGODABEC = OMHNGODABEC;
			Vector3 bHPNAHLMIHE = (OMHNGODABEC = IIHMKDNGOAA.position);
			switch (ECOEIALADGN)
			{
			case KLPKBMNKEDI.Homing:
				if (DBIJHAGHLNH == null)
				{
					ILJGOEHKPFH();
				}
				else if (IPEGBCBHJHD(DBIJHAGHLNH))
				{
					DLNACLCOIDA(DBIJHAGHLNH);
					ILJGOEHKPFH();
				}
				else
				{
					IIHMKDNGOAA.rotation = Quaternion.LookRotation(DBIJHAGHLNH.HFDJAMHIMAA<HPKFHINNGDB>().GNGLOGNENCG("1").position - IIHMKDNGOAA.position);
				}
				break;
			case KLPKBMNKEDI.Penetrate:
			{
				PFKPKOFAJKD pFKPKOFAJKD = INPCDELNIBI();
				foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
				{
					if (item.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die && DLPLGNHPJKE.HBHPMJLBJMM(FOGGPDJOKBP, item) && !BCGBOGNCDKB.Contains(item))
					{
						double num = DLPLGNHPJKE.OBMBLPHCNOB(FOGGPDJOKBP, item, pFKPKOFAJKD.PDAIPEAGPHG);
						if (POANMNDIODB(oMHNGODABEC, bHPNAHLMIHE, item.IIHMKDNGOAA.position, (float)num, JHHDGEAOBGG: true))
						{
							DLNACLCOIDA(item);
						}
					}
				}
				float num2 = (float)DLPLGNHPJKE.OBMBLPHCNOB(FOGGPDJOKBP, DBIJHAGHLNH, pFKPKOFAJKD.HIKEFEFCJAK);
				if (JGKCHEHGBBI.KCNHNBFBJMG >= num2)
				{
					ILJGOEHKPFH();
				}
				break;
			}
			case KLPKBMNKEDI.Simple:
			{
				foreach (MIDCHPOCOAJ item2 in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
				{
					if (item2.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die && DLPLGNHPJKE.HBHPMJLBJMM(FOGGPDJOKBP, item2) && !BCGBOGNCDKB.Contains(item2) && IPEGBCBHJHD(item2))
					{
						DLNACLCOIDA(item2);
						ILJGOEHKPFH();
					}
				}
				break;
			}
			case KLPKBMNKEDI.AimingTile:
				if (LPONKFFKDIJ == null)
				{
					ILJGOEHKPFH();
				}
				else if (IPEGBCBHJHD(LPONKFFKDIJ))
				{
					DLNACLCOIDA(LPONKFFKDIJ);
					ILJGOEHKPFH();
				}
				else
				{
					IIHMKDNGOAA.rotation = Quaternion.LookRotation(LPONKFFKDIJ.IIHMKDNGOAA.transform.position - IIHMKDNGOAA.position);
				}
				break;
			}
		}
	}

	private static Vector3 MDLBFGMLMLC(Vector3 PLBJLNMMDCI, Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, bool JHHDGEAOBGG = false)
	{
		if (JHHDGEAOBGG)
		{
			PLBJLNMMDCI.y = 0f;
			FEJNILNCPEL.y = 0f;
			BHPNAHLMIHE.y = 0f;
		}
		Vector3 vector = BHPNAHLMIHE - FEJNILNCPEL;
		float sqrMagnitude = vector.sqrMagnitude;
		float num = ((sqrMagnitude > 0.001f) ? Mathf.Clamp01(Vector3.Dot(PLBJLNMMDCI - FEJNILNCPEL, vector) / sqrMagnitude) : 0f);
		return FEJNILNCPEL + vector * num;
	}

	public override void FAGHHFMMNLH()
	{
		IIHMKDNGOAA.gameObject.name = $"{GetType().Name}-{IMMJDDPMPDO}-{OKNPJEMAEGG}";
		BFNMHCFDELN = DOHBFCKFJLD.Idle;
		JGKCHEHGBBI.BOCLKFPEKMF(0f);
		OMHNGODABEC = IIHMKDNGOAA.position;
	}

	public void LPGHBBNLIFA()
	{
		PFKPKOFAJKD pFKPKOFAJKD = INPCDELNIBI();
		HFDJAMHIMAA<PLHIPBONIGG>().MAGALKNMLEJ(pFKPKOFAJKD);
		float gMLNMKJCLGK = (float)DLPLGNHPJKE.OBMBLPHCNOB(FOGGPDJOKBP, DBIJHAGHLNH, pFKPKOFAJKD.EGBOLOJFMBE);
		JGKCHEHGBBI.BOCLKFPEKMF(gMLNMKJCLGK);
	}

	private void DLNACLCOIDA(AKJAHNFLLBL IEELGIJIDAL)
	{
		if (ChessDebug.DBGPrintBullet)
		{
			LoggerHelper.Info("[ChessBullet] <color=#66ccff> 子弹 entityid=[" + IIHMKDNGOAA.name + "] 落至目标点 target=[" + IEELGIJIDAL.IIHMKDNGOAA.name + "] </color>");
		}
		foreach (int item in INPCDELNIBI().PLDNADKNAIA)
		{
			Singleton<CCIBFPNNJGO>.Instance.OJGBOMBIPDB(new OFDDBOLHJPB
			{
				FOGGPDJOKBP = FOGGPDJOKBP,
				KKGEHCPMFDC = IEELGIJIDAL,
				GDCJCGOHAHK = (uint)item,
				BJADPACOOND = null,
				LPLLFOCGIBE = HMOAPHHHALK
			});
		}
		IEELGIJIDAL.HFDJAMHIMAA<EFEOGLDKDEB>()?.DJFNJEGMKCG(INPCDELNIBI().NANJCPFMICD);
	}

	public bool IPEGBCBHJHD(MDOOOEFIHNC IEELGIJIDAL)
	{
		float num = 0f;
		num = ((!(IEELGIJIDAL is MIDCHPOCOAJ)) ? Vector3.Distance(IIHMKDNGOAA.transform.position, IEELGIJIDAL.IIHMKDNGOAA.transform.position) : Vector3.Distance(IIHMKDNGOAA.transform.position, IEELGIJIDAL.HFDJAMHIMAA<HPKFHINNGDB>().GNGLOGNENCG("1").position));
		if (num < 0.2f)
		{
			return true;
		}
		return false;
	}

	public void LFDOPFOJFNM(StringBuilder PPONOKJECGK)
	{
		PPONOKJECGK.Append("子弹 ConfigId:").Append(IMMJDDPMPDO).Append(" 发射对象:")
			.Append(FOGGPDJOKBP?.MOLMKCBPIAH)
			.Append(" 目标对象:")
			.Append(DBIJHAGHLNH?.MOLMKCBPIAH)
			.Append(" 目标方向:")
			.Append(MPDLHEOGIBK.ToString());
		PPONOKJECGK.Append(" 伤害Tag:").Append('[');
		if (HMOAPHHHALK != null && HMOAPHHHALK.Count > 0)
		{
			foreach (LDFCDLCBJGF item in HMOAPHHHALK)
			{
				PPONOKJECGK.Append(global::CMGGOFEDIIJ<LDFCDLCBJGF>.AOGICOKKCMM(item)).Append(" ");
			}
		}
		PPONOKJECGK.Append(']');
	}

	private void DLNACLCOIDA(MIDCHPOCOAJ IEELGIJIDAL)
	{
		if (ChessDebug.DBGPrintBullet)
		{
			LoggerHelper.Info("[ChessBullet] <color=#66ccff> 子弹 entityid=[" + IIHMKDNGOAA.name + "] 对目标 target=[" + IEELGIJIDAL.IIHMKDNGOAA.name + "] 将造成伤害 </color>");
		}
		BCGBOGNCDKB.Add(IEELGIJIDAL);
		if (IEELGIJIDAL.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
		{
			if (ChessDebug.DBGPrintBullet)
			{
				LoggerHelper.Info($"[ChessBullet] 目标 target=[{IEELGIJIDAL.OKNPJEMAEGG}] 已死亡");
			}
			return;
		}
		foreach (int item in INPCDELNIBI().PLDNADKNAIA)
		{
			MDOOOEFIHNC kKGEHCPMFDC = ((LKPKEOCIFAI.HGAFFOBCBML.GetDataById((uint)item).JLJKODIMNGI != 0) ? Singleton<CCIBFPNNJGO>.Instance.DDDIEPGEELJ(FOGGPDJOKBP, (uint)item) : IEELGIJIDAL);
			Singleton<CCIBFPNNJGO>.Instance.OJGBOMBIPDB(new OFDDBOLHJPB
			{
				FOGGPDJOKBP = FOGGPDJOKBP,
				KKGEHCPMFDC = kKGEHCPMFDC,
				GDCJCGOHAHK = (uint)item,
				BJADPACOOND = null,
				LPLLFOCGIBE = HMOAPHHHALK,
				BBDOHCJJNOP = BBDOHCJJNOP
			});
		}
		IEELGIJIDAL.HFDJAMHIMAA<EFEOGLDKDEB>()?.DJFNJEGMKCG(INPCDELNIBI().NANJCPFMICD);
	}

	private Vector3 PIDBGJHMANH()
	{
		Vector3 vector = MPDLHEOGIBK;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			vector = ((FOGGPDJOKBP != null) ? FOGGPDJOKBP.IIHMKDNGOAA.forward : IIHMKDNGOAA.forward);
		}
		return vector.normalized;
	}

	public void HENJBFDDFDL()
	{
		switch (ECOEIALADGN)
		{
		case KLPKBMNKEDI.Homing:
		case KLPKBMNKEDI.Simple:
		case KLPKBMNKEDI.AimingTile:
			if (DBIJHAGHLNH != null)
			{
				IIHMKDNGOAA.LookAt(DBIJHAGHLNH.HFDJAMHIMAA<HPKFHINNGDB>().GNGLOGNENCG("1").position);
			}
			else
			{
				IIHMKDNGOAA.rotation = Quaternion.LookRotation(MPDLHEOGIBK);
			}
			break;
		case KLPKBMNKEDI.Penetrate:
			IIHMKDNGOAA.rotation = Quaternion.LookRotation(PIDBGJHMANH());
			break;
		}
		BFNMHCFDELN = DOHBFCKFJLD.Move;
		OMHNGODABEC = IIHMKDNGOAA.position;
		JGKCHEHGBBI.OKHMBFFPJKC();
	}

	public PFKPKOFAJKD INPCDELNIBI()
	{
		return LKPKEOCIFAI.ODIBLBOMLGI.GetDataById(IMMJDDPMPDO);
	}

	private bool POANMNDIODB(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, Vector3 AFEANGCIHIP, float MCGMAMCGAFK, bool JHHDGEAOBGG = false)
	{
		Vector3 vector = MDLBFGMLMLC(AFEANGCIHIP, FEJNILNCPEL, BHPNAHLMIHE, JHHDGEAOBGG);
		Vector3 forward = IIHMKDNGOAA.forward;
		Vector3 right = IIHMKDNGOAA.right;
		if (JHHDGEAOBGG)
		{
			forward.y = 0f;
			right.y = 0f;
			AFEANGCIHIP.y = 0f;
		}
		float num = Mathf.Abs(Vector3.Dot(forward, AFEANGCIHIP - vector));
		float num2 = Mathf.Abs(Vector3.Dot(right, AFEANGCIHIP - vector));
		if (num <= 0.2f)
		{
			return num2 <= MCGMAMCGAFK;
		}
		return false;
	}
}
