using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public abstract class NBKMIBNNJHL : PPDJJDMJNHM
{
	protected string LDNNPJIOMPP;

	protected GameObject PKJEHCFAHOC;

	protected Button ELCMLGJGAFB;

	protected Button LOACCADJNCH;

	protected Button GMBMDAPHBCB;

	protected abstract void OHFINPJHGHO(string FMBBPDFFBOA);

	public abstract void LGAPNPIOIEO();

	public void HHDHEEPJKHB()
	{
		if (PKJEHCFAHOC != null)
		{
			UnityEngine.Object.Destroy(PKJEHCFAHOC);
		}
	}

	protected void PGOCBAKNHLM(DBCBNIIACHO NCKJEFLCKJB)
	{
		if (LOACCADJNCH != null)
		{
			LOACCADJNCH.onClick.RemoveAllListeners();
			if (NCKJEFLCKJB == DBCBNIIACHO.Video)
			{
				LOACCADJNCH.onClick.AddListener(FALCDMCOLAO);
			}
			else
			{
				LOACCADJNCH.onClick.AddListener(LGAPNPIOIEO);
			}
		}
		if (GMBMDAPHBCB != null)
		{
			GMBMDAPHBCB.onClick.RemoveAllListeners();
			GMBMDAPHBCB.onClick.AddListener(FFLMKKFMPBH);
			GMBMDAPHBCB.gameObject.SetActive(NCKJEFLCKJB == DBCBNIIACHO.Normal);
		}
		if (ELCMLGJGAFB != null)
		{
			ELCMLGJGAFB.onClick.RemoveAllListeners();
			ELCMLGJGAFB.onClick.AddListener(FALCDMCOLAO);
		}
	}

	public abstract void FFLMKKFMPBH();

	public abstract void ENGADFKMDHK();

	public abstract void GCOIBHGFMOC();

	public virtual void NPDMGKJOMDO()
	{
		PKJEHCFAHOC = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(LDNNPJIOMPP));
		PKJEHCFAHOC.SetActive(value: false);
		UnityEngine.Object.DontDestroyOnLoad(PKJEHCFAHOC);
	}

	private void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1012u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1453u, null);
		ENGADFKMDHK();
	}

	public void FJCKNDEFDKB(string FMBBPDFFBOA, DBCBNIIACHO NCKJEFLCKJB = DBCBNIIACHO.Normal, Action ECBBJPIFALP = null)
	{
		OHFINPJHGHO(FMBBPDFFBOA);
		PGOCBAKNHLM(NCKJEFLCKJB);
	}

	protected NBKMIBNNJHL()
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
}
