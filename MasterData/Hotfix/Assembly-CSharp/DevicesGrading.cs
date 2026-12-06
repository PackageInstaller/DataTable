using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class DevicesGrading : MonoBehaviour
{
	public enum GLLLEKDMIHA
	{
		NONE = -1,
		High,
		Medium,
		Low
	}

	public enum OBIIHCDDKCE
	{
		NONE,
		SUPPORTED,
		NOT_SUPPORTED
	}

	public static CPUConfig m_cpuConfig = null;

	public static PCConfig m_pcConfig = null;

	private static GLLLEKDMIHA DBDNCKDLIJE = GLLLEKDMIHA.NONE;

	private static OBIIHCDDKCE NGHKAHPPENB = OBIIHCDDKCE.NONE;

	private static string IKALBJEJGDA = string.Empty;

	public static int AndroidSDKLevel = 30;

	public static GLLLEKDMIHA GEHDGIPELJC => DBDNCKDLIJE;

	public static OBIIHCDDKCE FBMNPPHOLGF => NGHKAHPPENB;

	public static string JOLDCNPENPE => IKALBJEJGDA;

	public DevicesGrading()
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

	private static bool EFFMFPFLNCF()
	{
		DBDNCKDLIJE = GLLLEKDMIHA.NONE;
		int processorCount = SystemInfo.processorCount;
		int processorFrequency = SystemInfo.processorFrequency;
		int systemMemorySize = SystemInfo.systemMemorySize;
		for (int i = 0; i < m_cpuConfig.m_settings.m_Ranks.Length; i++)
		{
			if (processorCount >= m_cpuConfig.m_settings.m_Ranks[i].coreCount && processorFrequency >= m_cpuConfig.m_settings.m_Ranks[i].frequency && systemMemorySize >= m_cpuConfig.m_settings.m_Ranks[i].memorySize)
			{
				DBDNCKDLIJE = (GLLLEKDMIHA)i;
				break;
			}
		}
		return DBDNCKDLIJE != GLLLEKDMIHA.NONE;
	}

	public static GLLLEKDMIHA IJJAGDKBCFI()
	{
		string text = SystemInfo.graphicsDeviceVendor.ToLower();
		string text2 = KBODNNOFDNO(text, SystemInfo.graphicsDeviceName.ToLower());
		if (text2 == "")
		{
			return GLLLEKDMIHA.Low;
		}
		GLLLEKDMIHA gLLLEKDMIHA = IJJAGDKBCFI(m_pcConfig.m_DesktoplistVendor, m_pcConfig.m_DesktopSettings, text, text2);
		if (gLLLEKDMIHA != GLLLEKDMIHA.NONE)
		{
			return gLLLEKDMIHA;
		}
		gLLLEKDMIHA = IJJAGDKBCFI(m_pcConfig.m_LaptoplistVendor, m_pcConfig.m_LaptopSettings, text, text2);
		if (gLLLEKDMIHA == GLLLEKDMIHA.NONE)
		{
			return GLLLEKDMIHA.Medium;
		}
		return gLLLEKDMIHA;
	}

	public static GLLLEKDMIHA OBPFDHJFDHH(ScriptableObject OHOBGIGFMNL)
	{
		m_pcConfig = OHOBGIGFMNL as PCConfig;
		if (m_pcConfig == null)
		{
			Debug.LogError("Scalability: should specify the devices grading config!");
		}
		else if (CKMPDKGMNAI())
		{
			Debug.Log("Scalability: set quality from device grade, " + DBDNCKDLIJE);
		}
		else if (EFFMFPFLNCF())
		{
			Debug.Log("Scalability: set quality from device hardware, " + DBDNCKDLIJE);
		}
		else
		{
			DBDNCKDLIJE = GLLLEKDMIHA.Low;
		}
		return DBDNCKDLIJE;
	}

	public static string KBODNNOFDNO(string EJBMFLKDKAB, string LIJHBENLLAC)
	{
		string[] array = null;
		switch (EJBMFLKDKAB)
		{
		case "nvidia":
			array = new string[3] { "rtx", "gtx", "titan" };
			break;
		case "intel":
			array = new string[1] { "arc" };
			break;
		case "ati":
			array = new string[4] { "rx", "r9", "radeon", "hd" };
			break;
		default:
			return "";
		}
		string[] array2 = LIJHBENLLAC.Split(' ');
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < array2.Length - 1; j++)
			{
				if (array2[j] == array[i])
				{
					return array2[j] + array2[j + 1];
				}
			}
		}
		return "";
	}

	public static bool FAOEJDLNMEH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private static bool CKMPDKGMNAI()
	{
		LoggerHelper.Info("SystemInfo.processorCount       = " + SystemInfo.processorCount);
		LoggerHelper.Info("SystemInfo.systemMemorySize     = " + SystemInfo.systemMemorySize);
		LoggerHelper.Info("SystemInfo.graphicsDeviceName   = " + SystemInfo.graphicsDeviceName);
		LoggerHelper.Info("SystemInfo.graphicsDeviceVendor = " + SystemInfo.graphicsDeviceVendor);
		LoggerHelper.Info("SystemInfo.processorType        = " + SystemInfo.processorType);
		LoggerHelper.Info("SystemInfo.graphicsMemorySize   = " + SystemInfo.graphicsMemorySize);
		DBDNCKDLIJE = GLLLEKDMIHA.NONE;
		DBDNCKDLIJE = IJJAGDKBCFI();
		return DBDNCKDLIJE != GLLLEKDMIHA.NONE;
	}

	public static GLLLEKDMIHA IJJAGDKBCFI(List<PCConfig.VendorGPU> NHKONKLNHBF, PCConfig.HardwareSetting JLGHAFBMMJN, string MFFIIMEFEKK, string IGFDLBLOIFK)
	{
		int num = 1000;
		for (int i = 0; i < NHKONKLNHBF.Count; i++)
		{
			PCConfig.VendorGPU vendorGPU = NHKONKLNHBF.get_Item(i);
			if (vendorGPU.m_vendor.ToLower().Equals(MFFIIMEFEKK) && vendorGPU.m_name.ToLower().Contains(IGFDLBLOIFK))
			{
				num = vendorGPU.m_rank;
				break;
			}
		}
		if (num == 1000)
		{
			return GLLLEKDMIHA.NONE;
		}
		if (num <= JLGHAFBMMJN.m_Ranks[0].GpuRankEnd && num >= JLGHAFBMMJN.m_Ranks[0].GpuRankBegin)
		{
			return GLLLEKDMIHA.High;
		}
		if (num <= JLGHAFBMMJN.m_Ranks[1].GpuRankEnd && num >= JLGHAFBMMJN.m_Ranks[1].GpuRankBegin)
		{
			return GLLLEKDMIHA.Medium;
		}
		return GLLLEKDMIHA.Low;
	}
}
