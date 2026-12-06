using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace DarkSpace;

public class CameraDataShowMono : DzMonoDebugBase<CameraDataShowMono>
{
	[Serializable]
	public class CameraShowData
	{
		public uint ID;

		public int Length;

		public int Range;

		public uint CanStack;

		public uint Priority;

		private Color JNAOEIEMMII()
		{
			if (DMAIBPDOCDD.OAENGIFIFHA != null && ID != 0)
			{
				if (CLOPMBLADPB)
				{
					if (CanStack == 1)
					{
						return Color.red;
					}
				}
				else if (APIENHLCEBN == ID)
				{
					return Color.red;
				}
			}
			return Color.white;
		}

		public CameraShowData()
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

	[SerializeField]
	private DzCameraSettingData _settingData = new DzCameraSettingData();

	private static uint APIENHLCEBN;

	private static bool CLOPMBLADPB;

	private static bool NODJJDIKLAE;

	[JDIMOFDFJIA]
	[SerializeField]
	private int defaultRange;

	[SerializeField]
	[JDIMOFDFJIA]
	private int defaultLength;

	[SerializeField]
	private List<CameraShowData> _cameraData = new List<CameraShowData>();

	public int LengthOffSet;

	private void FOBPHMPPKEK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_settingData = (DzCameraSettingData)DKMPBDOFJNA.PGLIFEADPLM;
		NODJJDIKLAE = _settingData.FocusType.Equals(OGOEBMNDMNN.Max);
		_cameraData.Clear();
		if (NODJJDIKLAE)
		{
			return;
		}
		defaultRange = DMAIBPDOCDD.OAENGIFIFHA.CJHIMFBFGLM().IOGPPMLPBDE;
		defaultLength = DMAIBPDOCDD.OAENGIFIFHA.CJHIMFBFGLM().LFBGOBBCKDE;
		APIENHLCEBN = DMAIBPDOCDD.OAENGIFIFHA.MNJNGKAMJCG();
		if (APIENHLCEBN == 0)
		{
			return;
		}
		PEFHFPNAHAL dataById = LKPKEOCIFAI.PHGEJIPLAGF.GetDataById(APIENHLCEBN);
		CLOPMBLADPB = dataById != null && dataById.OAEKOHMPPFP == 1;
		foreach (uint item in DMAIBPDOCDD.OAENGIFIFHA.EIFAOPKDPDM())
		{
			PEFHFPNAHAL dataById2 = LKPKEOCIFAI.PHGEJIPLAGF.GetDataById(item);
			_cameraData.Add(ELMCIJDFFIF(dataById2));
		}
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110014u, FOBPHMPPKEK);
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110014u, FOBPHMPPKEK);
	}

	private CameraShowData ELMCIJDFFIF(PEFHFPNAHAL EPIGBJAKIKC)
	{
		return new CameraShowData
		{
			ID = EPIGBJAKIKC.IHCHOJFOAAJ,
			Length = EPIGBJAKIKC.JKGKBGCPPDN * 100,
			Range = EPIGBJAKIKC.FMDDONDECMJ,
			CanStack = EPIGBJAKIKC.OAEKOHMPPFP,
			Priority = EPIGBJAKIKC.OFEAMDIDEMG
		};
	}

	public void MBOMPLAAIKP()
	{
		DMAIBPDOCDD.OAENGIFIFHA.JLOJKPMJHAM(LengthOffSet);
		defaultRange = DMAIBPDOCDD.OAENGIFIFHA.CJHIMFBFGLM().IOGPPMLPBDE;
		defaultLength = DMAIBPDOCDD.OAENGIFIFHA.CJHIMFBFGLM().LFBGOBBCKDE;
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区相机工具";
	}
}
