using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class EELJDNIHLGG : FMABEJIKOKB, GEPNBLDKMLJ
{
	private readonly List<BDMBBEEBBJP> BIEBEHLKOOA = new List<BDMBBEEBBJP>();

	private readonly List<MKHECBNKFHP> DPHKHIKJDBD = new List<MKHECBNKFHP>(2);

	private readonly Dictionary<uint, float> DGBMJBIFMFK = new Dictionary<uint, float>();

	private readonly HashSet<NCNLJOAEJGK> IEIDOGKMAGF = new HashSet<NCNLJOAEJGK>();

	private readonly HashSet<(int, int)> MLGJMAKFFLH = new HashSet<(int, int)>();

	private readonly BDMBBEEBBJP LIICGOPDAHI;

	private BDMBBEEBBJP AMGMDHLFDID;

	private const string HAIDCKNBBDJ = "Assets/ArtsResource/DarkSpace/prefab/Line.prefab";

	private BattleAttackArrow PHPIEFDMPLN;

	private HEBCIGFNFDA HCKLGEOAKEO;

	private bool NFJNAAGNGPC;

	private bool EHCHNBKEJNG;

	public List<int> DOPEAOCAKPP()
	{
		return (from item in MLGJMAKFFLH
			orderby item.Item2
			select item.Item1).ToList();
	}

	private void KGFHCKGEODK(GameObject PPHKIJMKKOA)
	{
		PPHKIJMKKOA.AddComponent<LineRenderer>();
		PHPIEFDMPLN = PPHKIJMKKOA.AddComponent<BattleAttackArrow>();
		PHPIEFDMPLN.gameObject.SetActive(value: false);
	}

	public EELJDNIHLGG(BDMBBEEBBJP KFGDHNELEOC)
		: base(KFGDHNELEOC)
	{
		LIICGOPDAHI = KFGDHNELEOC;
	}

	private void CHAMHHBELBG()
	{
		LoggerHelper.Info($"关闭显示 grid {IEIDOGKMAGF.Count}");
		DMAIBPDOCDD.ILNACBBFILG.COEBBJIMMGB(IEIDOGKMAGF);
		OIIJNHANAHB();
		IEIDOGKMAGF.Clear();
		if (AMGMDHLFDID != null)
		{
			DMAIBPDOCDD.CNEGNMJOJDI.AIJLHOHDFEK(AMGMDHLFDID, BIPIMHBCGPB: false);
			AMGMDHLFDID = null;
		}
	}

	public void ENIJFFKJFOF()
	{
		GGGKNEBEEKN();
	}

	private void CLPCPNMBGFM(BDMBBEEBBJP GLLBHMIBINE)
	{
		if (!DMAIBPDOCDD.BNNAOFANOEO.FBDBBJDKLIK && GLLBHMIBINE != null)
		{
			NIBLELJNBMD aPPPNBFMJHG = PLPFJHHHODC.OHLNEHAFAEH(LIICGOPDAHI, GLLBHMIBINE);
			DPHKHIKJDBD.Clear();
			DGBMJBIFMFK.Clear();
			if (IEIDOGKMAGF.Count > 0)
			{
				CHAMHHBELBG();
				ICGIBJMKKJL.HCACLDKOOCC("攻击警示区域未正常取消");
			}
			List<NIBLELJNBMD> list = PLPFJHHHODC.JMPBLLDDPIK(aPPPNBFMJHG, in DGBMJBIFMFK, in IEIDOGKMAGF);
			PLPFJHHHODC.GFNFJEJONLC(list, in DPHKHIKJDBD);
			PLPFJHHHODC.DOPEAOCAKPP(list, in MLGJMAKFFLH);
		}
	}

	public bool BHEBMGNMDDM(BDMBBEEBBJP IEELGIJIDAL)
	{
		if (DGBMJBIFMFK.TryGetValue(IEELGIJIDAL.EJNJEKKMDMC, out var value))
		{
			return value >= (float)IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.Hp);
		}
		return false;
	}

	private void ECBLMKNHNPC(GHHBCGMLIEG.AGAFOIKBOLA.DEKKGCODNMM KMJMKBKNKCI, uint NAMCNIHPEPF)
	{
		if (PHPIEFDMPLN == null)
		{
			return;
		}
		BDMBBEEBBJP PLJIMODMACH;
		if (KMJMKBKNKCI == GHHBCGMLIEG.AGAFOIKBOLA.DEKKGCODNMM.NoFire || KMJMKBKNKCI == GHHBCGMLIEG.AGAFOIKBOLA.DEKKGCODNMM.NotKill)
		{
			PHPIEFDMPLN.gameObject.SetActive(value: false);
		}
		else if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(NAMCNIHPEPF, out PLJIMODMACH))
		{
			PHPIEFDMPLN.gameObject.SetActive(value: true);
			bool flag = LIICGOPDAHI.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE);
			bool flag2 = PLJIMODMACH.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE2);
			if (flag & flag2)
			{
				PHPIEFDMPLN.LPGHBBNLIFA(DBJOIDADKOE.position, DBJOIDADKOE2.position, PHPIEFDMPLN.gameObject, KKBEGBNPCPP.AllEnemyAttack);
				PHPIEFDMPLN.m_LineWidth = 2f;
			}
		}
		else
		{
			PHPIEFDMPLN.gameObject.SetActive(value: false);
		}
	}

	public void FECFOELHJDM(BDMBBEEBBJP GLLBHMIBINE, bool LOOHGDHAOOF = false)
	{
		CHAMHHBELBG();
		if (DMAIBPDOCDD.BNNAOFANOEO.FBDBBJDKLIK || GLLBHMIBINE == null)
		{
			if (!LOOHGDHAOOF)
			{
				GGGKNEBEEKN();
			}
			return;
		}
		LoggerHelper.Info($"SendAttackPerformMsg Target{GLLBHMIBINE.EJNJEKKMDMC}");
		AMGMDHLFDID = GLLBHMIBINE;
		try
		{
			CLPCPNMBGFM(GLLBHMIBINE);
		}
		catch (Exception)
		{
			ICGIBJMKKJL.HCACLDKOOCC("技能数据错误");
			GGGKNEBEEKN();
			return;
		}
		if (DPHKHIKJDBD == null || DPHKHIKJDBD.Count <= 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("无法获取技能链的表现数据");
			GGGKNEBEEKN();
			return;
		}
		JCFBEKBMEJI.MJPCBDEJIBN.KKKHOCNEFLM(DPHKHIKJDBD, null, LOOHGDHAOOF);
		NFJNAAGNGPC = LOOHGDHAOOF;
		if (!LIICGOPDAHI.MCMNCLPAAAJ.IALMCCKOFJJ(GLLBHMIBINE, NFJNAAGNGPC).Result)
		{
			GGGKNEBEEKN();
		}
	}

	private void NCAPKMCKNAK(BDMBBEEBBJP JENCAPAELCK)
	{
		if (!DMAIBPDOCDD.BNNAOFANOEO.FBDBBJDKLIK)
		{
			LoggerHelper.Info($"显示 grid {IEIDOGKMAGF.Count}");
			DMAIBPDOCDD.ILNACBBFILG.NCKGKMGJEFH(IEIDOGKMAGF);
			JFLNKHMFCAK(DGBMJBIFMFK);
			DMAIBPDOCDD.CNEGNMJOJDI.AIJLHOHDFEK(JENCAPAELCK, BHEBMGNMDDM(JENCAPAELCK));
		}
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void OIIJNHANAHB()
	{
		foreach (BDMBBEEBBJP item in BIEBEHLKOOA)
		{
			switch (item.EOOGFICNNAN)
			{
			case CCPAMCMKACC.Character:
			case CCPAMCMKACC.Monster:
			case CCPAMCMKACC.Car:
				item?.LIFAOOOJAKP?.KHDONKCMHDL(KGLHBNLBMMA: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(2000050u, item);
				break;
			case CCPAMCMKACC.InteractObj:
				item?.DIMLPEDMIBI?.BLLHJBNHJEN?.KHDONKCMHDL(KGLHBNLBMMA: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(2000052u, item);
				break;
			}
		}
		BIEBEHLKOOA.Clear();
	}

	private void IAABHCFHDPH(GHHBCGMLIEG.AGAFOIKBOLA.DEKKGCODNMM KMJMKBKNKCI, uint NAMCNIHPEPF)
	{
		ILLBLHHCGGD eGKEKKJBGJJ = LIICGOPDAHI.DIMLPEDMIBI.EGKEKKJBGJJ;
		NCAPKMCKNAK(eGKEKKJBGJJ.OEPCPNGIPAF);
		ECBLMKNHNPC(KMJMKBKNKCI, NAMCNIHPEPF);
		DMAIBPDOCDD.CNEGNMJOJDI.MCIOAAFEAFG(OICEKNGHBHE: true);
		if (!NFJNAAGNGPC)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1001001u, LIICGOPDAHI);
			Singleton<MessageSystemEx>.Instance.SendMessage(1110003u, null);
			EHCHNBKEJNG = true;
		}
	}

	public override void Destroy()
	{
		HCKLGEOAKEO.BACGNJEFFDB();
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public override void Init()
	{
		HCKLGEOAKEO = new HEBCIGFNFDA("Assets/ArtsResource/DarkSpace/prefab/Line.prefab", KGFHCKGEODK);
		HCKLGEOAKEO.CBBBACEDFIK();
	}

	public void FBOAOIMFPKP(BDMBBEEBBJP GLLBHMIBINE)
	{
		if (LIICGOPDAHI.CBJCMKLPMJD.ICCPJMILHEP())
		{
			GGGKNEBEEKN();
		}
		else if (JCFBEKBMEJI.MJPCBDEJIBN.CIADIGLCJPN(GLLBHMIBINE, DPHKHIKJDBD))
		{
			HKLDIBJBAME();
		}
		else
		{
			GGGKNEBEEKN();
		}
	}

	private void NBDNAOKFGIN()
	{
		CHAMHHBELBG();
		BEMPLNMMAPG();
		DMAIBPDOCDD.CNEGNMJOJDI.MCIOAAFEAFG(OICEKNGHBHE: false);
		if (EHCHNBKEJNG)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1101002u, LIICGOPDAHI);
			Singleton<MessageSystemEx>.Instance.SendMessage(1110004u, null);
			EHCHNBKEJNG = false;
		}
	}

	private void HKLDIBJBAME()
	{
		LoggerHelper.Info("[DzSlg Shot]正常结束预算");
		NBDNAOKFGIN();
		BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.KEOJLCGKEBB();
	}

	public void GGGKNEBEEKN()
	{
		LoggerHelper.Info("[DzSlg Shot]取消预算");
		LIICGOPDAHI.MCMNCLPAAAJ.FODLDONHEEK();
		HKLDIBJBAME();
	}

	public void GGNKIFIJGDJ(GHHBCGMLIEG.AGAFOIKBOLA.DEKKGCODNMM KMJMKBKNKCI, uint NAMCNIHPEPF)
	{
		LIICGOPDAHI.LIFAOOOJAKP.KHDONKCMHDL(KGLHBNLBMMA: true);
		ILLBLHHCGGD eGKEKKJBGJJ = LIICGOPDAHI.DIMLPEDMIBI.EGKEKKJBGJJ;
		if (DOIAAKIFOEE.DEDDOLDGEDP && KMJMKBKNKCI == GHHBCGMLIEG.AGAFOIKBOLA.DEKKGCODNMM.NoFire && !NFJNAAGNGPC)
		{
			FBOAOIMFPKP(eGKEKKJBGJJ.OEPCPNGIPAF);
		}
		else
		{
			IAABHCFHDPH(KMJMKBKNKCI, NAMCNIHPEPF);
		}
	}

	private void BEMPLNMMAPG()
	{
		if (!(PHPIEFDMPLN == null))
		{
			PHPIEFDMPLN.gameObject.SetActive(value: false);
		}
	}

	private void JFLNKHMFCAK(Dictionary<uint, float> EJHCONHJKHC)
	{
		foreach (KeyValuePair<uint, float> item in EJHCONHJKHC)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item.Key, out var PLJIMODMACH) && PLJIMODMACH.JMJGDAGECHD(DevelopProperty.MaxHp) > 1)
			{
				switch (PLJIMODMACH.EOOGFICNNAN)
				{
				case CCPAMCMKACC.Character:
				case CCPAMCMKACC.Monster:
				case CCPAMCMKACC.Car:
					PLJIMODMACH.LIFAOOOJAKP.KHDONKCMHDL(KGLHBNLBMMA: true);
					Singleton<MessageSystemEx>.Instance.SendMessage(2000049u, PLJIMODMACH, item.Value);
					break;
				case CCPAMCMKACC.InteractObj:
					Singleton<MessageSystemEx>.Instance.SendMessage(2000051u, PLJIMODMACH, item.Value);
					PLJIMODMACH.DIMLPEDMIBI.BLLHJBNHJEN.KHDONKCMHDL(KGLHBNLBMMA: true);
					break;
				}
				BIEBEHLKOOA.Add(PLJIMODMACH);
			}
		}
	}
}
