using UnityEngine;
using UnityEngine.UI;

public class SystemGuideHighlightUI : MonoBehaviour
{
	private RectTransform GDLEOKDBOJD;

	private Vector3[] FCALHPLEJPK = new Vector3[4];

	private Vector4 PLKCKJHPOLM;

	private float FAMOEBKFMIF;

	private float EIHNINPMFAJ;

	private Material JFHODMIFPNM;

	private float JGPHFKAFEGN;

	private float LMJOCDMFANP = 0.5f;

	private float AIOKGDLGFED = 1f;

	private Vector3 NIKCBBCFGGC;

	private Canvas NCJNIAKGDKG;

	private static Camera CHDILGJOOFN
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public static Vector2 JMNMBMPFMFL(Canvas JAOOCHFJHGJ, Vector3 OKEJNPGHLKM)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(JAOOCHFJHGJ.transform as RectTransform, OKEJNPGHLKM, CHDILGJOOFN, out var localPoint);
		return localPoint;
	}

	public void ABLPJMFFHMB(Vector2 MICLJJNHJEA, Vector2 OEKBDIEELED)
	{
		FAMOEBKFMIF = MICLJJNHJEA.x;
		EIHNINPMFAJ = MICLJJNHJEA.y;
		NCJNIAKGDKG = null;
		Vector4 value = new Vector4(OEKBDIEELED.x, OEKBDIEELED.y, 0f, 0f);
		JFHODMIFPNM = GetComponent<Image>().material;
		JFHODMIFPNM.SetVector("_Center", value);
		JFHODMIFPNM.SetFloat("_Width", FAMOEBKFMIF);
		JFHODMIFPNM.SetFloat("_Height", EIHNINPMFAJ);
		JFHODMIFPNM.SetInt("_IsOval", 1);
	}

	public void MLCBIPNBJLE(RectTransform GIANBBJADPH, Canvas JAOOCHFJHGJ)
	{
		GDLEOKDBOJD = GIANBBJADPH;
		NCJNIAKGDKG = null;
		GDLEOKDBOJD.GetWorldCorners(FCALHPLEJPK);
		float num = 2048f / (float)Screen.width;
		_ = 1152f / (float)Screen.height;
		FAMOEBKFMIF = Mathf.Abs(FCALHPLEJPK[0].x - FCALHPLEJPK[2].x) * num * AIOKGDLGFED;
		EIHNINPMFAJ = Mathf.Abs(FCALHPLEJPK[0].y - FCALHPLEJPK[1].y) * num * AIOKGDLGFED;
		float x = FCALHPLEJPK[0].x + (FCALHPLEJPK[3].x - FCALHPLEJPK[0].x) / 2f;
		float y = FCALHPLEJPK[0].y + (FCALHPLEJPK[1].y - FCALHPLEJPK[0].y) / 2f;
		Vector3 oKEJNPGHLKM = new Vector3(x, y, 0f);
		Vector2 vector = JMNMBMPFMFL(JAOOCHFJHGJ, oKEJNPGHLKM);
		Vector4 value = new Vector4(vector.x * AIOKGDLGFED, vector.y, 0f, 0f);
		JFHODMIFPNM = GetComponent<Image>().material;
		JFHODMIFPNM.SetVector("_Center", value);
		JFHODMIFPNM.SetFloat("_Width", FAMOEBKFMIF + 10f);
		JFHODMIFPNM.SetFloat("_Height", EIHNINPMFAJ + 10f);
		JFHODMIFPNM.SetInt("_IsOval", 0);
	}

	private void Update()
	{
		if (NCJNIAKGDKG != null)
		{
			Vector3 oKEJNPGHLKM = Vector3.zero;
			if (Camera.main != null)
			{
				oKEJNPGHLKM = Camera.main.WorldToScreenPoint(NIKCBBCFGGC);
			}
			Vector2 vector = JMNMBMPFMFL(NCJNIAKGDKG, oKEJNPGHLKM);
			Vector4 value = new Vector4(vector.x, vector.y, 0f, 0f);
			JFHODMIFPNM = GetComponent<Image>().material;
			JFHODMIFPNM.SetVector("_Center", value);
		}
	}

	public void MLCBIPNBJLE(Vector2 MICLJJNHJEA, Vector3 FIMLDNPMIAJ, Canvas JAOOCHFJHGJ)
	{
		FAMOEBKFMIF = MICLJJNHJEA.x;
		EIHNINPMFAJ = MICLJJNHJEA.y;
		NIKCBBCFGGC = FIMLDNPMIAJ;
		NCJNIAKGDKG = JAOOCHFJHGJ;
		Vector3 oKEJNPGHLKM = Vector3.zero;
		if (NKKIJGDCLGA.NKAPEHMHMDB != null)
		{
			oKEJNPGHLKM = NKKIJGDCLGA.NKAPEHMHMDB.WorldToScreenPoint(FIMLDNPMIAJ);
		}
		Vector2 vector = JMNMBMPFMFL(JAOOCHFJHGJ, oKEJNPGHLKM);
		Vector4 value = new Vector4(vector.x, vector.y, 0f, 0f);
		JFHODMIFPNM = GetComponent<Image>().material;
		JFHODMIFPNM.SetVector("_Center", value);
		JFHODMIFPNM.SetFloat("_Width", FAMOEBKFMIF + 10f);
		JFHODMIFPNM.SetFloat("_Height", EIHNINPMFAJ + 10f);
		JFHODMIFPNM.SetInt("_IsOval", 0);
		if (MICLJJNHJEA == Vector2.zero)
		{
			NCJNIAKGDKG = null;
		}
	}
}
