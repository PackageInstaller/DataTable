using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.UI;

public class UIEffectNoiseSpectrum : MonoBehaviour
{
	private struct LFMKJLPJFFK : IJobParallelForTransform
	{
		[JDIMOFDFJIA]
		public float3 OIAKFEKMHOE;

		[JDIMOFDFJIA]
		public float3 CKGFLJLBELD;

		[JDIMOFDFJIA]
		public int DFBAMJMDJBB;

		[JDIMOFDFJIA]
		public int KLLLEADDKCB;

		[JDIMOFDFJIA]
		public float CBMMNJHIOLH;

		[JDIMOFDFJIA]
		public float PLGLKNAJEIL;

		[JDIMOFDFJIA]
		public float JGICDDIHFEB;

		[JDIMOFDFJIA]
		public float FPBLDEELLAG;

		[JDIMOFDFJIA]
		public float EHFMKFJOBCO;

		[JDIMOFDFJIA]
		public float BMJJHGNEBJN;

		[JDIMOFDFJIA]
		public NativeArray<float> ILGIHNLLNEC;

		public void Execute(int JFDBEBMJNEE, TransformAccess PPJGFEAOAKE)
		{
			if (JFDBEBMJNEE < DFBAMJMDJBB || JFDBEBMJNEE > KLLLEADDKCB)
			{
				PPJGFEAOAKE.localScale = new Vector3(1f, BMJJHGNEBJN, 1f);
				return;
			}
			float y = OFJDHKAAFDK(this, PPJGFEAOAKE.position, ILGIHNLLNEC.get_Item(JFDBEBMJNEE));
			Vector3 localScale = PPJGFEAOAKE.localScale;
			localScale.y = y;
			PPJGFEAOAKE.localScale = new float3(localScale.x, y, localScale.z);
		}

		public static float OFJDHKAAFDK(LFMKJLPJFFK DMLAAAJAFLL, float3 JCLLGAKMEMP, float FEHGBHGGLCA)
		{
			if (DMLAAAJAFLL.EHFMKFJOBCO < DMLAAAJAFLL.BMJJHGNEBJN)
			{
				return DMLAAAJAFLL.BMJJHGNEBJN;
			}
			float num = math.distance(JCLLGAKMEMP, DMLAAAJAFLL.OIAKFEKMHOE) / DMLAAAJAFLL.CBMMNJHIOLH * DMLAAAJAFLL.PLGLKNAJEIL;
			float4 float5 = new float4(num + DMLAAAJAFLL.FPBLDEELLAG, num - DMLAAAJAFLL.FPBLDEELLAG, 1f, 1f) * DMLAAAJAFLL.PLGLKNAJEIL;
			float num2 = noise.pnoise(float5.xy, float5.zw) * 0.5f + 0.5f;
			return math.max(math.lerp(num2, num2 * num2, DMLAAAJAFLL.JGICDDIHFEB) * (1f + DMLAAAJAFLL.JGICDDIHFEB) * FEHGBHGGLCA * DMLAAAJAFLL.EHFMKFJOBCO, DMLAAAJAFLL.BMJJHGNEBJN);
		}
	}

	private enum KAMMKDHPBAL
	{
		None,
		Tween2One,
		Tween2Zero
	}

	[CompilerGenerated]
	private sealed class KCKBFBFLAAM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIEffectNoiseSpectrum _003C_003E4__this;

		private int _003Cindex_003E5__2;

		private int _003CcountIndex_003E5__3;

		private int _003Chalf_003E5__4;

		private float _003CaddSignalIntensitySpeed_003E5__5;

		private EffectNoiseLevelConfig _003CeffectNoiseLevelConfig_003E5__6;

		private Color _003CcompleteColor_003E5__7;

