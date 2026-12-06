using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteAlways]
public class ParticleFade : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LLLOKNFKNPF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParticleFade _003C_003E4__this;

		private float _003CfadeTime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid branch target*/;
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
				/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public LLLOKNFKNPF(int _003C_003E1__state)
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
			ParticleFade particleFade = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				_003CfadeTime_003E5__2 -= Time.deltaTime;
				if (!(_003CfadeTime_003E5__2 > 0f))
				{
					for (int i = 0; i < particleFade.JHCBBHFNIHJ.Length; i++)
					{
						ParticleSystem.MainModule main = particleFade.JHCBBHFNIHJ[i].main;
						main.startColor = particleFade.LDGBIEFOILH[i];
						main.startLifetime = particleFade.KHNOCEHLPKN[i];
						ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleFade.JHCBBHFNIHJ[i].colorOverLifetime;
						colorOverLifetime.color = particleFade.BKGCADFBNNM[i];
						particleFade.JHCBBHFNIHJ[i].Stop();
					}
					particleFade.KLBDPMDGHBK = null;
					particleFade.gameObject.SetActive(value: false);
					return false;
				}
			}
			else
			{
				_003C_003E1__state = -1;
				_003CfadeTime_003E5__2 = particleFade.FadeTime;
				for (int j = 0; j < particleFade.JHCBBHFNIHJ.Length; j++)
				{
					ParticleSystem.MainModule main2 = particleFade.JHCBBHFNIHJ[j].main;
					ParticleSystem.ColorOverLifetimeModule colorOverLifetime2 = particleFade.JHCBBHFNIHJ[j].colorOverLifetime;
					bool flag = true;
					Color col = Color.black;
					if (particleFade.LDGBIEFOILH[j].mode == ParticleSystemGradientMode.Color)
					{
						col = particleFade.LDGBIEFOILH[j].color;
					}
					else if (particleFade.LDGBIEFOILH[j].mode == ParticleSystemGradientMode.Gradient)
					{
						col = particleFade.LDGBIEFOILH[j].colorMax;
					}
					else
					{
						flag = false;
					}
					main2.startLifetime = new ParticleSystem.MinMaxCurve(_003CfadeTime_003E5__2);
					if (colorOverLifetime2.enabled & flag)
					{
						Gradient gradient = new Gradient
						{
							mode = GradientMode.Blend
						};
						gradient.SetKeys(alphaKeys: new GradientAlphaKey[2]
						{
							new GradientAlphaKey(col.a, 0f),
							new GradientAlphaKey(0f, 1f)
						}, colorKeys: new GradientColorKey[2]
						{
							new GradientColorKey(col, 0f),
							new GradientColorKey(Color.white, 1f)
						});
						colorOverLifetime2.color = new ParticleSystem.MinMaxGradient(gradient);
					}
					particleFade.JHCBBHFNIHJ[j].Stop();
					particleFade.JHCBBHFNIHJ[j].Play();
				}
			}
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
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

	[CompilerGenerated]
	private sealed class MHEBGJODIEC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParticleFade _003C_003E4__this;

		private float _003CfadeTime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid branch target*/;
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
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public MHEBGJODIEC(int _003C_003E1__state)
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
			ParticleFade particleFade = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				_003CfadeTime_003E5__2 -= Time.deltaTime;
				if (!(_003CfadeTime_003E5__2 > 0f))
				{
					for (int i = 0; i < particleFade.JHCBBHFNIHJ.Length; i++)
					{
						ParticleSystem.MainModule main = particleFade.JHCBBHFNIHJ[i].main;
						main.startColor = particleFade.LDGBIEFOILH[i];
						main.startLifetime = particleFade.KHNOCEHLPKN[i];
						ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleFade.JHCBBHFNIHJ[i].colorOverLifetime;
						colorOverLifetime.color = particleFade.BKGCADFBNNM[i];
						particleFade.JHCBBHFNIHJ[i].Stop();
						particleFade.JHCBBHFNIHJ[i].Play();
					}
					particleFade.KLBDPMDGHBK = null;
					return false;
				}
			}
			else
			{
				_003C_003E1__state = -1;
				_003CfadeTime_003E5__2 = particleFade.FadeTime;
				for (int j = 0; j < particleFade.JHCBBHFNIHJ.Length; j++)
				{
					ParticleSystem.MainModule main2 = particleFade.JHCBBHFNIHJ[j].main;
					ParticleSystem.ColorOverLifetimeModule colorOverLifetime2 = particleFade.JHCBBHFNIHJ[j].colorOverLifetime;
					bool flag = true;
					Color color = Color.black;
					if (particleFade.LDGBIEFOILH[j].mode == ParticleSystemGradientMode.Color)
					{
						color = particleFade.LDGBIEFOILH[j].color;
					}
					else if (particleFade.LDGBIEFOILH[j].mode == ParticleSystemGradientMode.Gradient)
					{
						color = particleFade.LDGBIEFOILH[j].colorMin;
					}
					else
					{
						flag = false;
					}
					main2.startLifetime = new ParticleSystem.MinMaxCurve(_003CfadeTime_003E5__2);
					if (colorOverLifetime2.enabled & flag)
					{
						Gradient gradient = new Gradient
						{
							mode = GradientMode.Blend
						};
						gradient.SetKeys(alphaKeys: new GradientAlphaKey[2]
						{
							new GradientAlphaKey(0f, 0f),
							new GradientAlphaKey(color.a, 1f)
						}, colorKeys: new GradientColorKey[2]
						{
							new GradientColorKey(Color.white, 0f),
							new GradientColorKey(Color.white, 1f)
						});
						colorOverLifetime2.color = new ParticleSystem.MinMaxGradient(gradient);
					}
					particleFade.JHCBBHFNIHJ[j].Stop();
					particleFade.JHCBBHFNIHJ[j].Play();
				}
			}
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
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

	public bool NeedFadeIn;

	public float FadeTime = 0.5f;

	public bool NeedFadeOut;

	private ParticleSystem[] JHCBBHFNIHJ;

	private Coroutine KLBDPMDGHBK;

	private ParticleSystem.MinMaxGradient[] LDGBIEFOILH;

	private ParticleSystem.MinMaxCurve[] KHNOCEHLPKN;

	private ParticleSystem.MinMaxGradient[] BKGCADFBNNM;

	private List<ParticleSystem> JAENPHDKJFN = new List<ParticleSystem>();

	private List<ParticleSystem> ICAEEAGLDMJ = new List<ParticleSystem>();

	public void BNMIMODLHDJ()
	{
		if (!NeedFadeOut)
		{
			for (int i = 0; i < JHCBBHFNIHJ.Length; i++)
			{
				JHCBBHFNIHJ[i].Stop();
			}
			gameObject.SetActive(value: false);
		}
		else if (JHCBBHFNIHJ != null)
		{
			if (KLBDPMDGHBK != null)
			{
				GameRoot.Instance.StopCoroutine(KLBDPMDGHBK);
				KLBDPMDGHBK = null;
			}
			KLBDPMDGHBK = GameRoot.Instance.StartCoroutine(COCBNCLPPMN());
		}
	}

	private void OnDestroy()
	{
		if (KLBDPMDGHBK != null)
		{
			GameRoot.Instance.StopCoroutine(KLBDPMDGHBK);
			KLBDPMDGHBK = null;
		}
	}

	[IteratorStateMachine(typeof(LLLOKNFKNPF))]
	private IEnumerator COCBNCLPPMN()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LLLOKNFKNPF(0)
		{
			_003C_003E4__this = this
		};
	}

	public void ICAPDBDOOBK(bool NMBFAHLNFFF)
	{
		gameObject.SetActive(NMBFAHLNFFF);
	}

	[IteratorStateMachine(typeof(MHEBGJODIEC))]
	private IEnumerator KABGJBDJLIB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MHEBGJODIEC(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Awake()
	{
		JHCBBHFNIHJ = GetComponentsInChildren<ParticleSystem>();
		if (JHCBBHFNIHJ == null)
		{
			return;
		}
		LDGBIEFOILH = new ParticleSystem.MinMaxGradient[JHCBBHFNIHJ.Length];
		KHNOCEHLPKN = new ParticleSystem.MinMaxCurve[JHCBBHFNIHJ.Length];
		BKGCADFBNNM = new ParticleSystem.MinMaxGradient[JHCBBHFNIHJ.Length];
		for (int i = 0; i < JHCBBHFNIHJ.Length; i++)
		{
			ParticleSystem.MainModule main = JHCBBHFNIHJ[i].main;
			LDGBIEFOILH[i] = main.startColor;
			KHNOCEHLPKN[i] = main.startLifetime;
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = JHCBBHFNIHJ[i].colorOverLifetime;
			BKGCADFBNNM[i] = colorOverLifetime.color;
			if (main.loop)
			{
				JAENPHDKJFN.Add(JHCBBHFNIHJ[i]);
			}
			else
			{
				ICAEEAGLDMJ.Add(JHCBBHFNIHJ[i]);
			}
		}
	}

	public void FJCKNDEFDKB()
	{
		gameObject.SetActive(value: true);
		if (!NeedFadeIn)
		{
			for (int i = 0; i < JHCBBHFNIHJ.Length; i++)
			{
				JHCBBHFNIHJ[i].Play();
			}
		}
		else if (JHCBBHFNIHJ != null)
		{
			if (KLBDPMDGHBK != null)
			{
				GameRoot.Instance.StopCoroutine(KLBDPMDGHBK);
				KLBDPMDGHBK = null;
			}
			KLBDPMDGHBK = GameRoot.Instance.StartCoroutine(KABGJBDJLIB());
		}
	}
}
