using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace GF2.Battle;

public class BattleParticleFadeInOut : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct JKDKLGMPINE : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleParticleFadeInOut _003C_003E4__this;

		public AKHADLJBDAN mode;

		public CancellationToken ct;

		public float? overrideDuration;

		private CancellationTokenSource _003ClinkedCts_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleParticleFadeInOut battleParticleFadeInOut = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0058;
				}
				battleParticleFadeInOut.FLPINFACAHH();
				ParticleSystem[] array = battleParticleFadeInOut.CEHMGNNPBLL(mode);
				if (array != null && array.Length != 0)
				{
					battleParticleFadeInOut.KPBBIEPKPAD = new CancellationTokenSource();
					_003ClinkedCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct, battleParticleFadeInOut.KPBBIEPKPAD.Token);
					goto IL_0058;
				}
				goto end_IL_000e;
				IL_0058:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						float mKLGCENPBKL = overrideDuration ?? battleParticleFadeInOut.m_FadeInDuration;
						awaiter = battleParticleFadeInOut.FLEKJLJMCKB(array, 0f, 1f, mKLGCENPBKL, battleParticleFadeInOut.m_FadeInCurve, _003ClinkedCts_003E5__2.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				finally
				{
					if (num < 0 && _003ClinkedCts_003E5__2 != null)
					{
						((IDisposable)_003ClinkedCts_003E5__2).Dispose();
					}
				}
				_003ClinkedCts_003E5__2 = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NHAMLBIGHOP : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleParticleFadeInOut _003C_003E4__this;

		public AKHADLJBDAN mode;

		public CancellationToken ct;

		public float? overrideDuration;

		private CancellationTokenSource _003ClinkedCts_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleParticleFadeInOut battleParticleFadeInOut = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0058;
				}
				battleParticleFadeInOut.FLPINFACAHH();
				ParticleSystem[] array = battleParticleFadeInOut.CEHMGNNPBLL(mode);
				if (array != null && array.Length != 0)
				{
					battleParticleFadeInOut.KPBBIEPKPAD = new CancellationTokenSource();
					_003ClinkedCts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct, battleParticleFadeInOut.KPBBIEPKPAD.Token);
					goto IL_0058;
				}
				goto end_IL_000e;
				IL_0058:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						float mKLGCENPBKL = overrideDuration ?? battleParticleFadeInOut.m_FadeOutDuration;
						awaiter = battleParticleFadeInOut.FLEKJLJMCKB(array, 1f, 0f, mKLGCENPBKL, battleParticleFadeInOut.m_FadeOutCurve, _003ClinkedCts_003E5__2.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				finally
				{
					if (num < 0 && _003ClinkedCts_003E5__2 != null)
					{
						((IDisposable)_003ClinkedCts_003E5__2).Dispose();
					}
				}
				_003ClinkedCts_003E5__2 = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PJEPIOMPIME : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleParticleFadeInOut _003C_003E4__this;

		public ParticleSystem[] targets;

		public CancellationToken ct;

		public AnimationCurve curve;

		public float duration;

		public float fromAlpha;

		public float toAlpha;

		private float _003Celapsed_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleParticleFadeInOut battleParticleFadeInOut = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					battleParticleFadeInOut.CFILFAFFKMO(targets);
				}
				try
				{
					if (num != 0)
					{
						_003Celapsed_003E5__2 = 0f;
						goto IL_00f2;
					}
					UniTask.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
					IL_00eb:
					awaiter.GetResult();
					goto IL_00f2;
					IL_00f2:
					if (_003Celapsed_003E5__2 < duration)
					{
						if (!ct.IsCancellationRequested)
						{
							float t = curve.Evaluate(_003Celapsed_003E5__2 / duration);
							float nCAKKBGLALN = Mathf.Lerp(fromAlpha, toAlpha, t);
							battleParticleFadeInOut.PAMGPICCEID(nCAKKBGLALN);
							_003Celapsed_003E5__2 += Time.deltaTime;
							awaiter = UniTask.Yield(ct).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00eb;
						}
					}
					else
					{
						battleParticleFadeInOut.PAMGPICCEID(toAlpha);
					}
				}
				finally
				{
					if (num < 0 && !ct.IsCancellationRequested)
					{
						battleParticleFadeInOut.LAMBOEOPGGE();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[SerializeField]
	private ParticleSystem[] m_NormalParticles;

	[SerializeField]
	private ParticleSystem[] m_FullParticles;

	[SerializeField]
	private float m_FadeInDuration = 0.5f;

	[SerializeField]
	private float m_FadeOutDuration = 0.5f;

	[SerializeField]
	private AnimationCurve m_FadeInCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private AnimationCurve m_FadeOutCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private readonly Dictionary<ParticleSystemRenderer, MaterialPropertyBlock> PJEOONNCJCO = new Dictionary<ParticleSystemRenderer, MaterialPropertyBlock>();

	private CancellationTokenSource KPBBIEPKPAD;

	public float EOCLGAGKOFJ => m_FadeInDuration;

	public float KKNGKHIDOMM => m_FadeOutDuration;

	[AsyncStateMachine(typeof(JKDKLGMPINE))]
	public UniTask MGKAGNCAIOI(AKHADLJBDAN GDOKHMHOCKH = AKHADLJBDAN.Full, float? CDGHNGALPKE = null, CancellationToken PGGMJBEGCAL = default(CancellationToken))
	{
		JKDKLGMPINE stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.mode = GDOKHMHOCKH;
		stateMachine.overrideDuration = CDGHNGALPKE;
		stateMachine.ct = PGGMJBEGCAL;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(NHAMLBIGHOP))]
	public UniTask HIPOPMFAJFE(AKHADLJBDAN GDOKHMHOCKH = AKHADLJBDAN.Full, float? CDGHNGALPKE = null, CancellationToken PGGMJBEGCAL = default(CancellationToken))
	{
		NHAMLBIGHOP stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.mode = GDOKHMHOCKH;
		stateMachine.overrideDuration = CDGHNGALPKE;
		stateMachine.ct = PGGMJBEGCAL;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void LAMBOEOPGGE()
	{
		foreach (ParticleSystemRenderer key in PJEOONNCJCO.Keys)
		{
			if (!(key == null))
			{
				key.SetPropertyBlock(null);
			}
		}
		PJEOONNCJCO.Clear();
	}

	private void FLPINFACAHH()
	{
		KPBBIEPKPAD?.Cancel();
		KPBBIEPKPAD?.Dispose();
		KPBBIEPKPAD = null;
	}

	private void Reset()
	{
		m_FullParticles = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
	}

	private ParticleSystem[] CEHMGNNPBLL(AKHADLJBDAN GDOKHMHOCKH)
	{
		return GDOKHMHOCKH switch
		{
			AKHADLJBDAN.Normal => m_NormalParticles, 
			_ => m_FullParticles, 
		};
	}

	private void PAMGPICCEID(float NCAKKBGLALN)
	{
		foreach (KeyValuePair<ParticleSystemRenderer, MaterialPropertyBlock> item in PJEOONNCJCO)
		{
			ParticleSystemRenderer key = item.Key;
			if (!(key == null))
			{
				item.Value.SetFloat("_AdditionalAlpha", NCAKKBGLALN);
				key.SetPropertyBlock(item.Value);
			}
		}
	}

	private void CFILFAFFKMO(ParticleSystem[] FCCLKAPJDNH)
	{
		PJEOONNCJCO.Clear();
		foreach (ParticleSystem particleSystem in FCCLKAPJDNH)
		{
			if (!(particleSystem == null))
			{
				ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
				if (!(component == null) && !PJEOONNCJCO.ContainsKey(component))
				{
					PJEOONNCJCO.set_Item(component, new MaterialPropertyBlock());
				}
			}
		}
	}

	[AsyncStateMachine(typeof(PJEPIOMPIME))]
	private UniTask FLEKJLJMCKB(ParticleSystem[] FCCLKAPJDNH, float BODAENODPAC, float LEAFAJDNJID, float MKLGCENPBKL, AnimationCurve PGOKBCDFBNF, CancellationToken PGGMJBEGCAL)
	{
		PJEPIOMPIME stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.targets = FCCLKAPJDNH;
		stateMachine.fromAlpha = BODAENODPAC;
		stateMachine.toAlpha = LEAFAJDNJID;
		stateMachine.duration = MKLGCENPBKL;
		stateMachine.curve = PGOKBCDFBNF;
		stateMachine.ct = PGGMJBEGCAL;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
