using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[DisallowMultipleComponent]
public class ParticleNumberDisplay : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class AIIMIMANEGM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParticleNumberDisplay _003C_003E4__this;

		public int targetNumber;

		public Action onComplete;

		private float _003CelapsedTime_003E5__2;

		private int _003ClastDisplayedNumber_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
			}
		}

		[DebuggerHidden]
		public AIIMIMANEGM(int _003C_003E1__state)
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
			ParticleNumberDisplay particleNumberDisplay = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CelapsedTime_003E5__2 = 0f;
				_003ClastDisplayedNumber_003E5__3 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003CelapsedTime_003E5__2 += Time.deltaTime;
				break;
			}
			if (_003CelapsedTime_003E5__2 < particleNumberDisplay.changeDuration)
			{
				float num2 = Mathf.Clamp01(_003CelapsedTime_003E5__2 / particleNumberDisplay.changeDuration);
				float value = ((particleNumberDisplay.numberChangeCurve == null || particleNumberDisplay.numberChangeCurve.length <= 0) ? num2 : particleNumberDisplay.numberChangeCurve.Evaluate(num2));
				value = Mathf.Clamp01(value);
				int a = Mathf.FloorToInt((float)targetNumber * value);
				a = Mathf.Max(a, _003ClastDisplayedNumber_003E5__3);
				a = Mathf.Min(a, targetNumber);
				if (a != _003ClastDisplayedNumber_003E5__3)
				{
					particleNumberDisplay.CIPFNDMBMBM(a);
					_003ClastDisplayedNumber_003E5__3 = a;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			particleNumberDisplay.CIPFNDMBMBM(targetNumber);
			particleNumberDisplay.ECFCJPKIBBD = null;
			onComplete?.Invoke();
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

	[Tooltip("依次放入万位、千位、百位、十位、个位对应的粒子系统")]
	[SerializeField]
	[Header("数字粒子系统（从最高位到最低位）")]
	private ParticleSystem[] digitParticleSystems = new ParticleSystem[5];

	[Header("数字增长设置")]
	[Tooltip("数字从0增长到目标数字所需的时间")]
	[Min(0f)]
	[SerializeField]
	private float changeDuration = 1.5f;

	[SerializeField]
	[Tooltip("X轴是归一化时间，Y轴是数字增长进度。曲线需要从0变化到1。")]
	private AnimationCurve numberChangeCurve = new AnimationCurve(new Keyframe(0f, 0f, 2.2f, 2.2f), new Keyframe(1f, 1f, 0f, 0f));

	[Range(0f, 99999f)]
	[Header("手动测试")]
	[SerializeField]
	private int testTargetNumber = 12345;

	private Coroutine ECFCJPKIBBD;

	private const int PMMOBDFIGNP = 99999;

	private const int HINPEHCELJN = 5;

	[IteratorStateMachine(typeof(AIIMIMANEGM))]
	private IEnumerator JGNHBNDDDDB(int JFIJEBLIGKI, Action NBMEINEPCOJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AIIMIMANEGM(0)
		{
			_003C_003E4__this = this,
			targetNumber = JFIJEBLIGKI,
			onComplete = NBMEINEPCOJ
		};
	}

	private void JKMEIJPOJMK(ParticleSystem PDKCDAFBAFK, int MJMCBLHHGFO)
	{
		if (!(PDKCDAFBAFK == null))
		{
			MJMCBLHHGFO = Mathf.Clamp(MJMCBLHHGFO, 0, 9);
			ParticleSystem.TextureSheetAnimationModule textureSheetAnimation = PDKCDAFBAFK.textureSheetAnimation;
			textureSheetAnimation.enabled = true;
			textureSheetAnimation.animation = ParticleSystemAnimationType.WholeSheet;
			textureSheetAnimation.cycleCount = 1;
			textureSheetAnimation.startFrame = new ParticleSystem.MinMaxCurve(0f);
			int num = Mathf.Max(1, textureSheetAnimation.numTilesX * textureSheetAnimation.numTilesY);
			float constant = ((float)MJMCBLHHGFO + 0.5f) / (float)num;
			textureSheetAnimation.frameOverTime = new ParticleSystem.MinMaxCurve(constant);
		}
	}

	private void OnEnable()
	{
		ECFCJPKIBBD = null;
		CIPFNDMBMBM(0);
	}

	private void OBNAGGDGAJJ()
	{
		if (ECFCJPKIBBD != null)
		{
			StopCoroutine(ECFCJPKIBBD);
			ECFCJPKIBBD = null;
		}
		CIPFNDMBMBM(0);
	}

	public void LALIFMGACMD(int JFIJEBLIGKI, Action NBMEINEPCOJ = null)
	{
		JFIJEBLIGKI = Mathf.Clamp(JFIJEBLIGKI, 0, 99999);
		if (!isActiveAndEnabled)
		{
			UnityEngine.Debug.LogWarning("ParticleNumberDisplay所在的GameObject尚未激活，无法播放数字增长效果。", this);
			return;
		}
		if (ECFCJPKIBBD != null)
		{
			StopCoroutine(ECFCJPKIBBD);
			ECFCJPKIBBD = null;
		}
		CIPFNDMBMBM(0);
		if (JFIJEBLIGKI == 0 || changeDuration <= 0f)
		{
			CIPFNDMBMBM(JFIJEBLIGKI);
		}
		else
		{
			ECFCJPKIBBD = StartCoroutine(JGNHBNDDDDB(JFIJEBLIGKI, NBMEINEPCOJ));
		}
	}

	private void NNKDHKDELLD()
	{
		if (!Application.isPlaying)
		{
			UnityEngine.Debug.LogWarning("请先进入Play模式，然后右键ParticleNumberDisplay组件，选择“测试数字增长效果”。", this);
		}
		else
		{
			LALIFMGACMD(testTargetNumber);
		}
	}

	private void CIPFNDMBMBM(int LGBKMADJNPD)
	{
		LGBKMADJNPD = Mathf.Clamp(LGBKMADJNPD, 0, 99999);
		if (digitParticleSystems != null)
		{
			for (int num = Mathf.Min(digitParticleSystems.Length, 5) - 1; num >= 0; num--)
			{
				int mJMCBLHHGFO = LGBKMADJNPD % 10;
				LGBKMADJNPD /= 10;
				JKMEIJPOJMK(digitParticleSystems[num], mJMCBLHHGFO);
			}
		}
	}
}
