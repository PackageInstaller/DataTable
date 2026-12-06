using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class GrabScreen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CJBJLMJJCOH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GrabScreen _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 440219472;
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
				_ = 440219472;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CJBJLMJJCOH(int _003C_003E1__state)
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
			GrabScreen grabScreen = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (grabScreen.NHGDEIBKCDK == null || !grabScreen.NHGDEIBKCDK.HasProperty(NMHKOGKOJGI))
				{
					foreach (GameObject item in grabScreen.EEGFADDMCIP)
					{
						item.gameObject.SetActive(value: true);
					}
					return false;
				}
				grabScreen.NGBHMINKFKC = false;
				if (grabScreen.KKKGCEPEOJP)
				{
					RenderPipelineManager.beginCameraRendering -= grabScreen.GIEFDPKGLHC;
					RenderPipelineManager.beginCameraRendering += grabScreen.GIEFDPKGLHC;
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				RenderPipelineManager.beginCameraRendering -= grabScreen.GIEFDPKGLHC;
				if (!grabScreen.NGBHMINKFKC)
				{
					grabScreen.PKJEGJHEOHM();
				}
				if (grabScreen.GDJANDFBDJJ != null)
				{
					grabScreen.GDJANDFBDJJ();
				}
				grabScreen.GDJANDFBDJJ = null;
				if (grabScreen.circularBlur)
				{
					grabScreen.StartCoroutine(grabScreen.INIDNKPFJJE(MCHCBNJDIDL: true));
				}
				else
				{
					grabScreen.StartCoroutine(grabScreen.FMAOJDHAFIM(MCHCBNJDIDL: true));
				}
				return false;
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

	[CompilerGenerated]
	private sealed class AMPPOKENPKF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GrabScreen _003C_003E4__this;

		public bool fadeIn;

		private RenderTexture _003Crt1_003E5__2;

		private RenderTexture _003Crt2_003E5__3;

		private float _003Ctime_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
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
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public AMPPOKENPKF(int _003C_003E1__state)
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
			GrabScreen grabScreen = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (grabScreen.NHGDEIBKCDK == null || !grabScreen.NHGDEIBKCDK.HasProperty(NMHKOGKOJGI))
				{
					return false;
				}
				_003Crt1_003E5__2 = RenderTexture.GetTemporary(Screen.width >> grabScreen.downSample, Screen.height >> grabScreen.downSample, 0, RenderTextureFormat.Default);
				_003Crt2_003E5__3 = RenderTexture.GetTemporary(Screen.width >> grabScreen.downSample, Screen.height >> grabScreen.downSample, 0, RenderTextureFormat.Default);
				_003Ctime_003E5__4 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctime_003E5__4 <= grabScreen.blurTime)
			{
				float value = grabScreen.maxBlurRadius * (fadeIn ? (_003Ctime_003E5__4 / grabScreen.blurTime) : (1f - _003Ctime_003E5__4 / grabScreen.blurTime));
				grabScreen.HMOKMBHHEBJ.SetFloat("_BlurRadius", value);
				Graphics.Blit(grabScreen.PKAGDNIFPKO, _003Crt1_003E5__2);
				Graphics.Blit(_003Crt1_003E5__2, _003Crt2_003E5__3, grabScreen.HMOKMBHHEBJ, 1);
				Graphics.Blit(_003Crt2_003E5__3, _003Crt1_003E5__2, grabScreen.HMOKMBHHEBJ, 2);
				Graphics.Blit(_003Crt1_003E5__2, grabScreen.ECGDNFOEBMN);
				grabScreen.NHGDEIBKCDK.SetTexture("_GrabScreenTex", grabScreen.ECGDNFOEBMN);
				if (!grabScreen.DKNKKENAIJB)
				{
					foreach (GameObject item in grabScreen.EEGFADDMCIP)
					{
						item.gameObject.SetActive(value: true);
					}
				}
				grabScreen.DKNKKENAIJB = true;
				_003Ctime_003E5__4 += Time.deltaTime;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			if (fadeIn)
			{
				float maxBlurRadius = grabScreen.maxBlurRadius;
				grabScreen.HMOKMBHHEBJ.SetFloat("_BlurRadius", maxBlurRadius);
				Graphics.Blit(grabScreen.PKAGDNIFPKO, _003Crt1_003E5__2);
				Graphics.Blit(_003Crt1_003E5__2, _003Crt2_003E5__3, grabScreen.HMOKMBHHEBJ, 1);
				Graphics.Blit(_003Crt2_003E5__3, _003Crt1_003E5__2, grabScreen.HMOKMBHHEBJ, 2);
				Graphics.Blit(_003Crt1_003E5__2, grabScreen.ECGDNFOEBMN);
				grabScreen.NHGDEIBKCDK.SetTexture("_GrabScreenTex", grabScreen.ECGDNFOEBMN);
			}
			else
			{
				grabScreen.HMOKMBHHEBJ.SetFloat("_BlurRadius", 0f);
				Graphics.Blit(grabScreen.PKAGDNIFPKO, grabScreen.ECGDNFOEBMN);
			}
			RenderTexture.ReleaseTemporary(_003Crt1_003E5__2);
			RenderTexture.ReleaseTemporary(_003Crt2_003E5__3);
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

	[CompilerGenerated]
	private sealed class LNDGGKLFJKB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GrabScreen _003C_003E4__this;

		public bool fadeIn;

		private RenderTexture _003Crt1_003E5__2;

		private RenderTexture _003Crt2_003E5__3;

		private RenderTexture _003CrtRG_003E5__4;

		private RenderTexture _003CrtB_003E5__5;

		private float _003Ctime_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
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
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public LNDGGKLFJKB(int _003C_003E1__state)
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
			GrabScreen grabScreen = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (grabScreen.NHGDEIBKCDK == null || !grabScreen.NHGDEIBKCDK.HasProperty(NMHKOGKOJGI))
				{
					return false;
				}
				_003Crt1_003E5__2 = RenderTexture.GetTemporary(Screen.width >> grabScreen.downSample, Screen.height >> grabScreen.downSample, 0, RenderTextureFormat.Default);
				_003Crt2_003E5__3 = RenderTexture.GetTemporary(Screen.width >> grabScreen.downSample, Screen.height >> grabScreen.downSample, 0, RenderTextureFormat.Default);
				_003CrtRG_003E5__4 = RenderTexture.GetTemporary(Screen.width >> grabScreen.downSample, Screen.height >> grabScreen.downSample, 0, RenderTextureFormat.Default);
				_003CrtB_003E5__5 = RenderTexture.GetTemporary(Screen.width >> grabScreen.downSample, Screen.height >> grabScreen.downSample, 0, RenderTextureFormat.RG16);
				_003Ctime_003E5__6 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctime_003E5__6 <= grabScreen.blurTime)
			{
				float num2 = grabScreen.maxBlurRadius * (fadeIn ? (_003Ctime_003E5__6 / grabScreen.blurTime) : (1f - _003Ctime_003E5__6 / grabScreen.blurTime));
				grabScreen.HMOKMBHHEBJ.SetVector(ICBJHDJBDHD, new Vector4(0f, num2, 0f, 0f));
				Graphics.Blit(grabScreen.PKAGDNIFPKO, _003Crt1_003E5__2);
				Graphics.Blit(_003Crt1_003E5__2, _003CrtRG_003E5__4, grabScreen.HMOKMBHHEBJ, 3);
				Graphics.Blit(_003Crt1_003E5__2, _003CrtB_003E5__5, grabScreen.HMOKMBHHEBJ, 4);
				grabScreen.HMOKMBHHEBJ.SetTexture("_RedGreenTexture", _003CrtRG_003E5__4);
				grabScreen.HMOKMBHHEBJ.SetTexture("_BlueTexture", _003CrtB_003E5__5);
				grabScreen.HMOKMBHHEBJ.SetVector(ICBJHDJBDHD, new Vector4(num2, 0f, 0f, 0f));
				Graphics.Blit(_003Crt1_003E5__2, _003Crt2_003E5__3, grabScreen.HMOKMBHHEBJ, 5);
				Graphics.Blit(_003Crt2_003E5__3, grabScreen.ECGDNFOEBMN);
				grabScreen.NHGDEIBKCDK.SetTexture("_GrabScreenTex", grabScreen.ECGDNFOEBMN);
				if (!grabScreen.DKNKKENAIJB)
				{
					foreach (GameObject item in grabScreen.EEGFADDMCIP)
					{
						item.gameObject.SetActive(value: true);
					}
				}
				grabScreen.DKNKKENAIJB = true;
				_003Ctime_003E5__6 += Time.deltaTime;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			if (fadeIn)
			{
				float maxBlurRadius = grabScreen.maxBlurRadius;
				grabScreen.HMOKMBHHEBJ.SetVector(ICBJHDJBDHD, new Vector4(0f, maxBlurRadius, 0f, 0f));
				Graphics.Blit(grabScreen.PKAGDNIFPKO, _003Crt1_003E5__2);
				Graphics.Blit(_003Crt1_003E5__2, _003CrtRG_003E5__4, grabScreen.HMOKMBHHEBJ, 3);
				Graphics.Blit(_003Crt1_003E5__2, _003CrtB_003E5__5, grabScreen.HMOKMBHHEBJ, 4);
				grabScreen.HMOKMBHHEBJ.SetTexture("_RedGreenTexture", _003CrtRG_003E5__4);
				grabScreen.HMOKMBHHEBJ.SetTexture("_BlueTexture", _003CrtB_003E5__5);
				grabScreen.HMOKMBHHEBJ.SetVector(ICBJHDJBDHD, new Vector4(maxBlurRadius, 0f, 0f, 0f));
				Graphics.Blit(_003Crt1_003E5__2, _003Crt2_003E5__3, grabScreen.HMOKMBHHEBJ, 5);
				Graphics.Blit(_003Crt2_003E5__3, grabScreen.ECGDNFOEBMN);
				grabScreen.NHGDEIBKCDK.SetTexture("_GrabScreenTex", grabScreen.ECGDNFOEBMN);
			}
			else
			{
				grabScreen.HMOKMBHHEBJ.SetFloat("_BlurRadius", 0f);
				Graphics.Blit(grabScreen.PKAGDNIFPKO, grabScreen.ECGDNFOEBMN);
			}
			RenderTexture.ReleaseTemporary(_003Crt1_003E5__2);
			RenderTexture.ReleaseTemporary(_003Crt2_003E5__3);
			RenderTexture.ReleaseTemporary(_003CrtRG_003E5__4);
			RenderTexture.ReleaseTemporary(_003CrtB_003E5__5);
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

	public bool shouldGrabScreenOnEnable;

	[Tooltip("模糊持续时长")]
	public float blurTime = 0.3f;

	[Tooltip("最大模糊半径")]
	public float maxBlurRadius = 1f;

	[Tooltip("降低分辨率：越大越模糊，性能消耗降低")]
	public int downSample = 2;

	public bool circularBlur = true;

	private bool DKNKKENAIJB;

	private Shader HCAJNFGBNBD;

	private Material HMOKMBHHEBJ;

	private Material NHGDEIBKCDK;

	private List<GameObject> EEGFADDMCIP = new List<GameObject>();

	private RenderTexture ECGDNFOEBMN;

	public RawImage BackgroundRawImage;

	private static readonly int NMHKOGKOJGI = Shader.PropertyToID("_GrabScreenTex");

	private static readonly int ICBJHDJBDHD = Shader.PropertyToID("_BlurDirection");

	private RenderTexture PKAGDNIFPKO;

	private Action GDJANDFBDJJ;

	private bool KKKGCEPEOJP;

	private bool NGBHMINKFKC;

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(AMPPOKENPKF))]
	public IEnumerator FMAOJDHAFIM(bool MCHCBNJDIDL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AMPPOKENPKF(0)
		{
			_003C_003E4__this = this,
			fadeIn = MCHCBNJDIDL
		};
	}

	private void OnEnable()
	{
		if (shouldGrabScreenOnEnable)
		{
			HLNAPGCDCGD(GPOBPGMFCKF: false);
		}
	}

	private void JFDGDBJLMHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DKNKKENAIJB = false;
		HLNAPGCDCGD(GPOBPGMFCKF: false);
	}

	[IteratorStateMachine(typeof(LNDGGKLFJKB))]
	public IEnumerator INIDNKPFJJE(bool MCHCBNJDIDL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LNDGGKLFJKB(0)
		{
			_003C_003E4__this = this,
			fadeIn = MCHCBNJDIDL
		};
	}

	[IteratorStateMachine(typeof(CJBJLMJJCOH))]
	public IEnumerator BJGFJCMPFEB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CJBJLMJJCOH(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Awake()
	{
		_ = gameObject.name != "Root";
		HCAJNFGBNBD = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/ui/Blur.shader");
		if (!(HCAJNFGBNBD == null))
		{
			HMOKMBHHEBJ = new Material(HCAJNFGBNBD);
			if (BackgroundRawImage == null)
			{
				BackgroundRawImage = transform.Find("RawImage")?.GetComponent<RawImage>();
			}
			if (BackgroundRawImage != null)
			{
				NHGDEIBKCDK = new Material(BackgroundRawImage.material);
				BackgroundRawImage.material = NHGDEIBKCDK;
			}
			Singleton<MessageSystemEx>.Instance.AddListener(1135u, JFDGDBJLMHI);
		}
	}

	private void OnDestroy()
	{
		RenderPipelineManager.beginCameraRendering -= GIEFDPKGLHC;
		UnityEngine.Object.Destroy(HMOKMBHHEBJ);
		UnityEngine.Object.Destroy(NHGDEIBKCDK);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HCAJNFGBNBD);
		BackgroundRawImage = null;
		if (ECGDNFOEBMN != null)
		{
			RenderTexture.ReleaseTemporary(ECGDNFOEBMN);
		}
		if (PKAGDNIFPKO != null)
		{
			RenderTexture.ReleaseTemporary(PKAGDNIFPKO);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, JFDGDBJLMHI);
	}

	private void PKJEGJHEOHM()
	{
		LLLNODHELLJ(ref ECGDNFOEBMN, Screen.width, Screen.height);
		LLLNODHELLJ(ref PKAGDNIFPKO, Screen.width, Screen.height);
		Graphics.Blit(RenderTexture.active, PKAGDNIFPKO);
	}

	private void HLNAPGCDCGD(bool GPOBPGMFCKF)
	{
		KKKGCEPEOJP = GPOBPGMFCKF;
		int childCount = transform.childCount;
		if (childCount > 0)
		{
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if ((bool)child && child.gameObject.activeSelf)
				{
					child.gameObject.SetActive(value: false);
					EEGFADDMCIP.Add(child.gameObject);
				}
			}
		}
		DKNKKENAIJB = false;
		StartCoroutine(BJGFJCMPFEB());
	}

	public void MLEKOOECKPD(Action FFKOOLMIOGD = null, bool GPOBPGMFCKF = false)
	{
		if (!shouldGrabScreenOnEnable)
		{
			GDJANDFBDJJ = FFKOOLMIOGD;
			HLNAPGCDCGD(GPOBPGMFCKF);
		}
	}

	private void LLLNODHELLJ(ref RenderTexture APGDOBGPBLP, int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= (/*Error near IL_0002: Stack underflow*/ ^ 5))
		{
			/*Error near IL_0007: Invalid branch target*/;
		}
		_ = /*Error near IL_003a: Stack underflow*/| /*Error near IL_003a: Stack underflow*/;
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void GIEFDPKGLHC(ScriptableRenderContext LBAGFFMFJLC, Camera NBKOHMKKJII)
	{
		if (NBKOHMKKJII.TryGetComponent<UniversalAdditionalCameraData>(out var component) && component.renderType == CameraRenderType.CustomUILinear)
		{
			RenderPipelineManager.beginCameraRendering -= GIEFDPKGLHC;
			LLLNODHELLJ(ref ECGDNFOEBMN, Screen.width, Screen.height);
			LLLNODHELLJ(ref PKAGDNIFPKO, Screen.width, Screen.height);
			CommandBuffer commandBuffer = new CommandBuffer
			{
				name = "GrabScreen.SceneOnly"
			};
			commandBuffer.Blit(BuiltinRenderTextureType.CameraTarget, PKAGDNIFPKO);
			LBAGFFMFJLC.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Release();
			NGBHMINKFKC = true;
		}
	}

	public void EGINPECIHKM(bool MCHCBNJDIDL)
	{
		if (!(ECGDNFOEBMN == null) && !(PKAGDNIFPKO == null))
		{
			StopAllCoroutines();
			if (circularBlur)
			{
				StartCoroutine(INIDNKPFJJE(MCHCBNJDIDL));
			}
			else
			{
				StartCoroutine(FMAOJDHAFIM(MCHCBNJDIDL));
			}
		}
	}
}
