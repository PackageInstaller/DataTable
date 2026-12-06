using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class FNNBPLPFGKH : PFBMJGNNMAN
{
	private const float FEACCEECFFO = 1048576f;

	public static bool CFMOLPEIGBJ;

	public Func<long> BFJHFLOIEKL;

	public Func<Dictionary<string, long>> FBJBAGFKBJB;

	private bool HGDMAFBJOGM;

	private string DPJEOLDNJDI;

	private MemoryControl BLFOEJILJML;

	private float ANKABIPDNEG;

	private StringBuilder LEKOACBCJOE;

	private HashSet<OMGFOELOPJF> BMMMEGLENLD = new HashSet<OMGFOELOPJF>();

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!HGDMAFBJOGM)
		{
			return;
		}
		if (ANKABIPDNEG > 0f)
		{
			ANKABIPDNEG -= PHLIBECGKMO;
			if (ANKABIPDNEG <= 0f)
			{
				ANKABIPDNEG = BLFOEJILJML.interval;
				KCKLJFNLJID();
			}
		}
		if (Input.GetKeyDown(KeyCode.L))
		{
			CMHFCBLMKEL(0);
		}
	}

	public override void NICOKPIEMHN()
	{
		HGDMAFBJOGM = false;
		if (BLFOEJILJML != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BLFOEJILJML);
			BLFOEJILJML = null;
			DPJEOLDNJDI = null;
		}
	}

	public void GNCHLMIOCBK(OMGFOELOPJF OINGEAGOEFI)
	{
		if (BMMMEGLENLD.Contains(OINGEAGOEFI))
		{
			BMMMEGLENLD.Remove(OINGEAGOEFI);
		}
	}

	private bool GBHJEKIGIJP(string LOFOELMBDBM)
	{
		DPJEOLDNJDI = $"Assets/ConfigPrefab/Config/{LOFOELMBDBM}.asset";
		BLFOEJILJML = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<MemoryControl>(DPJEOLDNJDI);
		if (BLFOEJILJML == null)
		{
			return false;
		}
		return true;
	}

	private void CMHFCBLMKEL(int JJDBINEHHEK)
	{
		try
		{
			if (FBJBAGFKBJB == null)
			{
				return;
			}
			if (LEKOACBCJOE == null)
			{
				LEKOACBCJOE = new StringBuilder();
			}
			string text = DateTime.Now.ToString("MM-dd-HH:mm:ss");
			LEKOACBCJOE.Append($"[{text}]-MemoryWarning lv{JJDBINEHHEK}\r\n");
			(fix64, fix64) tuple = DKJAJHIHMBN.CMIOGJOOMLD(BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.COAJIAIFHLN.NNIKPDKALCI);
			LEKOACBCJOE.Append($"关卡：{DMAIBPDOCDD.CNEGNMJOJDI.HMBEICINMEP} 位置：({tuple.Item1.MOKLNBFLMFP()}, {tuple.Item2.MOKLNBFLMFP()})\r\n");
			LEKOACBCJOE.Append("已加载资源：\r\n");
			foreach (KeyValuePair<string, long> item in FBJBAGFKBJB())
			{
				LEKOACBCJOE.Append(item.Key);
				LEKOACBCJOE.Append("-");
				LEKOACBCJOE.Append(item.Value);
				LEKOACBCJOE.Append("\r\n");
			}
			string text2 = $"{Application.persistentDataPath}/MemoryLog/";
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			text2 = text2 + text + ".txt";
			text2 = text2.Replace("\\", "/");
			File.WriteAllText(text2, LEKOACBCJOE.ToString());
			LEKOACBCJOE.Clear();
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public void HBADCEFODGB(OMGFOELOPJF OINGEAGOEFI)
	{
		if (!BMMMEGLENLD.Contains(OINGEAGOEFI))
		{
			BMMMEGLENLD.Add(OINGEAGOEFI);
		}
	}

	private void KCKLJFNLJID()
	{
		if (BFJHFLOIEKL == null)
		{
			return;
		}
		float num = (float)BFJHFLOIEKL() / 1048576f;
		for (int num2 = BLFOEJILJML.levels.Count - 1; num2 <= 0; num2--)
		{
			if (num >= (float)BLFOEJILJML.levels.get_Item(num2).Value)
			{
				foreach (OMGFOELOPJF item in BMMMEGLENLD)
				{
					item.JGAOGPNHHEG(BLFOEJILJML.levels.get_Item(num2));
				}
				break;
			}
		}
	}

	public override void GHPCAEGMIMN()
	{
		if (!(BLFOEJILJML == null))
		{
			ANKABIPDNEG = BLFOEJILJML.interval;
			HGDMAFBJOGM = true;
		}
	}

	public override void FLEEKHBILKG()
	{
		if (BLFOEJILJML == null)
		{
			string lOFOELMBDBM = LODNKCGLIPG.KKADIAIBFPI();
			GBHJEKIGIJP(lOFOELMBDBM);
		}
	}
}
