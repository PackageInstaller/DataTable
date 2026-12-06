using System;
using System.Collections.Generic;
using LogEngine;

public abstract class BGNHLBBMIAL : CJPBKHCEOHB
{
	public sealed override bool BHMNKNMOPNK => true;

	public abstract override bool LCNBMABLKPC { get; }

	protected abstract uint KOADEIGFGMP { get; }

	internal sealed override bool BAMHOJONLLO => NMIEEMMOGEP.IJDJMLLMIBM(KOADEIGFGMP);

	protected virtual List<NLNOBANFGHG> OGDBPDLFLEA
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected void LEAICBGAHCB(List<NLNOBANFGHG> ENJBHIMCLOE)
	{
		if (ENJBHIMCLOE != null)
		{
			for (int i = 0; i < ENJBHIMCLOE.Count; i++)
			{
				ENJBHIMCLOE.get_Item(i)?.IMPALMKGPLB();
			}
		}
	}

	protected void JGENOOKCDCF(List<NLNOBANFGHG> ENJBHIMCLOE, bool OBLPGKNMAGO)
	{
		if (ENJBHIMCLOE == null)
		{
			return;
		}
		for (int i = 0; i < ENJBHIMCLOE.Count; i++)
		{
			NLNOBANFGHG nLNOBANFGHG = ENJBHIMCLOE.get_Item(i);
			if (nLNOBANFGHG != null)
			{
				try
				{
					nLNOBANFGHG.BGJFACBBMNN(OBLPGKNMAGO);
				}
				catch (Exception ex)
				{
					LoggerHelper.Error($"[DarKovOp] 单目标回滚异常，其余目标继续撤销 type={GetType().Name} elem={nLNOBANFGHG.ACIBPBNJPFD} attr={nLNOBANFGHG.AHJPDMPGKDO} pendingOnly={OBLPGKNMAGO} ver={IAFJDOGNNLM}\n{ex}");
				}
			}
		}
	}

	protected void OPDPDIECGLO(List<NLNOBANFGHG> ENJBHIMCLOE)
	{
		if (ENJBHIMCLOE == null)
		{
			return;
		}
		for (int i = 0; i < ENJBHIMCLOE.Count; i++)
		{
			NLNOBANFGHG nLNOBANFGHG = ENJBHIMCLOE.get_Item(i);
			if (nLNOBANFGHG != null)
			{
				try
				{
					nLNOBANFGHG.HNLMADEPDOK();
				}
				catch (Exception ex)
				{
					LoggerHelper.Error($"[DarKovOp] per-target expire failed, continuing with remaining targets type={GetType().Name} elem={nLNOBANFGHG.ACIBPBNJPFD} attr={nLNOBANFGHG.AHJPDMPGKDO} ver={IAFJDOGNNLM}\n{ex}");
				}
			}
		}
	}

	protected BGNHLBBMIAL()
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

	protected void NNABMOBNCML(List<NLNOBANFGHG> ENJBHIMCLOE)
	{
		if (ENJBHIMCLOE != null)
		{
			for (int i = 0; i < ENJBHIMCLOE.Count; i++)
			{
				ENJBHIMCLOE.get_Item(i)?.MHIGJLGDHGJ();
			}
		}
	}

	protected sealed override void OIEGONAHPML()
	{
		JGENOOKCDCF(OGDBPDLFLEA, OBLPGKNMAGO: true);
	}

	protected void DMMLHHHGHOH(List<NLNOBANFGHG> ENJBHIMCLOE)
	{
		if (ENJBHIMCLOE != null)
		{
			for (int i = 0; i < ENJBHIMCLOE.Count; i++)
			{
				ENJBHIMCLOE.get_Item(i)?.MGEFDLPCELH();
			}
		}
	}

	protected void JIGGOPONGPN(MEEAPLAMAPD EKKHGACDHMG)
	{
		JMHJIGNADOP jMHJIGNADOP = new JMHJIGNADOP
		{
			LPMBHAJLHEI = new OKIGDJPMENJ()
		};
		jMHJIGNADOP.LPMBHAJLHEI.OCKCOBONFIB.Add(new CPHBPAEDBNK
		{
			ACIBPBNJPFD = KOADEIGFGMP
		});
		jMHJIGNADOP.LPMBHAJLHEI.OCKCOBONFIB[0].BHHGAOODPKH.Add(EKKHGACDHMG);
		JEHJMALFIAP.AIJDIPCBEKJ(jMHJIGNADOP, this);
	}
}
