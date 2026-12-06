using CommonFrameWork;
using LogEngine;
using UnityEngine.SceneManagement;

public class KPIIEKMEMII : APHFKCMIALK
{
	public KPIIEKMEMII()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/> -1)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override float PCJJKIHNMGO()
	{
		return 1f;
	}

	protected override void EANFJGHKCNK()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		IMHOCDOPHBO kKOJCGCFJPP = OAFPJILGJFG.KKOJCGCFJPP;
		if (kKOJCGCFJPP == null)
		{
			LoggerHelper.Error("加载场景失败，没有找到BaseScene");
			HHJFKIFEALP();
			return;
		}
		if (Singleton<DAKEBNIBNDP>.Instance.GHOHIDDLGIB.Contains(kKOJCGCFJPP))
		{
			Singleton<DAKEBNIBNDP>.Instance.GHOHIDDLGIB.Remove(kKOJCGCFJPP);
		}
		if (OAFPJILGJFG.KGFGNHMJGBP == LoadSceneMode.Additive)
		{
			Singleton<DAKEBNIBNDP>.Instance.EEDOHLAAKJD.Add(kKOJCGCFJPP);
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB = kKOJCGCFJPP;
		}
		kKOJCGCFJPP?.MIBDKHBBEKM(OAFPJILGJFG.ILCBHCICCNI, OAFPJILGJFG.OEOEHHODOMN);
		HHJFKIFEALP();
	}
}
