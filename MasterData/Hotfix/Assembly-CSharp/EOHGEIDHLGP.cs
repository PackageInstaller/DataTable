using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;

public class EOHGEIDHLGP : IHFCEBPEJHG
{
	[CompilerGenerated]
	private readonly JFMFIBLOPCJ NPELIDIOIBB__BackingField = JFMFIBLOPCJ.MoveControlCamera;

	[CompilerGenerated]
	private readonly bool CJLKEDLGGGC__BackingField = true;

	private DNJBEJGCEKM INKKHPFIFHM;

	private GameObject LFBEKPCAOHF;

	private CNDGKNIKACK BLLCMDMBLKM;

	public override string GDFKCANJPHO => "DzCameraMoveControlState";

	public override JFMFIBLOPCJ NEEEBMNANPD
	{
		[CompilerGenerated]
		get
		{
			return NPELIDIOIBB__BackingField;
		}
	}

	protected override bool DJEOACAHAEE
	{
		[CompilerGenerated]
		get
		{
			return CJLKEDLGGGC__BackingField;
		}
	}

	protected override void BACOJANLEIE()
	{
		INEMMMDIKIL.BGEOHDGJPOC(LFBEKPCAOHF);
		base.BACOJANLEIE();
	}

	protected override void OJJAEOOHCKB()
	{
		base.OJJAEOOHCKB();
		PGBBFGGCDHL(OCIIMNMFKEM: false);
		BLLCMDMBLKM.HOBJOPKIAIN(DMABCFMOFHP: true);
		NCFFBJILFKD(IMBDBDFDNLH: false);
	}

	protected override void FFCKIDCPOGO()
	{
		LFBEKPCAOHF = INEMMMDIKIL.JOJECJKDEOF(null, "_sceneCenterGo");
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		base.MADNNPCIJGL(LCHDHKPOFMB);
		INKKHPFIFHM = (DNJBEJGCEKM)LCHDHKPOFMB;
		if (INKKHPFIFHM == null)
		{
			OBOONDNMPED<BKLABHAFBJA>(null, MAMDJECMAAF: false);
			return;
		}
		BLLCMDMBLKM = (CNDGKNIKACK)INKKHPFIFHM.PGLIFEADPLM;
		NGMNCDONPLG();
		PGBBFGGCDHL(OCIIMNMFKEM: true);
		BNNGFBOANFK(0f);
		DFBEEBEKDEK();
		NCFFBJILFKD(IMBDBDFDNLH: true);
	}

	public DNJBEJGCEKM CLNKIKJFFJM()
	{
		return INKKHPFIFHM;
	}

	private void NGMNCDONPLG()
	{
		MNCGEGOLCPO.transform.rotation = Quaternion.Euler(new Vector3(45f, 45f, 0f));
		LFBEKPCAOHF.transform.position = (JPKCGPJHJFK.BIJDNGKHKAP ? JPKCGPJHJFK.BIJDNGKHKAP.position : BJGCNJKPAGC.position);
		MBLPKENIAKM(LFBEKPCAOHF.transform);
	}

	public Transform MLLLDACLDOF()
	{
		return MNCGEGOLCPO.transform;
	}

	private void NCFFBJILFKD(bool IMBDBDFDNLH)
	{
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(IMBDBDFDNLH, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.InteractTo);
	}

	protected override void ALEAKJBMIJL()
	{
		base.ALEAKJBMIJL();
		GAOLAJPPONI();
		OBOONDNMPED<BKLABHAFBJA>();
	}

	private void DFBEEBEKDEK()
	{
		if (INKKHPFIFHM == null || !(BLLCMDMBLKM.ICEDNBFIGIO != null))
		{
			return;
		}
		foreach (DzCameraActionEvent item in BLLCMDMBLKM.ICEDNBFIGIO.dzCameraActionEvent)
		{
			PMGIJIBKNOF cKJJMCIMNJG = new PMGIJIBKNOF(this, item);
			switch (item.CameraExecuteType)
			{
			case DzCameraActionEvent.OJBEHDDKKKO.固定时间:
				CEICBFHCAME(cKJJMCIMNJG);
				break;
			case DzCameraActionEvent.OJBEHDDKKKO.顺序执行:
				OMGAIIFDGLO(cKJJMCIMNJG);
				break;
			}
		}
	}

	private void PGBBFGGCDHL(bool OCIIMNMFKEM)
	{
		if (OCIIMNMFKEM)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, false, PJEPAAIAIOC.IEJKCDBPJPD.DzCameraFsmSceneShow);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.DzCameraFsmSceneShow);
			Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, true, PJEPAAIAIOC.IEJKCDBPJPD.DzCameraFsmSceneShow);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.DzCameraFsmSceneShow);
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
	}
}
