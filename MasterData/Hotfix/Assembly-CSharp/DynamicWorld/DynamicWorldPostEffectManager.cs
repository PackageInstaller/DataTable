using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DynamicWorld;

public class DynamicWorldPostEffectManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class HGHOOKBJPAM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DynamicWorldPostEffectManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE7*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE7*/;
			}
		}

		[DebuggerHidden]
		public HGHOOKBJPAM(int _003C_003E1__state)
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
			DynamicWorldPostEffectManager dynamicWorldPostEffectManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				dynamicWorldPostEffectManager.KHHKHOEPDOJ = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (dynamicWorldPostEffectManager.KHHKHOEPDOJ < dynamicWorldPostEffectManager.FBFLINNECLM)
			{
				dynamicWorldPostEffectManager.KHHKHOEPDOJ += Time.deltaTime;
				float interpFactor = dynamicWorldPostEffectManager.KHHKHOEPDOJ / dynamicWorldPostEffectManager.FBFLINNECLM;
				foreach (KeyValuePair<VolumeComponent, VolumeComponent> item in dynamicWorldPostEffectManager.PDNGIJOCABD)
				{
					VolumeComponent key = item.Key;
					item.Value.Override(key, interpFactor);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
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

	private static DynamicWorldPostEffectManager HIBKCGELMJI;

	private Volume AKIGIMIBFFP;

	private Vignette OKCOOFCJINE;

	private ColorAdjustments CJJCIGAMBIB;

	private ColorCurves LEMGPOLLFOA;

	private float FBFLINNECLM;

	private float KHHKHOEPDOJ;

	private Dictionary<VolumeComponent, VolumeComponent> PDNGIJOCABD;

	public static DynamicWorldPostEffectManager IMEHFOJFKKB => HIBKCGELMJI;

	public void GCOIBHGFMOC()
	{
		AKIGIMIBFFP = null;
		HIBKCGELMJI = null;
		if (OKCOOFCJINE != null)
		{
			UnityEngine.Object.Destroy(OKCOOFCJINE);
		}
		if (CJJCIGAMBIB != null)
		{
			UnityEngine.Object.Destroy(CJJCIGAMBIB);
		}
	}

	private void Start()
	{
		NKNEIOMHCII();
	}

	public void NKNEIOMHCII()
	{
		GameObject gameObject = GameObject.Find("_PostEffect");
		if (gameObject != null)
		{
			Volume component = gameObject.GetComponent<Volume>();
			if (component != null && component.isGlobal)
			{
				AKIGIMIBFFP = component;
			}
		}
		PDNGIJOCABD = new Dictionary<VolumeComponent, VolumeComponent>();
		FBFLINNECLM = (float)LKPKEOCIFAI.FNDKCHDODEH.JBAJPFGEIBF / 100f;
	}

	[IteratorStateMachine(typeof(HGHOOKBJPAM))]
	private IEnumerator KEHEPGKBANI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HGHOOKBJPAM(0)
		{
			_003C_003E4__this = this
		};
	}

	public DynamicWorldPostEffectManager()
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

	public void DJGNIFABDOI(bool ECACABAAFDJ)
	{
		if (!(AKIGIMIBFFP != null))
		{
			return;
		}
		StopCoroutine(KEHEPGKBANI());
		VolumeProfile profile = AKIGIMIBFFP.profile;
		PDNGIJOCABD.Clear();
		if (ECACABAAFDJ)
		{
			if (!profile.TryGet<Vignette>(out var component))
			{
				component = profile.Add<Vignette>();
			}
			if (!profile.TryGet<ColorAdjustments>(out var component2))
			{
				component2 = profile.Add<ColorAdjustments>();
			}
			if (OKCOOFCJINE == null)
			{
				OKCOOFCJINE = UnityEngine.Object.Instantiate(component);
			}
			else
			{
				component.Override(OKCOOFCJINE, 1f);
			}
			if (CJJCIGAMBIB == null)
			{
				CJJCIGAMBIB = UnityEngine.Object.Instantiate(component2);
			}
			else
			{
				component2.Override(CJJCIGAMBIB, 1f);
			}
			Vignette vignette = UnityEngine.Object.Instantiate(component);
			ColorAdjustments colorAdjustments = UnityEngine.Object.Instantiate(component2);
			ColorUtility.TryParseHtmlString("#3B5162", out var color);
			vignette.color.Override(color);
			vignette.center.Override(new Vector2(0.5f, 0.5f));
			vignette.intensity.Override(0.4f);
			vignette.smoothness.Override(0.4f);
			vignette.rounded.Override(x: false);
			colorAdjustments.contrast.Override(15f);
			colorAdjustments.colorFilter.Override(new Color32(224, 233, byte.MaxValue, byte.MaxValue));
			colorAdjustments.saturation.Override(-26f);
			PDNGIJOCABD.Add(component, vignette);
			PDNGIJOCABD.Add(component2, colorAdjustments);
		}
		else
		{
			if (OKCOOFCJINE != null && profile.TryGet<Vignette>(out var component3))
			{
				PDNGIJOCABD.Add(component3, OKCOOFCJINE);
			}
			if (CJJCIGAMBIB != null && profile.TryGet<ColorAdjustments>(out var component4))
			{
				PDNGIJOCABD.Add(component4, CJJCIGAMBIB);
			}
		}
		StartCoroutine(KEHEPGKBANI());
	}

	private void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}
}
