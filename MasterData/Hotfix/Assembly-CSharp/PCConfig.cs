using System;
using System.Collections.Generic;
using UnityEngine;

public class PCConfig : ScriptableObject
{
	[Serializable]
	public class VendorGPU
	{
		public int m_rank;

		public string m_vendor;

		public string m_name;

		public VendorGPU(int LLHOLOLDGHL, string HKDIDMOHDJJ, string LOFOELMBDBM)
		{
			m_rank = LLHOLOLDGHL;
			m_vendor = HKDIDMOHDJJ;
			m_name = LOFOELMBDBM;
		}
	}

	[Serializable]
	public class Hardware
	{
		public int DeviceRankBegin;

		public int DeviceRankEnd;

		public int GpuRankBegin;

		public int GpuRankEnd;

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

	public HardwareSetting m_DesktopSettings = new HardwareSetting
	{
		m_Ranks = new Hardware[3]
		{
			new Hardware
			{
				coreCount = 8,
				frequency = 2800,
				memorySize = 8192,
				GpuRankBegin = 0,
				GpuRankEnd = 20
			},
			new Hardware
			{
				coreCount = 4,
				frequency = 2000,
				memorySize = 8192,
				GpuRankBegin = 21,
				GpuRankEnd = 32
			},
			new Hardware
			{
				coreCount = 4,
				frequency = 2000,
				memorySize = 8192,
				GpuRankBegin = 33,
				GpuRankEnd = 40
			}
		}
	};

	public HardwareSetting m_LaptopSettings = new HardwareSetting
	{
		m_Ranks = new Hardware[3]
		{
			new Hardware
			{
				coreCount = 8,
				frequency = 2800,
				memorySize = 8192,
				GpuRankBegin = 0,
				GpuRankEnd = 10
			},
			new Hardware
			{
				coreCount = 4,
				frequency = 2000,
				memorySize = 8192,
				GpuRankBegin = 11,
				GpuRankEnd = 20
			},
			new Hardware
			{
				coreCount = 4,
				frequency = 2000,
				memorySize = 8192,
				GpuRankBegin = 21,
				GpuRankEnd = 30
			}
		}
	};

	public List<VendorGPU> m_DesktoplistVendor = new List<VendorGPU>();

	public List<VendorGPU> m_LaptoplistVendor = new List<VendorGPU>();
}
