using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public sealed class PODIIKDNHJO : PCEPNDJDGOD
{
	private uint FLAGOKDGNPL;

	private uint PHPCIFPAELI;

	public override uint ODFNNDKHJOC => FLAGOKDGNPL;

	private void HAICGMDONOO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (NDPNBENBNIG())
		{
			BHJJHABHLIL();
		}
	}

	public void LPGHBBNLIFA(uint FLAGOKDGNPL, uint PHPCIFPAELI)
	{
		this.FLAGOKDGNPL = FLAGOKDGNPL;
		this.PHPCIFPAELI = PHPCIFPAELI;
	}

	protected override void MHEEICBDOEE()
	{
	}

	public PODIIKDNHJO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override bool NDPNBENBNIG()
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB)
		{
			return false;
		}
		return Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL >= PHPCIFPAELI;
	}

	protected override void CFHGLIJENFG()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41503u, HAICGMDONOO);
	}

	protected override void BJFOOFKNDEM()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41503u, HAICGMDONOO);
	}
}
