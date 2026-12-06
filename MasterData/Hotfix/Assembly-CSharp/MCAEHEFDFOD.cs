using CommonFrameWork;
using GF2.Message;
using LobbyMinigame.PlatformJump;

public class MCAEHEFDFOD : FLDAPMKMGAD
{
	private LobbyPlatformJumpPlayerController LEKEKFPGCAC;

	public uint DGJMBBHKNCA;

	public override void KHHAIAPMDAF(LobbyPlatformJumpPlayerController IEELGIJIDAL)
	{
		PEKNBPKFMBB = FHGFCABIMMN;
		LEKEKFPGCAC = IEELGIJIDAL;
		if (OOFNHKBPKHK != null)
		{
			DGJMBBHKNCA = OOFNHKBPKHK.EEMIJBMHGML;
			Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleButtletCountChanged, DGJMBBHKNCA, null);
		}
	}

	public MCAEHEFDFOD(LobbyPlatformJumpItemData OEDJAIAEONJ)
		: base("LobbyPlatformJumpAttackBuff", OEDJAIAEONJ)
	{
	}

	public override void BPHECINOEEH()
	{
		DGJMBBHKNCA = 0u;
	}

	public override void Update(float PHLIBECGKMO)
	{
	}

	public override bool COICNIOPOCG()
	{
		return DGJMBBHKNCA == 0;
	}

	public void JFOKFPNBEGK()
	{
		DGJMBBHKNCA--;
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleButtletCountChanged, DGJMBBHKNCA, null);
	}
}
