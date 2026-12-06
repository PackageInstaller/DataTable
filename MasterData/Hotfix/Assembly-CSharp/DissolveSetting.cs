using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

[ExecuteInEditMode]
public class DissolveSetting : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class FMBOADDMAHI
	{
		public Action onComplete;

		public FMBOADDMAHI()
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

		internal void DNKGEKBCHFP()
		{
			onComplete?.Invoke();
		}
	}

	private const string EICLMKPGFEK = "GFOutline";

	private const string CAKPJDCHCNJ = "GFCharUnderBG";

	private const string LEPHHNMIPGB = "GFCharUnderBGOutline";

	public Texture dissolveTex;

	public Vector2 dissolveTexTiling = Vector2.one;

	public Vector2 dissolveTexOffset = Vector2.zero;

	[Range(0f, 2f)]
	public float dissolveIntensity;

	private readonly List<Material> NDDEONBHDOI = new List<Material>();

	private bool KJLHHLOMPCL;

	private bool PKFJFPDGHBN = true;

	private Texture AAENFBAAIKC;

	private Vector2 OLICPIIFHBB = Vector2.one;

	private Vector2 HMIBELGAPAB = Vector2.zero;

	private float DFCHLGIEKLO = -1f;

	private bool MHJPIMNBOOO;

	private TweenerCore<float, float, FloatOptions> FBMKJFEOOIM;

	private static void HDNJJFJEIAG(Material GBHHJDCNCLH)
	{
		GBHHJDCNCLH.SetShaderPassEnabled("GFOutline", enabled: false);
		GBHHJDCNCLH.SetShaderPassEnabled("GFCharUnderBG", enabled: false);
		GBHHJDCNCLH.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: false);
	}

	private void LateUpdate()
	{
		APNGOKOPEDD();
	}

	private void IKOCNDLCPEB()
	{
		DLALBEDEOEG();
		PKFJFPDGHBN = IFONOONFFFM.GBAGPDADFNN();
		KJLHHLOMPCL = true;
	}

	public void HBPIFPBDAKA(float GMOBBPEAJFL, float MKLGCENPBKL, bool MKHDLMMIPJG = false, Action NBMEINEPCOJ = null)
	{
		FMBOADDMAHI CS_0024_003C_003E8__locals2 = new FMBOADDMAHI();
		CS_0024_003C_003E8__locals2.onComplete = NBMEINEPCOJ;
		if (enabled)
		{
			FBMKJFEOOIM?.Kill(MKHDLMMIPJG);
			FBMKJFEOOIM = DOTween.To(HANBBFKAKAI, LNKOIPPNONB, Mathf.Clamp01(GMOBBPEAJFL), MKLGCENPBKL).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals2.onComplete?.Invoke();
			});
		}
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE9*/;
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE9*/;
	}

	private void OnTransformChildrenChanged()
	{
		if (KJLHHLOMPCL)
		{
			DLALBEDEOEG();
			APNGOKOPEDD(KOIOGLNOFPH: true);
		}
	}

	private void OnEnable()
	{
		IKOCNDLCPEB();
		APNGOKOPEDD(KOIOGLNOFPH: true);
	}

	public float HANBBFKAKAI()
	{
		return dissolveIntensity;
	}

	public void LNKOIPPNONB(float IMBDBDFDNLH)
	{
		dissolveIntensity = Mathf.Clamp01(IMBDBDFDNLH);
		APNGOKOPEDD();
	}

	public void OGAJPHOPEJG()
	{
		dissolveIntensity = 0f;
		APNGOKOPEDD(KOIOGLNOFPH: true);
	}

	public void APNGOKOPEDD(bool KOIOGLNOFPH = false)
	{
		if (!KJLHHLOMPCL)
		{
			IKOCNDLCPEB();
		}
		bool flag = dissolveTex != null;
		bool flag2 = KOIOGLNOFPH || AAENFBAAIKC != dissolveTex;
		bool flag3 = KOIOGLNOFPH || OLICPIIFHBB != dissolveTexTiling || HMIBELGAPAB != dissolveTexOffset;
		bool flag4 = KOIOGLNOFPH || !Mathf.Approximately(DFCHLGIEKLO, dissolveIntensity);
		bool flag5 = KOIOGLNOFPH || MHJPIMNBOOO != flag;
		if (!flag2 && !flag3 && !flag4 && !flag5)
		{
			return;
		}
		for (int i = 0; i < NDDEONBHDOI.Count; i++)
		{
			Material material = NDDEONBHDOI.get_Item(i);
			if (material == null)
			{
				continue;
			}
			if (flag5)
			{
				GCFILGHFDMN.KDJHMOOBFOD(material, PKFJFPDGHBN, flag);
			}
			if (!flag)
			{
				if (flag4 | flag5)
				{
					GCFILGHFDMN.ONLKDEBNODL(material, 0f);
				}
				continue;
			}
			HDNJJFJEIAG(material);
			if (flag2 | flag5)
			{
				GCFILGHFDMN.JJJIGCDEING(material, dissolveTex);
			}
			if (flag3 | flag5)
			{
				GCFILGHFDMN.HOBNGCJPKFP(material, dissolveTexTiling, dissolveTexOffset);
			}
			if (flag4 | flag5)
			{
				GCFILGHFDMN.ONLKDEBNODL(material, dissolveIntensity);
			}
		}
		AAENFBAAIKC = dissolveTex;
		OLICPIIFHBB = dissolveTexTiling;
		HMIBELGAPAB = dissolveTexOffset;
		DFCHLGIEKLO = dissolveIntensity;
		MHJPIMNBOOO = flag;
	}

	private void DLALBEDEOEG()
	{
		NDDEONBHDOI.Clear();
		HashSet<Material> hashSet = new HashSet<Material>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] == null)
			{
				continue;
			}
			Material[] array = (Application.isPlaying ? componentsInChildren[i].materials : componentsInChildren[i].sharedMaterials);
			foreach (Material material in array)
			{
				if (!(material == null) && hashSet.Add(material))
				{
					NDDEONBHDOI.Add(material);
				}
			}
		}
	}

	public void DAIKNLPJHPG()
	{
		DLALBEDEOEG();
	}
}
