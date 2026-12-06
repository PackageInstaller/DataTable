using UnityEngine;

public static class PPILBLCNAHC
{
	public static NAIDOPICDKM JLDEADOIBLM(Vector3 JOCLPKEJGPM, Vector3 CNAEFEOPFPD, EHCEJDNIGNI KAAFGNGLFGL, float GMLNMKJCLGK, float PHLIBECGKMO, ref float AKAPPCONNKL)
	{
		float num = Mathf.Max(0f, PHLIBECGKMO);
		float num2 = Mathf.Max(0f, GMLNMKJCLGK) * num;
		Vector3 oPADFCOKLIM;
		if (KAAFGNGLFGL == EHCEJDNIGNI.DropLink)
		{
			Vector3 vector = CNAEFEOPFPD - JOCLPKEJGPM;
			vector.y = 0f;
			oPADFCOKLIM = JOCLPKEJGPM + vector.normalized * Mathf.Min(vector.magnitude, num2);
			AKAPPCONNKL -= 19.81f * num;
			oPADFCOKLIM.y = Mathf.Max(CNAEFEOPFPD.y, JOCLPKEJGPM.y + AKAPPCONNKL * num);
		}
		else
		{
			oPADFCOKLIM = Vector3.MoveTowards(JOCLPKEJGPM, CNAEFEOPFPD, num2);
		}
		return new NAIDOPICDKM(JOCLPKEJGPM, oPADFCOKLIM, CNAEFEOPFPD);
	}
}
