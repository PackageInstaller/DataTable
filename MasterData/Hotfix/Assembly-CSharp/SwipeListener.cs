using UnityEngine;

public class SwipeListener : MonoBehaviour
{
	private Vector2 MHMFCEGKIHD;

	private Vector2 KFHONDBICGA;

	private float KHONDFFLPOG = 10f;

	public CMOEKEFNNPN onSwipe;

	public CMOEKEFNNPN onSwipeBegin;

	public CMOEKEFNNPN onSwipeEnd;

	public CMOEKEFNNPN onZoom;

	private Vector2 GHGOCEPEKPG;

	private Vector2 PLHJDPAKJAG;

	private bool FCFCENICJHP = true;

	private float OKKMLFEDKMJ()
	{
		return Mathf.Abs(MHMFCEGKIHD.y - KFHONDBICGA.y);
	}

	private void FHAGCBPMEJD(float LNMBPJHDCHD)
	{
		ECEBDOJDEGO dCBLIOBDGII = new ECEBDOJDEGO
		{
			NLNIOFKGBOH = OJBJGLOIHOJ.Right
		};
		LNMBPJHDCHD *= 200f;
		dCBLIOBDGII.BNPMADONBLI = new Vector2(LNMBPJHDCHD, 0f);
		if (onZoom != null)
		{
			onZoom(dCBLIOBDGII);
		}
	}