		private float _003Ccountdown_003E5__8;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xB2*/;
			}
		}

		[DebuggerHidden]
		public KCKBFBFLAAM(int _003C_003E1__state)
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
			UIEffectNoiseSpectrum uIEffectNoiseSpectrum = _003C_003E4__this;
			float signalIntensity;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cindex_003E5__2 = 0;
				_003CcountIndex_003E5__3 = uIEffectNoiseSpectrum.FxSprites.Length - 1;
				_003Chalf_003E5__4 = uIEffectNoiseSpectrum.FxSprites.Length / 2;
				signalIntensity = uIEffectNoiseSpectrum.SignalIntensity;
				_003CaddSignalIntensitySpeed_003E5__5 = (1f - signalIntensity) / (float)_003Chalf_003E5__4;
				_003CeffectNoiseLevelConfig_003E5__6 = uIEffectNoiseSpectrum.EffectNoiseLevelConfigs[uIEffectNoiseSpectrum.EffectNoiseLevelConfigs.Length - 1];
				_003CcompleteColor_003E5__7 = _003CeffectNoiseLevelConfig_003E5__6.SilenceColor;
				uIEffectNoiseSpectrum.GHMNJOBJNHF = uIEffectNoiseSpectrum.MKCGPHGCCCF;
				goto IL_014a;
			case 1:
				_003C_003E1__state = -1;
				uIEffectNoiseSpectrum.SignalIntensity += _003CaddSignalIntensitySpeed_003E5__5;
				uIEffectNoiseSpectrum.FJIDFBKGEJI[_003Cindex_003E5__2].color = _003CcompleteColor_003E5__7;
				uIEffectNoiseSpectrum.FJIDFBKGEJI[_003CcountIndex_003E5__3 - _003Cindex_003E5__2].color = _003CcompleteColor_003E5__7;
				uIEffectNoiseSpectrum.ShadowImg.color = Color.Lerp(uIEffectNoiseSpectrum.GHMNJOBJNHF, Color.black, (float)_003Cindex_003E5__2 / (float)_003Chalf_003E5__4);
				_003Cindex_003E5__2++;
				goto IL_014a;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				goto IL_022a;
			case 4:
				_003C_003E1__state = -1;
				_003Ccountdown_003E5__8 += Time.deltaTime;
				uIEffectNoiseSpectrum.SignalIntensity += _003CaddSignalIntensitySpeed_003E5__5 * Time.deltaTime;
				uIEffectNoiseSpectrum.ShadowImg.color = Color.Lerp(uIEffectNoiseSpectrum.GHMNJOBJNHF, _003CeffectNoiseLevelConfig_003E5__6.ShadowColor, _003Ccountdown_003E5__8 / 3f);
				goto IL_022a;
			case 5:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_022a:
				if (_003Ccountdown_003E5__8 <= 3f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 5;
				return true;
				IL_014a:
				if (_003Cindex_003E5__2 <= _003Chalf_003E5__4)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003Ccountdown_003E5__8 = 0f;
				signalIntensity = uIEffectNoiseSpectrum.SignalIntensity;
				_003CaddSignalIntensitySpeed_003E5__5 = (0f - signalIntensity) / 3f;
				uIEffectNoiseSpectrum.GHMNJOBJNHF = Color.black;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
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

	[HideInInspector]
	public int Count = 50;

	public bool doNotNeedReset;

	[Space(10f)]
	[Header("噪波速度")]
	[Range(0f, 5f)]
	public float Speed = 0.8f;

	[Range(1f, 10f)]
	[Header("噪波大小")]
	public float NoiseScale = 5f;

	[Header("振幅增益")]
	[Range(0f, 1f)]
	public float AmplitudeGain = 0.5f;

	[Header("曲线控制从左到右大小变化")]
	public AnimationCurve Curve = AnimationCurve.Constant(0f, 1f, 1f);

	[Header("整体Y轴缩放")]
	[Range(0f, 2f)]
	public float ScaleY = 1f;

	[Header("最小Y轴缩放")]
	[Range(0f, 0.5f)]
	public float MinscaleY = 0.1f;

	[Header("动画开始节点索引")]
	public int StartIndex;

	[Header("动画结束节点索引")]
	public int EndIndex;

	[Header("表现等级配置")]
	public EffectNoiseLevelConfig[] EffectNoiseLevelConfigs;

	public Image ShadowImg;

	private Color MKCGPHGCCCF;

	[Space(10f)]
	public Transform[] FxSprites;

	private Image[] FJIDFBKGEJI;

	[Space(10f)]
	[Header("信号变化，程序动态调")]
	[Range(0f, 1f)]
	public float SignalIntensity = 1f;

	private float IGGJIGCDGHA;

	private float DKPNDHLGNBF;

	private float BKLEAOHFIKO;

	private TransformAccessArray OKBOMJCMCMP;

	private NativeArray<float> ILGIHNLLNEC;

	private JobHandle GDMHDIALNFA;

	private bool MKHDLMMIPJG;

	private const float EHPOLEDCPEK = 3f;

	private int AMHDFBIEKLH = -1;

	private float PPHJNKBLDHP;

	private float ODKFIAGBJGF;

	private float HEPHELLDBON;

	private Color GHMNJOBJNHF = Color.black;

	private float DIFOKNBMFKE;

	private float ECGIHINBMFN;

	private float EPPOAFAHMEM;

	private Color CEICNFEMBLF = Color.black;

	private float KCFLABAEHKJ;

	private float IONJEIIKPJL = 0.5f;

	private bool NPCHHNHDMCO;

	public void EEMEOOIGJMN()
	{
		MKHDLMMIPJG = true;
		GameRoot.Instance.StartCoroutine(BPEOPAILGHB());
	}

	[IteratorStateMachine(typeof(KCKBFBFLAAM))]
	private IEnumerator BPEOPAILGHB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KCKBFBFLAAM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Awake()
	{
		if (FJIDFBKGEJI == null)
		{
			MNEJJOABDGP();
		}
	}

	private int OMPEFEHPKLP(float IMBDBDFDNLH)
	{
		int result = EffectNoiseLevelConfigs.Length - 1;
		for (int i = 0; i < EffectNoiseLevelConfigs.Length; i++)
		{
			if (IMBDBDFDNLH <= EffectNoiseLevelConfigs[i].LevelSetting)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private void OnDisable()
	{
		GDMHDIALNFA.Complete();
		if (OKBOMJCMCMP.isCreated)
		{
			OKBOMJCMCMP.Dispose();
		}
		if (ILGIHNLLNEC.IsCreated)
		{
			ILGIHNLLNEC.Dispose();
		}
	}

	private void MNEJJOABDGP()
	{
		FJIDFBKGEJI = new Image[FxSprites.Length];
		for (int i = 0; i < FxSprites.Length; i++)
		{
			FJIDFBKGEJI[i] = FxSprites[i].GetComponent<Image>();
		}
	}

	private void Update()
	{
		if (FxSprites != null && FxSprites.Length != 0)
		{
			DKPNDHLGNBF = Mathf.Lerp(0f, Speed, SignalIntensity);
			BKLEAOHFIKO = Mathf.Lerp(0f, ScaleY, SignalIntensity);
			IGGJIGCDGHA += Time.deltaTime * DKPNDHLGNBF;
			if (StartIndex >= FxSprites.Length)
			{
				StartIndex = 0;
			}
			if (EndIndex >= FxSprites.Length)
			{
				EndIndex = FxSprites.Length - 1;
			}
			LFMKJLPJFFK jobData = new LFMKJLPJFFK
			{
				CBMMNJHIOLH = Vector3.Distance(FxSprites[0].position, FxSprites[FxSprites.Length - 1].position),
				PLGLKNAJEIL = NoiseScale,
				JGICDDIHFEB = AmplitudeGain,
				FPBLDEELLAG = IGGJIGCDGHA,
				DFBAMJMDJBB = StartIndex,
				KLLLEADDKCB = EndIndex,
				OIAKFEKMHOE = FxSprites[StartIndex].position,
				CKGFLJLBELD = FxSprites[EndIndex].position,
				EHFMKFJOBCO = BKLEAOHFIKO,
				BMJJHGNEBJN = MinscaleY,
				ILGIHNLLNEC = ILGIHNLLNEC
			};
			GDMHDIALNFA = jobData.Schedule(OKBOMJCMCMP);
		}
	}

	private void OnEnable()
	{
		if (!MKHDLMMIPJG)
		{
			CCGCEDIFJFN(0f);
		}
		IGGJIGCDGHA = 0f;
		OKBOMJCMCMP = new TransformAccessArray(FxSprites);
		JJBOINMDOCO();
		DKPNDHLGNBF = Speed;
		BKLEAOHFIKO = ScaleY;
	}

	private void LateUpdate()
	{
		if (!MKHDLMMIPJG && NPCHHNHDMCO)
		{
			KCFLABAEHKJ += Time.deltaTime;
			if (KCFLABAEHKJ > IONJEIIKPJL)
			{
				NPCHHNHDMCO = false;
			}
			float t = Mathf.Clamp(KCFLABAEHKJ / IONJEIIKPJL, 0f, 1f);
			EffectNoiseLevelConfig effectNoiseLevelConfig = EffectNoiseLevelConfigs[AMHDFBIEKLH];
			int num = (int)Mathf.Lerp(PPHJNKBLDHP, DIFOKNBMFKE, t);
			int num2 = (int)Mathf.Lerp(ODKFIAGBJGF, ECGIHINBMFN, t);
			if (num != StartIndex || num2 != EndIndex)
			{
				for (int i = 0; i < FJIDFBKGEJI.Length; i++)
				{
					if (i < StartIndex || i > EndIndex)
					{
						FJIDFBKGEJI[i].color = effectNoiseLevelConfig.SilenceColor;
					}
					else
					{
						FJIDFBKGEJI[i].color = effectNoiseLevelConfig.NoiseColor;
					}
				}
			}
			StartIndex = num;
			EndIndex = num2;
			if (ShadowImg != null)
			{
				ShadowImg.color = (MKCGPHGCCCF = Color.Lerp(GHMNJOBJNHF, CEICNFEMBLF, t));
			}
		}
		GDMHDIALNFA.Complete();
	}

	public void OBLKBNACOOA(float IMBDBDFDNLH)
	{
		GDMHDIALNFA.Complete();
		CCGCEDIFJFN(IMBDBDFDNLH);
	}

	public void CCGCEDIFJFN(float IMBDBDFDNLH)
	{
		if (MKHDLMMIPJG || doNotNeedReset)
		{
			return;
		}
		SignalIntensity = IMBDBDFDNLH;
		int num = OMPEFEHPKLP(IMBDBDFDNLH);
		if (AMHDFBIEKLH != num)
		{
			AMHDFBIEKLH = num;
			NPCHHNHDMCO = true;
			KCFLABAEHKJ = 0f;
			EffectNoiseLevelConfig effectNoiseLevelConfig = EffectNoiseLevelConfigs[AMHDFBIEKLH];
			PPHJNKBLDHP = StartIndex;
			ODKFIAGBJGF = EndIndex;
			HEPHELLDBON = SignalIntensity;
			GHMNJOBJNHF = MKCGPHGCCCF;
			DIFOKNBMFKE = effectNoiseLevelConfig.NoiseBeginIndex;
			ECGIHINBMFN = effectNoiseLevelConfig.NoiseEndIndex;
			EPPOAFAHMEM = effectNoiseLevelConfig.SignalIntensity;
			CEICNFEMBLF = effectNoiseLevelConfig.ShadowColor;
			if (FJIDFBKGEJI == null)
			{
				MNEJJOABDGP();
			}
		}
	}

	private void JJBOINMDOCO()
	{
		_ = ILGIHNLLNEC;
		if (!ILGIHNLLNEC.IsCreated)
		{
			ILGIHNLLNEC = new NativeArray<float>(Count, Allocator.Persistent);
		}
		for (int i = 0; i < Count; i++)
		{
			ILGIHNLLNEC.set_Item(i, Curve.Evaluate((float)i / ((float)Count - 1f)));
		}
	}
}
