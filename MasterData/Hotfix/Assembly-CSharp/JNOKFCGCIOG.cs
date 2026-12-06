using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class JNOKFCGCIOG : Singleton<JNOKFCGCIOG>
{
	public enum AGDNKGJCPBC
	{
		CGame = 1,
		GGame
	}

	public enum IGAOKMACDAN
	{
		None,
		Win,
		Defeat,
		Break
	}

	public delegate bool EGLGFGEJHDP(uint KMAPKKMEFKJ, out uint AKAMJNEBLHM);

	private Dictionary<uint, EGLGFGEJHDP> NHNHIANMGPM;

	private Random BELBFACBIAH;

	public bool ALLLEMFBHJF => DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle);

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		NHNHIANMGPM = new Dictionary<uint, EGLGFGEJHDP>();
		NHNHIANMGPM.Add(1u, LJGFPGOJBKG);
		NHNHIANMGPM.Add(2u, ILPHLBCCBDL);
		BELBFACBIAH = new Random();
	}

	private bool LJGFPGOJBKG(uint KMAPKKMEFKJ, out uint AKAMJNEBLHM)
	{
		GPACAFEFDHB dataById = LKPKEOCIFAI.DCDDIEDOBDN.GetDataById(KMAPKKMEFKJ);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			AKAMJNEBLHM = 0u;
			return false;
		}
		int index = BELBFACBIAH.Next(0, dataById.BJHIGAPDGBP.Count);
		AKAMJNEBLHM = dataById.BJHIGAPDGBP[index];
		return true;
	}

	private bool OAEOHPPKKFO(uint ANJPBACMACF, uint KMAPKKMEFKJ, out uint AKAMJNEBLHM)
	{
		if (NHNHIANMGPM.TryGetValue(ANJPBACMACF, out var value))
		{
			return value(KMAPKKMEFKJ, out AKAMJNEBLHM);
		}
		AKAMJNEBLHM = 0u;
		LoggerHelper.Error($"没有定义的小游戏类型:{ANJPBACMACF}，请检查配置或者查看是否没做这个类型的逻辑处理！");
		return false;
	}

	protected override void PPDFDNHBAIB()
	{
		base.PPDFDNHBAIB();
		NHNHIANMGPM.Clear();
	}

	private bool ILPHLBCCBDL(uint KMAPKKMEFKJ, out uint AKAMJNEBLHM)
	{
		EGFJKDIKMKM dataById = LKPKEOCIFAI.MOCLAEPOLLI.GetDataById(KMAPKKMEFKJ);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			AKAMJNEBLHM = 0u;
			return false;
		}
		int index = BELBFACBIAH.Next(0, dataById.BJHIGAPDGBP.Count);
		AKAMJNEBLHM = dataById.BJHIGAPDGBP[index];
		return true;
	}

	public bool PAHBAAHGMHP(uint ANJPBACMACF, uint KMAPKKMEFKJ, object DMLAAAJAFLL, Action<CMDGNECGEKI> JJKNCOLEFOO, float HJGAABAMKDL = 0f)
	{
		if (!OAEOHPPKKFO(ANJPBACMACF, KMAPKKMEFKJ, out var AKAMJNEBLHM))
		{
			JJKNCOLEFOO(new CMDGNECGEKI
			{
				IDFMPOOJKII = DMLAAAJAFLL,
				LPOHFLALDKF = IGAOKMACDAN.None,
				KKKKIHAGAIE = 0f,
				ENCOLHJFDKJ = ANJPBACMACF,
				ICNKNJLOLML = KMAPKKMEFKJ
			});
			return false;
		}
		CCDAEFDOEMP cCDAEFDOEMP = new CCDAEFDOEMP
		{
			AGPKDLOOENP = AKAMJNEBLHM,
			HEIHNKPOBIP = HJGAABAMKDL,
			DMLAAAJAFLL = DMLAAAJAFLL,
			JJKNCOLEFOO = JJKNCOLEFOO,
			ENCOLHJFDKJ = ANJPBACMACF,
			ICNKNJLOLML = KMAPKKMEFKJ
		};
		switch ((AGDNKGJCPBC)ANJPBACMACF)
		{
		case AGDNKGJCPBC.CGame:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneGameTurntableDialog, cCDAEFDOEMP);
			break;
		case AGDNKGJCPBC.GGame:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneGameCircuitDialog, cCDAEFDOEMP);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return true;
	}
}
