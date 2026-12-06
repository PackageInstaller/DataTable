using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ScreenshotFadeIn : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class KPMEIEJOFNN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ScreenshotFadeIn _003C_003E4__this;

		private WaitForEndOfFrame _003CcachedWaitForEndOfFrame_003E5__2;

		private float _003CelapsedTime_003E5__3;

		private Color _003CstartColor_003E5__4;

		private Color _003CendColor_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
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
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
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
		public KPMEIEJOFNN(int _003C_003E1__state)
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
			ScreenshotFadeIn screenshotFadeIn = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CcachedWaitForEndOfFrame_003E5__2 = new WaitForEndOfFrame();
				_003C_003E2__current = _003CcachedWaitForEndOfFrame_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				screenshotFadeIn.AFGNNNGNANA();
				_003C_003E2__current = _003CcachedWaitForEndOfFrame_003E5__2;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				screenshotFadeIn.FMLHGHGKDBO?.Invoke();
				screenshotFadeIn.FMLHGHGKDBO = null;
				_003CelapsedTime_003E5__3 = 0f;
				_003CstartColor_003E5__4 = Color.white;
				_003CendColor_003E5__5 = new Color(1f, 1f, 1f, 0f);
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
			}
			if (_003CelapsedTime_003E5__3 < screenshotFadeIn.fadeDuration)
			{
				_003CelapsedTime_003E5__3 += Time.deltaTime;
				float t = Mathf.Clamp01(_003CelapsedTime_003E5__3 / screenshotFadeIn.fadeDuration);
				Color value = Color.Lerp(_003CstartColor_003E5__4, _003CendColor_003E5__5, t);
				screenshotFadeIn.targetMaterial.SetColor("_Color", value);
				Graphics.Blit(screenshotFadeIn.MLAFELGFMFC, null, screenshotFadeIn.targetMaterial);
				_003C_003E2__current = _003CcachedWaitForEndOfFrame_003E5__2;
				_003C_003E1__state = 3;
				return true;
			}
			screenshotFadeIn.targetMaterial.SetColor("_Color", _003CendColor_003E5__5);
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

	[Header("指定要捕获的相机")]
	public Camera targetCamera;

	public Material targetMaterial;

	public float fadeDuration = 2f;

	private Texture2D MLAFELGFMFC;

	private int CMCKCADOKFK;

	private int GOHINIEJKDL;

	private Action FMLHGHGKDBO;

	private void OnEnable()
	{
		CMCKCADOKFK = Shader.PropertyToID("_Color");
		GOHINIEJKDL = Shader.PropertyToID("_MainTex");
		if (IIIIEDEGGIB())
		{
			StartCoroutine(HAMOGPGMGNO());
		}
	}

	private void AFGNNNGNANA()
	{
		Rect pixelRect = targetCamera.pixelRect;
		int num = (int)pixelRect.width;
		int num2 = (int)pixelRect.height;
		Rect source = new Rect(0f, 0f, num, num2);
		if (MLAFELGFMFC == null)
		{
			MLAFELGFMFC = new Texture2D((int)source.width, (int)source.height, TextureFormat.RGB24, mipChain: false);
		}
		else if ((float)MLAFELGFMFC.width != source.width || (float)MLAFELGFMFC.height != source.height)
		{
			MLAFELGFMFC.Resize((int)source.width, (int)source.height);
		}
		MLAFELGFMFC.ReadPixels(source, 0, 0);
		MLAFELGFMFC.Apply();
		targetMaterial.SetTexture(GOHINIEJKDL, MLAFELGFMFC);
	}

	private void Awake()
	{
		IIIIEDEGGIB();
	}

	[IteratorStateMachine(typeof(KPMEIEJOFNN))]
	private IEnumerator HAMOGPGMGNO()
	{
		//yield-return decompiler failed: get_Current has no body
		return new KPMEIEJOFNN(0)
		{
			_003C_003E4__this = this
		};
	}

	public void DKLKACPLFGJ(Action JJKNCOLEFOO)
	{
		FMLHGHGKDBO = JJKNCOLEFOO;
	}

	private bool IIIIEDEGGIB()
	{
		bool flag = targetCamera != null;
		if (!flag)
		{
			UnityEngine.Debug.LogError("Target Camera is null");
		}
		bool flag2 = targetMaterial != null;
		if (!flag2)
		{
			UnityEngine.Debug.LogError("Material is null");
		}
		else
		{
			targetMaterial.SetColor(CMCKCADOKFK, new Color(1f, 1f, 1f, 0f));
		}
		bool num = flag & flag2;
		if (num)
		{
			targetMaterial.SetColor(CMCKCADOKFK, new Color(1f, 1f, 1f, 0f));
		}
		return num;
	}

	private void OnDestroy()
	{
		if (MLAFELGFMFC != null)
		{
			UnityEngine.Object.Destroy(MLAFELGFMFC);
			MLAFELGFMFC = null;
		}
	}
}
