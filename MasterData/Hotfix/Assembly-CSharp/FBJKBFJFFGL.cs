using System;

internal sealed class FBJKBFJFFGL : IAALFCDMKDI
{
	protected override void JLDHPONMAKF(BFBBAKLDKEM LBAGFFMFJLC, Action<bool> NBMEINEPCOJ)
	{
		uint num = LBAGFFMFJLC.ABFIBOMEJBN?.OIOGIAAKIGN ?? 0;
		if (num == 0)
		{
			NBMEINEPCOJ?.Invoke(obj: false);
			return;
		}
		if (!DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(num, out var DKCCIKDMMLJ))
		{
			NBMEINEPCOJ?.Invoke(obj: false);
			return;
		}
		uint num2 = DKCCIKDMMLJ.ABFIBOMEJBN?.JPLPGLAMCNK ?? 0;
		uint num3 = LKPKEOCIFAI.MCFPAEAAIAH.GetDataById(num2)?.KFEBNDGJHFD ?? 0;
		if (LKPKEOCIFAI.DJKOHKAFDON.GetDataById(num3) == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"npc没找到商店配置, serverId:{num}, npcID:{num2}, storeId:{num3}");
			NBMEINEPCOJ?.Invoke(obj: false);
		}
		else
		{
			EEDOPBBPJBL.KHEKKIGBBLK dMLAAAJAFLL = EEDOPBBPJBL.KHEKKIGBBLK.PIPJGLEGJNE(num);
			EIHHPPAADKL.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, dMLAAAJAFLL);
			NBMEINEPCOJ?.Invoke(obj: true);
		}
	}

	public unsafe override bool JLLNDKCPGDC(BFBBAKLDKEM LBAGFFMFJLC)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < (int)checked((sbyte)(*unchecked((double*)8))))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ < -1)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_000b: Stack underflow*/ = /*Error near IL_000b: Stack underflow*/;
		/*Error near IL_000b: Unknown opcode: 0xF3*/;
	}
}
