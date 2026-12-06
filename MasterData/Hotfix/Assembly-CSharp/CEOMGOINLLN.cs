using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public sealed class CEOMGOINLLN : AKKFPAFPIJA
{
	private ScrollListChild IABBAMELMLF;

	private RectTransform KOIIMDCEJHB;

	private Canvas NCJNIAKGDKG;

	private readonly Vector3[] PNNBPCINBLB = new Vector3[4];

	private readonly List<MDNDBNCCKJK> LMONCBPPNJA = new List<MDNDBNCCKJK>(2);

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_TrackRoot", out IABBAMELMLF);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_TrackEllipse", out KOIIMDCEJHB);
		NCJNIAKGDKG = ((KOIIMDCEJHB != null) ? KOIIMDCEJHB.GetComponentInParent<Canvas>() : null);
	}

	public void NFLKPGBCBDO()
	{
		LMONCBPPNJA.Clear();
		IABBAMELMLF?.PNIJEOPHBEE();
	}

	public bool PCKMCJLMHKO(out Rect DFADCJIPDON)
	{
		DFADCJIPDON = default;
		if (KOIIMDCEJHB == null || KOIIMDCEJHB.rect.width <= 0f || KOIIMDCEJHB.rect.height <= 0f)
		{
			return false;
		}
		Camera cam = ((NCJNIAKGDKG != null && NCJNIAKGDKG.renderMode != RenderMode.ScreenSpaceOverlay) ? NCJNIAKGDKG.worldCamera : null);
		KOIIMDCEJHB.GetWorldCorners(PNNBPCINBLB);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(cam, PNNBPCINBLB[0]);
		Vector2 lhs = vector;
		for (int i = 1; i < PNNBPCINBLB.Length; i++)
		{
			Vector2 rhs = RectTransformUtility.WorldToScreenPoint(cam, PNNBPCINBLB[i]);
			vector = Vector2.Min(vector, rhs);
			lhs = Vector2.Max(lhs, rhs);
		}
		DFADCJIPDON = Rect.MinMaxRect(vector.x, vector.y, lhs.x, lhs.y);
		return LAIALHFPFPL.CHPBIOOMMEJ(DFADCJIPDON);
	}

	public MDNDBNCCKJK PLEEMAFJOIC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			return null;
		}
		if (IABBAMELMLF == null)
		{
			Debug.LogError("[MapMarkerHud] TrackRoot ScrollListChild binding is missing.");
			return null;
		}
		while (LMONCBPPNJA.Count <= JFDBEBMJNEE)
		{
			Transform transform = IABBAMELMLF.JBJILGPFMHJ();
			if (transform == null)
			{
				return null;
			}
			LMONCBPPNJA.Add(new MDNDBNCCKJK(transform, IABBAMELMLF.transform as RectTransform));
		}
		return LMONCBPPNJA.get_Item(JFDBEBMJNEE);
	}
}
