using CommonFrameWork;
using UnityEngine;

public class HKEHOBDNLCN
{
	private Transform OHMHKKGHKEC;

	private int BMJIDBKDPJA;

	private Material JFHODMIFPNM;

	private MaterialPropertyBlock LAOAOIJMHON;

	private Mesh GFODHDLNLKL;

	private bool BCBBIOBBHGA;

	private bool NMKJONDLDLP;

	private Color JANIHFBDKLH = Color.white;

	private float DAJCDMAMFBD;

	private float CMCOIPBLDAA;

	private float NAHFFDHLHIO;

	private float AFDEJEHFANJ;

	private float EKNPPADLKMG;

	public void CBHNBBGNINH(int INBEPFFJIJG, Color DEMILDDLMBN, bool DFOHHLDOJHC = false, bool JCKLKPMBLED = false)
	{
		DAJCDMAMFBD = 0f;
		BMJIDBKDPJA = INBEPFFJIJG;
		JANIHFBDKLH = DEMILDDLMBN;
		BCBBIOBBHGA = DFOHHLDOJHC;
		NMKJONDLDLP = JCKLKPMBLED;
		if (BCBBIOBBHGA)
		{
			BMJIDBKDPJA = 0;
		}
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (NMKJONDLDLP)
		{
			return;
		}
		DAJCDMAMFBD += PHLIBECGKMO;
		float num = 0f;
		float value = 1f;
		if (DAJCDMAMFBD < CMCOIPBLDAA)
		{
			float t = DAJCDMAMFBD / CMCOIPBLDAA;
			num = Mathf.Lerp(-0.3f, 0.5f, t);
			value = Mathf.Lerp(0f, 1f, t);
		}
		else if (DAJCDMAMFBD < CMCOIPBLDAA + NAHFFDHLHIO)
		{
			float t2 = (DAJCDMAMFBD - CMCOIPBLDAA) / NAHFFDHLHIO;
			num = Mathf.Lerp(0.5f, 0f, t2);
		}
		else if (DAJCDMAMFBD < CMCOIPBLDAA + NAHFFDHLHIO + AFDEJEHFANJ)
		{
			float t3 = (DAJCDMAMFBD - CMCOIPBLDAA - NAHFFDHLHIO) / AFDEJEHFANJ;
			num = Mathf.Lerp(0f, 0.6f, t3);
			value = 1f;
		}
		else
		{
			if (!(DAJCDMAMFBD < CMCOIPBLDAA + NAHFFDHLHIO + AFDEJEHFANJ + EKNPPADLKMG))
			{
				return;
			}
			float t4 = (DAJCDMAMFBD - CMCOIPBLDAA - NAHFFDHLHIO - AFDEJEHFANJ) / EKNPPADLKMG;
			num = Mathf.Lerp(0.6f, 1.2f, t4);
			value = Mathf.Lerp(1f, 0f, t4);
		}
		LAOAOIJMHON.SetInt("_MyInt", BMJIDBKDPJA);
		LAOAOIJMHON.SetFloat("_YOffset", num);
		LAOAOIJMHON.SetFloat("_Alpha", value);
		LAOAOIJMHON.SetInt("_Row", BCBBIOBBHGA ? 1 : 0);
		LAOAOIJMHON.SetColor("_Color", JANIHFBDKLH);
		Matrix4x4 localToWorldMatrix = OHMHKKGHKEC.localToWorldMatrix;
		Camera camera = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC()?.KCBDDPJCMNE() ?? null;
		Graphics.DrawMesh(GFODHDLNLKL, localToWorldMatrix, JFHODMIFPNM, OHMHKKGHKEC.gameObject.layer, camera, 0, LAOAOIJMHON);
	}

	public HKEHOBDNLCN(Transform LPGFNFEAEGM, float NGCKHCFHLDE, float EDEGBDBMKAA, float GIPJLOJIHIG, float GJCLCHBMLLA)
	{
		OHMHKKGHKEC = LPGFNFEAEGM;
		JFHODMIFPNM = LPGFNFEAEGM.GetComponent<MeshRenderer>().sharedMaterial;
		LAOAOIJMHON = new MaterialPropertyBlock();
		GFODHDLNLKL = LPGFNFEAEGM.GetComponent<MeshFilter>().sharedMesh;
		CMCOIPBLDAA = NGCKHCFHLDE;
		NAHFFDHLHIO = EDEGBDBMKAA;
		AFDEJEHFANJ = GIPJLOJIHIG;
		EKNPPADLKMG = GJCLCHBMLLA;
		LPGFNFEAEGM.GetComponent<MeshRenderer>().enabled = false;
	}
}
