using System;
using System.Text;

namespace IWanna;

[Serializable]
public class OnCreateTrigger : IWannaTriggerBase
{
	private bool mCreated;

	public override HFHNMKGMMKO Type => HFHNMKGMMKO.OnCreateTrigger;

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (!mCreated)
		{
			return IGLBBNGNMDB.Suspend;
		}
		if (mEvent == null)
		{
			return IGLBBNGNMDB.Complete;
		}
		return CEIFFJFKOJH();
	}

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: starg 225 (out-of-bounds)*/;
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_000b: Unknown opcode: 0xEF*/;
	}

	public override void LPGHBBNLIFA()
	{
		mCreated = true;
	}
}
