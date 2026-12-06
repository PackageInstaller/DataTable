using UnityEngine;

public class ADANOECPGGI : CPCJKNDFFEM
{
	protected override void FKFMNOOCBCL()
	{
		Vector3 vector = GFKBKBMMPCO.GLIINMBDFHA.EMIPJPODKKC - JOPHHGNACBO.BMPKMJAHGJB;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		if (GFKBKBMMPCO.GLIINMBDFHA.MOBOMJOGPIK.FLCALEBFJAH || magnitude < 0.25f)
		{
			base.FKFMNOOCBCL();
			return;
		}
		string cNFABFCBMFH = EGKLCIMIGDP.NCKJMBBKBOL.IdleToHCLong.ToString();
		float hCMatchStartNormalizedTime = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KHEOJPKDDPJ.HCMatchStartNormalizedTime;
		float hCMatchEndNormalizedTime = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.KHEOJPKDDPJ.HCMatchEndNormalizedTime;
		IKHAPCFFJFC(DLMPJEBIAAM(cNFABFCBMFH, 200, GFKBKBMMPCO.GLIINMBDFHA.EMIPJPODKKC, GFKBKBMMPCO.GLIINMBDFHA.PGBPKIDOLAC, hCMatchStartNormalizedTime, hCMatchEndNormalizedTime, "IdleToCoverIdleLong"), ABNJEPNAJDH: true);
	}
}
