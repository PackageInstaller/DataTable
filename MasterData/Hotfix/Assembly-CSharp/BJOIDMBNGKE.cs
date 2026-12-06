using CommonFrameWork;
using GF2.Message;
using Minigame.PlatformJump;

public class BJOIDMBNGKE : DOFLDDFAMIH
{
	private PlatformJumpPlayerController LEKEKFPGCAC;

	public uint DGJMBBHKNCA;

	public override void Update(float PHLIBECGKMO)
	{
	}

	public BJOIDMBNGKE(PlatformJumpItemData OEDJAIAEONJ)
		: base("PlatformJumpAttackBuff", OEDJAIAEONJ)
	{
	}

	public override void BPHECINOEEH()
	{
		DGJMBBHKNCA = 0u;
	}

	public override void KHHAIAPMDAF(PlatformJumpPlayerController IEELGIJIDAL)
	{
		PEKNBPKFMBB = FHGFCABIMMN;
		LEKEKFPGCAC = IEELGIJIDAL;
		if (OOFNHKBPKHK != null)
		{
			DGJMBBHKNCA = OOFNHKBPKHK.EEMIJBMHGML;
			Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleButtletCountChanged, DGJMBBHKNCA, null);
		}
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
