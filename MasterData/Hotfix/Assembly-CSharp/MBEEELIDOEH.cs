using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class MBEEELIDOEH : APHFKCMIALK
{
	private JMONJFCHFJH NDPOALIFJAL;

	private const float OKOMGMJJHBD = 2f;

	private MGOGKBEAJLM PJANNIEOAOP;

	private float FLOKMMEANLG;

	protected override void HPEMFOAJBLD()
	{
		ONBHCLCNKEA.DEBBMOHBIEC();
		NDPOALIFJAL = Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(OAFPJILGJFG.PMKFIMBHFJF, OAFPJILGJFG.OEOEHHODOMN, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		if (NDPOALIFJAL == null)
		{
			LoggerHelper.Error("打开Loading界面异常：" + OAFPJILGJFG.PMKFIMBHFJF);
			JDPODFODHNJ();
		}
	}

	protected override float PCJJKIHNMGO()
	{
		return 1f;
	}

	protected override void EANFJGHKCNK()
	{
		NDPOALIFJAL = null;
		PJANNIEOAOP = null;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (PJANNIEOAOP != null)
		{
			if (PJANNIEOAOP.BGKMMHFHGNC)
			{
				PJANNIEOAOP = null;
				HHJFKIFEALP();
			}
			else if (Time.realtimeSinceStartup - FLOKMMEANLG >= 2f)
			{
				PJANNIEOAOP = null;
				HHJFKIFEALP();
			}
		}
		else if (NDPOALIFJAL != null && NDPOALIFJAL.CHBHOPHEGHL())
		{
			JDPODFODHNJ();
			NDPOALIFJAL = null;
		}
	}

	public MBEEELIDOEH()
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

	private void JDPODFODHNJ()
	{
		OAFPJILGJFG.HNFCHONMALO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GDKGLKCMGFB>(OAFPJILGJFG.PMKFIMBHFJF, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		if (OAFPJILGJFG.HNFCHONMALO == null)
		{
			LoggerHelper.Error("没找到打开的Loading界面：" + OAFPJILGJFG.PMKFIMBHFJF);
			return;
		}
		PJANNIEOAOP = OAFPJILGJFG.HNFCHONMALO as MGOGKBEAJLM;
		if (PJANNIEOAOP != null && !PJANNIEOAOP.BGKMMHFHGNC)
		{
			FLOKMMEANLG = Time.realtimeSinceStartup;
			return;
		}
		PJANNIEOAOP = null;
		HHJFKIFEALP();
	}
}
