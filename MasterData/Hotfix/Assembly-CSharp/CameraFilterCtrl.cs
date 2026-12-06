using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Volume))]
public class CameraFilterCtrl : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PFCFJBOCFKK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CameraFilterCtrl _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
			}
		}

		[DebuggerHidden]
		public PFCFJBOCFKK(int _003C_003E1__state)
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
			CameraFilterCtrl cameraFilterCtrl = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (cameraFilterCtrl.PDGADOJPAKC != null)
				{
					RenderTexture active = RenderTexture.active;
					RenderTexture.active = cameraFilterCtrl.PDGADOJPAKC;
					Rect source = cameraFilterCtrl.CECFFPFHEIL(cameraFilterCtrl.PDGADOJPAKC.width, cameraFilterCtrl.PDGADOJPAKC.height);
					Texture2D texture2D = new Texture2D((int)source.width, (int)source.height, TextureFormat.ARGB32, mipChain: false);
					texture2D.ReadPixels(source, 0, 0);
					texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
					RenderTexture.active = active;
					if (cameraFilterCtrl.onCompleteCallBack != null)
					{
						cameraFilterCtrl.onCompleteCallBack(texture2D);
						cameraFilterCtrl.onCompleteCallBack = null;
					}
				}
				CameraCaptureBridge.RemoveCaptureAction(cameraFilterCtrl.NKAPEHMHMDB, cameraFilterCtrl.FMGMCEJGNEJ);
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

	public Action<Texture2D> onCompleteCallBack;

	[NonSerialized]
	public bool ShouldProcessCapture;

	public Volume baseFilter;

	public Volume dynamicFilter;

	private RenderTexture PDGADOJPAKC;

	private Camera NKAPEHMHMDB;

	private Material LLHLPNAKDAM;

	public void FNJHCOAENFF(Action<Texture2D> NBMEINEPCOJ)
	{
		ShouldProcessCapture = true;
		onCompleteCallBack = NBMEINEPCOJ;
		NKAPEHMHMDB = NKKIJGDCLGA.NKAPEHMHMDB;
		CameraCaptureBridge.AddCaptureAction(NKAPEHMHMDB, FMGMCEJGNEJ);
	}

	private void LateUpdate()
	{
		if (ShouldProcessCapture)
		{
			StartCoroutine(MKGCKEIONMM());
			ShouldProcessCapture = false;
		}
	}

	public CameraFilterCtrl()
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

	private Rect CECFFPFHEIL(int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		float num = FGCMPAFPBJP * 9;
		float num2 = KLCPEBDGJAM * 16;
		Rect result = default;
		if (num >= num2)
		{
			result.width = num2 / 9f;
			result.height = KLCPEBDGJAM;
		}
		else
		{
			result.width = FGCMPAFPBJP;
			result.height = num / 16f;
		}
		result.center = new Vector2(FGCMPAFPBJP / 2, KLCPEBDGJAM / 2);
		return result;
	}

	private void FMGMCEJGNEJ(RenderTargetIdentifier MJKJKKHBCDH, CommandBuffer FJIJPJEHALB)
	{
		if (PDGADOJPAKC == null)
		{
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			if (camera == null)
			{
				return;
			}
			float num = Singleton<MBHDLHCPHHN>.Instance.COIDGLLAMHB();
			int width = (int)((float)camera.pixelWidth * num);
			int height = (int)((float)camera.pixelHeight * num);
			PDGADOJPAKC = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
		}
		FJIJPJEHALB.Blit(MJKJKKHBCDH, PDGADOJPAKC, LLHLPNAKDAM);
	}

	private void OnDestroy()
	{
		if ((bool)PDGADOJPAKC)
		{
			PDGADOJPAKC.Release();
			PDGADOJPAKC = null;
		}
		if (LLHLPNAKDAM != null && LLHLPNAKDAM.shader != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(LLHLPNAKDAM.shader);
		}
	}

	private void Start()
	{
		string text = "Packages/com.sunborn.rp.universal/Shaders/Utils/BlitNoAlpha.shader";
		Shader shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>(text);
		if (shader == null)
		{
			UnityEngine.Debug.Log("着色器未找到: " + text);
		}
		LLHLPNAKDAM = new Material(shader);
		LLHLPNAKDAM.hideFlags = HideFlags.DontSave;
	}

	[IteratorStateMachine(typeof(PFCFJBOCFKK))]
	private IEnumerator MKGCKEIONMM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PFCFJBOCFKK(0)
		{
			_003C_003E4__this = this
		};
	}
}
