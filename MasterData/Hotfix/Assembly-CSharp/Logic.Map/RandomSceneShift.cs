using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.Serialization;

namespace Logic.Map;

public class RandomSceneShift : MonoBehaviour
{
	[Serializable]
	internal class RandomSceneEnv
	{
		[Serializable]
		internal class RandomSceneFloor
		{
			[FormerlySerializedAs("CurrentPartID")]
			public int CurrentPartIDIndex;

			public List<int> OptionPartID;

			public Vector3 Offset;

			public RandomSceneFloor()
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
		internal class RandomSceneEffect
		{
			public int CurrentPartIDIndex;

			public List<int> OptionPartID;

			public Vector3 Offset;

			public RandomSceneEffect()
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

		public RandomSceneFloor[] RandomSceneFloors = new RandomSceneFloor[0];

		public RandomSceneEffect[] RandomSceneEffects = new RandomSceneEffect[0];
	}

	[Serializable]
	internal class RandomScenePart
	{
		[Serializable]
		internal class RandomSceneSubPart
		{
			public int CurrentPartIDIndex;

			public List<int> CoverPartIDs;

			public RandomSceneSubPart()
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

		internal enum MBFKKFKNECG
		{
			Single,
			Continuation,
			Ladder,
			Left_Cover,
			Forbidden_Grid,
			Base_Grid,
			Abyss_Grid
		}

		internal enum LGLOKOOFENF
		{
			NONE,
			CC4,
			CC5,
			CC10_LEFT,
			CC10_BOTTOM,
			CC26_LEFT,
			CC26_BOTTOM,
			CC1,
			CC3,
			CC13_LEFT,
			CC13_BOTTOM,
			CC27_LEFT,
			CC27_BOTTOM,
			CC22_LEFT,
			CC22_BOTTOM,
			GIRD_TYPE8,
			UPLAND,
			MAP_EDGE,
			LADDER,
			GIRD_TYPE32,
			CC32_LEFT,
			CC32_BOTTOM,
			CC33_LEFT,
			CC33_BOTTOM,
			Empty_CC4C,
			Empty_CC5C,
			Empty_CC10CLeft,
			Empty_CC10CBottom,
			Empty_CC26CLeft,
			Empty_CC26CBottom,
			Half_CC5C,
			Half_CC26CLeft,
			Half_CC26CBottom,
			CC21_LEFT,
			CC21_BOTTOM,
			CC35_LEFT,
			CC35_BOTTOM,
			CC1005_LEFT,
			CC1005_BOTTOM,
			CC1004,
			HOLLOWUPLAND,
			AllWall,
			EdgeWall_Left,
			EdgeWall_Bottom,
			CanBreakUPLAND
		}

		[FormerlySerializedAs("CoverType")]
		public LGLOKOOFENF PartType;

		public MBFKKFKNECG BuilderType;

		public List<RandomSceneSubPart> RandomSceneCoverParts;

		public int CurrentRotationIndex;

		public int[] Rotation;

		public RandomScenePart()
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
	internal class PlatformRoot
	{
		public NLHLGOCIKCJ Platform;

		public Transform RandomSceneRoot;

		public Transform RandomCoverRoot;

		public PlatformRoot()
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

	internal enum OIHMBJAAHAD
	{
		MAP_STEP,
		BASE_STEP,
		UPLAND_STEP
	}

	internal enum AAGKFEMMCEE
	{
		BaseGrid,
		UPLAND,
		CENTER_COVER,
		LEFT_COVER,
		BOTTOM_COVER,
		LADDER,
		FORBIDDEN_GRID,
		ABYSS_GRID,
		HOLLOWUPLAND
	}

	internal class COLJGDBCMIJ
	{
		public class KMEGCLKBGEN
		{
			public OIHMBJAAHAD MPGDGALNHOB = OIHMBJAAHAD.BASE_STEP;

			public GameObject KKGEHCPMFDC;

			public AAGKFEMMCEE BHODGCGPDHG;
		}

		internal Vector3 MBBACMGANGM;

		private Dictionary<OIHMBJAAHAD, Dictionary<AAGKFEMMCEE, List<AOJKMFBIJPJ>>> OIAAJLJHDBL = new Dictionary<OIHMBJAAHAD, Dictionary<AAGKFEMMCEE, List<AOJKMFBIJPJ>>>();

		private AAGKFEMMCEE[] ELMIEPGOIIK = new AAGKFEMMCEE[8]
		{
			AAGKFEMMCEE.CENTER_COVER,
			AAGKFEMMCEE.BOTTOM_COVER,
			AAGKFEMMCEE.UPLAND,
			AAGKFEMMCEE.LADDER,
			AAGKFEMMCEE.FORBIDDEN_GRID,
			AAGKFEMMCEE.LEFT_COVER,
			AAGKFEMMCEE.ABYSS_GRID,
			AAGKFEMMCEE.HOLLOWUPLAND
		};

		private AAGKFEMMCEE[] OFKCFCGAJNH = new AAGKFEMMCEE[1] { AAGKFEMMCEE.LEFT_COVER };

		private AAGKFEMMCEE[] NPMMBJCNLLG = new AAGKFEMMCEE[5]
		{
			AAGKFEMMCEE.CENTER_COVER,
			AAGKFEMMCEE.BOTTOM_COVER,
			AAGKFEMMCEE.FORBIDDEN_GRID,
			AAGKFEMMCEE.LEFT_COVER,
			AAGKFEMMCEE.ABYSS_GRID
		};

		private AAGKFEMMCEE[] JOLLFJENLIA = new AAGKFEMMCEE[1] { AAGKFEMMCEE.LEFT_COVER };

		internal PJMCJFAEDFP NFONACBDMKK;

		internal NCNLJOAEJGK LDOEBMPJPHG;

		private RandomSceneShift MKMJLOBLKBI;

		private System.Random GOEGNPMMKJK = new System.Random((int)DateTime.Now.Ticks);

		private AAGKFEMMCEE[] LNHNOEMGKMH = new AAGKFEMMCEE[3]
		{
			AAGKFEMMCEE.CENTER_COVER,
			AAGKFEMMCEE.BOTTOM_COVER,
			AAGKFEMMCEE.UPLAND
		};

		public Dictionary<NLHLGOCIKCJ, List<KMEGCLKBGEN>> FJHGGMNDGPJ = new Dictionary<NLHLGOCIKCJ, List<KMEGCLKBGEN>>();

		private List<AOJKMFBIJPJ> PKMGIIGOKNB(OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC)
		{
			if (OIAAJLJHDBL.TryGetValue(MOOIAKONNFG, out var value) && value.TryGetValue(NIBDLLOJIHC, out var value2))
			{
				return value2;
			}
			return null;
		}

		public COLJGDBCMIJ(RandomSceneShift HDCHKHAPMNB, NCNLJOAEJGK AHPBDLGGLLM, PJMCJFAEDFP MCFCFONAKIL)
		{
			LDOEBMPJPHG = AHPBDLGGLLM;
			MKMJLOBLKBI = HDCHKHAPMNB;
			NFONACBDMKK = MCFCFONAKIL;
		}

		private void ILEOKPPENBH(COLJGDBCMIJ OOLIACMPOIM, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, out List<AOJKMFBIJPJ> APLPAJIHJPF, out RandomScenePart PMEIDJGBEJL)
		{
			APLPAJIHJPF = null;
			AOJKMFBIJPJ aOJKMFBIJPJ = null;
			PMEIDJGBEJL = null;
			if (OOLIACMPOIM != null)
			{
				APLPAJIHJPF = OOLIACMPOIM.PKMGIIGOKNB(MOOIAKONNFG, NIBDLLOJIHC);
				if (APLPAJIHJPF != null)
				{
					bool flag = false;
					foreach (AOJKMFBIJPJ item3 in APLPAJIHJPF)
					{
						if (item3.JONILJCICEL(LDOEBMPJPHG, MOOIAKONNFG, NIBDLLOJIHC))
						{
							aOJKMFBIJPJ = item3;
							flag = true;
						}
					}
					if (flag)
					{
						PMEIDJGBEJL = aOJKMFBIJPJ.EPHGNGPGEMM();
					}
				}
			}
			if (APLPAJIHJPF == null)
			{
				APLPAJIHJPF = new List<AOJKMFBIJPJ>();
			}
			List<RandomScenePart> list = null;
			if (aOJKMFBIJPJ == null)
			{
				RandomScenePart.LGLOKOOFENF lGLOKOOFENF = AKMIJBJKHJC(LDOEBMPJPHG, MOOIAKONNFG, NIBDLLOJIHC);
				if (lGLOKOOFENF == RandomScenePart.LGLOKOOFENF.NONE)
				{
					return;
				}
				list = MKMJLOBLKBI.IFCDICDFCFH(lGLOKOOFENF);
				if (list == null || list.Count == 0)
				{
					return;
				}
				PMEIDJGBEJL = list.get_Item(0);
				APLPAJIHJPF.Clear();
				{
					foreach (RandomScenePart item4 in list)
					{
						AOJKMFBIJPJ item = ILEOKPPENBH(item4, aOJKMFBIJPJ);
						APLPAJIHJPF.Add(item);
					}
					return;
				}
			}
			AOJKMFBIJPJ item2 = ILEOKPPENBH(PMEIDJGBEJL, aOJKMFBIJPJ);
			APLPAJIHJPF.Add(item2);
		}

