using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

internal sealed class CCODIJLCHPD
{
	internal sealed class BMDGNPPJDJK
	{
		internal readonly MaterialPropertyBlock GDFKNGDGPMK = new MaterialPropertyBlock();

		internal readonly int[] BMAMOIOLONL = new int[8];

		internal int NADOJKECFLI;

		internal int ADMFKLMEHJJ = -1;

		internal uint CJJAGEFIIJG;

		internal int MOOIAKONNFG = -1;

		internal Bounds DFADCJIPDON;

		internal float BHHLBKKCDPO;

		internal int LHCIMAFILFD = -1;

		internal Vector4 NJOJDKPMPNH;

		internal Vector4 IMBOCBAOMFA;
	}

	private struct EMOACADGFCI
	{
		internal int IHCHOJFOAAJ;

		internal int JFDBEBMJNEE;

		internal int BCDLGENOHEG;

		internal LightType PAPJDGEPNMB;

		internal Vector3 OPADFCOKLIM;

		internal Vector3 MAFGBGEHLBJ;

		internal float FLJFELKJHGB;

		internal float BIEIDMKIJPJ;

		internal float NJMOANFDGBB;

		internal float NKENGLHHDCG;
	}

	internal const int JIAKJKJFMHP = 8;

	private const float OPPFACLNAAE = 0.25f;

	private static readonly int KALFELPEBDB = Shader.PropertyToID("_GrassLightCount");

	private static readonly int DJOJENBAKCJ = Shader.PropertyToID("_GrassLightIndices0");

	private static readonly int GMLDCNJAJFD = Shader.PropertyToID("_GrassLightIndices1");

	private readonly List<EMOACADGFCI> JDNMCMIGEBO = new List<EMOACADGFCI>(32);

	private readonly Dictionary<int, int> COMFAJJECEG = new Dictionary<int, int>(32);

	private Dictionary<int, int> BNGNPMIHFIE = new Dictionary<int, int>(32);

	private Dictionary<int, int> DKFJCOHMKNL = new Dictionary<int, int>(32);

	private uint PKPNOMPKCKL;

	private readonly int[] GMODFENJIDL = new int[8];

	private readonly float[] FDGIIOFDGNI = new float[8];

	private int CDMNCIKAMDB;

	internal MaterialPropertyBlock HHFDGJNCPNO(BMDGNPPJDJK NFBGPDPNNKD, Bounds DFADCJIPDON, int MOOIAKONNFG, float LMPKNNDBFFF)
	{
		bool flag = false;
		for (int i = 0; i < NFBGPDPNNKD.NADOJKECFLI; i++)
		{
			if (!COMFAJJECEG.TryGetValue(NFBGPDPNNKD.BMAMOIOLONL[i], out var value) || (JDNMCMIGEBO.get_Item(value).BCDLGENOHEG & (1 << MOOIAKONNFG)) == 0)
			{
				flag = true;
				break;
			}
		}
		if (((NFBGPDPNNKD.CJJAGEFIIJG != PKPNOMPKCKL || NFBGPDPNNKD.MOOIAKONNFG != MOOIAKONNFG || NFBGPDPNNKD.ADMFKLMEHJJ != CDMNCIKAMDB || NFBGPDPNNKD.DFADCJIPDON != DFADCJIPDON) | flag) || LMPKNNDBFFF >= NFBGPDPNNKD.BHHLBKKCDPO)
		{
			FDHLOHNAMEN(NFBGPDPNNKD, DFADCJIPDON, MOOIAKONNFG);
			NFBGPDPNNKD.DFADCJIPDON = DFADCJIPDON;
			NFBGPDPNNKD.ADMFKLMEHJJ = CDMNCIKAMDB;
			NFBGPDPNNKD.CJJAGEFIIJG = PKPNOMPKCKL;
			NFBGPDPNNKD.MOOIAKONNFG = MOOIAKONNFG;
			NFBGPDPNNKD.BHHLBKKCDPO = LMPKNNDBFFF + 0.25f;
		}
		Vector4 zero = Vector4.zero;
		Vector4 zero2 = Vector4.zero;
		int num = 0;
		for (int j = 0; j < NFBGPDPNNKD.NADOJKECFLI; j++)
		{
			if (COMFAJJECEG.TryGetValue(NFBGPDPNNKD.BMAMOIOLONL[j], out var value2))
			{
				int jFDBEBMJNEE = JDNMCMIGEBO.get_Item(value2).JFDBEBMJNEE;
				if (num < 4)
				{
					zero.set_Item(num, (float)jFDBEBMJNEE);
				}
				else
				{
					zero2.set_Item(num - 4, (float)jFDBEBMJNEE);
				}
				num++;
			}
		}
		if (NFBGPDPNNKD.LHCIMAFILFD != num || NFBGPDPNNKD.NJOJDKPMPNH != zero || NFBGPDPNNKD.IMBOCBAOMFA != zero2)
		{
			NFBGPDPNNKD.GDFKNGDGPMK.SetFloat(KALFELPEBDB, num);
			NFBGPDPNNKD.GDFKNGDGPMK.SetVector(DJOJENBAKCJ, zero);
			NFBGPDPNNKD.GDFKNGDGPMK.SetVector(GMLDCNJAJFD, zero2);
			NFBGPDPNNKD.LHCIMAFILFD = num;
			NFBGPDPNNKD.NJOJDKPMPNH = zero;
			NFBGPDPNNKD.IMBOCBAOMFA = zero2;
		}
		return NFBGPDPNNKD.GDFKNGDGPMK;
	}

