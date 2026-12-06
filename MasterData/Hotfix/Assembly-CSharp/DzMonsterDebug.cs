using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class DzMonsterDebug : DzMonoDebugBase<DzMonsterDebug>
{
	public int InputX;

	public int InputZ;

	public uint MonsterDepotId;

	private const string PCEHGAPHCMM = "创建测试怪物（关卡结束后销毁）";

	public static void JPEMIDCGACF(uint DFCBGHDLFPI, ushort EOBIFIADEGL, ushort KGOLFEDJKOE, fix64 KLCPEBDGJAM)
	{
		ushort num = EOBIFIADEGL;
		ushort num2 = KGOLFEDJKOE;
		int num3 = fix64.EPKDOJLJKKD(KLCPEBDGJAM, fix64.MEKONCAOKFG(100)).MOKLNBFLMFP() / 100;
		Vector3 vector = LAPHFPGPNCG.ECODGCKNFCL(new Vector3((int)num, num3, (int)num2));
		string eFAOABPGIJN = $"2#GMBirthMonster@{DFCBGHDLFPI}@{vector.x * 100f}@{num3 * 100}@{vector.z * 100f}";
		DzMonoDebugBase<DzMonsterDebug>.IMEHFOJFKKB.OAFCDALCGPN(eFAOABPGIJN);
	}

	private void LJLOBGKBOFK()
	{
		NCNLJOAEJGK nCNLJOAEJGK = DKJAJHIHMBN.CHOCBICLEMN(InputX, InputZ);
		if (nCNLJOAEJGK == null)
		{
			LoggerHelper.Error($"无法找到指定地格 = {InputX}|{InputZ}");
		}
		else if (LKPKEOCIFAI.AIHMEHAGDJG.GetDataById(MonsterDepotId, ignoreEmpty: true) == null)
		{
			LoggerHelper.Error($"无法找到指定怪物 MonsterDepotId = {MonsterDepotId}");
		}
		else
		{
			JPEMIDCGACF(MonsterDepotId, nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK.KLCPEBDGJAM);
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区怪物工具";
	}
}
