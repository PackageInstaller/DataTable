using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DzProfilerAddressableDebug : MonoBehaviour
{
	private const int DOPNGLLDMFA = 0;

	private const int FNDFEOGPKFB = 10;

	private const int POCABBDLPKD = 20;

	private const int PCCHAIBNFGF = 30;

	private const int BAAOCPLAIAB = 40;

	[SerializeField]
	private string[] mSampleA;

	[SerializeField]
	private string[] mSampleB;

	[SerializeField]
	private string[] mCompareAB;

	private void HKGEPDLCEIK()
	{
		mSampleB = BHKGCEDPIGH();
	}

	private void JENLEDAECHI()
	{
		Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH("Assets/Scene/Empty.unity", LoadSceneMode.Single, null, null, (object o) =>
		{
			APCFNMEIDEM.NIJCKENBIHJ();
			Singleton<FBMILMFLJFI>.Instance.ClearSysData();
			Singleton<AHLDGDCHIPA>.Instance.IAOMKEPOMLD(PDENOFJOBDE: true);
			Resources.UnloadUnusedAssets();
			GC.Collect();
		});
	}

	private void AHDECDONBPN()
	{
		string[] array = mCompareAB;
		if (array != null && array.Length != 0)
		{
			string path = "Logs/CompareProfilerAddressableSampleAB_" + DateTime.Now.ToString("yyyy-MM-dd_hh-mm-ss");
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(path, string.Join(Environment.NewLine, mCompareAB));
		}
	}

	public DzProfilerAddressableDebug()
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

	private void PBJKJJHCFAF()
	{
		mSampleA = BHKGCEDPIGH();
	}

	private void KKJIAJJCABE()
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

	private string[] BHKGCEDPIGH()
	{
		List<string> list = new List<string>();
		Dictionary<string, List<string>> dictionary = Singleton<AHLDGDCHIPA>.Instance.DPKEHBDKJCC();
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
}
