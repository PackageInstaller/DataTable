using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class OCNDOMDADKD
{
	private string JAICMILLMCH;

	private int GEHBLKAIGIP;

	private AnimationClip MDCKHKDBPII;

	public string BELCOBHJFPH => JAICMILLMCH;

	public int BAKDNICPCLE => GEHBLKAIGIP;

	public AnimationClip HINODIFINBO => MDCKHKDBPII;

	public void NALMLFBHNBK()
	{
		GEHBLKAIGIP--;
	}

	public void EBKBEDDCAIG(string AIAFJJENNMK, AnimationClip OGJBIGNIFEL)
	{
		JAICMILLMCH = AIAFJJENNMK;
		MDCKHKDBPII = OGJBIGNIFEL;
		GEHBLKAIGIP = 0;
		if (MDCKHKDBPII == null)
		{
			LoggerHelper.Error("SkillAnimation.AsyncInit error, assetPath = " + JAICMILLMCH);
		}
	}

	public void LPGHBBNLIFA(string AIAFJJENNMK)
	{
		JAICMILLMCH = AIAFJJENNMK;
		MDCKHKDBPII = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(AIAFJJENNMK);
		GEHBLKAIGIP = 0;
		if (MDCKHKDBPII == null)
		{
			LoggerHelper.Error("SkillAnimation.Init error, assetPath = " + JAICMILLMCH);
		}
	}

	public OCNDOMDADKD()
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

	public void KIOMHMGBHLJ()
	{
		GEHBLKAIGIP++;
	}

	public void GCOIBHGFMOC()
	{
		if (MDCKHKDBPII != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MDCKHKDBPII);
			MDCKHKDBPII = null;
		}
		JAICMILLMCH = null;
		GEHBLKAIGIP = 0;
	}
}