	public static SwipeListener GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		SwipeListener swipeListener = PJIBLJBPEAO.GetComponent<SwipeListener>();
		if (swipeListener == null)
		{
			swipeListener = PJIBLJBPEAO.AddComponent<SwipeListener>();
		}
		return swipeListener;
	}

	public void IAEEDHMDEOJ(float IMBDBDFDNLH)
	{
		KHONDFFLPOG = IMBDBDFDNLH;
	}

	private void CEGDMPCMEGM(Vector2 IFGBNJHLALG, Vector2 PDGHBPFFIJB)
	{
		ECEBDOJDEGO dCBLIOBDGII = new ECEBDOJDEGO
		{
			NLNIOFKGBOH = OJBJGLOIHOJ.Right
		};
		float num = Vector3.Distance(IFGBNJHLALG, PDGHBPFFIJB);
		float num2 = Vector3.Distance(GHGOCEPEKPG, PLHJDPAKJAG);
		if (num2 != 0f)
		{
			float x = (num - num2) / 7f;
			dCBLIOBDGII.BNPMADONBLI = new Vector2(x, 0f);
			if (onZoom != null)
			{
				onZoom(dCBLIOBDGII);
			}
		}
	}

	private void CFPOPFLCODM()
	{
		ECEBDOJDEGO dCBLIOBDGII = new ECEBDOJDEGO
		{
			NLNIOFKGBOH = OJBJGLOIHOJ.Right,
			PKILCFJLIDB = MHMFCEGKIHD,
			BNPMADONBLI = KFHONDBICGA
		};
		if (onSwipeBegin != null)
		{
			onSwipeBegin(dCBLIOBDGII);
		}
	}

	private void OJJMNEKHJOG()
	{
		if (DMMNIFJHNKO())
		{
			if (NIEHMIHBGNA())
			{
				OJBJGLOIHOJ mAFGBGEHLBJ = ((!(MHMFCEGKIHD.y - KFHONDBICGA.y > 0f)) ? OJBJGLOIHOJ.Down : OJBJGLOIHOJ.Up);
				PENHONGHBEO(mAFGBGEHLBJ);
			}
			else
			{
				OJBJGLOIHOJ mAFGBGEHLBJ2 = ((MHMFCEGKIHD.x - KFHONDBICGA.x > 0f) ? OJBJGLOIHOJ.Right : OJBJGLOIHOJ.Left);
				PENHONGHBEO(mAFGBGEHLBJ2);
			}
			KFHONDBICGA = MHMFCEGKIHD;
		}
	}

	private bool DMMNIFJHNKO()
	{
		if (!(OKKMLFEDKMJ() > KHONDFFLPOG))
		{
			return BBJGKCENIAB() > KHONDFFLPOG;
		}
		return true;
	}

	private void IPGHDLABBEB()
	{
		ECEBDOJDEGO dCBLIOBDGII = new ECEBDOJDEGO
		{
			NLNIOFKGBOH = OJBJGLOIHOJ.Right,
			PKILCFJLIDB = MHMFCEGKIHD,
			BNPMADONBLI = KFHONDBICGA
		};
		if (onSwipeEnd != null)
		{
			onSwipeEnd(dCBLIOBDGII);
		}
	}

	private void Update()
	{
		if (GFInput.touchCount == 1)
		{
			if (!FCFCENICJHP && GFInput.GetTouch(0).phase != TouchPhase.Began)
			{
				GHGOCEPEKPG = Vector2.zero;
				PLHJDPAKJAG = Vector2.zero;
				return;
			}
			if (GFInput.GetTouch(0).phase == TouchPhase.Began)
			{
				KFHONDBICGA = GFInput.GetTouch(0).position;
				MHMFCEGKIHD = GFInput.GetTouch(0).position;
				CFPOPFLCODM();
			}
			if (GFInput.GetTouch(0).phase == TouchPhase.Moved)
			{
				MHMFCEGKIHD = GFInput.GetTouch(0).position;
				OJJMNEKHJOG();
			}
			if (GFInput.GetTouch(0).phase == TouchPhase.Ended)
			{
				KFHONDBICGA = GFInput.GetTouch(0).position;
				IPGHDLABBEB();
			}
			FCFCENICJHP = true;
			GHGOCEPEKPG = Vector2.zero;
			PLHJDPAKJAG = Vector2.zero;
		}
		else if (GFInput.touches.Length == 2)
		{
			if (FCFCENICJHP)
			{
				GHGOCEPEKPG = GFInput.GetTouch(0).position;
				PLHJDPAKJAG = GFInput.GetTouch(1).position;
				FCFCENICJHP = false;
			}
			else if (GFInput.GetTouch(0).phase == TouchPhase.Moved || GFInput.GetTouch(1).phase == TouchPhase.Moved)
			{
				CEGDMPCMEGM(GFInput.GetTouch(0).position, GFInput.GetTouch(1).position);
				GHGOCEPEKPG = GFInput.GetTouch(0).position;
				PLHJDPAKJAG = GFInput.GetTouch(1).position;
			}
		}
		else
		{
			FCFCENICJHP = true;
			GHGOCEPEKPG = Vector2.zero;
			PLHJDPAKJAG = Vector2.zero;
		}
	}

	public static Rect GNDHECFBNNL(RectTransform PPJGFEAOAKE)
	{
		Vector2 size = PPJGFEAOAKE.rect.size;
		return new Rect(new Vector2(PPJGFEAOAKE.position.x - size.x * 0.5f, 0f), size);
	}

	private void PENHONGHBEO(OJBJGLOIHOJ MAFGBGEHLBJ)
	{
		ECEBDOJDEGO dCBLIOBDGII = new ECEBDOJDEGO
		{
			NLNIOFKGBOH = MAFGBGEHLBJ,
			PKILCFJLIDB = MHMFCEGKIHD,
			BNPMADONBLI = KFHONDBICGA
		};
		if (onSwipe != null)
		{
			onSwipe(dCBLIOBDGII);
		}
	}

	public static bool GEDAADDOCJB(RectTransform PPJGFEAOAKE, Vector2 PLBJLNMMDCI)
	{
		if (GNDHECFBNNL(PPJGFEAOAKE).Contains(PLBJLNMMDCI))
		{
			return true;
		}
		return false;
	}

	private float BBJGKCENIAB()
	{
		return Mathf.Abs(MHMFCEGKIHD.x - KFHONDBICGA.x);
	}

	private bool NIEHMIHBGNA()
	{
		return OKKMLFEDKMJ() > BBJGKCENIAB();
	}
}
