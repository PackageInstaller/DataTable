using UnityEngine;

public class NCNPKIGJEIO : GIFLMGDMGBC
{
	public struct MDNBOMPHKCM
	{
		public Vector3 MAFGBGEHLBJ;

		public float NJPCFFBMAFP;

		public float GMLNMKJCLGK;
	}

	private DirectionalImpulseTrigger ABCMGGHAJAO;

	public override string GDFKCANJPHO => "CMTopViewCamera_DK_Hole";

	public override NGNLMMBMMLF.CHNCPNGBJIK NEEEBMNANPD => NGNLMMBMMLF.CHNCPNGBJIK.DragCamera;

	private bool OGBBAMGONID(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		ABCMGGHAJAO.transform.position = PAHPBBBPIBC.position;
		if (KADMGCKFHND is float cKNOEHJLFNG && KLEKEKBHFIK is Vector3 bIMLBBMNGDF)
		{
			ABCMGGHAJAO.JPOBKAICING(cKNOEHJLFNG, bIMLBBMNGDF);
		}
		else if (KADMGCKFHND is MDNBOMPHKCM mDNBOMPHKCM)
		{
			ABCMGGHAJAO.JPOBKAICING(mDNBOMPHKCM.NJPCFFBMAFP, mDNBOMPHKCM.MAFGBGEHLBJ, mDNBOMPHKCM.GMLNMKJCLGK);
		}
		return true;
	}

	protected override void BACOJANLEIE()
	{
		NIMAJCCANDJ(1110030u, ODIDBIJOGAH);
		NIMAJCCANDJ(1110028u, OGBBAMGONID);
	}

	protected override void FFCKIDCPOGO()
	{
		POKNMPLHGLK(1110030u, ODIDBIJOGAH);
		POKNMPLHGLK(1110028u, OGBBAMGONID);
	}

	private bool ODIDBIJOGAH(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 108)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void OJJAEOOHCKB()
	{
		GAOLAJPPONI();
		base.OJJAEOOHCKB();
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		MBLPKENIAKM(BJGCNJKPAGC);
		ABCMGGHAJAO = MNCGEGOLCPO.GetComponentInChildren<DirectionalImpulseTrigger>();
	}
}
