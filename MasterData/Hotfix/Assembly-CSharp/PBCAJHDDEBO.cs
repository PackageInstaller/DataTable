using CommonFrameWork;
using LogEngine;

public class PBCAJHDDEBO : APHFKCMIALK
{
	protected override void EANFJGHKCNK()
	{
		OAFPJILGJFG.HNFCHONMALO = null;
	}

	protected override void HPEMFOAJBLD()
	{
		ONBHCLCNKEA.OMEGKJIELBA();
		if (OAFPJILGJFG.HNFCHONMALO == null)
		{
			LoggerHelper.Error("关闭Loading界面失败，没有找到Loading界面：" + OAFPJILGJFG.PMKFIMBHFJF);
			HHJFKIFEALP();
			return;
		}
		OAFPJILGJFG.HNFCHONMALO.DCBAJJNBDMC(1f);
		if (OAFPJILGJFG.HNFCHONMALO.JGNCMIAPFFJ())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(OAFPJILGJFG.HNFCHONMALO.KNEHOBDMIMP);
			HHJFKIFEALP();
		}
	}

	protected override float PCJJKIHNMGO()
	{
		return 1f;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (OAFPJILGJFG.HNFCHONMALO != null && OAFPJILGJFG.HNFCHONMALO.JGNCMIAPFFJ())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(OAFPJILGJFG.HNFCHONMALO.KNEHOBDMIMP);
			HHJFKIFEALP();
			OAFPJILGJFG.HNFCHONMALO = null;
		}
	}

	public PBCAJHDDEBO()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/> -1)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
