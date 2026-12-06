using UnityEngine;

public class APIOBEGBNNJ : global::AHAAAPDFHHJ<HFGOMFGDHAP>
{
	private EAAGEMAGBLA APEIMLHLKPE;

	private OILMPPCEINN EFFCDELKGKN;

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		APEIMLHLKPE = null;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (APEIMLHLKPE != null && APEIMLHLKPE.EJDNGDNKGOK())
		{
			KIKIGOOBEJP();
		}
	}

	public APIOBEGBNNJ(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		EFFCDELKGKN = LBAGFFMFJLC.NKGFNBPBCGI<OILMPPCEINN>();
	}

	protected override void HPEMFOAJBLD()
	{
		AHJPBGLDBBE aHJPBGLDBBE = (AHJPBGLDBBE)IAMNDCLKDIB.LCCIGGBKMJF;
		Debug.Log($"施法失败了，技能id：{IAMNDCLKDIB.FDGBMNHFJAL}, 失败原因：{aHJPBGLDBBE}");
		if (aHJPBGLDBBE != AHJPBGLDBBE.OriginalGridBeBlocked && aHJPBGLDBBE != AHJPBGLDBBE.BesideGridBeBlocked)
		{
			KIKIGOOBEJP();
			return;
		}
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IAMNDCLKDIB.FDGBMNHFJAL);
		if (dataById == null || dataById.IMEBBOMLAKD == 0)
		{
			KIKIGOOBEJP();
			return;
		}
		if (PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(IAMNDCLKDIB.FJEGIIJKDDE) == null)
		{
			Debug.LogError("AttackGridId cannot found" + IAMNDCLKDIB.FJEGIIJKDDE);
			KIKIGOOBEJP();
			return;
		}
		Vector3 vector = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(IAMNDCLKDIB.NFIFNLJNCJD).DNDDFBCEICN;
		GEDOJPFMCMG gEDOJPFMCMG = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(IAMNDCLKDIB.GGCNAAFDMME);
		Vector3 vector2 = gEDOJPFMCMG.AMPNKEIAONA;
		if (gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
		{
			vector2 = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.ChestNode).OPADFCOKLIM;
		}
		Vector3 direction = vector - vector2;
		float maxDistance = Vector3.Distance(vector, vector2);
		Ray ray = new Ray(vector2, direction);
		int num = 4;
		float num2 = 0.1f;
		RaycastHit hitInfo = default;
		while (num >= 0 && !Physics.SphereCast(ray, num2, out hitInfo, maxDistance, KBEBLHEANKM.GKFGONPJJND()))
		{
			num2 *= 5f;
			num--;
		}
		if (num < 0)
		{
			Debug.LogError("射线检测异常");
			KIKIGOOBEJP();
			return;
		}
		IKCHAJCEOOO iEELGIJIDAL = new IKCHAJCEOOO(hitInfo.point);
		GFKMDABLMPH cCBAGNIFEIF = new GFKMDABLMPH(gEDOJPFMCMG.LJBPBDCPGBG(), hitInfo.point, gEDOJPFMCMG, null);
		APEIMLHLKPE = new EAAGEMAGBLA(gEDOJPFMCMG.LJBPBDCPGBG(), iEELGIJIDAL, dataById, new MFBDELOAKJE(gEDOJPFMCMG, hitInfo.point), CACGBPABACK.BDAAGDAKOKH, cCBAGNIFEIF);
		EFFCDELKGKN.PMGDPILBKOB(APEIMLHLKPE);
	}
}
