using System;
using System.Collections.Generic;
using GF.DarKov;
using UnityEngine;

public static class FKBGOKFMLFD
{
	public sealed class PONEGPFOHOL
	{
		public string MJLOJFKOEED;

		public float OLCCKIFEKOG;

		public float ECFJNJHLJDG;

		public bool? JBIEOPHCHIP;

		public string OMLJOLDNBOE;

		public Func<DarKovAimConfig, float> KKLDFPFNJJH;

		public Action<DarKovAimConfig, float> MCMLNCNPHLO;

		public PONEGPFOHOL()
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

	public static readonly PONEGPFOHOL[] LDLNLDKLPCA = new PONEGPFOHOL[15]
	{
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "WASD瞬切夹角阈值(度)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 180f,
			JBIEOPHCHIP = false,
			OMLJOLDNBOE = "DarKovAimV2_WasdTurnSnapAngleDeg",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.WasdTurnSnapAngleDeg,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.WasdTurnSnapAngleDeg = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "PC准星灵敏度(1=跟手)",
			OLCCKIFEKOG = 0.1f,
			ECFJNJHLJDG = 1f,
			JBIEOPHCHIP = false,
			OMLJOLDNBOE = "DarKovAimV2_PcCrosshairSensitivity",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.PcCrosshairSensitivity,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.PcCrosshairSensitivity = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "无准星移动回正角速度(度/秒)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 3600f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimLineRecenterAngularSpeedDeg",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimLineRecenterAngularSpeedDeg,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimLineRecenterAngularSpeedDeg = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "移动积蓄取消阈值(秒)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 10f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimRecenterMoveHoldSeconds",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimRecenterMoveHoldSeconds,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimRecenterMoveHoldSeconds = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "回正后准星初始距离(米)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 100f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimRecenterCursorDistance",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimRecenterCursorDistance,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimRecenterCursorDistance = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "基础灵敏度(1=拖多少走多少)",
			OLCCKIFEKOG = 0.05f,
			ECFJNJHLJDG = 30f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimBaseSensitivity",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimBaseSensitivity,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimBaseSensitivity = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "快甩额外加速倍数",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 50f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimAccelSensitivity",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimAccelSensitivity,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimAccelSensitivity = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "快甩判定-甩动距离(杆量)",
			OLCCKIFEKOG = 0.05f,
			ECFJNJHLJDG = 10f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimFlickDistance",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimFlickDistance,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimFlickDistance = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "快甩判定-甩动时间(秒)",
			OLCCKIFEKOG = 0.02f,
			ECFJNJHLJDG = 2f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimFlickTime",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimFlickTime,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimFlickTime = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "加速释放时间(秒)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 2f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimBoostReleaseTime",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimBoostReleaseTime,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimBoostReleaseTime = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "拖至最大敏感度时间(秒)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 2f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimSensitivityRampTime",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimSensitivityRampTime,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimSensitivityRampTime = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "手指速度防抖窗口(秒)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 1f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimDragSpeedSmoothTime",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimDragSpeedSmoothTime,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimDragSpeedSmoothTime = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "手抖死区(杆量)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 0.1f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimCursorMoveDeadzone",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimCursorMoveDeadzone,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimCursorMoveDeadzone = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "瞄准点离角色距离(米)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 100f,
			JBIEOPHCHIP = true,
			OMLJOLDNBOE = "DarKovAimV2_AimLineSpotWorldDistance",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.AimLineSpotWorldDistance,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.AimLineSpotWorldDistance = v;
			}
		},
		new PONEGPFOHOL
		{
			MJLOJFKOEED = "跟随相机阻尼(总值)",
			OLCCKIFEKOG = 0f,
			ECFJNJHLJDG = 20f,
			JBIEOPHCHIP = null,
			OMLJOLDNBOE = "DarKovAimV2_CameraFollowDamping",
			KKLDFPFNJJH = (DarKovAimConfig c) => c.CameraFollowDamping,
			MCMLNCNPHLO = (DarKovAimConfig c, float v) =>
			{
				c.CameraFollowDamping = v;
			}
		}
	};

	private static readonly Dictionary<string, float> PABPIGFEOHL = new Dictionary<string, float>();

	private static bool OCNCPJMNMDM;

	public static void HEFNMPNECFI(PONEGPFOHOL AKOPIEPIMGE, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = Mathf.Clamp(IMBDBDFDNLH, AKOPIEPIMGE.OLCCKIFEKOG, AKOPIEPIMGE.ECFJNJHLJDG);
		IMBDBDFDNLH = (float)Mathf.RoundToInt(IMBDBDFDNLH * 1000f) / 1000f;
		AKOPIEPIMGE.MCMLNCNPHLO(DarKovAimConfig.Runtime, IMBDBDFDNLH);
		PlayerPrefs.SetFloat(AKOPIEPIMGE.OMLJOLDNBOE, IMBDBDFDNLH);
	}

	public static float BDCJABPHONE(PONEGPFOHOL AKOPIEPIMGE)
	{
		return AKOPIEPIMGE.KKLDFPFNJJH(DarKovAimConfig.Runtime);
	}

	public static float BCICFDPAOJE(PONEGPFOHOL AKOPIEPIMGE, float GIANBBJADPH)
	{
		return Mathf.Lerp(AKOPIEPIMGE.OLCCKIFEKOG, AKOPIEPIMGE.ECFJNJHLJDG, Mathf.Clamp01(GIANBBJADPH));
	}

	public static float OMJCOOGGPJB(PONEGPFOHOL AKOPIEPIMGE)
	{
		if (!PABPIGFEOHL.TryGetValue(AKOPIEPIMGE.OMLJOLDNBOE, out var value))
		{
			return BDCJABPHONE(AKOPIEPIMGE);
		}
		return value;
	}

	public static float BDOIKGFFFLP(PONEGPFOHOL AKOPIEPIMGE, float IMBDBDFDNLH)
	{
		if (AKOPIEPIMGE.ECFJNJHLJDG <= AKOPIEPIMGE.OLCCKIFEKOG)
		{
			return 0f;
		}
		return Mathf.Clamp01((IMBDBDFDNLH - AKOPIEPIMGE.OLCCKIFEKOG) / (AKOPIEPIMGE.ECFJNJHLJDG - AKOPIEPIMGE.OLCCKIFEKOG));
	}

	public static void KJJDCAEPAGF(DarKovAimConfig OHOBGIGFMNL)
	{
		if (OCNCPJMNMDM || OHOBGIGFMNL == null)
		{
			return;
		}
		OCNCPJMNMDM = true;
		PONEGPFOHOL[] lDLNLDKLPCA = LDLNLDKLPCA;
		foreach (PONEGPFOHOL pONEGPFOHOL in lDLNLDKLPCA)
		{
			PABPIGFEOHL.set_Item(pONEGPFOHOL.OMLJOLDNBOE, pONEGPFOHOL.KKLDFPFNJJH(OHOBGIGFMNL));
			if (PlayerPrefs.HasKey(pONEGPFOHOL.OMLJOLDNBOE))
			{
				float value = PlayerPrefs.GetFloat(pONEGPFOHOL.OMLJOLDNBOE);
				pONEGPFOHOL.MCMLNCNPHLO(OHOBGIGFMNL, Mathf.Clamp(value, pONEGPFOHOL.OLCCKIFEKOG, pONEGPFOHOL.ECFJNJHLJDG));
			}
		}
	}

	public static string GDKNILNOIIE(float IMBDBDFDNLH)
	{
		return IMBDBDFDNLH.ToString("0.###");
	}
}
