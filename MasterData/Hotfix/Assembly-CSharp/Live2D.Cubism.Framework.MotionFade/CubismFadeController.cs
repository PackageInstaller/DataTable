using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Motion;
using UnityEngine;

namespace Live2D.Cubism.Framework.MotionFade;

[RequireComponent(typeof(Animator))]
public class CubismFadeController : MonoBehaviour, KKAGGKILCDO, MFIGAOFMPGC
{
	[SerializeField]
	public CubismFadeMotionList CubismFadeMotionList;

	[CompilerGenerated]
	private CubismParameter[] OHFGOFKPAMA__BackingField;

	[CompilerGenerated]
	private CubismPart[] FGEKOEBDCFC__BackingField;

	private CubismMotionController OGLPGMPAPMJ;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private GMEEIGJNPDB[] FCNIIHJFAPI;

	private Animator IOLNINABNNA;

	private CubismParameterStore GHMKDMEBLHP;

	private bool[] CMDMGCEHMFI;

	private CubismParameter[] CEPMBBMECNE
	{
		[CompilerGenerated]
		get
		{
			return OHFGOFKPAMA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OHFGOFKPAMA__BackingField = value;
		}
	}

	private CubismPart[] LNHMDAHNLLH
	{
		[CompilerGenerated]
		get
		{
			return FGEKOEBDCFC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FGEKOEBDCFC__BackingField = value;
		}
	}

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public unsafe int FHLFFMNNOAP
	{
		get
		{
			_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
			/*Error near IL_0001: Not a type handle*/;
		}
	}

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public int MNNDECMOKMC => FHLFFMNNOAP;

	public void OAGPFHBGKLJ()
	{
	}