		public void DMAJPDOOPAD(bool BELBFACBIAH)
		{
			OIHMBJAAHAD oIHMBJAAHAD = OIHMBJAAHAD.UPLAND_STEP;
			CELIDKDGJNL(oIHMBJAAHAD, out var CPMOHFIDEPF, out var OOLIACMPOIM);
			if (!CPMOHFIDEPF)
			{
				MBBACMGANGM = OOLIACMPOIM.MBBACMGANGM;
			}
			AAGKFEMMCEE[] nPMMBJCNLLG = NPMMBJCNLLG;
			foreach (AAGKFEMMCEE aAGKFEMMCEE in nPMMBJCNLLG)
			{
				ILEOKPPENBH(OOLIACMPOIM, oIHMBJAAHAD, aAGKFEMMCEE, out var APLPAJIHJPF, out var PMEIDJGBEJL);
				if (APLPAJIHJPF == null || PMEIDJGBEJL == null)
				{
					continue;
				}
				if (CPMOHFIDEPF)
				{
					if (BELBFACBIAH)
					{
						PMEIDJGBEJL.CurrentRotationIndex = GOEGNPMMKJK.Next(0, PMEIDJGBEJL.Rotation.Length);
					}
					MBBACMGANGM = new Vector3(0f, PMEIDJGBEJL.Rotation[PMEIDJGBEJL.CurrentRotationIndex], 0f);
					CPMOHFIDEPF = false;
				}
				if (!OIAAJLJHDBL.ContainsKey(oIHMBJAAHAD))
				{
					OIAAJLJHDBL.Add(oIHMBJAAHAD, new Dictionary<AAGKFEMMCEE, List<AOJKMFBIJPJ>>());
				}
				OIAAJLJHDBL.get_Item(oIHMBJAAHAD).Add(aAGKFEMMCEE, APLPAJIHJPF);
				foreach (AOJKMFBIJPJ item in APLPAJIHJPF)
				{
					AOJKMFBIJPJ.MKDKKLCANAL[] pEIEIOMAKFM = item.ODBMOJKCKHB(MKMJLOBLKBI.PlatformRoots, this, PMEIDJGBEJL, oIHMBJAAHAD, aAGKFEMMCEE, BELBFACBIAH);
					ALFECCBPCPK(pEIEIOMAKFM, oIHMBJAAHAD, aAGKFEMMCEE);
				}
			}
		}

		private void CELIDKDGJNL(OIHMBJAAHAD MOOIAKONNFG, out bool CPMOHFIDEPF, out COLJGDBCMIJ OOLIACMPOIM)
		{
			CPMOHFIDEPF = true;
			OOLIACMPOIM = null;
			if (MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP)
			{
				MKMJLOBLKBI.ELLMFIIOHAJ.TryGetValue(LDOEBMPJPHG, out OOLIACMPOIM);
				if (OOLIACMPOIM != null && OOLIACMPOIM.CDMLHOBAIMB(OIHMBJAAHAD.BASE_STEP, AAGKFEMMCEE.UPLAND))
				{
					CPMOHFIDEPF = false;
				}
				return;
			}
			NCNLJOAEJGK key = NFONACBDMKK.KOABAJHAPNJ((ushort)(LDOEBMPJPHG.HMAFMFPMMAA - 1), LDOEBMPJPHG.PDJKLHDPGMC);
			AAGKFEMMCEE[] lNHNOEMGKMH = LNHNOEMGKMH;
			foreach (AAGKFEMMCEE kLIELKKHMKJ in lNHNOEMGKMH)
			{
				if (!BIFIAFEHAFC(LDOEBMPJPHG, MOOIAKONNFG, kLIELKKHMKJ))
				{
					continue;
				}
				MKMJLOBLKBI.ELLMFIIOHAJ.TryGetValue(key, out OOLIACMPOIM);
				if (OOLIACMPOIM == null)
				{
					continue;
				}
				AAGKFEMMCEE[] lNHNOEMGKMH2 = LNHNOEMGKMH;
				foreach (AAGKFEMMCEE nIBDLLOJIHC in lNHNOEMGKMH2)
				{
					if (OOLIACMPOIM.CDMLHOBAIMB(MOOIAKONNFG, nIBDLLOJIHC))
					{
						CPMOHFIDEPF = false;
						break;
					}
				}
			}
		}

		private bool CDMLHOBAIMB(OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC)
		{
			if (OIAAJLJHDBL.TryGetValue(MOOIAKONNFG, out var value))
			{
				return value.ContainsKey(NIBDLLOJIHC);
			}
			return false;
		}

		private static AOJKMFBIJPJ ILEOKPPENBH(RandomScenePart GJBOGMIBPEE, AOJKMFBIJPJ PEOJDFBAJGB)
		{
			return GJBOGMIBPEE.BuilderType switch
			{
				RandomScenePart.MBFKKFKNECG.Single => (AOJKMFBIJPJ)new HLHFGEGOCKE(), 
				RandomScenePart.MBFKKFKNECG.Continuation => new NPELKFLANGA(PEOJDFBAJGB), 
				RandomScenePart.MBFKKFKNECG.Ladder => new ONHFLEHJNGJ(), 
				RandomScenePart.MBFKKFKNECG.Left_Cover => new ELMHDJCEJHE(), 
				RandomScenePart.MBFKKFKNECG.Forbidden_Grid => new FNIFBCNOMOF(), 
				RandomScenePart.MBFKKFKNECG.Abyss_Grid => new FIJIIIHOIPE(), 
				RandomScenePart.MBFKKFKNECG.Base_Grid => new BOMHCDPCIDE(), 
				_ => throw new Exception("SceneCoverBuilder类型不匹配"), 
			};
		}

		public void KDLMKCDGLOL(PlatformRoot FOMFAONJJPG)
		{
			AOJKMFBIJPJ.MKDKKLCANAL[] array = new AOJKMFBIJPJ.MKDKKLCANAL[1]
			{
				new AOJKMFBIJPJ.MKDKKLCANAL()
			};
			AOJKMFBIJPJ.MKDKKLCANAL mKDKKLCANAL = array[0];
			mKDKKLCANAL.APCHGALNNDA = FOMFAONJJPG.Platform;
			Vector3 vector = AOJKMFBIJPJ.GOFJOLPLMCI(NFONACBDMKK, LDOEBMPJPHG, OIHMBJAAHAD.MAP_STEP, AAGKFEMMCEE.BaseGrid) + new Vector3(0f, 1f, 0f);
			UnityEngine.Debug.DrawRay(vector, new Vector3(0f, -1f, 0f), Color.blue, 5f);
			if (Physics.Raycast(vector, new Vector3(0f, -1f, 0f), out var hitInfo, 2f))
			{
				mKDKKLCANAL.ODBMOJKCKHB = hitInfo.collider.gameObject;
			}
			else
			{
				UnityEngine.Debug.LogError($"无法行动点{LDOEBMPJPHG} 找不到地板");
			}
			ALFECCBPCPK(array, OIHMBJAAHAD.MAP_STEP, AAGKFEMMCEE.BaseGrid);
		}

		public void NIJCKENBIHJ()
		{
			foreach (KeyValuePair<NLHLGOCIKCJ, List<KMEGCLKBGEN>> item in FJHGGMNDGPJ)
			{
				foreach (KMEGCLKBGEN item2 in item.Value)
				{
					if (item2.BHODGCGPDHG == AAGKFEMMCEE.ABYSS_GRID && item2.KKGEHCPMFDC != null)
					{
						item2.KKGEHCPMFDC.SetActive(value: true);
					}
				}
			}
		}

		public void KFKGJDBPANN(bool BELBFACBIAH)
		{
			OIHMBJAAHAD oIHMBJAAHAD = OIHMBJAAHAD.BASE_STEP;
			CELIDKDGJNL(oIHMBJAAHAD, out var CPMOHFIDEPF, out var OOLIACMPOIM);
			if (!CPMOHFIDEPF)
			{
				MBBACMGANGM = OOLIACMPOIM.MBBACMGANGM;
			}
			AAGKFEMMCEE[] eLMIEPGOIIK = ELMIEPGOIIK;
			foreach (AAGKFEMMCEE aAGKFEMMCEE in eLMIEPGOIIK)
			{
				ILEOKPPENBH(OOLIACMPOIM, oIHMBJAAHAD, aAGKFEMMCEE, out var APLPAJIHJPF, out var PMEIDJGBEJL);
				if (APLPAJIHJPF == null || APLPAJIHJPF.Count == 0 || PMEIDJGBEJL == null)
				{
					continue;
				}
				if (CPMOHFIDEPF)
				{
					if (BELBFACBIAH)
					{
						PMEIDJGBEJL.CurrentRotationIndex = GOEGNPMMKJK.Next(0, PMEIDJGBEJL.Rotation.Length);
					}
					MBBACMGANGM = new Vector3(0f, PMEIDJGBEJL.Rotation[PMEIDJGBEJL.CurrentRotationIndex], 0f);
					CPMOHFIDEPF = false;
				}
				if (!OIAAJLJHDBL.ContainsKey(oIHMBJAAHAD))
				{
					OIAAJLJHDBL.Add(oIHMBJAAHAD, new Dictionary<AAGKFEMMCEE, List<AOJKMFBIJPJ>>());
				}
				OIAAJLJHDBL.get_Item(oIHMBJAAHAD).Add(aAGKFEMMCEE, APLPAJIHJPF);
				foreach (AOJKMFBIJPJ item in APLPAJIHJPF)
				{
					AOJKMFBIJPJ.MKDKKLCANAL[] pEIEIOMAKFM = item.ODBMOJKCKHB(MKMJLOBLKBI.PlatformRoots, this, PMEIDJGBEJL, oIHMBJAAHAD, aAGKFEMMCEE, BELBFACBIAH);
					ALFECCBPCPK(pEIEIOMAKFM, oIHMBJAAHAD, aAGKFEMMCEE);
				}
			}
		}

