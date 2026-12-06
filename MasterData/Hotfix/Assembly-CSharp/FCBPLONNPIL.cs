using Cinemachine;
using UnityEngine;

public class FCBPLONNPIL : GIFLMGDMGBC
{
	private DirectionalImpulseTrigger ABCMGGHAJAO;

	private CinemachineFramingTransposer AEBLHFMLAHK;

	private float FLLIGKLHAGK = 17f;

	private float LNJMFCGFJPA = 13.5f;

	private float OIIJLPLMMIO;

	public override string GDFKCANJPHO => "CMTopViewCamera_DK_Normal";

	public override NGNLMMBMMLF.CHNCPNGBJIK NEEEBMNANPD
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override void FFCKIDCPOGO()
	{
		base.FFCKIDCPOGO();
		POKNMPLHGLK(1110003u, BENPIOLFCNL);
		POKNMPLHGLK(1110028u, OGBBAMGONID);
		POKNMPLHGLK(1110029u, ILODMAMKFOF);
		POKNMPLHGLK(1110031u, OGDDHHMMNPI);
	}

	private bool OGBBAMGONID(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		ABCMGGHAJAO.transform.position = PAHPBBBPIBC.position;
		if (KADMGCKFHND is float cKNOEHJLFNG && KLEKEKBHFIK is Vector3 bIMLBBMNGDF)
		{
			ABCMGGHAJAO.JPOBKAICING(cKNOEHJLFNG, bIMLBBMNGDF);
		}
		return true;
	}

	private void KAMNPBPLNEE()
	{
		if (!(AEBLHFMLAHK == null))
		{
			PMNDGJJMIOH pMNDGJJMIOH = PHLALMOHEID.NJDAHKKCOKB;
			float? num;
			if (pMNDGJJMIOH == null)
			{
				num = null;
			}
			else
			{
				NOIBENINIII nOIBENINIII = pMNDGJJMIOH.AGKLHECLKBL;
				num = ((nOIBENINIII != null) ? new float?(nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.CameraZoomRatio)) : ((float?)null));
			}
			float num2 = num ?? 0f;
			AEBLHFMLAHK.m_CameraDistance = OIIJLPLMMIO * (1f + num2);
		}
	}

	private bool BENPIOLFCNL(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<DCLHJBIKAJB>();
		CBKKMGEBFPF("CameraEffectConfig", AKFBPHIKGDJ);
		return true;
	}

	protected override void BACOJANLEIE()
	{
		base.BACOJANLEIE();
		NIMAJCCANDJ(1110003u, BENPIOLFCNL);
		NIMAJCCANDJ(1110028u, OGBBAMGONID);
		NIMAJCCANDJ(1110029u, ILODMAMKFOF);
		NIMAJCCANDJ(1110031u, OGDDHHMMNPI);
	}

	private bool ILODMAMKFOF(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		OBOONDNMPED<NCNPKIGJEIO>();
		return true;
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		base.MADNNPCIJGL(LCHDHKPOFMB);
		MBLPKENIAKM(BJGCNJKPAGC);
		ABCMGGHAJAO = MNCGEGOLCPO.GetComponentInChildren<DirectionalImpulseTrigger>();
		AEBLHFMLAHK = PPAGDOHCAHF();
		if (!DHEEFIAKEGC<float>("CameraDistance", out OIIJLPLMMIO))
		{
			OIIJLPLMMIO = AEBLHFMLAHK.m_CameraDistance;
			CBKKMGEBFPF("CameraDistance", OIIJLPLMMIO);
		}
		KAMNPBPLNEE();
		ILNNDCCMEMD();
	}

	private bool OGDDHHMMNPI(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (KLEKEKBHFIK is float num)
		{
			if (num == 0f)
			{
				OIIJLPLMMIO = (Mathf.Approximately(OIIJLPLMMIO, FLLIGKLHAGK) ? FLLIGKLHAGK : LNJMFCGFJPA);
			}
			else
			{
				OIIJLPLMMIO = num;
			}
			CBKKMGEBFPF("CameraDistance", OIIJLPLMMIO);
			KAMNPBPLNEE();
			return true;
		}
		return false;
	}

	protected override void DLDPMBPPJFA(float LPEDLCHNPJK)
	{
		base.DLDPMBPPJFA(LPEDLCHNPJK);
		KAMNPBPLNEE();
		ILNNDCCMEMD();
	}

	private void ILNNDCCMEMD()
	{
		if (!(AEBLHFMLAHK == null))
		{
			float num = OBBEBPICOBA.AKJAPMKKAMK;
			if (!Mathf.Approximately(AEBLHFMLAHK.m_XDamping, num) || !Mathf.Approximately(AEBLHFMLAHK.m_YDamping, num) || !Mathf.Approximately(AEBLHFMLAHK.m_ZDamping, num))
			{
				AEBLHFMLAHK.m_XDamping = num;
				AEBLHFMLAHK.m_YDamping = num;
				AEBLHFMLAHK.m_ZDamping = num;
			}
		}
	}
}
