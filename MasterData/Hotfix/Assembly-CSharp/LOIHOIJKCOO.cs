using System;
using LogEngine;

public class LOIHOIJKCOO : EJPIMCCPBIG
{
	public LOIHOIJKCOO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		return OMBAEBPLJPG.BPLPGODEKHO.DarkovTeleport;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		DOCGDIFBBNK dOCGDIFBBNK = OHLLHOPBMBI.CCCJDKCEBEK;
		if (dOCGDIFBBNK == null)
		{
			return false;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovTeleport] 收到跨地图传送 roomId={dOCGDIFBBNK.IDCDOBMGOKG} mapId={dOCGDIFBBNK.OBABGIKACIM} isReenter={dOCGDIFBBNK.AENCHGMMFGE}");
		}
		DMAIBPDOCDD.MHLBKMBMMJI.JPHEIGGPILC(dOCGDIFBBNK.IDCDOBMGOKG, dOCGDIFBBNK.OBABGIKACIM, MJDKBAOGCLE: false, dOCGDIFBBNK.AENCHGMMFGE);
		return true;
	}
}
