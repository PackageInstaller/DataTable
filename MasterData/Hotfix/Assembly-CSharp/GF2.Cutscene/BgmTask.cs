using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Bgm")]
[JDLGJJPAOKN(typeof(NormalActionTrack))]
public class BgmTask : NormalTaskBase
{
	public int Bgmid;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = true;
		DPPCEEFOKPG dataById = LKPKEOCIFAI.HOMCOAOACPP.GetDataById(Bgmid);
		if (dataById != null && dataById.OALBLBHCHJH.Length > 0)
		{
			PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.OALBLBHCHJH[0]);
			if (dataById2 != null)
			{
				CGBMGEDJEOK.PEFGABHKBJH(dataById2.OALBLBHCHJH, (int)dataById.OFEAMDIDEMG, dataById.JKHGACPNEMP, dataById.ELNHEKLHDIE);
			}
		}
	}
}
