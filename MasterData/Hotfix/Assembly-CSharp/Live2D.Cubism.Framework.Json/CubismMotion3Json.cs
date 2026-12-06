using System;
using System.Collections.Generic;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.MouthMovement;
using Live2D.Cubism.Rendering;
using UnityEngine;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismMotion3Json
{
	private delegate void GMBEOIGEGJL(float[] IHFJDBBJPDI, List<Keyframe> PLDNADKNAIA, ref int OPADFCOKLIM);

	[Serializable]
	public struct SerializableMeta
	{
		[SerializeField]
		public float Duration;

		[SerializeField]
		public float Fps;

		[SerializeField]
		public bool Loop;

		[SerializeField]
		public int CurveCount;

		[SerializeField]
		public int TotalSegmentCount;

		[SerializeField]
		public int TotalPointCount;

		[SerializeField]
		public bool AreBeziersRestricted;

		[SerializeField]
		public int UserDataCount;

		[SerializeField]
		public int TotalUserDataSize;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;
	}

	[Serializable]
	public struct SerializableCurve
	{
		[SerializeField]
		public string Target;

		[SerializeField]
		public string Id;

		[SerializeField]
		public float[] Segments;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;
	}

	[Serializable]
	public struct SerializableUserData
	{
		[SerializeField]
		public float Time;

		[SerializeField]
		public string Value;
	}

	[SerializeField]
	public int Version;

	[SerializeField]
	public SerializableMeta Meta;

	[SerializeField]
	public SerializableCurve[] Curves;

	[SerializeField]
	public SerializableUserData[] UserData;

	private const float OffsetGranularity = 0.01f;

	private static Dictionary<float, GMBEOIGEGJL> Parsers = new Dictionary<float, GMBEOIGEGJL>
	{
		{ 0f, PHNDDGBPGNK },
		{ 1f, ANBBCDEOKHO },
		{ 2f, EIDFCEGPBNO },
		{ 3f, PFNPDBKKKEP }
	};

	public AnimationClip NCFPEALMDAK(AnimationClip OGJBIGNIFEL, bool DCCLNOKMGOE = false, bool AAAILJEKMJD = false, bool IFLOJECPFCD = false, CubismPose3Json LOGPGDNJJAE = null)
	{
		if (AAAILJEKMJD && (!DCCLNOKMGOE || (IFLOJECPFCD & DCCLNOKMGOE)))
		{
			OGJBIGNIFEL.ClearCurves();
		}
		for (int i = 0; i < Curves.Length; i++)
		{
			SerializableCurve pGOKBCDFBNF = Curves[i];
			if (((pGOKBCDFBNF.Target == "PartOpacity") & DCCLNOKMGOE) && !IFLOJECPFCD)
			{
				continue;
			}
			string relativePath = string.Empty;
			Type type = null;
			string propertyName = string.Empty;
			AnimationCurve curve = new AnimationCurve(MKFFCLOOFAL(pGOKBCDFBNF.Segments));
			if (pGOKBCDFBNF.Target == "Model")
			{
				if (pGOKBCDFBNF.Id == "Opacity")
				{
					relativePath = string.Empty;
					propertyName = "Opacity";
					type = typeof(CubismRenderController);
				}
				else if (pGOKBCDFBNF.Id == "EyeBlink")
				{
					relativePath = string.Empty;
					propertyName = "EyeOpening";
					type = typeof(CubismEyeBlinkController);
				}
				else if (pGOKBCDFBNF.Id == "LipSync")
				{
					relativePath = string.Empty;
					propertyName = "MouthOpening";
					type = typeof(CubismMouthController);
				}
			}
			else if (pGOKBCDFBNF.Target == "Parameter")
			{
				relativePath = "Parameters/" + pGOKBCDFBNF.Id;
				propertyName = "Value";
				type = typeof(CubismParameter);
			}
			else if (pGOKBCDFBNF.Target == "PartOpacity")
			{
				relativePath = "Parts/" + pGOKBCDFBNF.Id;
				propertyName = "Opacity";
				type = typeof(CubismPart);
				if (DCCLNOKMGOE && LOGPGDNJJAE != null && LOGPGDNJJAE.FadeInTime != 0f)
				{
					curve = BIMKGIAFIIB(pGOKBCDFBNF, LOGPGDNJJAE.FadeInTime);
				}
			}
			OGJBIGNIFEL.SetCurve(relativePath, type, propertyName, curve);
		}
		return OGJBIGNIFEL;
	}

	private static void PFNPDBKKKEP(float[] IHFJDBBJPDI, List<Keyframe> PLDNADKNAIA, ref int OPADFCOKLIM)
	{
		Keyframe value = PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1);
		float inTangent = (value.outTangent = (float)Math.Atan2(IHFJDBBJPDI[OPADFCOKLIM + 2] - value.value, IHFJDBBJPDI[OPADFCOKLIM + 1] - value.time));
		PLDNADKNAIA.set_Item(PLDNADKNAIA.Count - 1, value);
		PLDNADKNAIA.Add(new Keyframe(value.time + 0.01f, IHFJDBBJPDI[OPADFCOKLIM + 2])
		{
			inTangent = inTangent,
			outTangent = 0f
		});
		PLDNADKNAIA.Add(new Keyframe(IHFJDBBJPDI[OPADFCOKLIM + 1], IHFJDBBJPDI[OPADFCOKLIM + 2])
		{
			inTangent = 0f
		});
		OPADFCOKLIM += 3;
	}

	public AnimationClip NCFPEALMDAK(bool DCCLNOKMGOE = false, bool AAAILJEKMJD = false, bool IFLOJECPFCD = false, CubismPose3Json LOGPGDNJJAE = null)
	{
		_ = Meta.AreBeziersRestricted;
		AnimationClip oGJBIGNIFEL = new AnimationClip
		{
			frameRate = Meta.Fps,
			legacy = true,
			wrapMode = (Meta.Loop ? WrapMode.Loop : WrapMode.Default)
		};
		return NCFPEALMDAK(oGJBIGNIFEL, DCCLNOKMGOE, AAAILJEKMJD, IFLOJECPFCD, LOGPGDNJJAE);
	}

	public static CubismMotion3Json BCBIAEHOEBD(string MEBIKNGFKKN)
	{
		if (string.IsNullOrEmpty(MEBIKNGFKKN))
		{
			return null;
		}
		CubismMotion3Json cubismMotion3Json = JsonUtility.FromJson<CubismMotion3Json>(MEBIKNGFKKN);
		cubismMotion3Json.Meta.FadeInTime = -1f;
		cubismMotion3Json.Meta.FadeOutTime = -1f;
		for (int i = 0; i < cubismMotion3Json.Curves.Length; i++)
		{
			cubismMotion3Json.Curves[i].FadeInTime = -1f;
			cubismMotion3Json.Curves[i].FadeOutTime = -1f;
		}
		JsonUtility.FromJsonOverwrite(MEBIKNGFKKN, cubismMotion3Json);
		return cubismMotion3Json;
	}

	private static void ANBBCDEOKHO(float[] IHFJDBBJPDI, List<Keyframe> PLDNADKNAIA, ref int OPADFCOKLIM)
	{
		float num = Mathf.Abs(PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).time - IHFJDBBJPDI[OPADFCOKLIM + 5]) * 0.333333f;
		float outTangent = (IHFJDBBJPDI[OPADFCOKLIM + 2] - PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).value) / num;
		float inTangent = (IHFJDBBJPDI[OPADFCOKLIM + 6] - IHFJDBBJPDI[OPADFCOKLIM + 4]) / num;
		Keyframe value = new Keyframe(PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).time, PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).value, PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).inTangent, outTangent);
		PLDNADKNAIA.set_Item(PLDNADKNAIA.Count - 1, value);
		value = new Keyframe(IHFJDBBJPDI[OPADFCOKLIM + 5], IHFJDBBJPDI[OPADFCOKLIM + 6], inTangent, 0f);
		PLDNADKNAIA.Add(value);
		OPADFCOKLIM += 7;
	}

	private CubismMotion3Json()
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

	public static AnimationCurve BIMKGIAFIIB(SerializableCurve PGOKBCDFBNF, float AGEMKELGCDO)
	{
		AGEMKELGCDO = ((AGEMKELGCDO < 0f) ? 0.5f : AGEMKELGCDO);
		float[] array = PGOKBCDFBNF.Segments;
		int num = 2;
		for (int i = 2; i < PGOKBCDFBNF.Segments.Length; i += 3)
		{
			bool flag = PGOKBCDFBNF.Segments[i] == 2f;
			bool flag2 = i == PGOKBCDFBNF.Segments.Length - 3;
			bool flag3 = !flag2 && PGOKBCDFBNF.Segments[i + 3] == 2f;
			bool flag4 = !flag2 && i + 3 == PGOKBCDFBNF.Segments.Length - 3;
			if (flag && (flag3 | flag4))
			{
				Array.Resize(ref array, array.Length + 3);
				array[num] = 0f;
				array[num + 1] = PGOKBCDFBNF.Segments[i + 1];
				array[num + 2] = PGOKBCDFBNF.Segments[i - 1];
				array[num + 3] = 0f;
				array[num + 4] = PGOKBCDFBNF.Segments[i + 1] + AGEMKELGCDO;
				array[num + 5] = PGOKBCDFBNF.Segments[i + 2];
				num += 6;
			}
			else if (PGOKBCDFBNF.Segments[i] == 1f)
			{
				array[num] = PGOKBCDFBNF.Segments[i];
				array[num + 1] = PGOKBCDFBNF.Segments[i + 1];
				array[num + 2] = PGOKBCDFBNF.Segments[i + 2];
				array[num + 3] = PGOKBCDFBNF.Segments[i + 3];
				array[num + 4] = PGOKBCDFBNF.Segments[i + 4];
				array[num + 5] = PGOKBCDFBNF.Segments[i + 5];
				array[num + 6] = PGOKBCDFBNF.Segments[i + 6];
				i += 4;
				num += 7;
			}
			else
			{
				array[num] = PGOKBCDFBNF.Segments[i];
				array[num + 1] = PGOKBCDFBNF.Segments[i + 1];
				array[num + 2] = PGOKBCDFBNF.Segments[i + 2];
				num += 3;
			}
		}
		return new AnimationCurve(MKFFCLOOFAL(array));
	}

	private static void PHNDDGBPGNK(float[] IHFJDBBJPDI, List<Keyframe> PLDNADKNAIA, ref int OPADFCOKLIM)
	{
		float num = IHFJDBBJPDI[OPADFCOKLIM + 1] - PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).time;
		float num2 = (IHFJDBBJPDI[OPADFCOKLIM + 2] - PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).value) / num;
		float inTangent = num2;
		Keyframe value = new Keyframe(PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).time, PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).value, PLDNADKNAIA.get_Item(PLDNADKNAIA.Count - 1).inTangent, num2);
		PLDNADKNAIA.set_Item(PLDNADKNAIA.Count - 1, value);
		value = new Keyframe(IHFJDBBJPDI[OPADFCOKLIM + 1], IHFJDBBJPDI[OPADFCOKLIM + 2], inTangent, 0f);
		PLDNADKNAIA.Add(value);
		OPADFCOKLIM += 3;
	}

	private static void EIDFCEGPBNO(float[] IHFJDBBJPDI, List<Keyframe> PLDNADKNAIA, ref int OPADFCOKLIM)
	{
		PLDNADKNAIA.Add(new Keyframe(IHFJDBBJPDI[OPADFCOKLIM + 1], IHFJDBBJPDI[OPADFCOKLIM + 2])
		{
			inTangent = float.PositiveInfinity
		});
		OPADFCOKLIM += 3;
	}

	public static CubismMotion3Json BCBIAEHOEBD(TextAsset NHMLGJLLCEN)
	{
		if (!(NHMLGJLLCEN == null))
		{
			return BCBIAEHOEBD(NHMLGJLLCEN.text);
		}
		return null;
	}

	public static Keyframe[] MKFFCLOOFAL(float[] IHFJDBBJPDI)
	{
		if (IHFJDBBJPDI.Length < 1)
		{
			return new Keyframe[0];
		}
		List<Keyframe> list = new List<Keyframe>
		{
			new Keyframe(IHFJDBBJPDI[0], IHFJDBBJPDI[1])
		};
		int OPADFCOKLIM = 2;
		while (OPADFCOKLIM < IHFJDBBJPDI.Length)
		{
			Parsers.get_Item(IHFJDBBJPDI[OPADFCOKLIM])(IHFJDBBJPDI, list, ref OPADFCOKLIM);
		}
		return list.ToArray();
	}
}
