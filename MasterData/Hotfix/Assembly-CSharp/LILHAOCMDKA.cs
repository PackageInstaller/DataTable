using UnityEngine;

public class LILHAOCMDKA : global::GHLALIIJONK<JICEBKJMKHE.NOKKBGIJNJJ>
{
	public LILHAOCMDKA(Transform IIHMKDNGOAA, JICEBKJMKHE.NOKKBGIJNJJ IEILGMKCPBD)
		: base(IIHMKDNGOAA, IEILGMKCPBD)
	{
		FNHOIPPPNIL(IEILGMKCPBD);
	}

	private void FNHOIPPPNIL(JICEBKJMKHE.NOKKBGIJNJJ IEILGMKCPBD)
	{
		switch (IEILGMKCPBD)
		{
		case JICEBKJMKHE.NOKKBGIJNJJ.CafePage:
			UIRedPointWatcher.FNHOIPPPNIL(HILDGJDMOAA, "KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook/KittyCatRedHandbook_Coffee");
			break;
		case JICEBKJMKHE.NOKKBGIJNJJ._Start_:
			UIRedPointWatcher.FNHOIPPPNIL(HILDGJDMOAA, "KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook/KittyCatRedHandbook_Cat");
			break;
		case JICEBKJMKHE.NOKKBGIJNJJ.GuestPage:
			UIRedPointWatcher.FNHOIPPPNIL(HILDGJDMOAA, "KittyCatRedRoot/KittyCatRedHandbook/KittyOneKeyRewardHandbook/KittyCatRedHandbook_Guest");
			break;
		}
	}

	public override int ECHJLEGGMKC(JICEBKJMKHE.NOKKBGIJNJJ IEILGMKCPBD)
	{
		return JICEBKJMKHE.IJLCFIDCIIM(IEILGMKCPBD);
	}

	public override Sprite BLGLGDDFLGF(JICEBKJMKHE.NOKKBGIJNJJ IEILGMKCPBD)
	{
		return JICEBKJMKHE.BLGLGDDFLGF(IEILGMKCPBD);
	}
}
