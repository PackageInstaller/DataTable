using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public static class OFIPIPDNHML
{
	public static void PJBGPBFBANL(this GameObject LLJMDMEOLKJ, bool NMBFAHLNFFF, PIMBOIHDNAI DDMOBNCIEBJ, HNOIJIAPLAD PLIAKPIMEOB, bool JNFINIOCLBP = false)
	{
		bool flag = NMBFAHLNFFF && Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(DDMOBNCIEBJ, PLIAKPIMEOB);
		GFButton component = LLJMDMEOLKJ.GetComponent<GFButton>();
		if (component != null)
		{
			component.gameObject.SetActive(value: true);
			if (!flag)
			{
				ColorUtility.TryParseHtmlString("#696B6B", out var color);
				Image image = BJELBPNBMGF.HFDJAMHIMAA<Image>(LLJMDMEOLKJ.transform, "IconNor");
				if (image != null)
				{
					image.color = color;
				}
			}
			else
			{
				Color color2;
				if (JNFINIOCLBP)
				{
					ColorUtility.TryParseHtmlString("#f0af14", out color2);
				}
				else
				{
					ColorUtility.TryParseHtmlString("#DCDCDC", out color2);
				}
				Image image2 = BJELBPNBMGF.HFDJAMHIMAA<Image>(LLJMDMEOLKJ.transform, "IconNor");
				if (image2 != null)
				{
					image2.color = color2;
				}
			}
			component.EOIGBGCEDOG(flag);
		}
		else
		{
			LLJMDMEOLKJ.SetActive(flag);
		}
	}
}
