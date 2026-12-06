using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DBlackScreenManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MENCAFFPLBA
	{
		public Action fadeEndCallback;

		internal void PPBIEJBOFIM()
		{
			fadeEndCallback?.Invoke();
		}

		public MENCAFFPLBA()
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
	private sealed class NLEOIKHGNJB
	{
		public Action fadeEndCallback;

		internal void BKFKBCKNKFM()
		{
			fadeEndCallback?.Invoke();
		}

		public NLEOIKHGNJB()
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

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected Canvas canvas;

	private POPEEGIHAAO PICFFGHIMEL;

	public AVG3DEngine AFCNKFAELJK => engine;

	public Canvas ANHADEMGJGE => canvas;

	public void NIJCKENBIHJ()
	{
		if (PICFFGHIMEL != null && PICFFGHIMEL.LNGNJFFNFCM != null)
		{
			DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
			PICFFGHIMEL.LNGNJFFNFCM.alpha = 0f;
		}
	}

	[KLHOELNDKEP]
	public void FMCKAJBKENG(float GNBNPIEHJCC = 0.5f)
	{
		CCCEDIBMMAM(GNBNPIEHJCC);
	}

	public POPEEGIHAAO NKAPFKHIPFE()
	{
		if (PICFFGHIMEL != null)
		{
			return PICFFGHIMEL;
		}
		return PICFFGHIMEL = new POPEEGIHAAO(UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/BlackMask"), canvas.transform, worldPositionStays: false));
	}

	public AVG3DBlackScreenManager()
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

	public void CCCEDIBMMAM(float MKLGCENPBKL, Action LAPFADPILGC = null)
	{
		MENCAFFPLBA CS_0024_003C_003E8__locals2 = new MENCAFFPLBA();
		CS_0024_003C_003E8__locals2.fadeEndCallback = LAPFADPILGC;
		DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
		PICFFGHIMEL.LNGNJFFNFCM.alpha = 1f;
		PICFFGHIMEL.LNGNJFFNFCM.DOFade(0f, MKLGCENPBKL).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			CS_0024_003C_003E8__locals2.fadeEndCallback?.Invoke();
		});
	}

	public void AKPGFBCHOBE(float MKLGCENPBKL, Action LAPFADPILGC = null)
	{
		NLEOIKHGNJB CS_0024_003C_003E8__locals2 = new NLEOIKHGNJB();
		CS_0024_003C_003E8__locals2.fadeEndCallback = LAPFADPILGC;
		DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
		PICFFGHIMEL.LNGNJFFNFCM.alpha = 0f;
		PICFFGHIMEL.LNGNJFFNFCM.DOFade(1f, MKLGCENPBKL).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			CS_0024_003C_003E8__locals2.fadeEndCallback?.Invoke();
		});
	}

	[CompilerGenerated]
	private void NDODHMDNLHG()
	{
		CCCEDIBMMAM(0.5f);
	}

	public void IGHFKEPGNOB(float KODLOFBINHB)
	{
		if (PICFFGHIMEL != null && PICFFGHIMEL.LNGNJFFNFCM != null)
		{
			DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
			PICFFGHIMEL.LNGNJFFNFCM.alpha = 1f;
		}
	}

	[KLHOELNDKEP]
	public void JCAOKOECMAJ(float GNBNPIEHJCC = 0.5f)
	{
		AKPGFBCHOBE(GNBNPIEHJCC);
	}

	[KLHOELNDKEP]
	public void FPPHHOMGMML()
	{
		AKPGFBCHOBE(0.5f, () =>
		{
			CCCEDIBMMAM(0.5f);
		});
	}
}
