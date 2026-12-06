using System.Threading.Tasks;
using CommonFrameWork;

public class PJMNMLNPPEP : CKDBPNGOEDK
{
	protected async Task<JIOHDAJHPIN> OOJAPLLDKKG()
	{
		DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.MHAJPKNBKAF(null);
		DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.GCEBMAKJJKL(LBAGFFMFJLC.PJBBFJBCHIC, LBAGFFMFJLC.GLMHFKJLMDP, LBAGFFMFJLC.PAPNJOHELJJ, LBAGFFMFJLC.IGCJFEMAFAG, LBAGFFMFJLC.CNIAKPFKFJF);
		return JIOHDAJHPIN.Success;
	}

	private async Task<JIOHDAJHPIN> MPMPFEEPNCJ()
	{
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzRogue)
		{
			return JIOHDAJHPIN.Success;
		}
		JDLIKLIDHNC jDLIKLIDHNC = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JDLIKLIDHNC;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(401, jDLIKLIDHNC.FCPKPJJDJLD);
		if ((await GMJDLPCGECB(1010002u, 300f)).Item2 != ADACNNHIHMJ.Success)
		{
			return JIOHDAJHPIN.FailedBack;
		}
		return JIOHDAJHPIN.Success;
	}

	protected override async void IAEAODFINFO()
	{
		JIOHDAJHPIN jIOHDAJHPIN = await OOJAPLLDKKG();
		if (jIOHDAJHPIN != JIOHDAJHPIN.Success)
		{
			KJFBKFFEHOJ(jIOHDAJHPIN);
			return;
		}
		jIOHDAJHPIN = await GFLFBHKGOHG();
		if (jIOHDAJHPIN != JIOHDAJHPIN.Success)
		{
			KJFBKFFEHOJ(jIOHDAJHPIN);
			return;
		}
		jIOHDAJHPIN = await OGGIEBCLAJB();
		if (jIOHDAJHPIN != JIOHDAJHPIN.Success)
		{
			KJFBKFFEHOJ(jIOHDAJHPIN);
		}
		else
		{
			KJFBKFFEHOJ(JIOHDAJHPIN.Success);
		}
	}

	protected async Task<JIOHDAJHPIN> OGGIEBCLAJB()
	{
		(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JDLIKLIDHNC)?.CKPLAPNHCJK();
		return await MPMPFEEPNCJ();
	}

	protected async Task<JIOHDAJHPIN> GFLFBHKGOHG()
	{
		DMAIBPDOCDD.MHLBKMBMMJI.CCAMHONPADN();
		if ((await GMJDLPCGECB(1010001u, 300f)).Item2 != ADACNNHIHMJ.Success)
		{
			return JIOHDAJHPIN.FailedBack;
		}
		return JIOHDAJHPIN.Success;
	}

	public PJMNMLNPPEP()
	{
		//IL_0004: Expected I8, but got Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (long)((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