		private void ALFECCBPCPK(AOJKMFBIJPJ.MKDKKLCANAL[] PEIEIOMAKFM, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC)
		{
			foreach (AOJKMFBIJPJ.MKDKKLCANAL mKDKKLCANAL in PEIEIOMAKFM)
			{
				KMEGCLKBGEN kMEGCLKBGEN = new KMEGCLKBGEN();
				kMEGCLKBGEN.MPGDGALNHOB = MOOIAKONNFG;
				kMEGCLKBGEN.KKGEHCPMFDC = mKDKKLCANAL.ODBMOJKCKHB;
				kMEGCLKBGEN.BHODGCGPDHG = NIBDLLOJIHC;
				if (!FJHGGMNDGPJ.TryGetValue(mKDKKLCANAL.APCHGALNNDA, out var value))
				{
					value = new List<KMEGCLKBGEN>();
					FJHGGMNDGPJ.Add(mKDKKLCANAL.APCHGALNNDA, value);
				}
				value.Add(kMEGCLKBGEN);
			}
		}
	}

	internal abstract class AOJKMFBIJPJ
	{
		public class MKDKKLCANAL
		{
			public NLHLGOCIKCJ APCHGALNNDA;

			public GameObject ODBMOJKCKHB;

			public MKDKKLCANAL()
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

		protected System.Random GOEGNPMMKJK = new System.Random((int)DateTime.Now.Ticks);

		private static List<GameObject> LPABCGPLJAK = new List<GameObject>();

		protected RandomScenePart JHNPDDPFGFG;

		private List<MKDKKLCANAL> LDGOCDKAMAP = new List<MKDKKLCANAL>();

		public void CFLEFCCBHBP(RandomScenePart PMEIDJGBEJL)
		{
			JHNPDDPFGFG = PMEIDJGBEJL;
		}

		protected MKDKKLCANAL[] KIGBMFBBOOE(PlatformRoot[] JBNPLDCCILC, Vector3 CIFGCLAPDHI, Vector3 NHLPKFFGLCK, RandomScenePart.RandomSceneSubPart AICIIDMCMFO, NCNLJOAEJGK AHPBDLGGLLM = null)
		{
			int num = AICIIDMCMFO.CoverPartIDs.get_Item(AICIIDMCMFO.CurrentPartIDIndex);
			LDGOCDKAMAP.Clear();
			INGECMPAHCD dataById = LKPKEOCIFAI.FMHFIAACHCO.GetDataById(num);
			foreach (PlatformRoot platformRoot in JBNPLDCCILC)
			{
				string empty = string.Empty;
				NLHLGOCIKCJ platform = platformRoot.Platform;
				if (platform != NLHLGOCIKCJ._GFPC)
				{
					if (platform != NLHLGOCIKCJ._GFMB)
					{
						continue;
					}
					empty = dataById.DLDCPAAKJFB;
				}
				else
				{
					empty = dataById.KHJNLDKKNFN;
				}
				GameObject gameObject = null;
				string[] array = empty.Split(',');
				if (AHPBDLGGLLM != null && AHPBDLGGLLM.BEKHOLNEJPB && AHPBDLGGLLM.KEDPPBJMCCL == 2 && array.Length > 1)
				{
					string lJOKKHADJFE = array[0];
					string jOKHGFMKLHL = array[1];
					gameObject = JMNEMOBDLJN(lJOKKHADJFE, platformRoot.RandomCoverRoot, DEOFNMNBAKN: false);
					if (gameObject == null)
					{
						gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
						gameObject.transform.SetParent(platformRoot.RandomCoverRoot, worldPositionStays: false);
					}
					gameObject.transform.localPosition = new Vector3(CIFGCLAPDHI.x, fix64.KPIDMNAKHIJ(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(CIFGCLAPDHI.y), AHPBDLGGLLM.KLCPEBDGJAM)), CIFGCLAPDHI.z);
					LHCIKDJHILD(AHPBDLGGLLM, jOKHGFMKLHL, platformRoot, CIFGCLAPDHI);
				}
				else
				{
					gameObject = JMNEMOBDLJN(empty, platformRoot.RandomCoverRoot, DEOFNMNBAKN: false);
					if (gameObject == null)
					{
						gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
						gameObject.transform.SetParent(platformRoot.RandomCoverRoot, worldPositionStays: false);
					}
					gameObject.transform.localPosition = CIFGCLAPDHI;
				}
				gameObject.transform.eulerAngles = NHLPKFFGLCK;
				LPABCGPLJAK.Add(gameObject);
				MKDKKLCANAL mKDKKLCANAL = new MKDKKLCANAL();
				mKDKKLCANAL.APCHGALNNDA = platformRoot.Platform;
				mKDKKLCANAL.ODBMOJKCKHB = gameObject;
				LDGOCDKAMAP.Add(mKDKKLCANAL);
			}
			return LDGOCDKAMAP.ToArray();
		}

		internal virtual MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			CFLEFCCBHBP(PMEIDJGBEJL);
			return null;
		}

		public RandomScenePart EPHGNGPGEMM()
		{
			return JHNPDDPFGFG;
		}

		public GameObject GPIDCAHIEJN(string JOKHGFMKLHL, PlatformRoot EFPEEMMJFJH)
		{
			GameObject gameObject = JMNEMOBDLJN(JOKHGFMKLHL, EFPEEMMJFJH.RandomCoverRoot, DEOFNMNBAKN: false);
			if (gameObject == null)
			{
				gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.transform.SetParent(EFPEEMMJFJH.RandomCoverRoot, worldPositionStays: false);
			}
			return gameObject;
		}

		public virtual bool JONILJCICEL(NCNLJOAEJGK AHPBDLGGLLM, OIHMBJAAHAD PMEIDJGBEJL, AAGKFEMMCEE NIBDLLOJIHC)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public static void NIJCKENBIHJ()
		{
			foreach (GameObject item in LPABCGPLJAK)
			{
				UnityEngine.Object.DestroyImmediate(item);
			}
		}

