using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class TpsShootCamraController : MonoSingleton<TpsShootCamraController>
{
	[CompilerGenerated]
	private sealed class PFPFOOOGIKK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TpsShootCamraController _003C_003E4__this;

		public float magnitude;

		public float duration;

		private Vector3 _003CoriginalPos_003E5__2;

		private float _003Celapsed_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0002: ldarg 1 (out-of-bounds)*/ > /*Error near IL_0003: ldarga 53 (out-of-bounds)*/)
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
				if (/*Error near IL_0002: ldarg 1 (out-of-bounds)*/ > /*Error near IL_0003: ldarga 53 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PFPFOOOGIKK(int _003C_003E1__state)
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
			TpsShootCamraController tpsShootCamraController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				tpsShootCamraController.AHBFNCKLGBF = true;
				_003CoriginalPos_003E5__2 = tpsShootCamraController.camera.transform.localPosition;
				_003Celapsed_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Celapsed_003E5__3 < duration)
			{
				float x = UnityEngine.Random.Range(-1f, 1f) * magnitude;
				float y = UnityEngine.Random.Range(-1f, 1f) * magnitude;
				tpsShootCamraController.camera.transform.localPosition = _003CoriginalPos_003E5__2 + new Vector3(x, y, 0f);
				_003Celapsed_003E5__3 += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			tpsShootCamraController.camera.transform.localPosition = _003CoriginalPos_003E5__2;
			tpsShootCamraController.AHBFNCKLGBF = false;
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

	public Camera camera;

	private Animator BKLLFJLFHOC;

	private RuntimeAnimatorController FKLCEKDNBNI;

	private bool AHBFNCKLGBF;

	private float AICMHDPIIPG;

	private bool AOMINKCFONB;

	private bool FBJADMJKLEI;

	private float PCALPBONCLB;

	private float MKLGCENPBKL = 0.1f;

	private float EDPPBCAJEGI;

	private float DBJMLNDLEKJ;

	public override void OnDestroy()
	{
		base.OnDestroy();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FKLCEKDNBNI);
	}

	private void Update()
	{
		if (BKLLFJLFHOC.enabled)
		{
			AnimatorStateInfo currentAnimatorStateInfo = BKLLFJLFHOC.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("Ani_TpsShootMainCamera_FadeIn") && currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				BKLLFJLFHOC.enabled = false;
			}
		}
		if (FBJADMJKLEI)
		{
			PCALPBONCLB += Time.deltaTime;
			float num = Mathf.Clamp01(PCALPBONCLB / MKLGCENPBKL);
			camera.fieldOfView = Mathf.Lerp(EDPPBCAJEGI, DBJMLNDLEKJ, num);
			if (num >= 1f)
			{
				FBJADMJKLEI = false;
			}
		}
		float num2 = 1f;
		float x = Mathf.Tan(camera.fieldOfView * 0.5f * ((float)Math.PI / 180f)) * 2f * num2 * camera.aspect;
		camera.transform.localScale = new Vector3(x, 1f, 1f);
	}

	public void FDKIFBOMNDA()
	{
		BKLLFJLFHOC.enabled = true;
		BKLLFJLFHOC.SetTrigger("FadeIn");
	}

	public void ECBLAMOCEIE(float MKLGCENPBKL, float KPFMABIPGCI)
	{
		if (!AHBFNCKLGBF)
		{
			StartCoroutine(FPPMBFIHCFF(MKLGCENPBKL, KPFMABIPGCI));
		}
	}

	public void AAFFKIDEGPH()
	{
		if (!AOMINKCFONB)
		{
			AOMINKCFONB = true;
			EDPPBCAJEGI = camera.fieldOfView;
			DBJMLNDLEKJ = AICMHDPIIPG + (float)LKPKEOCIFAI.ANBAOBPFKMD.DNJJGDHCLCO;
			PCALPBONCLB = 0f;
			FBJADMJKLEI = true;
		}
	}

	public override void Awake()
	{
		base.Awake();
		AICMHDPIIPG = camera.fieldOfView;
		BKLLFJLFHOC = camera.gameObject.AddComponent<Animator>();
		FKLCEKDNBNI = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>("Assets/_UI/Animation/ActivityMiniGame/TpsShoot/Ani_TpsShootMainCamera_Def.controller");
		if (FKLCEKDNBNI != null)
		{
			BKLLFJLFHOC.runtimeAnimatorController = FKLCEKDNBNI;
		}
	}

	public void DFNNPNNOIOP()
	{
		if (AOMINKCFONB)
		{
			AOMINKCFONB = false;
			EDPPBCAJEGI = camera.fieldOfView;
			DBJMLNDLEKJ = AICMHDPIIPG;
			PCALPBONCLB = 0f;
			FBJADMJKLEI = true;
		}
	}

	[IteratorStateMachine(typeof(PFPFOOOGIKK))]
	private IEnumerator FPPMBFIHCFF(float MKLGCENPBKL, float KPFMABIPGCI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PFPFOOOGIKK(0)
		{
			_003C_003E4__this = this,
			duration = MKLGCENPBKL,
			magnitude = KPFMABIPGCI
		};
	}
}
