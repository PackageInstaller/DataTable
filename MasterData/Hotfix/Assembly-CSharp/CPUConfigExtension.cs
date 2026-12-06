using System;
using System.Collections.Generic;
using UnityEngine;

public class CPUConfigExtension : ScriptableObject
{
	[Serializable]
	public class CPUPartNumInfo
	{
		public string m_cpuName;

		public string m_cpuPartName;

		public CPUPartNumInfo(string GNNFDHPLNEI, string IGMFDOGBEGH)
		{
			m_cpuName = GNNFDHPLNEI;
			m_cpuPartName = IGMFDOGBEGH;
		}
	}

	public List<CPUPartNumInfo> m_cpuPartList = new List<CPUPartNumInfo>();

	public Dictionary<string, string> m_cpuPartDict = new Dictionary<string, string>();

	public void ECIBMLAFFJN()
	{
		m_cpuPartList.Add(new CPUPartNumInfo("SDM8Gen2", "SM8550"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM8+Gen1", "SM8475"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM8Gen1", "SM8450"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM8+", "SM8450"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM8", "SM8450"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM888+", "SM8350-AC"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM888", "SM8350"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM870", "SM8250-AC"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM865+", "SM8250-AB"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM865", "SM8250"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM860", "SM8150"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM855+", "SM8150-AC"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM855", "SM8150"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM845", "SM845"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM835", "8998"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM821", "8996Pro"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM820", "8996"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM810", "8994"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM7+Gen2", "SM7475-AB"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM7Gen1", "SM7450-AB"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM780G", "SM7350-AB"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM778G", "SM7325"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM768G", "SM7250-AC"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM765G", "SM7150-AB-"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM765G", "SM7250-AB-"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM765", "SM7250-AA"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM750", "SM7225"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM732G", "SM7150-AC"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM730G", "SM7150-AB"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM730", "SM7150-AA"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM712", "SDM712"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM710", "SDM710"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM675", "SM6150"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM670", "SDM670"));
		m_cpuPartList.Add(new CPUPartNumInfo("SDM665", "SM6125"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioX25", "MT6797"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioX27", "MT6797X"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioP60", "MT6771"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioX30", "MT6799"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioG70", "MT6769V/CB"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioG80", "MT6769V/CU"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioG85", "MT6769Z"));
		m_cpuPartList.Add(new CPUPartNumInfo("HelioG90T", "MT6785"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity720", "MT6853V"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity800U", "MT6853T"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity800", "MT6873V"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity6020", "Dimensity6020"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity810", "MT6833P"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity820", "MT6875"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1000C", "MT6883Z/CZA"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1000", "MT6885"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1000L", "MT6885Z"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1000+", "MT6889Z"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity900", "MT6877V/ZA"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity920", "MT6877V/TZA"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity930", "MT6855"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1050", "MT6879"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1080", "MT6877V/TTZA"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1100", "MT6891Z"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1200", "MT6893"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity1300", "MT6893Z"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity7020", "MT6886"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity7050", "MT6886"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity7200", "MT6886"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity8000", "MT6895"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity8050", "MT6895"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity8100", "MT6895Z"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity8200", "MT6896"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity9000", "MT6983"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity9000+", "MT6983"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity9200", "MT6985"));
		m_cpuPartList.Add(new CPUPartNumInfo("Dimensity9200+", "MT6985Z"));
	}

	public string DBFCDICDFLH(string GNNFDHPLNEI)
	{
		if (m_cpuPartDict.Count == 0)
		{
			for (int i = 0; i < m_cpuPartList.Count; i++)
			{
				m_cpuPartDict.set_Item(m_cpuPartList.get_Item(i).m_cpuName, m_cpuPartList.get_Item(i).m_cpuPartName);
			}
		}
		string value = null;
		m_cpuPartDict.TryGetValue(GNNFDHPLNEI, out value);
		if (value != null)
		{
			return value;
		}
		return GNNFDHPLNEI;
	}
}
