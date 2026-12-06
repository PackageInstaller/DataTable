using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class HONCHOHGCFG : IHFCEBPEJHG
{
	public static float CIGKMOLNOGN = 2f;

	public static float FJKKANMMLGK = 0.5f;

	public static float KFPOAHADFCM = 2f;

	public static float ANJFLEABHHF = 1f;

	public static uint BGCAOHKJJFD = 2u;

	private GameObject IAGKIGFCLLM;

	private DJBKNMPFPJL IDBAANFIFJK;

	public override string GDFKCANJPHO => "CMTopSceneShowCamera";

	public override JFMFIBLOPCJ NEEEBMNANPD
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private void ELLJDICMPEC()
	{
		LoggerHelper.Info("[DZ_LOG_Camera] 房间展示. 镜头开始移动到房间中间");
		DMAIBPDOCDD.OAENGIFIFHA.GPGEDOKFPDC(BGCAOHKJJFD, CIGKMOLNOGN);
	}

	private void BIGIKPCIKCB()
	{
		LoggerHelper.Info("[DZ_LOG_Camera] 房间展示. 镜头开始回到初始的位置");
		DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG(BGCAOHKJJFD);
		DMAIBPDOCDD.OAENGIFIFHA.OPHOAJDFPLO(new DzCameraSettingData
		{
			Distance = JPKCGPJHJFK.CBMMNJHIOLH,
			Damping = KFPOAHADFCM,
			FocusType = OGOEBMNDMNN.Player
		});
	}

	protected override void FFCKIDCPOGO()
	{
		base.FFCKIDCPOGO();
		IAGKIGFCLLM = INEMMMDIKIL.JOJECJKDEOF(null, "SceneRoomCenter");
	}

	private void LFHOLHGGOCA()
	{
		LoggerHelper.Info("[DZ_LOG_Camera] 房间展示. 镜头开始停留在房间中间");
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		base.MADNNPCIJGL();
		if (LCHDHKPOFMB is DNJBEJGCEKM dNJBEJGCEKM)
		{
			IDBAANFIFJK = (DJBKNMPFPJL)dNJBEJGCEKM.PGLIFEADPLM;
			if (dNJBEJGCEKM.NGKDJOAJPGD is global::HBACLKNINLB<uint, Vector3> hBACLKNINLB)
			{
				BGCAOHKJJFD = hBACLKNINLB.EIJHCFIFEOE;
			}
		}
		else
		{
			LoggerHelper.Error("[DZ_LOG_Camera] 展示房间镜头,数据错误");
		}
		DMAIBPDOCDD.CNEGNMJOJDI.EPCECPPLHCO(GIIJFJBGHPE.COLPDHOGCCB.Camera);
		LoggerHelper.Info("[DZ_LOG_Camera] 开始展示房间镜头");
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: true, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenCamera);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, false, PJEPAAIAIOC.IEJKCDBPJPD.DzCameraFsmSceneShow);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.DzCameraFsmSceneShow);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		LPODCIIGHID.LAJFHCIHOJL<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, NOEHEAMEOKI, FPDPCLKGMJF.Main);
		if (JPKCGPJHJFK.PONPHNKLBAG.HasValue)
		{
			IAGKIGFCLLM.transform.position = JPKCGPJHJFK.PONPHNKLBAG.Value;
		}
		MBLPKENIAKM(IAGKIGFCLLM.transform);
		CEICBFHCAME(new HJDNOAMPNDA(0.1f, ELLJDICMPEC));
		CEICBFHCAME(new HJDNOAMPNDA(CIGKMOLNOGN, LFHOLHGGOCA));
		CEICBFHCAME(new HJDNOAMPNDA(CIGKMOLNOGN + FJKKANMMLGK, BIGIKPCIKCB));
		CEICBFHCAME(new HJDNOAMPNDA(CIGKMOLNOGN + FJKKANMMLGK + KFPOAHADFCM, LCKPEEFIOHP));
	}

	protected override void BACOJANLEIE()
	{
		INEMMMDIKIL.BGEOHDGJPOC(IAGKIGFCLLM);
	}

	private void NOEHEAMEOKI(DHIAMOMOGMN FJIJPJEHALB)
	{
		IICPKEGBFPI();
	}

	private void LCKPEEFIOHP()
	{
		LoggerHelper.Info("[DZ_LOG_Camera] 房间展示. 镜头已经回到初始的位置");
		OBOONDNMPED<BKLABHAFBJA>();
	}

	protected override void OJJAEOOHCKB()
	{
		base.OJJAEOOHCKB();
		IDBAANFIFJK?.HOBJOPKIAIN(DMABCFMOFHP: true);
		IDBAANFIFJK = null;
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: false, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenCamera);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, true, PJEPAAIAIOC.IEJKCDBPJPD.DzCameraFsmSceneShow);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.DzCameraFsmSceneShow);
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		DMAIBPDOCDD.CNEGNMJOJDI.EPCECPPLHCO(GIIJFJBGHPE.COLPDHOGCCB.Player);
		LPODCIIGHID.GGBAEPMBPOH<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, NOEHEAMEOKI, FPDPCLKGMJF.Main);
	}

	private void IICPKEGBFPI()
	{
		LoggerHelper.Info("[DZ_LOG_Camera] 房间展示结束");
		OBOONDNMPED<BKLABHAFBJA>();
	}
}
