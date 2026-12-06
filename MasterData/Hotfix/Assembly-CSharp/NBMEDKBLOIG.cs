using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class NBMEDKBLOIG : NBKMIBNNJHL
{
	private UniWebView FJGGLMCMLAE;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private ScreenOrientation EIFGIACONPE;

	private bool NLGMMIHGAII;

	private bool LBFDEGLNCBG;

	private bool AKDKBIKMKGI;

	private bool IHJEDEBHMHE;

	private void LCMNMODFOAK(UniWebView MMKEAGBGCBF, ScreenOrientation PLCFFDLGPCK)
	{
		FJGGLMCMLAE.Frame = new Rect(0f, 0f, Screen.width, Screen.height);
	}

	private void FCHHOANDHML()
	{
		LOACCADJNCH = PKJEHCFAHOC.transform.Find("BackGroud/Back").GetComponent<Button>();
		GMBMDAPHBCB = PKJEHCFAHOC.transform.Find("BackGroud/Forward").GetComponent<Button>();
		ELCMLGJGAFB = PKJEHCFAHOC.transform.Find("BackGroud/Close").GetComponent<Button>();
	}

	protected override void OHFINPJHGHO(string FMBBPDFFBOA)
	{
		if (PKJEHCFAHOC == null)
		{
			base.NPDMGKJOMDO();
		}
		LoggerHelper.Info(" MobileBrowser OnShow " + FMBBPDFFBOA + " ");
		FJGGLMCMLAE = PKJEHCFAHOC.GetComponentInChildren<UniWebView>();
		FJGGLMCMLAE.SetShowToolbar(show: false);
		EIFGIACONPE = Screen.orientation;
		NLGMMIHGAII = Screen.autorotateToLandscapeRight;
		LBFDEGLNCBG = Screen.autorotateToLandscapeLeft;
		AKDKBIKMKGI = Screen.autorotateToPortrait;
		IHJEDEBHMHE = Screen.autorotateToPortraitUpsideDown;
		Screen.orientation = ScreenOrientation.Portrait;
		Screen.autorotateToLandscapeRight = false;
		Screen.autorotateToLandscapeLeft = false;
		Screen.autorotateToPortrait = true;
		Screen.autorotateToPortraitUpsideDown = true;
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			if (Screen.orientation != ScreenOrientation.Portrait)
			{
				Screen.orientation = ScreenOrientation.Portrait;
			}
			if (Screen.autorotateToLandscapeRight)
			{
				Screen.autorotateToLandscapeRight = false;
			}
			if (Screen.autorotateToLandscapeLeft)
			{
				Screen.autorotateToLandscapeLeft = false;
			}
			if (!Screen.autorotateToPortrait)
			{
				Screen.autorotateToPortrait = true;
			}
			if (!Screen.autorotateToPortraitUpsideDown)
			{
				Screen.autorotateToPortraitUpsideDown = true;
			}
		}, null, -1);
		FCHHOANDHML();
		FJGGLMCMLAE.OnShouldClose += BCMJFLKBGDK;
		FJGGLMCMLAE.OnOrientationChanged += LCMNMODFOAK;
		PKJEHCFAHOC.SetActive(value: true);
		FJGGLMCMLAE.Load(FMBBPDFFBOA);
		FJGGLMCMLAE.Show();
	}

	public override void GCOIBHGFMOC()
	{
		_ = FJGGLMCMLAE != null;
		if (PKJEHCFAHOC != null)
		{
			Object.Destroy(PKJEHCFAHOC);
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		FJGGLMCMLAE = null;
		PKJEHCFAHOC = null;
	}

	private void DPGAJLEDMDB(UniWebView MMKEAGBGCBF, int JLMPDANDCFK, string FMBBPDFFBOA)
	{
		FJGGLMCMLAE.Show();
	}

	public override void LGAPNPIOIEO()
	{
		FJGGLMCMLAE.GoBack();
	}

	public override void ENGADFKMDHK()
	{
		if (!(FJGGLMCMLAE == null))
		{
			Singleton<FBMILMFLJFI>.Instance.BJAHNHPMBOO();
			FJGGLMCMLAE.OnPageFinished -= DPGAJLEDMDB;
			FJGGLMCMLAE.OnShouldClose -= BCMJFLKBGDK;
			FJGGLMCMLAE.Hide();
			GCOIBHGFMOC();
		}
	}

	private bool BCMJFLKBGDK(UniWebView MMKEAGBGCBF)
	{
		ENGADFKMDHK();
		return true;
	}

	public override void NPDMGKJOMDO()
	{
	}

	public override void FFLMKKFMPBH()
	{
		FJGGLMCMLAE.GoForward();
	}

	public NBMEDKBLOIG()
	{
		LDNNPJIOMPP = "Preload/MobileBrowserCanvas";
	}
}
