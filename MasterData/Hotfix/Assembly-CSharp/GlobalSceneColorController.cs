using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

[ExecuteAlways]
public class GlobalSceneColorController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class IABPKPPBGNI
	{
		public GlobalSceneColorController _003C_003E4__this;

		public float t;

		public IABPKPPBGNI()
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

		internal void DJJGIFKBBHI()
		{
			Shader.SetGlobalFloat(_GlobalSceneColorWeight, 1f);
			Shader.SetGlobalColor(_GlobalSceneColor, _003C_003E4__this.colorLifetime.Evaluate(1f));
		}

		internal float OKIDOBIOAAJ()
		{
			return t;
		}

		internal void MCNPOCANBNP(float v)
		{
			t = v;
		}

		internal void PHEBHABHCIC()
		{
			if (!(APIGPEMABDD != _003C_003E4__this))
			{
				Shader.SetGlobalFloat(_GlobalSceneColorWeight, 1f);
				Shader.SetGlobalColor(_GlobalSceneColor, _003C_003E4__this.colorLifetime.Evaluate(t));
			}
		}
	}

	public Gradient colorLifetime = new Gradient();

	public float startDelay;

	public float startLifetime = 1f;

	public static readonly int _GlobalSceneColorWeight = Shader.PropertyToID("_GlobalSceneColorWeight");

	public static readonly int _GlobalSceneColor = Shader.PropertyToID("_GlobalSceneColor");

	private static GlobalSceneColorController APIGPEMABDD;

	private static Sequence DNJNIDHKIDE;

	private static void NIEJLNDAEFN()
	{
		if (DNJNIDHKIDE != null && DNJNIDHKIDE.IsActive())
		{
			DNJNIDHKIDE.Kill();
			DNJNIDHKIDE = null;
		}
	}

	private void OnDisable()
	{
		if (APIGPEMABDD == this)
		{
			NIEJLNDAEFN();
			Shader.SetGlobalFloat(_GlobalSceneColorWeight, 0f);
			Shader.SetGlobalColor(_GlobalSceneColor, Color.white);
			APIGPEMABDD = null;
		}
	}

	private void GCMKEENFHLK()
	{
		IABPKPPBGNI CS_0024_003C_003E8__locals8 = new IABPKPPBGNI();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		float globalFloat = Shader.GetGlobalFloat(_GlobalSceneColorWeight);
		Color globalColor = Shader.GetGlobalColor(_GlobalSceneColor);
		if (APIGPEMABDD != null && APIGPEMABDD != this)
		{
			NIEJLNDAEFN();
		}
		APIGPEMABDD = this;
		float value = ((globalFloat <= 0.0001f) ? 0f : MKBOHAPDHPL(colorLifetime, globalColor, 64));
		value = Mathf.Clamp01(value);
		float num = Mathf.Max(0.0001f, startLifetime);
		float num2 = Mathf.Max(0f, (1f - value) * num);
		Shader.SetGlobalFloat(_GlobalSceneColorWeight, Mathf.Max(globalFloat, 0f));
		Shader.SetGlobalColor(_GlobalSceneColor, (globalFloat <= 0.0001f) ? Color.white : globalColor);
		CS_0024_003C_003E8__locals8.t = value;
		DNJNIDHKIDE = DOTween.Sequence().SetTarget(this).SetUpdate(UpdateType.Normal, isIndependentUpdate: false)
			.AppendInterval(Mathf.Max(0f, startDelay))
			.AppendCallback(() =>
			{
				Shader.SetGlobalFloat(_GlobalSceneColorWeight, 1f);
			});
		if (num2 <= 0.0001f)
		{
			DNJNIDHKIDE.AppendCallback(() =>
			{
				Shader.SetGlobalFloat(_GlobalSceneColorWeight, 1f);
				Shader.SetGlobalColor(_GlobalSceneColor, CS_0024_003C_003E8__locals8._003C_003E4__this.colorLifetime.Evaluate(1f));
			});
		}
		else
		{
			DNJNIDHKIDE.Append(DOTween.To(() => CS_0024_003C_003E8__locals8.t, (float v) =>
			{
				CS_0024_003C_003E8__locals8.t = v;
			}, 1f, num2).SetEase(Ease.Linear).OnUpdate(() =>
			{
				if (!(APIGPEMABDD != CS_0024_003C_003E8__locals8._003C_003E4__this))
				{
					Shader.SetGlobalFloat(_GlobalSceneColorWeight, 1f);
					Shader.SetGlobalColor(_GlobalSceneColor, CS_0024_003C_003E8__locals8._003C_003E4__this.colorLifetime.Evaluate(CS_0024_003C_003E8__locals8.t));
				}
			}));
		}
		DNJNIDHKIDE.Play();
	}

	private static float MKBOHAPDHPL(Gradient JLFPBEAAJPL, Color EPCMFJADIGC, int DOLAENHIDMG)
	{
		DOLAENHIDMG = Mathf.Clamp(DOLAENHIDMG, 8, 256);
		float result = 0f;
		float num = float.MaxValue;
		for (int i = 0; i <= DOLAENHIDMG; i++)
		{
			float num2 = (float)i / (float)DOLAENHIDMG;
			Color color = JLFPBEAAJPL.Evaluate(num2);
			float num3 = color.r - EPCMFJADIGC.r;
			float num4 = color.g - EPCMFJADIGC.g;
			float num5 = color.b - EPCMFJADIGC.b;
			float num6 = num3 * num3 + num4 * num4 + num5 * num5;
			if (num6 < num)
			{
				num = num6;
				result = num2;
			}
		}
		return result;
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			GCMKEENFHLK();
		}
	}
}
