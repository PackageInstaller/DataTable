using System.Threading.Tasks;
using LogEngine;

public class HMIELBPFGJI : CKDBPNGOEDK
{
	private async Task<JIOHDAJHPIN> ECLNMCDAPCE()
	{
		global::NBJLOGKMIIH<NADFLOMKIBN> nBJLOGKMIIH = await OGFHOPDKPGI<NADFLOMKIBN, CDKPOFNNLJB>(new CDKPOFNNLJB(), FPDPCLKGMJF.Main);
		if (!nBJLOGKMIIH.MBMAABPMKGO() || nBJLOGKMIIH.DCAPJGFNDFA == null)
		{
			LoggerHelper.Error($"[新暗区重连诊断] CS_DarkovGetReconnectInfo 失败 code={nBJLOGKMIIH.CLPIBAHMDDP}");
			return JIOHDAJHPIN.FailedBack;
		}
		EKOEKCAODMP reconnectType = nBJLOGKMIIH.DCAPJGFNDFA.JEJCMIEDHAP;
		AEPOKFJNPED.DLCIOFNIPIF(reconnectType);
		if (reconnectType == EKOEKCAODMP.None)
		{
			return JIOHDAJHPIN.FailedBack;
		}
		IDHPNPALDKG oJONEPKHCFD = new IDHPNPALDKG
		{
			JEJCMIEDHAP = reconnectType
		};
		global::NBJLOGKMIIH<KFPFAEPCABK> nBJLOGKMIIH2 = await OGFHOPDKPGI<KFPFAEPCABK, IDHPNPALDKG>(oJONEPKHCFD, FPDPCLKGMJF.Main);
		if (!nBJLOGKMIIH2.MBMAABPMKGO() || nBJLOGKMIIH2.DCAPJGFNDFA == null)
		{
			LoggerHelper.Error($"[新暗区重连诊断] 重连 CS_DarkovMarch 失败 code={nBJLOGKMIIH2.CLPIBAHMDDP}");
			return JIOHDAJHPIN.FailedBack;
		}
		LBAGFFMFJLC.COOIPINJLOH(nBJLOGKMIIH2.DCAPJGFNDFA);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[新暗区重连诊断] 重连 March 完成 type={reconnectType} roomId={nBJLOGKMIIH2.DCAPJGFNDFA.LKFDNAABKHC?.IDCDOBMGOKG ?? 0}");
		}
		return JIOHDAJHPIN.Success;
	}

	protected override async void IAEAODFINFO()
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info("[新暗区重连诊断] 管线① Reconnect 起手:置 Recnn + 终结在途 op 预测");
		}
		LBAGFFMFJLC.DPOLKCMDGBF(JLDANEKNAAH: false);
		LBAGFFMFJLC.GJAJGDDCHCJ(MCAEACHGLJG.Recnn);
		IFDFPIGHBAG.JGOBFFOHCHL?.JMLKFCHANJE();
		KJFBKFFEHOJ(await ECLNMCDAPCE());
	}

	public HMIELBPFGJI()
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
