using System;
using UnityEngine;

public abstract class EDGEICKCMLA : FPFDELFLLNI
{
	public Component KKGEHCPMFDC;

	protected void EKPONHFMPAI(string LOFOELMBDBM, Material[] BENLCAGKOJI, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(LOFOELMBDBM);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("Size", GUILayout.Width(KNJKPHONAIA - 20));
		GUILayout.TextField(BENLCAGKOJI.Length.ToString(), EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		for (int i = 0; i < BENLCAGKOJI.Length; i++)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(20f);
			GUILayout.Label($"Element {i}", GUILayout.Width(KNJKPHONAIA - 20));
			GUILayout.TextField((BENLCAGKOJI[i] != null) ? BENLCAGKOJI[i].name : "<None>", EGDBNFCGDDA);
			GUILayout.EndHorizontal();
		}
	}

	protected uint CGDIDHIPMMN(string LOFOELMBDBM, uint IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		string text = IMBDBDFDNLH.ToString();
		string text2 = GUILayout.TextField(text, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		if (text2 != text)
		{
			if (uint.TryParse(text2, out var result))
			{
				return result;
			}
			return IMBDBDFDNLH;
		}
		return IMBDBDFDNLH;
	}

	protected Vector3 BKANKAOPEDN(string LOFOELMBDBM, Vector3 IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		string text = IMBDBDFDNLH.x.ToString();
		string text2 = IMBDBDFDNLH.y.ToString();
		string text3 = IMBDBDFDNLH.z.ToString();
		string text4 = GUILayout.TextField(text, EGDBNFCGDDA);
		string text5 = GUILayout.TextField(text2, EGDBNFCGDDA);
		string text6 = GUILayout.TextField(text3, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		if (!string.Equals(text4, text) || !string.Equals(text5, text2) || !string.Equals(text6, text3))
		{
			if (float.TryParse(text4, out var result) && float.TryParse(text5, out var result2) && float.TryParse(text6, out var result3))
			{
				IMBDBDFDNLH.Set(result, result2, result3);
				return IMBDBDFDNLH;
			}
			return IMBDBDFDNLH;
		}
		return IMBDBDFDNLH;
	}

	protected int AOAMDNMCKCN(string LOFOELMBDBM, int IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		string text = IMBDBDFDNLH.ToString();
		string text2 = GUILayout.TextField(text, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		if (text2 != text)
		{
			if (int.TryParse(text2, out var result))
			{
				return result;
			}
			return IMBDBDFDNLH;
		}
		return IMBDBDFDNLH;
	}

	protected float BHOMPMLGPDC(string LOFOELMBDBM, float IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		string text = IMBDBDFDNLH.ToString();
		string text2 = GUILayout.TextField(text, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		if (text2 != text)
		{
			if (float.TryParse(text2, out var result))
			{
				return result;
			}
			return IMBDBDFDNLH;
		}
		return IMBDBDFDNLH;
	}

	public virtual void GGMBBFPLMHH()
	{
		KKGEHCPMFDC = null;
	}

	protected Enum DEMOGKPOMHH(string LOFOELMBDBM, Enum IMBDBDFDNLH, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUI.contentColor = Color.white;
		GUILayout.BeginHorizontal();
		GUILayout.Label(LOFOELMBDBM);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Space(20f);
		foreach (Enum value in Enum.GetValues(IMBDBDFDNLH.GetType()))
		{
			if (GUILayout.Toggle(IMBDBDFDNLH.Equals(value), value.ToString(), EGDBNFCGDDA))
			{
				IMBDBDFDNLH = value;
			}
		}
		GUILayout.EndHorizontal();
		return IMBDBDFDNLH;
	}

	protected Vector3 CAGHHNJAFCB(string LOFOELMBDBM, Vector2 IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		string text = IMBDBDFDNLH.x.ToString();
		string text2 = IMBDBDFDNLH.y.ToString();
		string text3 = GUILayout.TextField(text, EGDBNFCGDDA);
		string text4 = GUILayout.TextField(text2, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		if (!string.Equals(text3, text) || !string.Equals(text4, text2))
		{
			if (float.TryParse(text3, out var result) && float.TryParse(text4, out var result2))
			{
				IMBDBDFDNLH.Set(result, result2);
				return IMBDBDFDNLH;
			}
			return IMBDBDFDNLH;
		}
		return IMBDBDFDNLH;
	}

	protected void FOBAMACEKJC(string LOFOELMBDBM, UnityEngine.Object IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		GUILayout.TextField((IMBDBDFDNLH != null) ? IMBDBDFDNLH.name : "<None>", EGDBNFCGDDA);
		GUILayout.EndHorizontal();
	}

	public abstract void BEGKLNCAFOL();

	protected void DOLDBKNDMDD(string LOFOELMBDBM, string IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		GUILayout.TextField(IMBDBDFDNLH, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
	}

	protected EDGEICKCMLA()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected bool OMAAGMEDBMF(string LOFOELMBDBM, bool IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = (IMBDBDFDNLH ? Color.cyan : Color.white);
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		bool result = GUILayout.Toggle(IMBDBDFDNLH, "", EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		return result;
	}

	protected string NCEMBHFFKDC(string LOFOELMBDBM, string IMBDBDFDNLH, int KNJKPHONAIA = 120, params GUILayoutOption[] EGDBNFCGDDA)
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(LOFOELMBDBM, GUILayout.Width(KNJKPHONAIA));
		string text = GUILayout.TextField(IMBDBDFDNLH, EGDBNFCGDDA);
		GUILayout.EndHorizontal();
		if (text != IMBDBDFDNLH)
		{
			return text;
		}
		return IMBDBDFDNLH;
	}

	public abstract void KEINKKPOJNL();
}
