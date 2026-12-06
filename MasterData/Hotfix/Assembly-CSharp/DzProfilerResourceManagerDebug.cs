using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommonFrameWork;
using UnityEngine;

public class DzProfilerResourceManagerDebug : MonoBehaviour
{
	private const int DOPNGLLDMFA = 0;

	private const int FNDFEOGPKFB = 10;

	private const int POCABBDLPKD = 20;

	private const int PCCHAIBNFGF = 30;

	[SerializeField]
	private string[] mSampleA;

	[SerializeField]
	private string[] mSampleB;

	[SerializeField]
	private string[] mCompareAB;

	private string[] BNNKBHLMJBI()
	{
		List<string> list = new List<string>();
		Dictionary<string, List<string>> dictionary = Singleton<AHLDGDCHIPA>.Instance.JEHFEJBGBOC();
		if (dictionary != null && dictionary.Count > 0)
		{
			foreach (KeyValuePair<string, List<string>> item in dictionary)
			{
				foreach (string item2 in item.Value)
				{
					list.Add($"{item}-{item2}");
				}
			}
		}
		return list.ToArray();
	}

	private void IDMPCFCPJMI()
	{
		string[] array = mCompareAB;
		if (array != null && array.Length != 0)
		{
			string path = "Logs/CompareProfilerReferenceSampleAB_" + DateTime.Now.ToString("yyyy-MM-dd_hh-mm-ss");
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(path, string.Join(Environment.NewLine, mCompareAB));
		}
	}

	private void KACLBCNPGGE()
	{
		mSampleA = BNNKBHLMJBI();
	}

	public DzProfilerResourceManagerDebug()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void AAFDMPANPDH()
	{
		if (mSampleA == null || mSampleB == null)
		{
			return;
		}
		List<string> list = mSampleA.ToList();
		List<string> list2 = mSampleB.ToList();
		foreach (string item in list)
		{
			list2.Remove(item);
		}
		if (list2.Count <= 0)
		{
			list2.Add("AB采样相同");
		}
		mCompareAB = list2.ToArray();
	}

	private void AKAKJFFMCMM()
	{
		mSampleB = BNNKBHLMJBI();
	}
}
