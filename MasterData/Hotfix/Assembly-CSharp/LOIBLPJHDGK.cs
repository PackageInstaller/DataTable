using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public sealed class LOIBLPJHDGK : ALGKEBNCLDD
{
	private readonly GLPOFEKIJNM IJEOHMPLPHK;

	private readonly List<JKCIJNAMLEC> MPGAELJOFKJ = new List<JKCIJNAMLEC>();

	private static int BADOMFNMFEJ(IReadOnlyList<uint> DCBDEHJCPJM)
	{
		int num = 17;
		for (int i = 0; i < DCBDEHJCPJM.Count; i++)
		{
			num = num * 31 + (int)DCBDEHJCPJM.get_Item(i);
		}
		return num;
	}

	private static int MBIDLGEPHPF(uint DIKGEGCBPNH, uint IKPJFAAONCM)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DIKGEGCBPNH, ignoreEmpty: true);
		int num = (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IKPJFAAONCM, ignoreEmpty: true)?.LLHOLOLDGHL ?? 1).CompareTo(dataById?.LLHOLOLDGHL ?? 1);
		if (num == 0)
		{
			return DIKGEGCBPNH.CompareTo(IKPJFAAONCM);
		}
		return num;
	}

	protected override void LKMIJANHBGE()
	{
		MPGAELJOFKJ.Clear();
		if (IJEOHMPLPHK?.KKGEHCPMFDC == null || IJEOHMPLPHK.MGMLFPBAKDG == null)
		{
			HJHNNCMCBGH();
			return;
		}
		List<uint> list = new List<uint>(IJEOHMPLPHK.MGMLFPBAKDG.Count);
		for (int i = 0; i < IJEOHMPLPHK.MGMLFPBAKDG.Count; i++)
		{
			uint num = IJEOHMPLPHK.MGMLFPBAKDG.get_Item(i);
			if (ADCLHHGOPFH.MCHDDPABJFP(num))
			{
				list.Add(num);
			}
			else
			{
				LoggerHelper.Error($"[FamousGunShardPerform] 无效名枪碎片配置, shardId={num}");
			}
		}
		if (list.Count == 0)
		{
			HJHNNCMCBGH();
			return;
		}
		list.Sort(MBIDLGEPHPF);
		Vector3 vector = IJEOHMPLPHK.NPBJLBJAAOK;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			vector = Vector3.forward;
		}
		else
		{
			vector.Normalize();
		}
		Vector3 vector2 = Quaternion.AngleAxis(-90f, Vector3.up) * vector;
		float num2 = 180f / (float)list.Count;
		System.Random random = new System.Random(BADOMFNMFEJ(list));
		JLHNFDBDOIP fNDKCHDODEH = LKPKEOCIFAI.FNDKCHDODEH;
		float num3 = ((fNDKCHDODEH != null) ? ((float)fNDKCHDODEH.MCNOMLGJEDH * 0.01f) : 0.6f);
		float num4 = ((fNDKCHDODEH != null) ? ((float)fNDKCHDODEH.FAJAMGGFPEH * 0.01f) : 0.4f);
		float aCPAIGINLHC = ((fNDKCHDODEH != null) ? ((float)fNDKCHDODEH.KGBIDLPBJMO * 0.001f) : 0.25f);
		float jLKMONDEFMM = ((fNDKCHDODEH != null) ? ((float)fNDKCHDODEH.GMMBJCIDGMC * 0.001f) : 0.5f);
		for (int j = 0; j < list.Count; j++)
		{
			float num5 = (float)random.NextDouble();
			Vector3 vector3 = Quaternion.AngleAxis(((float)j + num5) * num2, Vector3.up) * vector2;
			Vector3 oHEHBHFJNOI = IJEOHMPLPHK.IBEOOLBAGLA + vector3.normalized * (num3 + num4 * num5);
			JKCIJNAMLEC jKCIJNAMLEC = new JKCIJNAMLEC(list.get_Item(j), oHEHBHFJNOI, aCPAIGINLHC, jLKMONDEFMM);
			jKCIJNAMLEC.Start();
			MPGAELJOFKJ.Add(jKCIJNAMLEC);
		}
	}

	private Transform MDIFEKIFFIK()
	{
		NCBKOGOLNEK nCBKOGOLNEK = IJEOHMPLPHK.KKGEHCPMFDC?.NKGLAKNLJJM;
		if (nCBKOGOLNEK == null || nCBKOGOLNEK.DIMLPEDMIBI == null)
		{
			return null;
		}
		return nCBKOGOLNEK.GNGLOGNENCG(104u);
	}

	public LOIBLPJHDGK(GLPOFEKIJNM OIPNMIIEPGM)
	{
		IJEOHMPLPHK = OIPNMIIEPGM;
	}

	protected override void PGOBNPCMNHA()
	{
		for (int i = 0; i < MPGAELJOFKJ.Count; i++)
		{
			MPGAELJOFKJ.get_Item(i).CMDIPCEEPHO();
		}
		MPGAELJOFKJ.Clear();
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (MPGAELJOFKJ.Count == 0)
		{
			HJHNNCMCBGH();
			return;
		}
		Transform iEELGIJIDAL = MDIFEKIFFIK();
		bool flag = true;
		for (int i = 0; i < MPGAELJOFKJ.Count; i++)
		{
			if (!MPGAELJOFKJ.get_Item(i).Update(PHLIBECGKMO, iEELGIJIDAL))
			{
				flag = false;
			}
		}
		if (flag)
		{
			HJHNNCMCBGH();
		}
	}
}
