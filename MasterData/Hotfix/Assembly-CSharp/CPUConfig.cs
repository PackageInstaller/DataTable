using System;
using System.Collections.Generic;
using UnityEngine;

public class CPUConfig : ScriptableObject
{
	[Serializable]
	public class VendorCPU
	{
		public int m_rank;

		public string m_vendor;

		public string m_name;

		public string m_partName;

		public VendorCPU(int LLHOLOLDGHL, string HKDIDMOHDJJ, string LOFOELMBDBM, string OGPDOHIMLDG)
		{
			m_rank = LLHOLOLDGHL;
			m_vendor = HKDIDMOHDJJ;
			m_name = LOFOELMBDBM;
			m_partName = OGPDOHIMLDG;
		}
	}

	[Serializable]
	public class Hardware
	{
		public int androidDeviceRankBegin;

		public int androidDeviceRankEnd;

		public int androidCpuRankBegin;

		public int androidCpuRankEnd;

		public int coreCount;

		public int frequency;

		public int memorySize;

		public Hardware()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	public class HardwareSetting
	{
		public Hardware[] m_Ranks;

		public HardwareSetting()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	public class DeviceModel
	{
		public string m_deviceModel;

		public float m_fps;

		public int m_rank;

		public DeviceModel(string KJPKDDICPGN, float DJINCACAAPC, int LLHOLOLDGHL)
		{
			m_deviceModel = KJPKDDICPGN;
			m_fps = DJINCACAAPC;
			m_rank = LLHOLOLDGHL;
		}
	}

	public HardwareSetting m_settings = new HardwareSetting
	{
		m_Ranks = new Hardware[3]
		{
			new Hardware
			{
				coreCount = 8,
				frequency = 2800,
				memorySize = 6144
			},
			new Hardware
			{
				coreCount = 6,
				frequency = 2400,
				memorySize = 6144
			},
			new Hardware
			{
				coreCount = 4,
				frequency = 2000,
				memorySize = 4096
			}
		}
	};

	public List<VendorCPU> m_listVendor = new List<VendorCPU>();

	[HideInInspector]
	public Dictionary<int, List<VendorCPU>> m_dictRankVendor = new Dictionary<int, List<VendorCPU>>();

	[HideInInspector]
	public Dictionary<string, List<VendorCPU>> m_dictNameVendor = new Dictionary<string, List<VendorCPU>>();

	[NonSerialized]
	private bool m_init;

	public void LPGHBBNLIFA()
	{
		if (m_init)
		{
			return;
		}
		foreach (VendorCPU item in m_listVendor)
		{
			if (!m_dictNameVendor.ContainsKey(item.m_vendor))
			{
				m_dictNameVendor.set_Item(item.m_vendor, new List<VendorCPU>());
			}
			m_dictNameVendor.get_Item(item.m_vendor).Add(item);
		}
		m_init = true;
	}
}
