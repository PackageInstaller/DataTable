using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NCEEKHKAMOD
{
	private const float OGAPOIOFJFN = 25f;

	private const float FKHMIANAADN = 300f;

	private const float DIEJOFJGAJC = 700f;

	private static readonly Vector3[] MHNGNGJJGNL = new Vector3[4];

	private readonly List<CGPCAGADJHC> GLMBDFKPCNB = new List<CGPCAGADJHC>();

	private Vector2 ICDMOBECEHK;

	private Camera EKOJJLALHPL;

	private bool IFAMGDOKHMJ;

	public void HODPFDFFGMB()
	{
		CJBPNINOEHI();
		GLMBDFKPCNB.Clear();
	}

	public void ANGCMEMJBKO(bool GJNDCOKIPLN)
	{
		IFAMGDOKHMJ = GJNDCOKIPLN;
		if (!IFAMGDOKHMJ)
		{
			CJBPNINOEHI();
		}
	}

	public void Update()
	{
		if (!IFAMGDOKHMJ)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < GLMBDFKPCNB.Count; i++)
		{
			CGPCAGADJHC cGPCAGADJHC = GLMBDFKPCNB.get_Item(i);
			if (cGPCAGADJHC != null)
			{
				float ILCNIJGKBGA2;
				if (MMJPNOAHOMD(cGPCAGADJHC.DLFEICJBLEO(), 1f, out var ILCNIJGKBGA))
				{
					flag |= cGPCAGADJHC.ILOBBLFCHLC(1f, ILCNIJGKBGA);
				}
				else if (MMJPNOAHOMD(cGPCAGADJHC.FFJHBFLDLOD(), -1f, out ILCNIJGKBGA2))
				{
					flag |= cGPCAGADJHC.ILOBBLFCHLC(-1f, ILCNIJGKBGA2);
				}
				else
				{
					cGPCAGADJHC.DIDPOCALJDD();
				}
			}
		}
		if (!flag)
		{
			CJBPNINOEHI();
		}
	}

	internal static float BNKKMLIHEDO(ScrollRect DGDEAALIDFK, float ILCNIJGKBGA)
	{
		if (DGDEAALIDFK == null || DGDEAALIDFK.content == null)
		{
			return 0f;
		}
		RectTransform rectTransform = ((DGDEAALIDFK.viewport != null) ? DGDEAALIDFK.viewport : (DGDEAALIDFK.transform as RectTransform));
		if (rectTransform == null)
		{
			return 0f;
		}
		DGDEAALIDFK.content.GetWorldCorners(MHNGNGJJGNL);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < MHNGNGJJGNL.Length; i++)
		{
			float y = rectTransform.InverseTransformPoint(MHNGNGJJGNL[i]).y;
			num = Mathf.Min(num, y);
			num2 = Mathf.Max(num2, y);
		}
		float num3 = num2 - num - rectTransform.rect.height;
		if (!(num3 > 0f))
		{
			return 0f;
		}
		return ILCNIJGKBGA / num3;
	}

	public void MMHLNBCNOFI(CGPCAGADJHC IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && !GLMBDFKPCNB.Contains(IEELGIJIDAL))
		{
			GLMBDFKPCNB.Add(IEELGIJIDAL);
		}
	}

	private void CJBPNINOEHI()
	{
		for (int i = 0; i < GLMBDFKPCNB.Count; i++)
		{
			GLMBDFKPCNB.get_Item(i)?.DIDPOCALJDD();
		}
	}

	public void JFJANACKJJK(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		ICDMOBECEHK = HOCCILHDMBC;
		EKOJJLALHPL = PKONBMECNDM;
	}

	private bool MMJPNOAHOMD(RectTransform AJCPPGBMDJO, float MAFGBGEHLBJ, out float ILCNIJGKBGA)
	{
		ILCNIJGKBGA = 0f;
		if (AJCPPGBMDJO == null || !AJCPPGBMDJO.gameObject.activeInHierarchy || !RectTransformUtility.ScreenPointToLocalPointInRectangle(AJCPPGBMDJO, ICDMOBECEHK, EKOJJLALHPL, out var localPoint))
		{
			return false;
		}
		Rect rect = AJCPPGBMDJO.rect;
		float num = localPoint.y - rect.center.y;
		if (localPoint.x < rect.xMin || localPoint.x > rect.xMax || Mathf.Abs(num) > 25f)
		{
			return false;
		}
		float t = Mathf.InverseLerp(-25f, 25f, num * MAFGBGEHLBJ);
		ILCNIJGKBGA = Mathf.Lerp(300f, 700f, t) * Time.unscaledDeltaTime;
		return true;
	}
}
