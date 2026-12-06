using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using ZenFulcrum.EmbeddedBrowser;

public class BAAJAHGEGEH : NBKMIBNNJHL
{
	private Browser OOPBKOINELO;

	public override void NPDMGKJOMDO()
	{
		if (PKJEHCFAHOC != null)
		{
			return;
		}
		if (!BrowserNative.NativeLoaded && string.IsNullOrEmpty(BrowserNative.ProfilePath))
		{
			if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
			{
				BrowserNative.ProfilePath = FFHMEDHDOCG.AFCJHBHEIOE() + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_BrowserProfile";
			}
			else
			{
				BrowserNative.ProfilePath = FFHMEDHDOCG.AFCJHBHEIOE() + "BrowserProfile";
			}
		}
		base.NPDMGKJOMDO();
		OOPBKOINELO = PKJEHCFAHOC.GetComponentInChildren<Browser>();
		LOACCADJNCH = PKJEHCFAHOC.transform.Find("Content/Back").GetComponent<Button>();
		GMBMDAPHBCB = PKJEHCFAHOC.transform.Find("Content/Forward").GetComponent<Button>();
		ELCMLGJGAFB = PKJEHCFAHOC.transform.Find("Content/Close").GetComponent<Button>();
	}

	public BAAJAHGEGEH()
	{
		LDNNPJIOMPP = "Preload/StandaloneBrowserCanvas";
	}

	public override void GCOIBHGFMOC()
	{
		if (!(PKJEHCFAHOC == null))
		{
			Object.Destroy(PKJEHCFAHOC);
			PKJEHCFAHOC = null;
		}
	}

	public override void LGAPNPIOIEO()
	{
		OOPBKOINELO.GoBack();
	}

	public override void FFLMKKFMPBH()
	{
		OOPBKOINELO.GoForward();
	}

	protected override void OHFINPJHGHO(string FMBBPDFFBOA)
	{
		NPDMGKJOMDO();
		PKJEHCFAHOC.SetActive(value: true);
		OOPBKOINELO.LoadURL(FMBBPDFFBOA, true);
	}

	public override void ENGADFKMDHK()
	{
		GCOIBHGFMOC();
	}
}
