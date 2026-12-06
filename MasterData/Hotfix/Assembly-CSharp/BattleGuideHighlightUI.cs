using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class BattleGuideHighlightUI : MonoBehaviour
{
	[SerializeField]
	private float _widthPlus = 15f;

	[SerializeField]
	private float _heightPlus = 15f;

	private RectTransform GDLEOKDBOJD;

	private Vector3[] FCALHPLEJPK = new Vector3[4];

	private Vector4 PLKCKJHPOLM;

	private float FAMOEBKFMIF;

	private float EIHNINPMFAJ;

	private Material JFHODMIFPNM;

	private float JGPHFKAFEGN;

	private float LMJOCDMFANP = 0.5f;

	private float AIOKGDLGFED = 1f;

	private static Camera LBIENJNLDJC;

	private Vector3 NIKCBBCFGGC;

	private Canvas NCJNIAKGDKG;

	private static readonly int KLCPEBDGJAM = Shader.PropertyToID("_Height");

	private static readonly int FGCMPAFPBJP = Shader.PropertyToID("_Width");

	private static readonly int OEKBDIEELED = Shader.PropertyToID("_Center");

	private static readonly int ICKOJMODBKF = Shader.PropertyToID("_IsOval");

	private static Camera CHDILGJOOFN
	{
		get
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE3*/;
		}
	}

	private void Update()
	{
		if (NCJNIAKGDKG != null)
		{
			Vector3 vector = Vector3.zero;
			if (NKKIJGDCLGA.NKAPEHMHMDB != null)
			{
				vector = NKKIJGDCLGA.NKAPEHMHMDB.WorldToScreenPoint(NIKCBBCFGGC);
			}
			Vector2 vector2 = IGKFMPDFACE(NCJNIAKGDKG, vector);
			Vector4 value = new Vector4(vector2.x, vector2.y, 0f, 0f);
			JFHODMIFPNM.SetVector(OEKBDIEELED, value);
		}
	}

	public static Vector2 IGKFMPDFACE(Canvas JAOOCHFJHGJ, Vector2 HOCCILHDMBC)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(JAOOCHFJHGJ.transform as RectTransform, HOCCILHDMBC, CHDILGJOOFN, out var localPoint);
		return localPoint;
	}

	public void MLCBIPNBJLE(Vector2 MICLJJNHJEA, Vector3 FIMLDNPMIAJ, Canvas JAOOCHFJHGJ)
	{
		FAMOEBKFMIF = MICLJJNHJEA.x;
		EIHNINPMFAJ = MICLJJNHJEA.y;
		NIKCBBCFGGC = FIMLDNPMIAJ;
		NCJNIAKGDKG = JAOOCHFJHGJ;
		Vector3 vector = Vector3.zero;
		if (NKKIJGDCLGA.NKAPEHMHMDB != null)
		{
			vector = NKKIJGDCLGA.NKAPEHMHMDB.WorldToScreenPoint(FIMLDNPMIAJ);
		}
		Vector2 vector2 = IGKFMPDFACE(JAOOCHFJHGJ, vector);
		Vector4 value = new Vector4(vector2.x, vector2.y, 0f, 0f);
		JFHODMIFPNM.SetVector(OEKBDIEELED, value);
		JFHODMIFPNM.SetFloat(FGCMPAFPBJP, FAMOEBKFMIF + _widthPlus);
		JFHODMIFPNM.SetFloat(KLCPEBDGJAM, EIHNINPMFAJ + _heightPlus);
		JFHODMIFPNM.SetInt(ICKOJMODBKF, 0);
		if (MICLJJNHJEA == Vector2.zero)
		{
			NCJNIAKGDKG = null;
		}
		gameObject.SetActive(value: true);
	}

	public void ABLPJMFFHMB(Vector2 MICLJJNHJEA, Vector2 OEKBDIEELED)
	{
		FAMOEBKFMIF = MICLJJNHJEA.x;
		EIHNINPMFAJ = MICLJJNHJEA.y;
		NCJNIAKGDKG = null;
		Vector4 value = new Vector4(OEKBDIEELED.x, OEKBDIEELED.y, 0f, 0f);
		JFHODMIFPNM.SetVector(BattleGuideHighlightUI.OEKBDIEELED, value);
		JFHODMIFPNM.SetFloat(FGCMPAFPBJP, FAMOEBKFMIF);
		JFHODMIFPNM.SetFloat(KLCPEBDGJAM, EIHNINPMFAJ);
		JFHODMIFPNM.SetInt(ICKOJMODBKF, 1);
		gameObject.SetActive(value: true);
	}

	private void Awake()
	{
		JFHODMIFPNM = GetComponent<Image>().material;
	}

	public unsafe void NIJCKENBIHJ()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void MLCBIPNBJLE(RectTransform GIANBBJADPH, Canvas JAOOCHFJHGJ)
	{
		GDLEOKDBOJD = GIANBBJADPH;
		NCJNIAKGDKG = null;
		GDLEOKDBOJD.GetWorldCorners(FCALHPLEJPK);
		float x = FCALHPLEJPK[0].x + (FCALHPLEJPK[3].x - FCALHPLEJPK[0].x) / 2f;
		float y = FCALHPLEJPK[0].y + (FCALHPLEJPK[1].y - FCALHPLEJPK[0].y) / 2f;
		float z = FCALHPLEJPK[0].z;
		Vector3 vector = CHDILGJOOFN.WorldToScreenPoint(new Vector3(x, y, z));
		Vector2 vector2 = IGKFMPDFACE(JAOOCHFJHGJ, vector);
		Vector4 value = new Vector4(vector2.x * AIOKGDLGFED, vector2.y, 0f, 0f);
		Rect rect = GDLEOKDBOJD.rect;
		List<Vector2> list = new List<Vector2>();
		Canvas canvas = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).NJGOAIEBIIC();
		RectTransform rectTransform = GDLEOKDBOJD;
		while ((bool)rectTransform && !(rectTransform == canvas.transform))
		{
			Vector3 localScale = rectTransform.localScale;
			if (localScale != Vector3.one)
			{
				list.Add(localScale);
			}
			rectTransform = rectTransform.parent as RectTransform;
		}
		foreach (Vector2 item in list)
		{
			rect.width *= item.x;
			rect.height *= item.y;
		}
		FAMOEBKFMIF = rect.width * AIOKGDLGFED + _widthPlus;
		EIHNINPMFAJ = rect.height * AIOKGDLGFED + _heightPlus;
		JFHODMIFPNM.SetVector(OEKBDIEELED, value);
		JFHODMIFPNM.SetFloat(FGCMPAFPBJP, FAMOEBKFMIF);
		JFHODMIFPNM.SetFloat(KLCPEBDGJAM, EIHNINPMFAJ);
		JFHODMIFPNM.SetInt(ICKOJMODBKF, 0);
		gameObject.SetActive(value: true);
	}
}
