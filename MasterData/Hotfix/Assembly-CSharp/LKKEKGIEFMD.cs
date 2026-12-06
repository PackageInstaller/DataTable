using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class LKKEKGIEFMD : IGDGJNOHABC
{
	[CompilerGenerated]
	private readonly PNDKIMMLKGH PCNEKAAHLCL__BackingField;

	public PNDKIMMLKGH GFPMIPKCCDN
	{
		[CompilerGenerated]
		get
		{
			return PCNEKAAHLCL__BackingField;
		}
	}

	public LKKEKGIEFMD(PNDKIMMLKGH PAPJDGEPNMB)
	{
		PCNEKAAHLCL__BackingField = PAPJDGEPNMB;
	}

	public void EJJKBMDMLEO(uint ENCPFIOCOPG, NJJIFINPNME ENJDHOKAKCC)
	{
		KBDBFHEEPIL content = new KBDBFHEEPIL
		{
			PIIFNEGIGBD = ENCPFIOCOPG
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
	}

	public bool CANKHMGGNKG(NJJIFINPNME ENJDHOKAKCC)
	{
		return true;
	}
}
