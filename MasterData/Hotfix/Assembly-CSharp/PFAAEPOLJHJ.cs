using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public class PFAAEPOLJHJ : APHFKCMIALK
{
	private float DEPDCJCCLGP;

	protected override void HPEMFOAJBLD()
	{
		DEPDCJCCLGP = 0f;
		PBECOLMKADA();
		if (OAFPJILGJFG.ILCBHCICCNI == OPAIOHOAACK.Login && ResUpdateConfig.Instance.MBFBHEIKDCF)
		{
			Addressables.LoadSceneAsync(OAFPJILGJFG.BMPEMEFFIAJ.JFALKJFCCDE).WaitForCompletion();
			if (SceneManager.sceneCount > 0)
			{
				OAFPJILGJFG.OEOEHHODOMN.DFEGCAIJOBG = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
			}
			HHJFKIFEALP();
			return;
		}
		if (string.IsNullOrEmpty(OAFPJILGJFG.OEOEHHODOMN.NKLOIHCAJOG))
		{
			LoggerHelper.Info($"场景：{OAFPJILGJFG.ILCBHCICCNI} 不需要加载场景资源");
			HHJFKIFEALP();
			return;
		}
		Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(OAFPJILGJFG.OEOEHHODOMN.NKLOIHCAJOG, OAFPJILGJFG.KGFGNHMJGBP, null, HPMOICIAOIP, (object BPHHALPPCME) =>
		{
			if (SceneManager.sceneCount > 0)
			{
				OAFPJILGJFG.OEOEHHODOMN.DFEGCAIJOBG = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
			}
			HHJFKIFEALP();
		});
	}

	protected override void EANFJGHKCNK()
	{
	}

	[CompilerGenerated]
	private void GFBEGPMHGIO(object BPHHALPPCME)
	{
		if (SceneManager.sceneCount > 0)
		{
			OAFPJILGJFG.OEOEHHODOMN.DFEGCAIJOBG = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
		}
		HHJFKIFEALP();
	}

	public PFAAEPOLJHJ()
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
		return DEPDCJCCLGP;
	}

	private void PBECOLMKADA()
	{
	}

	private void HPMOICIAOIP(float CJKIMHCCNEJ)
	{
		DEPDCJCCLGP = CJKIMHCCNEJ;
	}
}