	private void FDHLOHNAMEN(BMDGNPPJDJK NFBGPDPNNKD, Bounds DFADCJIPDON, int MOOIAKONNFG)
	{
		int num = 0;
		bool flag = JDNMCMIGEBO.Count <= CDMNCIKAMDB;
		for (int i = 0; i < JDNMCMIGEBO.Count && CDMNCIKAMDB > 0; i++)
		{
			EMOACADGFCI eMOACADGFCI = JDNMCMIGEBO.get_Item(i);
			if ((eMOACADGFCI.BCDLGENOHEG & (1 << MOOIAKONNFG)) == 0)
			{
				continue;
			}
			float num2 = 1f;
			if (!flag)
			{
				float num3 = DFADCJIPDON.SqrDistance(eMOACADGFCI.OPADFCOKLIM);
				if (eMOACADGFCI.PAPJDGEPNMB != LightType.Directional)
				{
					if (num3 >= eMOACADGFCI.FLJFELKJHGB)
					{
						continue;
					}
					if (eMOACADGFCI.PAPJDGEPNMB == LightType.Spot)
					{
						Vector3 lhs = DFADCJIPDON.center - eMOACADGFCI.OPADFCOKLIM;
						float num4 = Vector3.Dot(lhs, eMOACADGFCI.MAFGBGEHLBJ);
						float magnitude = DFADCJIPDON.extents.magnitude;
						float num5 = Mathf.Sqrt(Mathf.Max(0f, lhs.sqrMagnitude - num4 * num4));
						if (num4 < 0f - magnitude || num5 * eMOACADGFCI.NJMOANFDGBB - num4 * eMOACADGFCI.NKENGLHHDCG > magnitude)
						{
							continue;
						}
					}
					num2 = eMOACADGFCI.BIEIDMKIJPJ / (1f + num3);
				}
				else
				{
					num2 = eMOACADGFCI.BIEIDMKIJPJ;
				}
				for (int j = 0; j < NFBGPDPNNKD.NADOJKECFLI; j++)
				{
					if (NFBGPDPNNKD.BMAMOIOLONL[j] == eMOACADGFCI.IHCHOJFOAAJ)
					{
						num2 *= 1.1f;
						break;
					}
				}
			}
			int num6 = num;
			while (num6 > 0 && (num2 > FDGIIOFDGNI[num6 - 1] || (num2 == FDGIIOFDGNI[num6 - 1] && eMOACADGFCI.IHCHOJFOAAJ < GMODFENJIDL[num6 - 1])))
			{
				num6--;
			}
			if (num6 < CDMNCIKAMDB)
			{
				for (int num7 = Mathf.Min(num, CDMNCIKAMDB - 1); num7 > num6; num7--)
				{
					GMODFENJIDL[num7] = GMODFENJIDL[num7 - 1];
					FDGIIOFDGNI[num7] = FDGIIOFDGNI[num7 - 1];
				}
				GMODFENJIDL[num6] = eMOACADGFCI.IHCHOJFOAAJ;
				FDGIIOFDGNI[num6] = num2;
				num = Mathf.Min(num + 1, CDMNCIKAMDB);
			}
		}
		NFBGPDPNNKD.NADOJKECFLI = num;
		for (int k = 0; k < num; k++)
		{
			NFBGPDPNNKD.BMAMOIOLONL[k] = GMODFENJIDL[k];
		}
	}