		public void LHCIKDJHILD(NCNLJOAEJGK AHPBDLGGLLM, string JOKHGFMKLHL, PlatformRoot EFPEEMMJFJH, Vector3 CIFGCLAPDHI)
		{
			if (!LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eLeft).BEKHOLNEJPB && !LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eDown).BEKHOLNEJPB)
			{
				GameObject gameObject = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject.transform.localPosition = new Vector3(CIFGCLAPDHI.x, CIFGCLAPDHI.y, CIFGCLAPDHI.z);
				gameObject.transform.eulerAngles = new Vector3(0f, 90f, 0f);
				LPABCGPLJAK.Add(gameObject);
			}
			if (!LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eDown).BEKHOLNEJPB && !LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eRight).BEKHOLNEJPB)
			{
				GameObject gameObject2 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject2.transform.localPosition = new Vector3(CIFGCLAPDHI.x, CIFGCLAPDHI.y, CIFGCLAPDHI.z);
				gameObject2.transform.eulerAngles = Vector3.zero;
				LPABCGPLJAK.Add(gameObject2);
			}
			if (!LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eRight).BEKHOLNEJPB && !LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eUp).BEKHOLNEJPB)
			{
				GameObject gameObject3 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject3.transform.localPosition = new Vector3(CIFGCLAPDHI.x, CIFGCLAPDHI.y, CIFGCLAPDHI.z);
				gameObject3.transform.eulerAngles = new Vector3(0f, 270f, 0f);
				LPABCGPLJAK.Add(gameObject3);
			}
			if (!LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eUp).BEKHOLNEJPB && !LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eLeft).BEKHOLNEJPB)
			{
				GameObject gameObject4 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject4.transform.localPosition = new Vector3(CIFGCLAPDHI.x, CIFGCLAPDHI.y, CIFGCLAPDHI.z);
				gameObject4.transform.eulerAngles = new Vector3(0f, 180f, 0f);
				LPABCGPLJAK.Add(gameObject4);
			}
			if (LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eUp).BABOECCGENL && LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eLeft).BABOECCGENL && !LevelEditTool.Instance.LMIIDBEPPIF.FGCDGLNDLFN(AHPBDLGGLLM.GPNEDNDNELJ, OHADCKIIGIO.eLeftUp).BEKHOLNEJPB)
			{
				GameObject gameObject5 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject5.transform.localPosition = new Vector3(CIFGCLAPDHI.x - 1.8f, CIFGCLAPDHI.y, CIFGCLAPDHI.z + 1.8f);
				gameObject5.transform.eulerAngles = Vector3.zero;
				LPABCGPLJAK.Add(gameObject5);
			}
			if (LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eUp).BABOECCGENL && LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eRight).BABOECCGENL && !LevelEditTool.Instance.LMIIDBEPPIF.FGCDGLNDLFN(AHPBDLGGLLM.GPNEDNDNELJ, OHADCKIIGIO.eRightUp).BEKHOLNEJPB)
			{
				GameObject gameObject6 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject6.transform.localPosition = new Vector3(CIFGCLAPDHI.x + 1.8f, CIFGCLAPDHI.y, CIFGCLAPDHI.z + 1.8f);
				gameObject6.transform.eulerAngles = new Vector3(0f, 90f, 0f);
				LPABCGPLJAK.Add(gameObject6);
			}
			if (LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eDown).BABOECCGENL && LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eLeft).BABOECCGENL && !LevelEditTool.Instance.LMIIDBEPPIF.FGCDGLNDLFN(AHPBDLGGLLM.GPNEDNDNELJ, OHADCKIIGIO.eLeftDown).BEKHOLNEJPB)
			{
				GameObject gameObject7 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject7.transform.localPosition = new Vector3(CIFGCLAPDHI.x - 1.8f, CIFGCLAPDHI.y, CIFGCLAPDHI.z - 1.8f);
				gameObject7.transform.eulerAngles = new Vector3(0f, 270f, 0f);
				LPABCGPLJAK.Add(gameObject7);
			}
			if (LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eDown).BABOECCGENL && LevelEditTool.Instance.LMIIDBEPPIF.BOGCIJHBKPK(AHPBDLGGLLM, PHIKKEPADGA.eRight).BABOECCGENL && !LevelEditTool.Instance.LMIIDBEPPIF.FGCDGLNDLFN(AHPBDLGGLLM.GPNEDNDNELJ, OHADCKIIGIO.eRightDown).BEKHOLNEJPB)
			{
				GameObject gameObject8 = GPIDCAHIEJN(JOKHGFMKLHL, EFPEEMMJFJH);
				gameObject8.transform.localPosition = new Vector3(CIFGCLAPDHI.x + 1.8f, CIFGCLAPDHI.y, CIFGCLAPDHI.z - 1.8f);
				gameObject8.transform.eulerAngles = new Vector3(0f, 180f, 0f);
				LPABCGPLJAK.Add(gameObject8);
			}
		}

		public static Vector3 GOFJOLPLMCI(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK AHPBDLGGLLM, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE KLIELKKHMKJ)
		{
			Vector3 result = AHPBDLGGLLM.DNDDFBCEICN;
			if (MOOIAKONNFG == OIHMBJAAHAD.MAP_STEP)
			{
				result.y = 0f;
			}
			if (MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP)
			{
				result.y = 0f;
			}
			if (MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP)
			{
				result.y = 3f;
			}
			if (KLIELKKHMKJ == AAGKFEMMCEE.LEFT_COVER)
			{
				result.x += -0.9f;
				ushort fABHKIENPEK = (ushort)(AHPBDLGGLLM.HMAFMFPMMAA - 1);
				ushort lMBGELDDLDF = AHPBDLGGLLM.PDJKLHDPGMC;
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(fABHKIENPEK, lMBGELDDLDF);
				if (!AHPBDLGGLLM.BEKHOLNEJPB && nCNLJOAEJGK.BEKHOLNEJPB)
				{
					result.y = 3f;
				}
			}
			if (KLIELKKHMKJ == AAGKFEMMCEE.BOTTOM_COVER)
			{
				result.z += -0.9f;
				ushort fABHKIENPEK2 = AHPBDLGGLLM.HMAFMFPMMAA;
				ushort lMBGELDDLDF2 = (ushort)(AHPBDLGGLLM.PDJKLHDPGMC - 1);
				NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ(fABHKIENPEK2, lMBGELDDLDF2);
				if (!AHPBDLGGLLM.BEKHOLNEJPB && nCNLJOAEJGK2.BEKHOLNEJPB)
				{
					result.y = 3f;
				}
			}
			return result;
		}
	}

	private class HLHFGEGOCKE : AOJKMFBIJPJ
	{
		private const int AJIBODNEIOC = 0;

		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			base.ODBMOJKCKHB(JBNPLDCCILC, PHLLJLICLGO, PMEIDJGBEJL, MOOIAKONNFG, NIBDLLOJIHC, BELBFACBIAH);
			RandomScenePart.RandomSceneSubPart randomSceneSubPart = PMEIDJGBEJL.RandomSceneCoverParts.get_Item(0);
			if (BELBFACBIAH)
			{
				randomSceneSubPart.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneSubPart.CoverPartIDs.Count);
			}
			Vector3 mBBACMGANGM = PHLLJLICLGO.MBBACMGANGM;
			return KIGBMFBBOOE(JBNPLDCCILC, AOJKMFBIJPJ.GOFJOLPLMCI(PHLLJLICLGO.NFONACBDMKK, PHLLJLICLGO.LDOEBMPJPHG, MOOIAKONNFG, NIBDLLOJIHC), mBBACMGANGM, randomSceneSubPart, PHLLJLICLGO.LDOEBMPJPHG);
		}
	}

	private class NPELKFLANGA : AOJKMFBIJPJ
	{
		private int AOMFHKJDKJF;

		private RandomScenePart.LGLOKOOFENF BELHGJMEICG;

		public override bool JONILJCICEL(NCNLJOAEJGK AHPBDLGGLLM, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC)
		{
			RandomScenePart.LGLOKOOFENF lGLOKOOFENF = AKMIJBJKHJC(AHPBDLGGLLM, MOOIAKONNFG, NIBDLLOJIHC);
			if (BELHGJMEICG == lGLOKOOFENF)
			{
				return AOMFHKJDKJF < JHNPDDPFGFG.RandomSceneCoverParts.Count - 1;
			}
			return false;
		}

		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			base.ODBMOJKCKHB(JBNPLDCCILC, PHLLJLICLGO, PMEIDJGBEJL, MOOIAKONNFG, NIBDLLOJIHC, BELBFACBIAH);
			BELHGJMEICG = JHNPDDPFGFG.PartType;
			RandomScenePart.RandomSceneSubPart randomSceneSubPart = JHNPDDPFGFG.RandomSceneCoverParts.get_Item(AOMFHKJDKJF);
			if (BELBFACBIAH)
			{
				randomSceneSubPart.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneSubPart.CoverPartIDs.Count);
			}
			Vector3 mBBACMGANGM = PHLLJLICLGO.MBBACMGANGM;
			return KIGBMFBBOOE(JBNPLDCCILC, AOJKMFBIJPJ.GOFJOLPLMCI(PHLLJLICLGO.NFONACBDMKK, PHLLJLICLGO.LDOEBMPJPHG, MOOIAKONNFG, NIBDLLOJIHC), mBBACMGANGM, randomSceneSubPart, PHLLJLICLGO.LDOEBMPJPHG);
		}

		public NPELKFLANGA(AOJKMFBIJPJ PEOJDFBAJGB)
		{
			if (PEOJDFBAJGB is NPELKFLANGA nPELKFLANGA)
			{
				AOMFHKJDKJF = nPELKFLANGA.AOMFHKJDKJF + 1;
				CFLEFCCBHBP(nPELKFLANGA.JHNPDDPFGFG);
				BELHGJMEICG = nPELKFLANGA.BELHGJMEICG;
			}
		}
	}

	internal class BOMHCDPCIDE : AOJKMFBIJPJ
	{
		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public MKDKKLCANAL[] NOFGMIJOKIB()
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private class FNIFBCNOMOF : AOJKMFBIJPJ
	{
		private const int AJIBODNEIOC = 0;

		private List<MKDKKLCANAL> LDGOCDKAMAP = new List<MKDKKLCANAL>();

		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			base.ODBMOJKCKHB(JBNPLDCCILC, PHLLJLICLGO, PMEIDJGBEJL, MOOIAKONNFG, NIBDLLOJIHC, BELBFACBIAH);
			if ((!PHLLJLICLGO.LDOEBMPJPHG.BEKHOLNEJPB || MOOIAKONNFG != OIHMBJAAHAD.UPLAND_STEP) && (PHLLJLICLGO.LDOEBMPJPHG.BEKHOLNEJPB || MOOIAKONNFG != OIHMBJAAHAD.BASE_STEP) && (!PHLLJLICLGO.LDOEBMPJPHG.BABOECCGENL || MOOIAKONNFG != OIHMBJAAHAD.BASE_STEP))
			{
				return Array.Empty<MKDKKLCANAL>();
			}
			if (PHLLJLICLGO.LDOEBMPJPHG.BEKHOLNEJPB && MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP)
			{
				LJGGDDMIOFM.Add(PHLLJLICLGO.LDOEBMPJPHG);
			}
			else if (!PHLLJLICLGO.LDOEBMPJPHG.BEKHOLNEJPB && MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP)
			{
				OIEKKILAOCI.Add(PHLLJLICLGO.LDOEBMPJPHG);
			}
			else if (PHLLJLICLGO.LDOEBMPJPHG.BABOECCGENL && MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP)
			{
				OIEKKILAOCI.Add(PHLLJLICLGO.LDOEBMPJPHG);
			}
			LDGOCDKAMAP.Clear();
			foreach (PlatformRoot platformRoot in JBNPLDCCILC)
			{
				MKDKKLCANAL mKDKKLCANAL = new MKDKKLCANAL();
				mKDKKLCANAL.APCHGALNNDA = platformRoot.Platform;
				NLHLGOCIKCJ aPCHGALNNDA = mKDKKLCANAL.APCHGALNNDA;
				if ((uint)(aPCHGALNNDA - 1) <= 1u)
				{
					LBBNILDJADO(mKDKKLCANAL, PHLLJLICLGO, MOOIAKONNFG);
					LDGOCDKAMAP.Add(mKDKKLCANAL);
				}
			}
			return LDGOCDKAMAP.ToArray();
		}

		private void LBBNILDJADO(MKDKKLCANAL GNBCJKEJAOJ, COLJGDBCMIJ PHLLJLICLGO, OIHMBJAAHAD MOOIAKONNFG)
		{
			if (!PHLLJLICLGO.FJHGGMNDGPJ.TryGetValue(GNBCJKEJAOJ.APCHGALNNDA, out var value))
			{
				return;
			}
			foreach (COLJGDBCMIJ.KMEGCLKBGEN item in value)
			{
				if (MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP && item.MPGDGALNHOB == OIHMBJAAHAD.MAP_STEP && item.BHODGCGPDHG == AAGKFEMMCEE.BaseGrid)
				{
					if (item.KKGEHCPMFDC != null)
					{
						GNBCJKEJAOJ.ODBMOJKCKHB = item.KKGEHCPMFDC;
					}
					else
					{
						UnityEngine.Debug.LogError($"无法行动点{PHLLJLICLGO.LDOEBMPJPHG} 找不到地板");
					}
				}
				else if (MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP && item.MPGDGALNHOB == OIHMBJAAHAD.BASE_STEP && item.BHODGCGPDHG == AAGKFEMMCEE.UPLAND)
				{
					if (item.KKGEHCPMFDC != null)
					{
						Transform transform = item.KKGEHCPMFDC.transform.Find("ForbiddenArea");
						if (transform == null)
						{
							UnityEngine.Debug.LogError($"无法行动点{PHLLJLICLGO.LDOEBMPJPHG} 找不到高地的ForbiddenArea");
						}
						else
						{
							GNBCJKEJAOJ.ODBMOJKCKHB = transform.gameObject;
						}
					}
					else
					{
						UnityEngine.Debug.LogError($"无法行动点{PHLLJLICLGO.LDOEBMPJPHG} 找不到高地");
					}
				}
				if (GNBCJKEJAOJ.ODBMOJKCKHB != null)
				{
					GNBCJKEJAOJ.ODBMOJKCKHB.gameObject.SetActive(value: false);
				}
			}
		}
	}

	private class FIJIIIHOIPE : AOJKMFBIJPJ
	{
		private List<MKDKKLCANAL> LDGOCDKAMAP = new List<MKDKKLCANAL>();

		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			base.ODBMOJKCKHB(JBNPLDCCILC, PHLLJLICLGO, PMEIDJGBEJL, MOOIAKONNFG, NIBDLLOJIHC, BELBFACBIAH);
			if ((!PHLLJLICLGO.LDOEBMPJPHG.BEKHOLNEJPB || MOOIAKONNFG != OIHMBJAAHAD.UPLAND_STEP) && (PHLLJLICLGO.LDOEBMPJPHG.BEKHOLNEJPB || MOOIAKONNFG != OIHMBJAAHAD.BASE_STEP))
			{
				return Array.Empty<MKDKKLCANAL>();
			}
			LDGOCDKAMAP.Clear();
			foreach (PlatformRoot platformRoot in JBNPLDCCILC)
			{
				MKDKKLCANAL mKDKKLCANAL = new MKDKKLCANAL();
				mKDKKLCANAL.APCHGALNNDA = platformRoot.Platform;
				NLHLGOCIKCJ aPCHGALNNDA = mKDKKLCANAL.APCHGALNNDA;
				if ((uint)(aPCHGALNNDA - 1) <= 1u)
				{
					LBBNILDJADO(mKDKKLCANAL, PHLLJLICLGO, MOOIAKONNFG);
					LDGOCDKAMAP.Add(mKDKKLCANAL);
				}
			}
			return LDGOCDKAMAP.ToArray();
		}

		private void LBBNILDJADO(MKDKKLCANAL GNBCJKEJAOJ, COLJGDBCMIJ PHLLJLICLGO, OIHMBJAAHAD MOOIAKONNFG)
		{
			if (!PHLLJLICLGO.FJHGGMNDGPJ.TryGetValue(GNBCJKEJAOJ.APCHGALNNDA, out var value))
			{
				return;
			}
			foreach (COLJGDBCMIJ.KMEGCLKBGEN item in value)
			{
				if (MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP && item.MPGDGALNHOB == OIHMBJAAHAD.MAP_STEP && item.BHODGCGPDHG == AAGKFEMMCEE.BaseGrid)
				{
					if (item.KKGEHCPMFDC != null)
					{
						GNBCJKEJAOJ.ODBMOJKCKHB = item.KKGEHCPMFDC;
					}
					else
					{
						UnityEngine.Debug.LogError($"无法行动点{PHLLJLICLGO.LDOEBMPJPHG} 找不到地板");
					}
				}
				else if (MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP && item.MPGDGALNHOB == OIHMBJAAHAD.BASE_STEP && item.BHODGCGPDHG == AAGKFEMMCEE.UPLAND)
				{
					if (item.KKGEHCPMFDC != null)
					{
						Transform transform = item.KKGEHCPMFDC.transform.Find("AbyssArea");
						if (transform == null)
						{
							UnityEngine.Debug.LogError($"无法行动点{PHLLJLICLGO.LDOEBMPJPHG} 找不到高地的AbyssArea");
						}
						else
						{
							GNBCJKEJAOJ.ODBMOJKCKHB = transform.gameObject;
						}
					}
					else
					{
						UnityEngine.Debug.LogError($"无法行动点{PHLLJLICLGO.LDOEBMPJPHG} 找不到高地");
					}
				}
				if (GNBCJKEJAOJ.ODBMOJKCKHB != null)
				{
					GNBCJKEJAOJ.ODBMOJKCKHB.gameObject.SetActive(value: false);
				}
			}
		}
	}

	private class ONHFLEHJNGJ : AOJKMFBIJPJ
	{
		private List<MKDKKLCANAL> LDGOCDKAMAP = new List<MKDKKLCANAL>();

		private void EGFHMMKBNEC(PlatformRoot[] JBNPLDCCILC, NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, RandomScenePart PMEIDJGBEJL, bool BELBFACBIAH)
		{
			if (GGFBFILKPKM.BEKHOLNEJPB && GGFBFILKPKM.HGBBGCEMIAB && !AHFBLMCPBIL.BEKHOLNEJPB)
			{
				Vector3 cIFGCLAPDHI = AHFBLMCPBIL.DNDDFBCEICN;
				Vector3 zero = Vector3.zero;
				RandomScenePart.RandomSceneSubPart randomSceneSubPart = PMEIDJGBEJL.RandomSceneCoverParts.get_Item(0);
				if (BELBFACBIAH)
				{
					randomSceneSubPart.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneSubPart.CoverPartIDs.Count);
				}
				int num = GGFBFILKPKM.HMAFMFPMMAA - AHFBLMCPBIL.HMAFMFPMMAA;
				int num2 = GGFBFILKPKM.PDJKLHDPGMC - AHFBLMCPBIL.PDJKLHDPGMC;
				if (num2 > 0)
				{
					cIFGCLAPDHI.z += 0.9f;
				}
				else if (num2 < 0)
				{
					zero.y = 180f;
					cIFGCLAPDHI.z -= 0.9f;
				}
				else if (num > 0)
				{
					zero.y = 90f;
					cIFGCLAPDHI.x += 0.9f;
				}
				else if (num < 0)
				{
					zero.y = 270f;
					cIFGCLAPDHI.x -= 0.9f;
				}
				LDGOCDKAMAP.AddRange(KIGBMFBBOOE(JBNPLDCCILC, cIFGCLAPDHI, zero, randomSceneSubPart));
			}
		}

		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			base.ODBMOJKCKHB(JBNPLDCCILC, PHLLJLICLGO, PMEIDJGBEJL, MOOIAKONNFG, NIBDLLOJIHC, BELBFACBIAH);
			LDGOCDKAMAP.Clear();
			NCNLJOAEJGK lDOEBMPJPHG = PHLLJLICLGO.LDOEBMPJPHG;
			int num = lDOEBMPJPHG.HMAFMFPMMAA;
			int num2 = lDOEBMPJPHG.PDJKLHDPGMC;
			PJMCJFAEDFP nFONACBDMKK = PHLLJLICLGO.NFONACBDMKK;
			for (int i = num - 1; i <= num + 1; i++)
			{
				for (int j = num2 - 1; j <= num2 + 1; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = nFONACBDMKK.KOABAJHAPNJ((ushort)i, (ushort)j);
					if (nFONACBDMKK.BJLHJLFKMMM(nCNLJOAEJGK) && !nCNLJOAEJGK.AFLEEEPAHJC && !object.Equals(nCNLJOAEJGK, lDOEBMPJPHG) && (nCNLJOAEJGK.HMAFMFPMMAA == num || nCNLJOAEJGK.PDJKLHDPGMC == num2))
					{
						EGFHMMKBNEC(JBNPLDCCILC, lDOEBMPJPHG, nCNLJOAEJGK, PMEIDJGBEJL, BELBFACBIAH);
					}
				}
			}
			return LDGOCDKAMAP.ToArray();
		}
	}

	private class ELMHDJCEJHE : AOJKMFBIJPJ
	{
		private const int AJIBODNEIOC = 0;

		internal override MKDKKLCANAL[] ODBMOJKCKHB(PlatformRoot[] JBNPLDCCILC, COLJGDBCMIJ PHLLJLICLGO, RandomScenePart PMEIDJGBEJL, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE NIBDLLOJIHC, bool BELBFACBIAH)
		{
			base.ODBMOJKCKHB(JBNPLDCCILC, PHLLJLICLGO, PMEIDJGBEJL, MOOIAKONNFG, NIBDLLOJIHC, BELBFACBIAH);
			RandomScenePart.RandomSceneSubPart randomSceneSubPart = PMEIDJGBEJL.RandomSceneCoverParts.get_Item(0);
			if (BELBFACBIAH)
			{
				randomSceneSubPart.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneSubPart.CoverPartIDs.Count);
				PMEIDJGBEJL.CurrentRotationIndex = GOEGNPMMKJK.Next(0, PMEIDJGBEJL.Rotation.Length);
			}
			return KIGBMFBBOOE(NHLPKFFGLCK: new Vector3(0f, PMEIDJGBEJL.Rotation[PMEIDJGBEJL.CurrentRotationIndex], 0f), JBNPLDCCILC: JBNPLDCCILC, CIFGCLAPDHI: AOJKMFBIJPJ.GOFJOLPLMCI(PHLLJLICLGO.NFONACBDMKK, PHLLJLICLGO.LDOEBMPJPHG, MOOIAKONNFG, NIBDLLOJIHC), AICIIDMCMFO: randomSceneSubPart, AHPBDLGGLLM: PHLLJLICLGO.LDOEBMPJPHG);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GIIFHIBNKAM
	{
		public PlatformRoot[] roots;

		public RandomSceneShift _003C_003E4__this;
	}

	[CompilerGenerated]
	private sealed class DNFGFGODMCC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RandomSceneShift _003C_003E4__this;

		public uint sceneID;

		public uint birthGrid;

		public bool random;

		private GMBKHJEHPJN _003CgridMap_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public DNFGFGODMCC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			RandomSceneShift randomSceneShift = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				randomSceneShift.LGPNOJCNLFB();
				OEAKONFIJEA oEAKONFIJEA = new OEAKONFIJEA();
				oEAKONFIJEA.KBMEAOJKHLI(sceneID, $"{birthGrid}:0,0,0");
				_003CgridMap_003E5__2 = new GMBKHJEHPJN(oEAKONFIJEA);
				_003C_003E2__current = randomSceneShift.NOFGMIJOKIB(_003CgridMap_003E5__2);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				randomSceneShift.KDLMKCDGLOL(_003CgridMap_003E5__2, random);
				randomSceneShift.PBNGIGPJONC(_003CgridMap_003E5__2);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class POPDFMIFIKP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RandomSceneShift _003C_003E4__this;

		public PJMCJFAEDFP gridMap;

		private PlatformRoot[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private PlatformRoot _003Croot_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public POPDFMIFIKP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			RandomSceneShift randomSceneShift = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				PlatformRoot[] platformRoots = randomSceneShift.PlatformRoots;
				for (int i = 0; i < platformRoots.Length; i++)
				{
					platformRoots[i].RandomSceneRoot.gameObject.SetActive(value: false);
				}
				_003C_003E2__current = new OICJBIDKLHB.IFAAKJMAKHJ(5);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = randomSceneShift.PlatformRoots;
				_003C_003E7__wrap2 = 0;
				goto IL_01d7;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = new OICJBIDKLHB.IFAAKJMAKHJ(5);
				_003C_003E1__state = 3;
				return true;
			case 3:
			{
				_003C_003E1__state = -1;
				for (ushort num2 = gridMap.BEMNKOPKJAG; num2 <= gridMap.AFLNLPINBHC; num2++)
				{
					for (ushort num3 = gridMap.OCOKJBLDFFD; num3 <= gridMap.KCEBGBAJOJJ; num3++)
					{
						NCNLJOAEJGK nCNLJOAEJGK = gridMap.KOABAJHAPNJ(num3, num2);
						if (!randomSceneShift.ELLMFIIOHAJ.TryGetValue(nCNLJOAEJGK, out var value))
						{
							value = new COLJGDBCMIJ(randomSceneShift, nCNLJOAEJGK, gridMap);
							randomSceneShift.ELLMFIIOHAJ.Add(nCNLJOAEJGK, value);
						}
						value.KDLMKCDGLOL(_003Croot_003E5__4);
					}
				}
				_003Croot_003E5__4.RandomSceneRoot.gameObject.SetActive(value: false);
				_003C_003E2__current = new OICJBIDKLHB.IFAAKJMAKHJ(5);
				_003C_003E1__state = 4;
				return true;
			}
			case 4:
				_003C_003E1__state = -1;
				_003Croot_003E5__4 = null;
				_003C_003E7__wrap2++;
				goto IL_01d7;
			case 5:
			{
				_003C_003E1__state = -1;
				PlatformRoot[] platformRoots = randomSceneShift.PlatformRoots;
				for (int i = 0; i < platformRoots.Length; i++)
				{
					platformRoots[i].RandomSceneRoot.gameObject.SetActive(value: true);
				}
				_003C_003E2__current = new OICJBIDKLHB.IFAAKJMAKHJ(5);
				_003C_003E1__state = 6;
				return true;
			}
			case 6:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_01d7:
				if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
				{
					_003Croot_003E5__4 = _003C_003E7__wrap1[_003C_003E7__wrap2];
					_003Croot_003E5__4.RandomSceneRoot.gameObject.SetActive(value: true);
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E7__wrap1 = null;
				_003C_003E2__current = new OICJBIDKLHB.IFAAKJMAKHJ(5);
				_003C_003E1__state = 5;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private System.Random GOEGNPMMKJK = new System.Random((int)DateTime.Now.Ticks);

	[Header("场景id")]
	public uint SceneID;

	[Header("界内点")]
	public uint BirthGridID;

	[Header("场景类型选择")]
	public int SceneEnvType;

	[Header("场景地板尺寸类型选择")]
	public int SceneFloorType;

	[SerializeField]
	[Header("场景类型及地板配置")]
	private RandomSceneEnv[] SceneEnvs = new RandomSceneEnv[0];

	[Header("掩体配置")]
	[SerializeField]
	private RandomScenePart[] SceneCovers = new RandomScenePart[0];

	[Header("平台节点")]
	[SerializeField]
	private PlatformRoot[] PlatformRoots;

	private List<GameObject> DMEEKDPDNBI = new List<GameObject>();

	private Dictionary<NLHLGOCIKCJ, GameObject> GEMDFKJPCPK = new Dictionary<NLHLGOCIKCJ, GameObject>();

	[Header("不可通行区域特效材质id")]
	public long Forbiddenmaterial;

	[Header("不可通行区域特效mesh高度")]
	public float meshheight = 1f;

	[Header("不可通行区域向内缩小距离")]
	public float offset;

	private GridBorder3DCtrl KLLEHPPECIJ;

	private GridBorder3DCtrl CAJHIJKJKGN;

	private static List<NCNLJOAEJGK> LJGGDDMIOFM = new List<NCNLJOAEJGK>();

	private static List<NCNLJOAEJGK> OIEKKILAOCI = new List<NCNLJOAEJGK>();

	private Dictionary<NCNLJOAEJGK, COLJGDBCMIJ> ELLMFIIOHAJ = new Dictionary<NCNLJOAEJGK, COLJGDBCMIJ>();

	private Dictionary<RandomScenePart.LGLOKOOFENF, List<RandomScenePart>> PHMFAPAEGHE = new Dictionary<RandomScenePart.LGLOKOOFENF, List<RandomScenePart>>();

	[CompilerGenerated]
	private void MFGEOEHGAEI(int HINFAIGCCCA, Vector3 MKEMAJFGGCH, ref GIIFHIBNKAM P_2)
	{
		INGECMPAHCD dataById = LKPKEOCIFAI.FMHFIAACHCO.GetDataById(HINFAIGCCCA);
		PlatformRoot[] array = P_2.roots;
		foreach (PlatformRoot platformRoot in array)
		{
			string empty = string.Empty;
			NLHLGOCIKCJ platform = platformRoot.Platform;
			if (platform != NLHLGOCIKCJ._GFPC)
			{
				if (platform != NLHLGOCIKCJ._GFMB)
				{
					continue;
				}
				empty = dataById.DLDCPAAKJFB;
			}
			else
			{
				empty = dataById.KHJNLDKKNFN;
			}
			GameObject gameObject = JMNEMOBDLJN(empty, platformRoot.RandomSceneRoot, DEOFNMNBAKN: false);
			gameObject.transform.localPosition += MKEMAJFGGCH;
			DMEEKDPDNBI.Add(gameObject);
		}
	}

	private void LGPNOJCNLFB()
	{
		PHMFAPAEGHE.Clear();
		RandomScenePart[] sceneCovers = SceneCovers;
		foreach (RandomScenePart randomScenePart in sceneCovers)
		{
			if (!PHMFAPAEGHE.ContainsKey(randomScenePart.PartType))
			{
				PHMFAPAEGHE.Add(randomScenePart.PartType, new List<RandomScenePart>());
			}
			PHMFAPAEGHE.get_Item(randomScenePart.PartType).Add(randomScenePart);
		}
	}

	[IteratorStateMachine(typeof(POPDFMIFIKP))]
	private IEnumerator NOFGMIJOKIB(PJMCJFAEDFP MCFCFONAKIL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new POPDFMIFIKP(0)
		{
			_003C_003E4__this = this,
			gridMap = MCFCFONAKIL
		};
	}

	[IteratorStateMachine(typeof(DNFGFGODMCC))]
	private IEnumerator IHPMGCCAAJA(uint EFEKNNAJONG, uint AGFPDPOHBPP, bool BELBFACBIAH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DNFGFGODMCC(0)
		{
			_003C_003E4__this = this,
			sceneID = EFEKNNAJONG,
			birthGrid = AGFPDPOHBPP,
			random = BELBFACBIAH
		};
	}

	public IEnumerator PPENMMPBGKL()
	{
		return IHPMGCCAAJA(SceneID, BirthGridID, BELBFACBIAH: false);
	}

	public void NMOHMGBMMJB()
	{
		PlatformRoot[] platformRoots = PlatformRoots;
		foreach (PlatformRoot platformRoot in platformRoots)
		{
			for (int j = 0; j < platformRoot.RandomSceneRoot.childCount; j++)
			{
				UnityEngine.Object.DestroyImmediate(platformRoot.RandomSceneRoot.GetChild(j).gameObject);
			}
		}
	}

	private RandomScenePart PGLBINFNKMB(RandomScenePart.LGLOKOOFENF CGIPCBMGCGC)
	{
		if (PHMFAPAEGHE.ContainsKey(CGIPCBMGCGC))
		{
			List<RandomScenePart> list = PHMFAPAEGHE.get_Item(CGIPCBMGCGC);
			return list.get_Item(GOEGNPMMKJK.Next(0, list.Count));
		}
		return null;
	}

	private void PBNGIGPJONC(PJMCJFAEDFP MCFCFONAKIL)
	{
		ushort num = ushort.MaxValue;
		ushort num2 = ushort.MaxValue;
		ushort num3 = 0;
		ushort num4 = 0;
		foreach (uint item in MCFCFONAKIL.ECAFGMPLLHC)
		{
			OEOECJDKKGM.EBEKJHFGHOF(item, out var FABHKIENPEK, out var LMBGELDDLDF);
			if (num > FABHKIENPEK)
			{
				num = FABHKIENPEK;
			}
			if (num2 > LMBGELDDLDF)
			{
				num2 = LMBGELDDLDF;
			}
			if (num3 < FABHKIENPEK)
			{
				num3 = FABHKIENPEK;
			}
			if (num4 < LMBGELDDLDF)
			{
				num4 = LMBGELDDLDF;
			}
		}
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(num, num2);
		int num5 = num3 - num - 1;
		int num6 = num4 - num2 - 1;
		RandomScenePart randomScenePart = PGLBINFNKMB(RandomScenePart.LGLOKOOFENF.MAP_EDGE);
		RandomScenePart.RandomSceneSubPart randomSceneSubPart = randomScenePart.RandomSceneCoverParts.get_Item(GOEGNPMMKJK.Next(0, randomScenePart.RandomSceneCoverParts.Count));
		randomSceneSubPart.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneSubPart.CoverPartIDs.Count);
		int num7 = randomSceneSubPart.CoverPartIDs.get_Item(randomSceneSubPart.CurrentPartIDIndex);
		INGECMPAHCD dataById = LKPKEOCIFAI.FMHFIAACHCO.GetDataById(num7);
		PlatformRoot[] platformRoots = PlatformRoots;
		foreach (PlatformRoot platformRoot in platformRoots)
		{
			string empty = string.Empty;
			NLHLGOCIKCJ platform = platformRoot.Platform;
			if (platform != NLHLGOCIKCJ._GFPC)
			{
				if (platform != NLHLGOCIKCJ._GFMB)
				{
					continue;
				}
				empty = dataById.DLDCPAAKJFB;
			}
			else
			{
				empty = dataById.KHJNLDKKNFN;
			}
			GameObject gameObject = JMNEMOBDLJN(empty, platformRoot.RandomCoverRoot, DEOFNMNBAKN: false);
			if (gameObject == null)
			{
				gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.transform.SetParent(platformRoot.RandomCoverRoot, worldPositionStays: false);
			}
			gameObject.transform.localPosition = nCNLJOAEJGK.DNDDFBCEICN + new Vector3(0.9f, 0f, 0.9f) + new Vector3(1.8f * (float)num5 / 2f, 0f, 1.8f * (float)num6 / 2f);
			gameObject.transform.localScale = new Vector3(num5, 1f, num6);
			GEMDFKJPCPK.Add(platformRoot.Platform, gameObject);
		}
	}

	public void DGJBKPLNLAD()
	{
		foreach (KeyValuePair<NCNLJOAEJGK, COLJGDBCMIJ> item in ELLMFIIOHAJ)
		{
			item.Value.NIJCKENBIHJ();
		}
		ELLMFIIOHAJ.Clear();
		PlatformRoot[] platformRoots = PlatformRoots;
		foreach (PlatformRoot platformRoot in platformRoots)
		{
			for (int j = 0; j < platformRoot.RandomCoverRoot.childCount; j++)
			{
				UnityEngine.Object.DestroyImmediate(platformRoot.RandomCoverRoot.GetChild(j).gameObject);
			}
		}
		foreach (KeyValuePair<NLHLGOCIKCJ, GameObject> item2 in GEMDFKJPCPK)
		{
			UnityEngine.Object.DestroyImmediate(item2.Value);
		}
		GEMDFKJPCPK.Clear();
		AOJKMFBIJPJ.NIJCKENBIHJ();
	}

	public IEnumerator NNDDNKCADHA()
	{
		return IHPMGCCAAJA(SceneID, BirthGridID, BELBFACBIAH: true);
	}

	private void FDEIMDFNMKP()
	{
		foreach (GameObject item in DMEEKDPDNBI)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		DMEEKDPDNBI.Clear();
	}

	public void OKHNHLDNPIG()
	{
		List<GameObject> list = new List<GameObject>();
		BoxCollider[] componentsInChildren = transform.GetComponentsInChildren<BoxCollider>();
		foreach (BoxCollider boxCollider in componentsInChildren)
		{
			GameObject gameObject = boxCollider.gameObject;
			if (gameObject.tag != "Transparent" && gameObject.tag != "TransparentHigh")
			{
				UnityEngine.Object.DestroyImmediate(boxCollider);
				list.Add(gameObject);
			}
		}
	}

	private void OnDestroy()
	{
		FDEIMDFNMKP();
	}

	private void JPBHFKDEJCH(PlatformRoot[] JBNPLDCCILC, RandomSceneEnv.RandomSceneFloor EMPHGGCKHOO, RandomSceneEnv.RandomSceneEffect OCBCLBKEPKH)
	{
		GIIFHIBNKAM gIIFHIBNKAM = default;
		gIIFHIBNKAM.roots = JBNPLDCCILC;
		gIIFHIBNKAM._003C_003E4__this = this;
		int hINFAIGCCCA = EMPHGGCKHOO.OptionPartID.get_Item(EMPHGGCKHOO.CurrentPartIDIndex);
		MFGEOEHGAEI(hINFAIGCCCA, EMPHGGCKHOO.Offset, ref gIIFHIBNKAM);
		hINFAIGCCCA = OCBCLBKEPKH.OptionPartID.get_Item(OCBCLBKEPKH.CurrentPartIDIndex);
		MFGEOEHGAEI(hINFAIGCCCA, OCBCLBKEPKH.Offset, ref gIIFHIBNKAM);
	}

	public void FPPHJPDFIGN(bool BELBFACBIAH)
	{
		if (SceneEnvs.Length <= SceneEnvType)
		{
			UnityEngine.Debug.LogError($"请添加[场景类型及地板配置]. SceneEnvType:{SceneEnvType}，小于SceneEnvs的数量! ");
			return;
		}
		if (SceneEnvs[SceneEnvType].RandomSceneFloors.Length <= SceneFloorType)
		{
			UnityEngine.Debug.LogError($"SceneFloorType:{SceneFloorType}，小于RandomSceneFloors的数量");
			return;
		}
		if (SceneEnvs[SceneEnvType].RandomSceneEffects.Length <= SceneFloorType)
		{
			UnityEngine.Debug.LogError($"SceneFloorType:{SceneFloorType}，小于RandomSceneEffects的数量");
			return;
		}
		RandomSceneEnv.RandomSceneFloor randomSceneFloor = SceneEnvs[SceneEnvType].RandomSceneFloors[SceneFloorType];
		if (BELBFACBIAH)
		{
			randomSceneFloor.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneFloor.OptionPartID.Count);
		}
		RandomSceneEnv.RandomSceneEffect randomSceneEffect = SceneEnvs[SceneEnvType].RandomSceneEffects[SceneFloorType];
		if (BELBFACBIAH)
		{
			randomSceneEffect.CurrentPartIDIndex = GOEGNPMMKJK.Next(0, randomSceneEffect.OptionPartID.Count);
		}
		JPBHFKDEJCH(PlatformRoots, randomSceneFloor, randomSceneEffect);
	}

	private void KDLMKCDGLOL(PJMCJFAEDFP MCFCFONAKIL, bool BELBFACBIAH)
	{
		for (ushort num = MCFCFONAKIL.BEMNKOPKJAG; num <= MCFCFONAKIL.AFLNLPINBHC; num++)
		{
			for (ushort num2 = MCFCFONAKIL.OCOKJBLDFFD; num2 <= MCFCFONAKIL.KCEBGBAJOJJ; num2++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(num2, num);
				if (!ELLMFIIOHAJ.TryGetValue(nCNLJOAEJGK, out var value))
				{
					value = new COLJGDBCMIJ(this, nCNLJOAEJGK, MCFCFONAKIL);
					ELLMFIIOHAJ.Add(nCNLJOAEJGK, value);
				}
				value.KFKGJDBPANN(BELBFACBIAH);
			}
		}
		for (ushort num3 = MCFCFONAKIL.BEMNKOPKJAG; num3 <= MCFCFONAKIL.AFLNLPINBHC; num3++)
		{
			for (ushort num4 = MCFCFONAKIL.OCOKJBLDFFD; num4 <= MCFCFONAKIL.KCEBGBAJOJJ; num4++)
			{
				NCNLJOAEJGK key = MCFCFONAKIL.KOABAJHAPNJ(num4, num3);
				if (ELLMFIIOHAJ.TryGetValue(key, out var value2))
				{
					value2.DMAJPDOOPAD(BELBFACBIAH);
				}
			}
		}
	}

	private static bool BIFIAFEHAFC(NCNLJOAEJGK AHPBDLGGLLM, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE KLIELKKHMKJ)
	{
		if (MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP && KLIELKKHMKJ == AAGKFEMMCEE.UPLAND)
		{
			return AHPBDLGGLLM.BEKHOLNEJPB;
		}
		if ((MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP && AHPBDLGGLLM.BEKHOLNEJPB) || (MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP && !AHPBDLGGLLM.BEKHOLNEJPB))
		{
			switch (KLIELKKHMKJ)
			{
			case AAGKFEMMCEE.LADDER:
				return AHPBDLGGLLM.HGBBGCEMIAB;
			case AAGKFEMMCEE.ABYSS_GRID:
				if (AHPBDLGGLLM.LJENIPPOOHC)
				{
					return true;
				}
				break;
			}
			if (KLIELKKHMKJ == AAGKFEMMCEE.FORBIDDEN_GRID && AHPBDLGGLLM.AFLEEEPAHJC)
			{
				return true;
			}
			IJEEMAOCCFE iJEEMAOCCFE = LevelEditTool.Instance.LJEEAADBLOF;
			if (KLIELKKHMKJ == AAGKFEMMCEE.LEFT_COVER && (iJEEMAOCCFE.PPPNJMKFDJB(AHPBDLGGLLM.GPNEDNDNELJ, PHIKKEPADGA.eLeft) || iJEEMAOCCFE.NBCIKMCKILA(AHPBDLGGLLM.GPNEDNDNELJ, PHIKKEPADGA.eLeft)))
			{
				return true;
			}
			if (KLIELKKHMKJ == AAGKFEMMCEE.BOTTOM_COVER && (iJEEMAOCCFE.PPPNJMKFDJB(AHPBDLGGLLM.GPNEDNDNELJ, PHIKKEPADGA.eDown) || iJEEMAOCCFE.NBCIKMCKILA(AHPBDLGGLLM.GPNEDNDNELJ, PHIKKEPADGA.eDown)))
			{
				return true;
			}
			if (KLIELKKHMKJ == AAGKFEMMCEE.CENTER_COVER && (iJEEMAOCCFE.IELDPCDONIK(AHPBDLGGLLM.GPNEDNDNELJ) || iJEEMAOCCFE.GNNOHOLMCOD(AHPBDLGGLLM.GPNEDNDNELJ)))
			{
				return true;
			}
		}
		return false;
	}

	private List<RandomScenePart> IFCDICDFCFH(RandomScenePart.LGLOKOOFENF CGIPCBMGCGC)
	{
		if (PHMFAPAEGHE.ContainsKey(CGIPCBMGCGC))
		{
			return PHMFAPAEGHE.get_Item(CGIPCBMGCGC);
		}
		return null;
	}

	private static GameObject JMNEMOBDLJN(string LJOKKHADJFE, Transform NMMILDIJDLE, bool DEOFNMNBAKN)
	{
		/*Error: Read out of bounds.*/;
	}

	private static RandomScenePart.LGLOKOOFENF AKMIJBJKHJC(NCNLJOAEJGK AHPBDLGGLLM, OIHMBJAAHAD MOOIAKONNFG, AAGKFEMMCEE KLIELKKHMKJ)
	{
		switch (KLIELKKHMKJ)
		{
		case AAGKFEMMCEE.UPLAND:
			if (AHPBDLGGLLM.BEKHOLNEJPB && MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP)
			{
				if (AHPBDLGGLLM.KEDPPBJMCCL == 1)
				{
					return RandomScenePart.LGLOKOOFENF.UPLAND;
				}
				if (AHPBDLGGLLM.KEDPPBJMCCL == 3)
				{
					return RandomScenePart.LGLOKOOFENF.CanBreakUPLAND;
				}
			}
			return RandomScenePart.LGLOKOOFENF.NONE;
		case AAGKFEMMCEE.HOLLOWUPLAND:
			if (AHPBDLGGLLM.BEKHOLNEJPB && MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP && AHPBDLGGLLM.KEDPPBJMCCL == 2)
			{
				return RandomScenePart.LGLOKOOFENF.HOLLOWUPLAND;
			}
			return RandomScenePart.LGLOKOOFENF.NONE;
		default:
		{
			RandomScenePart.LGLOKOOFENF result = RandomScenePart.LGLOKOOFENF.NONE;
			if ((MOOIAKONNFG == OIHMBJAAHAD.UPLAND_STEP && AHPBDLGGLLM.BEKHOLNEJPB) || (MOOIAKONNFG == OIHMBJAAHAD.BASE_STEP && !AHPBDLGGLLM.BEKHOLNEJPB))
			{
				if (KLIELKKHMKJ == AAGKFEMMCEE.LADDER && AHPBDLGGLLM.HGBBGCEMIAB)
				{
					return RandomScenePart.LGLOKOOFENF.LADDER;
				}
				if (KLIELKKHMKJ == AAGKFEMMCEE.ABYSS_GRID && AHPBDLGGLLM.LJENIPPOOHC)
				{
					return RandomScenePart.LGLOKOOFENF.GIRD_TYPE32;
				}
				if (KLIELKKHMKJ == AAGKFEMMCEE.FORBIDDEN_GRID && AHPBDLGGLLM.AFLEEEPAHJC)
				{
					return RandomScenePart.LGLOKOOFENF.GIRD_TYPE8;
				}
				uint num = 0u;
				bool flag = false;
				int num2 = 0;
				AAGKFEMMCEE aAGKFEMMCEE = AAGKFEMMCEE.CENTER_COVER;
				IJEEMAOCCFE iJEEMAOCCFE = LevelEditTool.Instance.LJEEAADBLOF;
				GMMFOCLGFHO PDDNCBMGJHJ2;
				EKCFANBOHEA PDDNCBMGJHJ3;
				if (KLIELKKHMKJ == AAGKFEMMCEE.LEFT_COVER && iJEEMAOCCFE.EAGFGHFBHDJ(AHPBDLGGLLM.GPNEDNDNELJ, PHIKKEPADGA.eLeft, out var PDDNCBMGJHJ))
				{
					num = PDDNCBMGJHJ.DMLAAAJAFLL.BJHIGAPDGBP;
					aAGKFEMMCEE = AAGKFEMMCEE.LEFT_COVER;
					if (PDDNCBMGJHJ.ODIHGDNGFOI != 0)
					{
						num2 = PDDNCBMGJHJ.ODIHGDNGFOI;
						flag = true;
					}
				}
				else if (KLIELKKHMKJ == AAGKFEMMCEE.BOTTOM_COVER && iJEEMAOCCFE.EAGFGHFBHDJ(AHPBDLGGLLM.GPNEDNDNELJ, PHIKKEPADGA.eDown, out PDDNCBMGJHJ2))
				{
					num = PDDNCBMGJHJ2.DMLAAAJAFLL.BJHIGAPDGBP;
					aAGKFEMMCEE = AAGKFEMMCEE.BOTTOM_COVER;
					if (PDDNCBMGJHJ2.ODIHGDNGFOI != 0)
					{
						num2 = PDDNCBMGJHJ2.ODIHGDNGFOI;
						flag = true;
					}
				}
				else if (KLIELKKHMKJ == AAGKFEMMCEE.CENTER_COVER && (iJEEMAOCCFE.PNHJJGEINKO(AHPBDLGGLLM.GPNEDNDNELJ, out PDDNCBMGJHJ3) || iJEEMAOCCFE.KOEALMIMPHH(AHPBDLGGLLM.GPNEDNDNELJ, out PDDNCBMGJHJ3)))
				{
					num = PDDNCBMGJHJ3.DMLAAAJAFLL.BJHIGAPDGBP;
					aAGKFEMMCEE = AAGKFEMMCEE.CENTER_COVER;
					if (PDDNCBMGJHJ3.ODIHGDNGFOI != 0)
					{
						num2 = PDDNCBMGJHJ3.ODIHGDNGFOI;
						flag = true;
					}
				}
				if (flag)
				{
					switch (num2)
					{
					case 904:
						result = RandomScenePart.LGLOKOOFENF.Empty_CC4C;
						break;
					case 906:
						result = RandomScenePart.LGLOKOOFENF.Empty_CC5C;
						break;
					case 908:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.Empty_CC10CLeft;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.Empty_CC10CBottom;
							break;
						}
						break;
					case 910:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.Empty_CC26CLeft;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.Empty_CC26CBottom;
							break;
						}
						break;
					case 907:
						result = RandomScenePart.LGLOKOOFENF.Half_CC5C;
						break;
					case 911:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.Half_CC26CLeft;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.Half_CC26CBottom;
							break;
						}
						break;
					}
				}
				else
				{
					switch (num)
					{
					case 1u:
						result = RandomScenePart.LGLOKOOFENF.CC1;
						break;
					case 3u:
						result = RandomScenePart.LGLOKOOFENF.CC3;
						break;
					case 4u:
						result = RandomScenePart.LGLOKOOFENF.CC4;
						break;
					case 5u:
						result = RandomScenePart.LGLOKOOFENF.CC5;
						break;
					case 10u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC10_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC10_BOTTOM;
							break;
						}
						break;
					case 13u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC13_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC13_BOTTOM;
							break;
						}
						break;
					case 21u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC21_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC21_BOTTOM;
							break;
						}
						break;
					case 22u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC22_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC22_BOTTOM;
							break;
						}
						break;
					case 26u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC26_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC26_BOTTOM;
							break;
						}
						break;
					case 27u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC27_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC27_BOTTOM;
							break;
						}
						break;
					case 32u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC32_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC32_BOTTOM;
							break;
						}
						break;
					case 33u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC33_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC33_BOTTOM;
							break;
						}
						break;
					case 35u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC35_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC35_BOTTOM;
							break;
						}
						break;
					case 1004u:
						result = RandomScenePart.LGLOKOOFENF.CC1004;
						break;
					case 1005u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC1005_LEFT;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.CC1005_BOTTOM;
							break;
						}
						break;
					case 8u:
						result = RandomScenePart.LGLOKOOFENF.AllWall;
						break;
					case 37u:
						switch (aAGKFEMMCEE)
						{
						case AAGKFEMMCEE.LEFT_COVER:
							result = RandomScenePart.LGLOKOOFENF.EdgeWall_Left;
							break;
						case AAGKFEMMCEE.BOTTOM_COVER:
							result = RandomScenePart.LGLOKOOFENF.EdgeWall_Bottom;
							break;
						}
						break;
					default:
						result = RandomScenePart.LGLOKOOFENF.NONE;
						break;
					}
				}
			}
			return result;
		}
		}
	}
}
