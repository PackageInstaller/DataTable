using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OKDOPPGPADJ : COJCNPDKJBH, INMFMEFPLDH
{
	[CompilerGenerated]
	private sealed class HGPOHMFAGGO
	{
		public bool rotation;

		public HGPOHMFAGGO()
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

	[CompilerGenerated]
	private sealed class KGGHGCLCPJJ
	{
		public int captured;

		public HGPOHMFAGGO CS_0024_003C_003E8__locals1;

		internal string HNIPFDAMIOC()
		{
			return PNIPJOEBPDJ(captured, CS_0024_003C_003E8__locals1.rotation);
		}

		public KGGHGCLCPJJ()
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

	private const float ELJCMFPINLE = 14f;

	private const float BLENPOIKDIG = 96f;

	private const float BBHLEPNJBAP = 20f;

	private const float EGOAMHJFKBB = 40f;

	private const string KNHKALGGCKC = "0.###";

	public string OOMPMKEGHFJ => "相机";

	private static Camera PJGIMOGAPPF
	{
		get
		{
			RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
			if (runtimeCharacterTimelineTestCameraManager == null || BarrackHelper.JPLAOKPLEJF == null)
			{
				return null;
			}
			return runtimeCharacterTimelineTestCameraManager.HCLHKANHJGB;
		}
	}

	private static void JHBGDFEEPMN(PDKKCMKOBFH ILNNHDBMNMF, string NKBLLIDEIHL, Color ECDIGNMDEJK, Func<string> NEBONKLGHPI, float DJPAADDKPIC = 14f)
	{
		using (ILNNHDBMNMF.KNMOONJHJPI(0f, 20f))
		{
			ILNNHDBMNMF.ODABMLGKIBL(NKBLLIDEIHL, 12, ECDIGNMDEJK).FHOHKHLGAMM(DJPAADDKPIC, 0f);
			ILNNHDBMNMF.ODABMLGKIBL(NEBONKLGHPI(), 12, GFHFGNBNGKC.ODABMLGKIBL, NEBONKLGHPI).FHOHKHLGAMM(96f, 0f);
		}
	}

	private static float KDFNNAEBFFF(float DHGMFPJDFNG)
	{
		return Mathf.Repeat(DHGMFPJDFNG + 180f, 360f) - 180f;
	}

	private static string JOIKFMLJLPC()
	{
		Camera camera = PJGIMOGAPPF;
		if (!(camera != null))
		{
			return "--";
		}
		return camera.fieldOfView.ToString("0.#");
	}

	private static string BDBEFJPGCJM()
	{
		RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestCameraManager == null)
		{
			return "机位：--";
		}
		if (!runtimeCharacterTimelineTestCameraManager.DLKPIMNGCPO)
		{
			return "机位：timeline";
		}
		return "机位：漫游";
	}

	private static void GLFOGJLPBAL(PDKKCMKOBFH ILNNHDBMNMF, string FGEANDDHBBM, bool LLKOLAIIBDB)
	{
		HGPOHMFAGGO hGPOHMFAGGO = new HGPOHMFAGGO();
		hGPOHMFAGGO.rotation = LLKOLAIIBDB;
		ILNNHDBMNMF.ODABMLGKIBL(FGEANDDHBBM, 12, GFHFGNBNGKC.IIKACOPPOAI);
		string[] array = new string[3] { "X", "Y", "Z" };
		Color[] array2 = new Color[3]
		{
			GFHFGNBNGKC.NOILGBDPCPG,
			GFHFGNBNGKC.NGIKCFMANAC,
			GFHFGNBNGKC.GAILBCOOKJD
		};
		for (int i = 0; i < 3; i++)
		{
			KGGHGCLCPJJ CS_0024_003C_003E8__locals4 = new KGGHGCLCPJJ();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = hGPOHMFAGGO;
			CS_0024_003C_003E8__locals4.captured = i;
			JHBGDFEEPMN(ILNNHDBMNMF, array[i], array2[i], () => PNIPJOEBPDJ(CS_0024_003C_003E8__locals4.captured, CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1.rotation));
		}
	}

	private static string PNIPJOEBPDJ(int AINAKKLMPEA, bool LLKOLAIIBDB)
	{
		Camera camera = PJGIMOGAPPF;
		if (camera == null)
		{
			return "--";
		}
		Vector3 vector = (LLKOLAIIBDB ? camera.transform.eulerAngles : camera.transform.position);
		float num = AINAKKLMPEA switch
		{
			1 => vector.y, 
			0 => vector.x, 
			_ => vector.z, 
		};
		return (LLKOLAIIBDB ? KDFNNAEBFFF(num) : num).ToString("0.###");
	}

	public void LCDPGLOIAGK(PDKKCMKOBFH ILNNHDBMNMF)
	{
		if (PJGIMOGAPPF == null)
		{
			ILNNHDBMNMF.ODABMLGKIBL("相机没起来", 12, GFHFGNBNGKC.IIKACOPPOAI);
			return;
		}
		using (ILNNHDBMNMF.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.HFMCDDPKIHL;
			st.LPLBCMMCIGL = 8f;
			st.AMIGGLGELMO = 6f;
		}))
		{
			using (ILNNHDBMNMF.HEJPILMKMAL(0f, 0f, GMMOMGEMNBG: true))
			{
				ILNNHDBMNMF.ODABMLGKIBL("相机 [TestSceneCamera]", 12, GFHFGNBNGKC.IIKACOPPOAI);
				ILNNHDBMNMF.ODABMLGKIBL(BDBEFJPGCJM(), 12, GFHFGNBNGKC.IIKACOPPOAI, BDBEFJPGCJM);
				GLFOGJLPBAL(ILNNHDBMNMF, "坐标", LLKOLAIIBDB: false);
				GLFOGJLPBAL(ILNNHDBMNMF, "旋转(度)", LLKOLAIIBDB: true);
				ILNNHDBMNMF.JLGEDILCNOB();
				JHBGDFEEPMN(ILNNHDBMNMF, "FOV", GFHFGNBNGKC.IIKACOPPOAI, JOIKFMLJLPC, 40f);
			}
		}
	}

	public OKDOPPGPADJ()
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
