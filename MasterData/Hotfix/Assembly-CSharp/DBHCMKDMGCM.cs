using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public sealed class DBHCMKDMGCM : PCEPNDJDGOD
{
	private uint FLAGOKDGNPL;

	private uint EBIKBKEKOHI;

	public override uint ODFNNDKHJOC => FLAGOKDGNPL;

	private void KCKEEFGMOEC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((uint)IHIJNGMLPPK.NGKDJOAJPGD == EBIKBKEKOHI)
		{
			BHJJHABHLIL();
		}
	}

	protected override void BJFOOFKNDEM()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyTutorialEventFinished, KCKEEFGMOEC);
	}

	public void LPGHBBNLIFA(uint FLAGOKDGNPL, uint EBIKBKEKOHI)
	{
		this.FLAGOKDGNPL = FLAGOKDGNPL;
		this.EBIKBKEKOHI = EBIKBKEKOHI;
	}

	protected override void CFHGLIJENFG()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyTutorialEventFinished, KCKEEFGMOEC);
	}

	public override bool NDPNBENBNIG()
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager == null)
		{
			return false;
		}
		return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.EJECNEKDCLK(EBIKBKEKOHI);
	}

	protected override void MHEEICBDOEE()
	{
	}

	public DBHCMKDMGCM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}
}
