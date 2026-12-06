using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ELCACGELBKM : JNNKNONBJFO
{
	[CompilerGenerated]
	private sealed class MIBAIMNAONC
	{
		public BPEAMOHJAAJ dzSceneParam;

		public ELCACGELBKM _003C_003E4__this;

		public MIBAIMNAONC()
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
	private sealed class INLDBFHBGCJ
	{
		public string sceneScenePath2;

		public MIBAIMNAONC CS_0024_003C_003E8__locals1;

		public INLDBFHBGCJ()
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

		internal void BKCCEEPOPLL(IMHOCDOPHBO scene)
		{
			NGCBIJHFHEK.NEGDMPAIGFG(CS_0024_003C_003E8__locals1.dzSceneParam.DMMMCJNEBOB, "DarKovSceneQuickLoad");
			AHPEGDPMPOL.KCAFHPALHMG();
			DFBFPIPEODI.IMEHFOJFKKB?.EBBEFOFELCI(SceneManager.GetSceneByPath(sceneScenePath2));
			CHBCNNPCEDO.HOBPOADFJMG("quickload-scene-ready", string.Empty);
			CS_0024_003C_003E8__locals1._003C_003E4__this.MPFCFALGHBJ = 1f;
			CS_0024_003C_003E8__locals1._003C_003E4__this.NJGKICPJIHN = true;
		}
	}

	private bool NJGKICPJIHN;

	private float MPFCFALGHBJ;

	private float CIGKMOLNOGN;

	private const float HIMFJNBMDJD = 60f;

	public float KFEPOFHDMJA => MPFCFALGHBJ;

	public bool EJDNGDNKGOK()
	{
		if (NJGKICPJIHN)
		{
			return true;
		}
		if (Time.realtimeSinceStartup - CIGKMOLNOGN > 60f)
		{
			Debug.LogWarning("[DarKovSceneQuickLoad] Additive scene load timeout, force finish.");
			NJGKICPJIHN = true;
		}
		return NJGKICPJIHN;
	}

	private unsafe static void KJKHJJGJLJK(string IGCJFEMAFAG)
	{
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		checked
		{
			if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_001f: Stack underflow*/)
			{
				if (/*Error near IL_0021: Stack underflow*/ >= /*Error near IL_0021: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (sbyte)/*Error near IL_0022: Stack underflow*/;
				/*Error near IL_0022: Invalid calli metadata token*/;
			}
			if (unchecked((int)/*Error near IL_003e: Stack underflow*/) > (int)/*Error near IL_0039: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (4 == 0)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_0049: Stack underflow*/ >= *(sbyte*)(nint)/*Error near IL_0045: Stack underflow*/ >> 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004e: Stack underflow*/ < /*Error near IL_004e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0050: Stack underflow*/ != /*Error near IL_0050: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0055: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0058: Stack underflow*/% checked((nint)unchecked((uint)checked((int)/*Error near IL_0056: Stack underflow*/)));
		/*Error near IL_0058: Unknown opcode: 0xB0*/;
	}

	public ELCACGELBKM(BPEAMOHJAAJ JAJMEIBNDNP)
	{
		MIBAIMNAONC mIBAIMNAONC = new MIBAIMNAONC();
		mIBAIMNAONC.dzSceneParam = JAJMEIBNDNP;
		base._002Ector();
		mIBAIMNAONC._003C_003E4__this = this;
		INLDBFHBGCJ CS_0024_003C_003E8__locals12 = new INLDBFHBGCJ();
		CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = mIBAIMNAONC;
		NJGKICPJIHN = false;
		MPFCFALGHBJ = 0f;
		CIGKMOLNOGN = Time.realtimeSinceStartup;
		AFPFFJBFNPA(Vector3.zero, CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.dzSceneParam.DMMMCJNEBOB);
		CS_0024_003C_003E8__locals12.sceneScenePath2 = "Assets/ArtsResource/Scene/ES/{0}/{0}{1}.unity";
		CS_0024_003C_003E8__locals12.sceneScenePath2 = string.Format(CS_0024_003C_003E8__locals12.sceneScenePath2, CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.dzSceneParam.DMMMCJNEBOB, NLHLGOCIKCJ._EDIT);
		OEOEHHODOMN iAFDJEGAPCB = new OEOEHHODOMN(CS_0024_003C_003E8__locals12.sceneScenePath2);
		Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN(OPAIOHOAACK.DarKovAdditive, iAFDJEGAPCB, out var _, (IMHOCDOPHBO scene) =>
		{
			NGCBIJHFHEK.NEGDMPAIGFG(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.dzSceneParam.DMMMCJNEBOB, "DarKovSceneQuickLoad");
			AHPEGDPMPOL.KCAFHPALHMG();
			DFBFPIPEODI.IMEHFOJFKKB?.EBBEFOFELCI(SceneManager.GetSceneByPath(CS_0024_003C_003E8__locals12.sceneScenePath2));
			CHBCNNPCEDO.HOBPOADFJMG("quickload-scene-ready", string.Empty);
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.MPFCFALGHBJ = 1f;
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.NJGKICPJIHN = true;
		}, JMJGIJNECIN: false);
		KJKHJJGJLJK(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.dzSceneParam.DMMMCJNEBOB);
		JCEAPMDAEGG.ABHPDOLCHJJ("DarKovSceneQuickLoad");
	}

	private void AFPFFJBFNPA(Vector3 HIBJHKBGELE, string IGCJFEMAFAG)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Not a type handle*/;
	}
}