	public float NNANHFAGKBI(AnimationCurve PGOKBCDFBNF, float PCALPBONCLB, float JIOKLLGBMKC, float GHPNFLGBKDD, float MKNABCFNJPM, float AGICOIMNFJP, float MAFBMKMBKLF, float GNDOLNPFDLM, float OPECJMCDENM)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0052: Invalid comparison between F4 and I4
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					if ((int)/*Error near IL_0011: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0013: Stack underflow*/ > /*Error near IL_0013: Stack underflow*/)
					{
						if (!(JIOKLLGBMKC <= 4f))
						{
							/*Error near IL_0054: Unknown opcode: 0xB1*/;
						}
						if (/*Error near IL_008c: Stack underflow*/ > /*Error near IL_008c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_008e: Stack underflow*/ < /*Error near IL_008e: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0090: Stack underflow*/ == (int)(uint)/*Error near IL_008f: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = /*Error near IL_0092: Stack underflow*/| (uint)/*Error near IL_0091: Stack underflow*/;
						/*Error near IL_0092: Read out of bounds.*/;
					}
					if ((int)/*Error near IL_004f: Stack underflow*/ > (int)((short[])(ulong)/*Error near IL_004a: Stack underflow*/)[7])
					{
						goto IL_004f;
					}
				}
				else
				{
					if ((int)/*Error near IL_0030: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0032: Stack underflow*/ == /*Error near IL_0032: Stack underflow*/)
					{
						if (/*Error near IL_0034: Stack underflow*/ > /*Error near IL_0034: Stack underflow*/)
						{
							goto IL_0068;
						}
						if (/*Error near IL_0036: Stack underflow*/ == /*Error near IL_0036: Stack underflow*/)
						{
							goto IL_0036;
						}
						goto IL_006d;
					}
					if (/*Error near IL_004f: Stack underflow*/ > /*Error near IL_004f: Stack underflow*/)
					{
						goto IL_004f;
					}
				}
				if (/*Error near IL_0086: Stack underflow*/ <= /*Error near IL_0086: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0088: Stack underflow*/ > /*Error near IL_0088: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_008b: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0089: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0090: Stack underflow*/ < /*Error near IL_0090: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0092: Stack underflow*/| (uint)/*Error near IL_0091: Stack underflow*/;
				/*Error near IL_0092: Read out of bounds.*/;
			}
			goto IL_0036;
		}
		float num;
		if (/*Error near IL_005c: Stack underflow*/ < /*Error near IL_005c: Stack underflow*/)
		{
			if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			num = (float)/*Error near IL_005f: Stack underflow*/;
			if (/*Error near IL_0061: Stack underflow*/ >= /*Error near IL_0061: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0063: Stack underflow*/ >= /*Error near IL_0063: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0066: Stack underflow*/ >= 8)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0068: Stack underflow*/ >= /*Error near IL_0068: Stack underflow*/)
			{
				goto IL_0068;
			}
			goto IL_007e;
		}
		if (/*Error near IL_0090: Stack underflow*/ == /*Error near IL_0090: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0092: Stack underflow*/| (uint)/*Error near IL_0091: Stack underflow*/;
		/*Error near IL_0092: Read out of bounds.*/;
		IL_0068:
		if (/*Error near IL_006a: Stack underflow*/ < /*Error near IL_006a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_006a: Invalid branch target*/;
		IL_007e:
		if (/*Error near IL_0083: Stack underflow*/ <= /*Error near IL_0083: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0088: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_008b: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0089: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0090: Stack underflow*/ < /*Error near IL_0090: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0092: Stack underflow*/| (uint)/*Error near IL_0091: Stack underflow*/;
		/*Error near IL_0092: Read out of bounds.*/;
		IL_0079:
		/*Error near IL_0079: stloc 54 (out-of-bounds)*/;
		if (/*Error near IL_007d: Stack underflow*/ <= /*Error near IL_007d: Stack underflow*/)
		{
			if ((int)/*Error near IL_0034: Stack underflow*/ == 5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0036: Stack underflow*/ == /*Error near IL_0036: Stack underflow*/)
			{
				goto IL_0036;
			}
			goto IL_006d;
		}
		float num2 = (float)/*Error near IL_007e: Stack underflow*/;
		goto IL_007e;
		IL_0036:
		num = (float)/*Error near IL_0037: Stack underflow*/;
		if (/*Error near IL_003c: Stack underflow*/ > /*Error near IL_003c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
		{
			if (/*Error near IL_0043: Stack underflow*/ < /*Error near IL_0043: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0043: Invalid branch target*/;
		}
		goto IL_0079;
		IL_004f:
		if ((int)/*Error near IL_0055: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005c: Stack underflow*/ == /*Error near IL_0055: ldarg 63 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		num = (float)/*Error near IL_005f: Stack underflow*/;
		if (/*Error near IL_0061: Stack underflow*/ >= /*Error near IL_0061: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0063: Stack underflow*/ >= /*Error near IL_0063: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0066: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0068: Stack underflow*/ >= /*Error near IL_0068: Stack underflow*/)
		{
			goto IL_0068;
		}
		goto IL_007e;
		IL_006d:
		if (/*Error near IL_0072: Stack underflow*/ > /*Error near IL_0072: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0077: Stack underflow*/ <= (int)((ushort[])/*Error near IL_0075: Stack underflow*/)[/*Error near IL_0072: ldloc 223 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0077: stloc 61 (out-of-bounds)*/;
		goto IL_0079;
	}

	private void KFMMBLOANJP(GMEEIGJNPDB KHPNMPPBHFG)
	{
		List<MBCLOJJHOBE> list = KHPNMPPBHFG.KILLPFHMHOO();
		if (list == null)
		{
			return;
		}
		float num = KHPNMPPBHFG.GFLIIJJKJKH();
		float time = Time.time;
		if (list.Count > 0 && list.get_Item(list.Count - 1).Motion != null && list.get_Item(list.Count - 1).IsLooping)
		{
			MBCLOJJHOBE value = list.get_Item(list.Count - 1);
			float endTime = time + value.Motion.FadeOutTime;
			value.EndTime = endTime;
			while (!(value.StartTime + value.Motion.MotionLength >= time))
			{
				value.StartTime += value.Motion.MotionLength;
			}
			list.set_Item(list.Count - 1, value);
		}
		for (int i = 0; i < list.Count; i++)
		{
			MBCLOJJHOBE value2 = list.get_Item(i);
			CubismFadeMotionData motion = value2.Motion;
			if (motion == null)
			{
				continue;
			}
			float num2 = time - value2.StartTime;
			float jIOKLLGBMKC = value2.EndTime - num2;
			float fadeInTime = motion.FadeInTime;
			float fadeOutTime = motion.FadeOutTime;
			float num3 = ((fadeInTime <= 0f) ? 1f : HGINAGLNFHG.BMOCBEHNNFG(num2 / fadeInTime));
			float num4 = ((fadeOutTime <= 0f) ? 1f : HGINAGLNFHG.BMOCBEHNNFG((value2.EndTime - Time.time) / fadeOutTime));
			list.set_Item(i, value2);
			float gNDOLNPFDLM = ((i == 0) ? (num3 * num4) : (num3 * num4 * num));
			for (int j = 0; j < CEPMBBMECNE.Length; j++)
			{
				int num5 = -1;
				for (int k = 0; k < motion.ParameterIds.Length; k++)
				{
					if (!(motion.ParameterIds[k] != CEPMBBMECNE[j].BJHIGAPDGBP))
					{
						num5 = k;
						break;
					}
				}
				if (num5 >= 0)
				{
					CEPMBBMECNE[j].Value = NNANHFAGKBI(motion.ParameterCurves[num5], num2, jIOKLLGBMKC, num3, num4, motion.ParameterFadeInTimes[num5], motion.ParameterFadeOutTimes[num5], gNDOLNPFDLM, CEPMBBMECNE[j].Value);
				}
			}
			for (int l = 0; l < LNHMDAHNLLH.Length; l++)
			{
				int num6 = -1;
				for (int m = 0; m < motion.ParameterIds.Length; m++)
				{
					if (!(motion.ParameterIds[m] != LNHMDAHNLLH[l].BJHIGAPDGBP))
					{
						num6 = m;
						break;
					}
				}
				if (num6 >= 0)
				{
					LNHMDAHNLLH[l].Opacity = NNANHFAGKBI(motion.ParameterCurves[num6], num2, jIOKLLGBMKC, num3, num4, motion.ParameterFadeInTimes[num6], motion.ParameterFadeOutTimes[num6], gNDOLNPFDLM, LNHMDAHNLLH[l].Opacity);
				}
			}
		}
	}

	public void IFEOEGOLKAI()
	{
		if (!enabled || FCNIIHJFAPI == null || GHMKDMEBLHP == null || CEPMBBMECNE == null || LNHMDAHNLLH == null)
		{
			return;
		}
		float time = Time.time;
		for (int i = 0; i < FCNIIHJFAPI.Length; i++)
		{
			CMDMGCEHMFI[i] = false;
			List<MBCLOJJHOBE> list = FCNIIHJFAPI[i].KILLPFHMHOO();
			if (list == null || list.Count <= 1)
			{
				continue;
			}
			MBCLOJJHOBE mBCLOJJHOBE = list.get_Item(list.Count - 1);
			CubismFadeMotionData motion = mBCLOJJHOBE.Motion;
			float num = time - mBCLOJJHOBE.StartTime;
			for (int j = 0; j < motion.ParameterFadeInTimes.Length; j++)
			{
				if (num <= motion.FadeInTime || (0f <= motion.ParameterFadeInTimes[j] && num <= motion.ParameterFadeInTimes[j]))
				{
					CMDMGCEHMFI[i] = true;
					break;
				}
			}
		}
		bool flag = true;
		for (int k = 0; k < FCNIIHJFAPI.Length; k++)
		{
			List<MBCLOJJHOBE> list2 = FCNIIHJFAPI[k].KILLPFHMHOO();
			int num2 = list2.Count - 1;
			if (CMDMGCEHMFI[k])
			{
				flag = false;
				continue;
			}
			int num3 = num2;
			while (num3 >= 0 && list2.Count > 1)
			{
				if (!(time <= list2.get_Item(num3).EndTime))
				{
					FCNIIHJFAPI[k].MONEBKPEEGH(num3);
				}
				num3--;
			}
		}
		if (flag)
		{
			return;
		}
		GHMKDMEBLHP.GIPHDGJIDEC();
		for (int l = 0; l < FCNIIHJFAPI.Length; l++)
		{
			if (CMDMGCEHMFI[l])
			{
				KFMMBLOANJP(FCNIIHJFAPI[l]);
			}
		}
	}

	public CubismFadeController()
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

	private void LateUpdate()
	{
		if (!PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	public void EADLCGFOODK()
	{
	}

	public void OOBMAFNFHCM()
	{
		IOLNINABNNA = GetComponent<Animator>();
		if (!(IOLNINABNNA == null))
		{
			CEPMBBMECNE = this.EJMBEPBDDBH().BJMDHBMDEPI;
			LNHMDAHNLLH = this.EJMBEPBDDBH().PCKGGIMNNOC;
			OGLPGMPAPMJ = GetComponent<CubismMotionController>();
			GHMKDMEBLHP = GetComponent<CubismParameterStore>();
			PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
			GMEEIGJNPDB[] behaviours = IOLNINABNNA.GetBehaviours<CubismFadeStateObserver>();
			FCNIIHJFAPI = behaviours;
			if ((FCNIIHJFAPI == null || FCNIIHJFAPI.Length == 0) && OGLPGMPAPMJ != null)
			{
				FCNIIHJFAPI = OGLPGMPAPMJ.PKFKCOGLKHD();
			}
			if (FCNIIHJFAPI != null)
			{
				CMDMGCEHMFI = new bool[FCNIIHJFAPI.Length];
			}
		}
	}

	public void BPHKHLIPFPP()
	{
	}

	private void OnEnable()
	{
		OOBMAFNFHCM();
	}
}
