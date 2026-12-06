using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class OPDBJIJDNEI
{
	private class NELPCDCHFKL
	{
		public Color GBEEDCININE = Color.white;

		public float GKJHBLMNMOA;

		public NELPCDCHFKL(Color DEMILDDLMBN, float FGCMPAFPBJP)
		{
			GBEEDCININE = DEMILDDLMBN;
			GKJHBLMNMOA = FGCMPAFPBJP;
		}
	}

	[CompilerGenerated]
	private sealed class ELAHMMKLNBJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action<Transform, bool> action;

		public Transform target;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public ELAHMMKLNBJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				action(target, arg2: false);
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

	public static Color OJEECIKMABP = new Color(0.45f, 0.28f, 0.12f, 1f);

	public static Color LCCCPCJCFHC = new Color(0.88f, 0.43f, 0.2f, 1f);

	public static float KNHIKOAJEDL = 30f;

	private static Dictionary<KIOINEHAAON, NELPCDCHFKL> IJBDCILNIFA = new Dictionary<KIOINEHAAON, NELPCDCHFKL>(32);

	private static Dictionary<SkinnedMeshRenderer, NELPCDCHFKL> ANNAHHFPADL = new Dictionary<SkinnedMeshRenderer, NELPCDCHFKL>(4);

	private static Color EIEDMMOJKJI;

	private static float IHAECPLNDHG;

	private static Dictionary<Transform, Coroutine> ONDEPLBFCNA = new Dictionary<Transform, Coroutine>();

	private static readonly int EFAFCLICACD = Shader.PropertyToID("_Tutorial");

	private static readonly int ABDHDGBEMFI = Shader.PropertyToID("_TutorialColor");

	private static readonly int OIHEGNIOCJL = Shader.PropertyToID("_OutlineColor");

	private static readonly int NIJCDPEPLPM = Shader.PropertyToID("_OutlineWidth");

	public static void IEBJCFBDBEN(Transform IEELGIJIDAL, bool NMBFAHLNFFF)
	{
		if (ONDEPLBFCNA.ContainsKey(IEELGIJIDAL))
		{
			if (!NMBFAHLNFFF)
			{
				return;
			}
			GameRoot.Instance.StopCoroutine(ONDEPLBFCNA.get_Item(IEELGIJIDAL));
			ONDEPLBFCNA.Remove(IEELGIJIDAL);
		}
		if (NMBFAHLNFFF)
		{
			ONBPIIPFGOM(IEELGIJIDAL, NMBFAHLNFFF: true);
			return;
		}
		Coroutine value = GameRoot.Instance.StartCoroutine(OJHKJMKOALM(ONBPIIPFGOM, IEELGIJIDAL));
		ONDEPLBFCNA.Add(IEELGIJIDAL, value);
	}

	private static void AOLKLNKAKID(KIOINEHAAON OPAACJBJAFB, bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			OPGHIKDMIKK(OPAACJBJAFB);
		}
		else
		{
			LJFLGICACNF(OPAACJBJAFB);
		}
	}

	private static void PMFMPELKNOL(SkinnedMeshRenderer PIKMELFJMGI, bool NMBFAHLNFFF)
	{
		Material material = PIKMELFJMGI.material;
		if (NMBFAHLNFFF)
		{
			if (!ANNAHHFPADL.ContainsKey(PIKMELFJMGI))
			{
				GCFILGHFDMN.OMIFMFAADOA(material, FHPFHBGAHFB: false, NMBFAHLNFFF);
				GCFILGHFDMN.IJFHAOLGLMI(material, OJEECIKMABP, LCCCPCJCFHC, KNHIKOAJEDL, out EIEDMMOJKJI, out IHAECPLNDHG);
				ANNAHHFPADL.Add(PIKMELFJMGI, new NELPCDCHFKL(EIEDMMOJKJI, IHAECPLNDHG));
			}
		}
		else
		{
			GCFILGHFDMN.OMIFMFAADOA(material, FHPFHBGAHFB: false, NMBFAHLNFFF);
			EIEDMMOJKJI = ANNAHHFPADL.get_Item(PIKMELFJMGI).GBEEDCININE;
			IHAECPLNDHG = ANNAHHFPADL.get_Item(PIKMELFJMGI).GKJHBLMNMOA;
			GCFILGHFDMN.IJFHAOLGLMI(material, OJEECIKMABP, EIEDMMOJKJI, IHAECPLNDHG, out EIEDMMOJKJI, out IHAECPLNDHG);
			ANNAHHFPADL.Remove(PIKMELFJMGI);
		}
	}

	private static void HFMHPLCEBDB(Material GBHHJDCNCLH, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			GBHHJDCNCLH.SetFloat(EFAFCLICACD, 1f);
			GBHHJDCNCLH.SetColor(ABDHDGBEMFI, OJEECIKMABP);
			GBHHJDCNCLH.SetShaderPassEnabled("GFStencilUnderBG", enabled: true);
			GBHHJDCNCLH.SetShaderPassEnabled("GFStencilBGOutline", enabled: true);
			GBHHJDCNCLH.SetColor(OIHEGNIOCJL, LCCCPCJCFHC);
			GBHHJDCNCLH.SetFloat(NIJCDPEPLPM, KNHIKOAJEDL);
			DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.Tutorial);
		}
		else
		{
			GBHHJDCNCLH.SetFloat(EFAFCLICACD, 0f);
			GBHHJDCNCLH.SetShaderPassEnabled("GFStencilUnderBG", enabled: false);
			GBHHJDCNCLH.SetShaderPassEnabled("GFStencilBGOutline", enabled: false);
		}
	}

	[IteratorStateMachine(typeof(ELAHMMKLNBJ))]
	private static IEnumerator OJHKJMKOALM(Action<Transform, bool> EKKHGACDHMG, Transform IEELGIJIDAL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new ELAHMMKLNBJ(0)
		{
			action = EKKHGACDHMG,
			target = IEELGIJIDAL
		};
	}

	private static void ONBPIIPFGOM(Transform IEELGIJIDAL, bool NMBFAHLNFFF)
	{
		KIOINEHAAON kIOINEHAAON = KIOINEHAAON.HDPFFPLFGCA(IEELGIJIDAL.gameObject, JKFPMJLPPCG: true, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Normal);
		if (kIOINEHAAON != null)
		{
			AOLKLNKAKID(kIOINEHAAON, NMBFAHLNFFF);
		}
		else
		{
			OAEHHCAJOED(IEELGIJIDAL, NMBFAHLNFFF);
		}
	}

	private static void OPGHIKDMIKK(KIOINEHAAON OPAACJBJAFB)
	{
		if (!IJBDCILNIFA.ContainsKey(OPAACJBJAFB))
		{
			OPAACJBJAFB.MPGBDIGEDLG(NMBFAHLNFFF: true);
			OPAACJBJAFB.IJFHAOLGLMI(OJEECIKMABP, LCCCPCJCFHC, KNHIKOAJEDL * 3f, out EIEDMMOJKJI, out IHAECPLNDHG);
			IJBDCILNIFA.Add(OPAACJBJAFB, new NELPCDCHFKL(EIEDMMOJKJI, IHAECPLNDHG));
		}
	}

	private static void OAEHHCAJOED(Transform IEELGIJIDAL, bool NMBFAHLNFFF)
	{
		InteractiveContourOutliner interactiveContourOutliner = IEELGIJIDAL.GetComponent<InteractiveContourOutliner>();
		if (interactiveContourOutliner == null)
		{
			interactiveContourOutliner = IEELGIJIDAL.gameObject.AddComponent<InteractiveContourOutliner>();
		}
		interactiveContourOutliner.enabled = NMBFAHLNFFF;
		if (IEELGIJIDAL.GetComponent<CoverArtCtrl>() == null)
		{
			if (IEELGIJIDAL.childCount == 0)
			{
				if (!(IEELGIJIDAL.GetComponent<MeshRenderer>() == null))
				{
					HFMHPLCEBDB(IEELGIJIDAL.GetComponentInChildren<MeshRenderer>().material, NMBFAHLNFFF);
				}
				return;
			}
			MeshRenderer[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<MeshRenderer>();
			if (componentsInChildren.Length == 0)
			{
				SkinnedMeshRenderer[] componentsInChildren2 = IEELGIJIDAL.GetComponentsInChildren<SkinnedMeshRenderer>();
				if (componentsInChildren2.Length == 0)
				{
					return;
				}
				SkinnedMeshRenderer[] array = componentsInChildren2;
				for (int i = 0; i < array.Length; i++)
				{
					HFMHPLCEBDB(array[i].material, NMBFAHLNFFF);
				}
			}
			MeshRenderer[] array2 = componentsInChildren;
			for (int i = 0; i < array2.Length; i++)
			{
				HFMHPLCEBDB(array2[i].material, NMBFAHLNFFF);
			}
			return;
		}
		Renderer[] componentsInChildren3 = IEELGIJIDAL.GetComponentsInChildren<Renderer>();
		if (componentsInChildren3.Length != 0)
		{
			Renderer[] array3 = componentsInChildren3;
			for (int i = 0; i < array3.Length; i++)
			{
				HFMHPLCEBDB(array3[i].material, NMBFAHLNFFF);
			}
		}
	}

	private static void LJFLGICACNF(KIOINEHAAON OPAACJBJAFB)
	{
		if (IJBDCILNIFA.ContainsKey(OPAACJBJAFB))
		{
			EIEDMMOJKJI = IJBDCILNIFA.get_Item(OPAACJBJAFB).GBEEDCININE;
			IHAECPLNDHG = IJBDCILNIFA.get_Item(OPAACJBJAFB).GKJHBLMNMOA;
			OPAACJBJAFB.MPGBDIGEDLG(NMBFAHLNFFF: false);
			OPAACJBJAFB.IJFHAOLGLMI(OJEECIKMABP, EIEDMMOJKJI, IHAECPLNDHG, out EIEDMMOJKJI, out IHAECPLNDHG);
			IJBDCILNIFA.Remove(OPAACJBJAFB);
		}
	}

	public static void FLJHHFIMFCM(Transform IEELGIJIDAL, bool NMBFAHLNFFF)
	{
		SkinnedMeshRenderer componentInChildren = IEELGIJIDAL.GetComponentInChildren<SkinnedMeshRenderer>();
		if (componentInChildren != null)
		{
			PMFMPELKNOL(componentInChildren, NMBFAHLNFFF);
		}
	}
}
