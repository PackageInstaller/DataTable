using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;

public class DFLNDCFBFED
{
	private AVG3DEngine KABEFJGNOMD;

	private OPAIOHOAACK PKIPLDABEIO;

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public OPAIOHOAACK MOLDBGCPHMJ => PKIPLDABEIO;

	public void OELOHEBHAMK(OPAIOHOAACK GPOELMKMMCB)
	{
		PKIPLDABEIO = GPOELMKMMCB;
	}

	public DFLNDCFBFED(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}

	internal void NIJCKENBIHJ()
	{
		PKIPLDABEIO = OPAIOHOAACK.Lobby;
	}

	internal void MPKAPMFAOAK()
	{
		PKIPLDABEIO = OPAIOHOAACK.Lobby;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene != null && KABEFJGNOMD != null && KABEFJGNOMD.IBLHFEPPAHI != null && KABEFJGNOMD.IBLHFEPPAHI.MetaData != null && KABEFJGNOMD.IBLHFEPPAHI.MetaData.AFIKNLDIJMI)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.FGJBAACGMNF(JLDANEKNAAH: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.lobbyScene.IIGEJMDBEAG(JLDANEKNAAH: true);
		}
	}
}
