using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class BuildingFlash : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PPDMJINJPOD
	{
		public BuildingFlash _003C_003E4__this;

		public float toAlpha;

		public float fromAlpha;

		public float duration;

		internal float ANIJBBCOAKI()
		{
			return _003C_003E4__this.IMEJPLDNBCA.color.a;
		}

		internal void BHAFBFPGFJE()
		{
			_003C_003E4__this.GOEAIIHECDH(toAlpha, fromAlpha, duration);
		}

		public PPDMJINJPOD()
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

		internal void OHIOKFJMGHC(float x)
		{
			_003C_003E4__this.FILKJDJIJAC(x);
		}
	}

	public float flashInterval = 0.5f;

	private Tweener EMGHKJGHGNK;

	private Renderer KNICCMHFAHM;

	private Material EIDAENDMOPK;

	private Material IMEJPLDNBCA;

	private void Start()
	{
		KNICCMHFAHM = GetComponent<Renderer>();
		EIDAENDMOPK = KNICCMHFAHM.material;
		LDLFOOGFMJC();
		JCAGGFOAOOJ();
	}

	private void OnDisable()
	{
		EMGHKJGHGNK.Kill();
		KNICCMHFAHM.material = EIDAENDMOPK;
	}

	public void JCAGGFOAOOJ()
	{
		GOEAIIHECDH(1f, 0.5f, flashInterval);
	}

	private void LDLFOOGFMJC()
	{
		IMEJPLDNBCA = new Material(EIDAENDMOPK);
		IMEJPLDNBCA.SetOverrideTag("RenderType", "Transparent");
		IMEJPLDNBCA.SetInt("_SrcBlend", 5);
		IMEJPLDNBCA.SetInt("_DstBlend", 10);
		IMEJPLDNBCA.SetInt("_ColorMask1", 7);
		IMEJPLDNBCA.SetInt("_ZWrite", 0);
		IMEJPLDNBCA.DisableKeyword("_ALPHATEST_ON");
		IMEJPLDNBCA.EnableKeyword("_ALPHABLEND_ON");
		IMEJPLDNBCA.DisableKeyword("_ALPHAPREMULTIPLY_ON");
		IMEJPLDNBCA.renderQueue = 3250;
		IMEJPLDNBCA.SetShaderPassEnabled("ShadowCaster", enabled: false);
	}

	private void FILKJDJIJAC(float NCAKKBGLALN)
	{
		if (IMEJPLDNBCA != null)
		{
			IMEJPLDNBCA.color = new Color(IMEJPLDNBCA.color.r, IMEJPLDNBCA.color.g, IMEJPLDNBCA.color.b, NCAKKBGLALN);
		}
	}

	private void OnDestroy()
	{
		if (IMEJPLDNBCA != null)
		{
			Object.Destroy(IMEJPLDNBCA);
		}
	}

	private void GOEAIIHECDH(float BODAENODPAC, float LEAFAJDNJID, float MKLGCENPBKL)
	{
		PPDMJINJPOD CS_0024_003C_003E8__locals12 = new PPDMJINJPOD();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.toAlpha = LEAFAJDNJID;
		CS_0024_003C_003E8__locals12.fromAlpha = BODAENODPAC;
		CS_0024_003C_003E8__locals12.duration = MKLGCENPBKL;
		if (EMGHKJGHGNK != null)
		{
			EMGHKJGHGNK.Kill();
		}
		KNICCMHFAHM.material = IMEJPLDNBCA;
		EMGHKJGHGNK = DOTween.To(() => CS_0024_003C_003E8__locals12._003C_003E4__this.IMEJPLDNBCA.color.a, (float x) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.FILKJDJIJAC(x);
		}, CS_0024_003C_003E8__locals12.toAlpha, CS_0024_003C_003E8__locals12.duration);
		EMGHKJGHGNK.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.GOEAIIHECDH(CS_0024_003C_003E8__locals12.toAlpha, CS_0024_003C_003E8__locals12.fromAlpha, CS_0024_003C_003E8__locals12.duration);
		});
	}
}
