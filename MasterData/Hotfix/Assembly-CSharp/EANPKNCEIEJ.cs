using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public class EANPKNCEIEJ
{
	private Dictionary<string, Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>>> ELPCHDDGFPI = new Dictionary<string, Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>>>(50);

	public void EIBHFOGAMMM()
	{
		ELPCHDDGFPI.Clear();
	}

	public bool CMMDDELEOHF(string JJHIEGJDPCP, string LJOKKHADJFE)
	{
		if (!ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		return value.ContainsKey(LJOKKHADJFE);
	}

	protected void JHHFOIFLAAO(Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> FEJNILNCPEL, Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> BHPNAHLMIHE)
	{
		if (BHPNAHLMIHE == null)
		{
			UnityEngine.Debug.LogError("拷贝对象为NULL");
			return;
		}
		BHPNAHLMIHE?.Clear();
		foreach (KeyValuePair<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> item in FEJNILNCPEL)
		{
			string key = item.Key;
			Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> value = null;
			if (!BHPNAHLMIHE.TryGetValue(key, out value))
			{
				value = new Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>();
				BHPNAHLMIHE.Add(key, value);
			}
			foreach (KeyValuePair<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> item2 in item.Value)
			{
				MBANJPOFLLO.JHPLLNEMJFF key2 = item2.Key;
				BIBLBFIHEGK value2 = item2.Value;
				if (!value.ContainsKey(key2))
				{
					value.Add(key2, value2);
				}
			}
		}
	}

	private bool PGBHIKIOPDK(Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> JILDMOAHKOH, Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> PJBLNEONJCA, out Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> DLPMMHAHFCI, HashSet<MBANJPOFLLO.JHPLLNEMJFF> FCGCLHIAHIA = null)
	{
		DLPMMHAHFCI = new Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>>();
		JHHFOIFLAAO(JILDMOAHKOH, DLPMMHAHFCI);
		Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> dictionary = new Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>>(PJBLNEONJCA);
		JHHFOIFLAAO(PJBLNEONJCA, dictionary);
		foreach (KeyValuePair<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> item in JILDMOAHKOH)
		{
			Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> value = item.Value;
			if (!DLPMMHAHFCI.TryGetValue(item.Key, out var value2))
			{
				continue;
			}
			foreach (KeyValuePair<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> item2 in value)
			{
				if (FCGCLHIAHIA != null && !FCGCLHIAHIA.Contains(item2.Key))
				{
					value2.Remove(item2.Key);
				}
			}
		}
		foreach (KeyValuePair<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> item3 in DLPMMHAHFCI)
		{
			string key = item3.Key;
			if (!dictionary.TryGetValue(key, out var value3))
			{
				continue;
			}
			foreach (KeyValuePair<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> item4 in item3.Value)
			{
				MBANJPOFLLO.JHPLLNEMJFF key2 = item4.Key;
				BIBLBFIHEGK value4 = item4.Value;
				if (value3.TryGetValue(key2, out var value5))
				{
					value4.LAIONACKLAH(value5);
				}
			}
		}
		return true;
	}

	public void EIBHFOGAMMM(string LCHEENAAGGA)
	{
		ELPCHDDGFPI.TryGetValue(LCHEENAAGGA, out var value);
		value?.Clear();
	}

	private bool PGBHIKIOPDK((string a, string b) NCOLMEDOOPD, HashSet<MBANJPOFLLO.JHPLLNEMJFF> FCGCLHIAHIA, out Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> DLPMMHAHFCI)
	{
		if (!ELPCHDDGFPI.TryGetValue(NCOLMEDOOPD.a, out var value) || !ELPCHDDGFPI.TryGetValue(NCOLMEDOOPD.b, out var value2))
		{
			DLPMMHAHFCI = null;
			return false;
		}
		return PGBHIKIOPDK(value2, value, out DLPMMHAHFCI, FCGCLHIAHIA);
	}

	public void BODGGEIHLON((string a, string b) DIIACNDBBAD, (string a, string b) JNHENNBEPJA, HashSet<MBANJPOFLLO.JHPLLNEMJFF> FCGCLHIAHIA)
	{
		if (!PGBHIKIOPDK(DIIACNDBBAD, FCGCLHIAHIA, out var DLPMMHAHFCI) || !PGBHIKIOPDK(JNHENNBEPJA, FCGCLHIAHIA, out var DLPMMHAHFCI2))
		{
			UnityEngine.Debug.LogError("比较失败，请检测是否达成导出的最低限需求");
			return;
		}
		PGBHIKIOPDK(DLPMMHAHFCI2, DLPMMHAHFCI, out var DLPMMHAHFCI3);
		KKNMNEIBIGP(DLPMMHAHFCI3, out var MHPMIFPKFAA);
		KJIMLAEGLNK(MHPMIFPKFAA);
	}

	private void KKNMNEIBIGP(Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> ENJBHIMCLOE, out List<BIBLBFIHEGK> MHPMIFPKFAA)
	{
		MHPMIFPKFAA = new List<BIBLBFIHEGK>();
		int num = 0;
		foreach (KeyValuePair<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> item in ENJBHIMCLOE)
		{
			foreach (KeyValuePair<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> item2 in item.Value)
			{
				BIBLBFIHEGK value = item2.Value;
				if (value.FGEAMGGKPMF > 0)
				{
					value.IEHIOEDNFAH = num++;
					MHPMIFPKFAA.Add(value);
				}
			}
		}
		MHPMIFPKFAA.Sort((BIBLBFIHEGK a, BIBLBFIHEGK b) => (a.IEHIOEDNFAH + (int)a.LCHEENAAGGA * 10000).CompareTo(b.IEHIOEDNFAH + (int)b.LCHEENAAGGA * 10000));
	}

	private void EONEGAIBFIA(StringBuilder KJENKDJNDOO)
	{
		string text = "Assets/../TempOutput/OutPut.txt";
		Directory.CreateDirectory(Path.GetDirectoryName(text));
		if (!File.Exists(text))
		{
			using (File.Create(text))
			{
				Console.WriteLine("文件已创建: " + text);
			}
		}
		File.WriteAllText(text, string.Empty);
		using (StreamWriter streamWriter = new StreamWriter(text, append: true))
		{
			streamWriter.Write(KJENKDJNDOO.ToString());
		}
		Process.Start("notepad.exe", text);
	}

	public void KJIMLAEGLNK(List<BIBLBFIHEGK> MHPMIFPKFAA)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (MHPMIFPKFAA == null || MHPMIFPKFAA.Count <= 0)
		{
			stringBuilder.Append("无任何内容输出");
		}
		else
		{
			int num = 0;
			foreach (BIBLBFIHEGK item in MHPMIFPKFAA)
			{
				num++;
				stringBuilder.Append($" [No.{num} \n ");
				stringBuilder.Append($" Type = {item.LCHEENAAGGA} ");
				stringBuilder.Append(" path = " + item.LPKNPCOLKDJ + "  ");
				stringBuilder.Append($" RefCount = {item.FGEAMGGKPMF}  ");
				if (item.JFAHDLAMNMF.Count > 0)
				{
					stringBuilder.Append(" loadStackTrace = " + item.JFAHDLAMNMF.First() + "  ]");
				}
				stringBuilder.Append("\n");
			}
		}
		EONEGAIBFIA(stringBuilder);
	}

	public void LAANNJGKGFA((string a, string b) DIIACNDBBAD, HashSet<MBANJPOFLLO.JHPLLNEMJFF> FCGCLHIAHIA)
	{
		if (!PGBHIKIOPDK(DIIACNDBBAD, FCGCLHIAHIA, out var DLPMMHAHFCI))
		{
			UnityEngine.Debug.LogError("比较失败，请检测是否达成导出的最低限需求");
			return;
		}
		KKNMNEIBIGP(DLPMMHAHFCI, out var MHPMIFPKFAA);
		KJIMLAEGLNK(MHPMIFPKFAA);
	}

	public void BMHNFIHMHCD(string LCHEENAAGGA, MBANJPOFLLO.JHPLLNEMJFF LMBHOHNMDID, AHLDGDCHIPA.DDNLDIFHMHD OBEHNOOLDJK)
	{
		Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>> value = null;
		if (!ELPCHDDGFPI.TryGetValue(LCHEENAAGGA, out value))
		{
			value = new Dictionary<string, Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>>();
			ELPCHDDGFPI.Add(LCHEENAAGGA, value);
		}
		Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK> value2 = null;
		if (!value.TryGetValue(OBEHNOOLDJK.LPKNPCOLKDJ, out value2))
		{
			value2 = new Dictionary<MBANJPOFLLO.JHPLLNEMJFF, BIBLBFIHEGK>();
			value.Add(OBEHNOOLDJK.LPKNPCOLKDJ, value2);
		}
		BIBLBFIHEGK value3 = null;
		if (!value2.TryGetValue(LMBHOHNMDID, out value3))
		{
			value3 = BIBLBFIHEGK.NOAKAPAGHLE(LMBHOHNMDID, OBEHNOOLDJK.LPKNPCOLKDJ);
			value2.Add(LMBHOHNMDID, value3);
		}
		value3.BMHNFIHMHCD(OBEHNOOLDJK);
	}
}
