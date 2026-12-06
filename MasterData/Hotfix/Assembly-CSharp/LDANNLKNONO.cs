using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class LDANNLKNONO
{
	private uint GDLEOKDBOJD;

	private RectTransform POAPLGCFIOE;

	private RectTransform ONNOIJLMMJP;

	public void PKBKGFGNFBL(GKKMIAGNAHD OHOBGIGFMNL, uint AJECFPCBFLE)
	{
		GDLEOKDBOJD = OHOBGIGFMNL.IEELGIJIDAL;
		Text componentInChildren = POAPLGCFIOE.GetComponentInChildren<Text>(includeInactive: true);
		uint num = OHOBGIGFMNL.IEELGIJIDAL;
		componentInChildren.IADCEMBKBHK(num.ToString());
		ONNOIJLMMJP.GetComponentInChildren<Text>(includeInactive: true).IADCEMBKBHK(num.ToString());
		float hIBJHKBGELE = math.clamp(1f * (float)num / (float)AJECFPCBFLE, 0f, 1f);
		FBDPGDOINDK(POAPLGCFIOE, hIBJHKBGELE);
		FBDPGDOINDK(ONNOIJLMMJP, hIBJHKBGELE);
		AKFCGEMCBGP(JLDANEKNAAH: false);
	}

	public void HHKHLMHEOOK()
	{
		uint num = Singleton<HAICIEFCEOB>.Instance.NPHOPELMIEJ();
		AKFCGEMCBGP(num >= GDLEOKDBOJD);
	}

	public void AKFCGEMCBGP(bool JLDANEKNAAH)
	{
		POAPLGCFIOE.KJKHOEOBEPE(JLDANEKNAAH);
	}

	public LDANNLKNONO(Transform PFPEICDIOBH, Transform LJJEBOLBGPD)
	{
		POAPLGCFIOE = PFPEICDIOBH as RectTransform;
		ONNOIJLMMJP = LJJEBOLBGPD as RectTransform;
	}

	public void GCOIBHGFMOC()
	{
		if (POAPLGCFIOE != null)
		{
			Object.Destroy(POAPLGCFIOE.gameObject);
		}
		if (ONNOIJLMMJP != null)
		{
			Object.Destroy(ONNOIJLMMJP.gameObject);
		}
	}

	public void FBDPGDOINDK(RectTransform APGDOBGPBLP, float HIBJHKBGELE)
	{
		if (APGDOBGPBLP != null)
		{
			float width = APGDOBGPBLP.parent.GetComponent<RectTransform>().rect.width;
			APGDOBGPBLP.anchoredPosition = new Vector2(HIBJHKBGELE * width, APGDOBGPBLP.anchoredPosition.y);
			APGDOBGPBLP.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}
}
