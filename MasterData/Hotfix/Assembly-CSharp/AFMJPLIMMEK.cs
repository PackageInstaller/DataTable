using System;
using CommonFrameWork;
using GraphSettings;
using LogEngine;
using UnityEngine;

public class AFMJPLIMMEK : PFBMJGNNMAN
{
	private PEDGCHGFPEJ GCNBHLDALOD;

	public int MBLIHEOJLEC => GCNBHLDALOD.LEADNIFHFPD.PNMJLDNDKMG;

	public long IEPCHPLIGJL => GCNBHLDALOD.LEADNIFHFPD.IEPCHPLIGJL;

	public int NIBDOIGEGHB
	{
		get
		{
			if (GCNBHLDALOD == null)
			{
				return 0;
			}
			return GCNBHLDALOD.DNFLJBBMKBJ;
		}
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		GCNBHLDALOD?.KBIEPEIGKDF();
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public override void GHPCAEGMIMN()
	{
	}

	public override void FLEEKHBILKG()
	{
		DOIAAKIFOEE.KBPGKHCOKII();
		DOIAAKIFOEE.CDOEENKJAPJ();
	}

	public void JCJOPBDJDOO()
	{
		if (GCNBHLDALOD != null)
		{
			Singleton<BPKKMBMFOFD>.Instance.GCOIBHGFMOC();
			HPBMAAIANDE.GCOIBHGFMOC();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI, KOIOGLNOFPH: true);
			GCNBHLDALOD.GCOIBHGFMOC();
			GCNBHLDALOD = null;
			Singleton<EAFCGEBEOOI>.Instance.GCOIBHGFMOC();
		}
	}

	public void AGDMFKLLBED()
	{
		GCNBHLDALOD?.BKCNMKPBKKB();
	}

	public void FHCHCDJJMBC()
	{
		GCNBHLDALOD?.FHCHCDJJMBC();
	}

	public override void NICOKPIEMHN()
	{
		JCJOPBDJDOO();
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		GCNBHLDALOD?.Update();
	}

	public void DPJOEKJIMGM(MICJOAPKCJA FCELMGKAMIB, bool LHENFEFLINE, long NDFKDKMGJPE)
	{
		uint num = FCELMGKAMIB.HLPFBCFMBNI.StageId;
		if (num == 0)
		{
			Debug.LogError("当前关卡战斗场景服务器给的StageId为0,使用GlobalDarkzoneData中的DarkzoneSLGStageId,不影响逻辑正常运行，只是可能镜头等表现会不对!!!");
			num = LKPKEOCIFAI.FNDKCHDODEH.PAOIMHLOGHG;
		}
		JCJOPBDJDOO();
		DzTestAssetsLoader dzTestAssetsLoader = GEFOHDNPMNG.CNHHMFDDDEK<DzTestAssetsLoader>();
		if (null != dzTestAssetsLoader)
		{
			dzTestAssetsLoader.AHBPDEJDFPC();
		}
		DMAIBPDOCDD.BNNAOFANOEO.KHDDAAAMCOA(FCELMGKAMIB);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		if (GameObject.Find("MainCamera") == null)
		{
			Debug.LogException(new NullReferenceException("当前关卡战斗场景找不到MainCamera,请确认是否存在MainCamera且未被隐藏!"));
		}
		Camera camera = DMAIBPDOCDD.LHPMBLEIAIJ.IGKANLBFFGJ;
		if (camera.GetComponent<CameraProfileData>() == null)
		{
			camera.gameObject.AddComponent<CameraProfileData>();
		}
		Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
		OEOEHHODOMN oEOEHHODOMN = new KAOFLFGGEPF(dataById);
		oEOEHHODOMN.HPBNKJPDKIC("BattleReconnect", (object)LHENFEFLINE);
		oEOEHHODOMN.HPBNKJPDKIC("BattleRandomSeed", (object)NDFKDKMGJPE);
		GCNBHLDALOD = new PEDGCHGFPEJ(camera, dataById, oEOEHHODOMN, FCELMGKAMIB);
		(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as IIOGOAAHIJH)?.EMFDBFLFKKA(GCNBHLDALOD);
		GCNBHLDALOD?.CNPBKPOBKKB();
		GCNBHLDALOD?.KOFOEHPFELD();
		GCNBHLDALOD?.OGOCLLGKOKB();
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public AFMJPLIMMEK()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void KEKAHPCIGBM()
	{
		if (GCNBHLDALOD == null)
		{
			LoggerHelper.Error("mDarkZoneBattleStageBase 已经被释放");
		}
		else
		{
			JCJOPBDJDOO();
		}
	}
}
