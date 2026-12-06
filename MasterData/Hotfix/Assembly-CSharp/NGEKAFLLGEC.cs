using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class NGEKAFLLGEC : CJPBKHCEOHB
{
	private uint EONGALBBLOO;

	private int CCFNJIAIHMB;

	private JMHJIGNADOP FDLGDNLDOLH;

	private FPMEMJGMAJF LCFOKDFLPPJ;

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
		KOHBGMPELCI();
	}

	private void KOHBGMPELCI()
	{
		if (DNGPEKOHODC.LNNJCFNKHLO(EONGALBBLOO, out var _))
		{
			return;
		}
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(EONGALBBLOO);
		if (dataById == null || dataById.MBDABOECGJH.OMLJOLDNBOE.Count == 0)
		{
			return;
		}
		Dictionary<HJIDLMLOJGF, Dictionary<uint, int>> dictionary = new Dictionary<HJIDLMLOJGF, Dictionary<uint, int>>();
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		dictionary.Add(HJIDLMLOJGF.Bag, dictionary2);
		for (int i = 0; i < dataById.MBDABOECGJH.OMLJOLDNBOE.Count; i++)
		{
			uint key = dataById.MBDABOECGJH.OMLJOLDNBOE[i];
			uint num = dataById.MBDABOECGJH.DNKINNAGKKE[i];
			if (dictionary2.TryGetValue(key, out var value))
			{
				dictionary2.set_Item(key, value + (int)num);
			}
			else
			{
				dictionary2.Add(key, (int)num);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(43009u, new MHJIIPMGNOD.GBFDIEAMEFD
		{
			FBEPNMGECPC = dictionary
		});
	}

	public NGEKAFLLGEC FEFCMDCNIAL(uint PEPGCNDOOGP, uint EONGALBBLOO, int CCFNJIAIHMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		this.EONGALBBLOO = EONGALBBLOO;
		this.CCFNJIAIHMB = CCFNJIAIHMB;
		JMHJIGNADOP.FGKDCDDGFPB.AOJOEDGMOKI aOJOEDGMOKI = new JMHJIGNADOP.FGKDCDDGFPB.AOJOEDGMOKI();
		aOJOEDGMOKI.ACIBPBNJPFD = PEPGCNDOOGP;
		aOJOEDGMOKI.OLDCFFCHHMK.Add(EONGALBBLOO, (uint)CCFNJIAIHMB);
		FDLGDNLDOLH = new JMHJIGNADOP
		{
			HIBNMMLJGAM = aOJOEDGMOKI
		};
		LCFOKDFLPPJ = JJKNCOLEFOO;
		return this;
	}

	protected override void BLDAIEKGHJG()
	{
	}

	protected override void MHEEICBDOEE()
	{
		FDLGDNLDOLH = null;
		LCFOKDFLPPJ = null;
		EONGALBBLOO = 0u;
		CCFNJIAIHMB = 0;
	}

	public NGEKAFLLGEC()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool FEIBPPLPJJF()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void AIIBAAAOEDI()
	{
	}

	public override void EJKACELDLFE()
	{
		KFADDIPKINH(FDLGDNLDOLH, LCFOKDFLPPJ);
	}
}