	internal void NKNEIOMHCII(ref LightData BDKODIABLEF)
	{
		Dictionary<int, int> dKFJCOHMKNL = DKFJCOHMKNL;
		DKFJCOHMKNL = BNGNPMIHFIE;
		BNGNPMIHFIE = dKFJCOHMKNL;
		BNGNPMIHFIE.Clear();
		bool flag = false;
		JDNMCMIGEBO.Clear();
		COMFAJJECEG.Clear();
		CDMNCIKAMDB = Mathf.Clamp(BDKODIABLEF.maxPerObjectAdditionalLightsCount, 0, 8);
		int num = Mathf.Min(BDKODIABLEF.additionalLightsCount, UniversalRenderPipeline.maxVisibleAdditionalLights);
		int i = 0;
		int num2 = 0;
		for (; i < BDKODIABLEF.visibleLights.Length; i++)
		{
			if (num2 >= num)
			{
				break;
			}
			if (i == BDKODIABLEF.mainLightIndex)
			{
				continue;
			}
			VisibleLight visibleLight = BDKODIABLEF.visibleLights.get_Item(i);
			int jFDBEBMJNEE = num2++;
			Light light = visibleLight.light;
			if (light == null || !light.isActiveAndEnabled || (visibleLight.lightType != LightType.Point && visibleLight.lightType != LightType.Spot && visibleLight.lightType != LightType.Directional))
			{
				continue;
			}
			Color finalColor = visibleLight.finalColor;
			float num3 = Mathf.Max(finalColor.r, Mathf.Max(finalColor.g, finalColor.b));
			if (!(num3 <= 0f))
			{
				float f = visibleLight.spotAngle * ((float)Math.PI / 180f) * 0.5f;
				EMOACADGFCI item = new EMOACADGFCI
				{
					IHCHOJFOAAJ = light.GetInstanceID(),
					JFDBEBMJNEE = jFDBEBMJNEE,
					BCDLGENOHEG = light.cullingMask,
					PAPJDGEPNMB = visibleLight.lightType,
					OPADFCOKLIM = visibleLight.localToWorldMatrix.GetColumn(3),
					MAFGBGEHLBJ = visibleLight.localToWorldMatrix.GetColumn(2),
					FLJFELKJHGB = visibleLight.range * visibleLight.range,
					BIEIDMKIJPJ = num3,
					NJMOANFDGBB = Mathf.Cos(f),
					NKENGLHHDCG = Mathf.Sin(f)
				};
				COMFAJJECEG.set_Item(item.IHCHOJFOAAJ, JDNMCMIGEBO.Count);
				JDNMCMIGEBO.Add(item);
				BNGNPMIHFIE.set_Item(item.IHCHOJFOAAJ, item.BCDLGENOHEG);
				if (!DKFJCOHMKNL.TryGetValue(item.IHCHOJFOAAJ, out var value) || value != item.BCDLGENOHEG)
				{
					flag = true;
				}
			}
		}
		if (flag || BNGNPMIHFIE.Count != DKFJCOHMKNL.Count)
		{
			PKPNOMPKCKL++;
		}
	}
}
