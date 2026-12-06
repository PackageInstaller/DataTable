using LogEngine;
using UnityEngine;

internal class OOAGGLONNDG : NFHDGADJMHE
{
	public override KPBFDANOODK EOKMEBKMKNC(uint BKKFAHBKMGN)
	{
		PMEECNPJFAJ dataById = LKPKEOCIFAI.FPOPOIMKGMN.GetDataById(BKKFAHBKMGN);
		if (!uint.TryParse(dataById.AMAJBINKHEM, out var result))
		{
			LoggerHelper.Error($"[Tutorial] TimingParam1解析错误! timingId:{dataById.IHCHOJFOAAJ}");
			return null;
		}
		Vector3 gCPIBHIMNNP = dataById.ILAJAHACPGP.DABFGEAIMIC();
		Vector3 pPNKICEHMAO = dataById.KKPDICHONCN.DABFGEAIMIC();
		return new DHCDEAONPFE(dataById.IHCHOJFOAAJ, result, gCPIBHIMNNP, pPNKICEHMAO, dataById.GBJLGEMMPIN);
	}
}
