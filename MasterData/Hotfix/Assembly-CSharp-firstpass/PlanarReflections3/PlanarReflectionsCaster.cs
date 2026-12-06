using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlanarReflections3;

[ExecuteAlways]
public class PlanarReflectionsCaster : MonoBehaviour
{
	[Serializable]
	public struct BlurSettings
	{
		[NonSerialized]
		public RenderTexture blurredMap;

		public bool useBlur;

		public int blurPassMode;

		public float blurRadius;

		public int blurDownscale;
	}

	[CompilerGenerated]
	private sealed class BGMBFBHIHLA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlanarReflectionsCaster _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((uint)/*Error near IL_0003: Stack underflow*/) != 0)
				{
					/*Error: Invalid branch target*/;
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
				if (checked((uint)/*Error near IL_0003: Stack underflow*/) != 0)
				{
					/*Error: Invalid branch target*/;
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
		public BGMBFBHIHLA(int _003C_003E1__state)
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
			PlanarReflectionsCaster planarReflectionsCaster = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (planarReflectionsCaster.SRPMode)
				{
					RenderPipelineManager.beginCameraRendering -= planarReflectionsCaster.JGNGPODMEJG;
					RenderPipelineManager.beginCameraRendering += planarReflectionsCaster.JGNGPODMEJG;
					RenderPipelineManager.beginCameraRendering -= planarReflectionsCaster.PMLDFJEBPMJ;
					RenderPipelineManager.beginCameraRendering += planarReflectionsCaster.PMLDFJEBPMJ;
					RenderPipelineManager.endCameraRendering -= planarReflectionsCaster.CKCJHMBFIMI;
					RenderPipelineManager.endCameraRendering += planarReflectionsCaster.CKCJHMBFIMI;
					if (Application.isPlaying && planarReflectionsCaster.SRPMode)
					{
						planarReflectionsCaster.OnDisable();
						_003C_003E2__current = new WaitForEndOfFrame();
						_003C_003E1__state = 1;
						return true;
					}
				}
				else
				{
					Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(planarReflectionsCaster.DLNKBDGHBIB));
					Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(planarReflectionsCaster.DLNKBDGHBIB));
					Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(planarReflectionsCaster.LHPNBMNJLGC));
					Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(planarReflectionsCaster.LHPNBMNJLGC));
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				planarReflectionsCaster.OnEnable();
				break;
			}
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
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public PlanarReflectionsRenderer castFromRenderer;

	public Material BlurMaterial;

	public bool[] castDepth = new bool[0];

	public bool[] castReflection = new bool[0];

	public BlurSettings[] blurSettings = new BlurSettings[0];

	[SerializeField]
	protected bool SRPMode;

	private Renderer AMFNEGKKOBL;

	private Material[] KPJCBDPPAOP = new Material[0];

	private MaterialPropertyBlock NKNDDKOMJBK;

	public bool KEFCKEOANLF => SRPMode;

	public void OnEnable()
	{
		if (!(castFromRenderer == null))
		{
			AMFNEGKKOBL = GetComponent<Renderer>();
			if (castDepth.Length != AMFNEGKKOBL.sharedMaterials.Length)
			{
				castDepth = new bool[AMFNEGKKOBL.sharedMaterials.Length];
			}
			if (castReflection.Length != castDepth.Length)
			{
				castReflection = new bool[castDepth.Length];
			}
			if (blurSettings.Length != castDepth.Length)
			{
				blurSettings = new BlurSettings[castDepth.Length];
			}
			for (int i = 0; i < blurSettings.Length; i++)
			{
				blurSettings[i].blurDownscale = Mathf.Clamp(blurSettings[i].blurDownscale, 1, 4);
			}
			if (GraphicsSettings.renderPipelineAsset != null)
			{
				SRPMode = true;
			}
			else
			{
				SRPMode = false;
			}
			if (SRPMode)
			{
				RenderPipelineManager.beginCameraRendering -= JGNGPODMEJG;
				RenderPipelineManager.beginCameraRendering += JGNGPODMEJG;
				RenderPipelineManager.beginCameraRendering -= PMLDFJEBPMJ;
				RenderPipelineManager.beginCameraRendering += PMLDFJEBPMJ;
				RenderPipelineManager.endCameraRendering -= CKCJHMBFIMI;
				RenderPipelineManager.endCameraRendering += CKCJHMBFIMI;
			}
			else
			{
				Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(DLNKBDGHBIB));
				Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(DLNKBDGHBIB));
				Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(LHPNBMNJLGC));
				Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(LHPNBMNJLGC));
			}
		}
	}

	public void JGNGPODMEJG(ScriptableRenderContext LBAGFFMFJLC, Camera MJLGDEDMFMM)
	{
		DLNKBDGHBIB(MJLGDEDMFMM);
	}

	private void DLFGNEGDMOJ(ref MaterialPropertyBlock POAAELKFHKN, int JFDBEBMJNEE)
	{
		if (!AMFNEGKKOBL)
		{
			AMFNEGKKOBL = GetComponent<Renderer>();
		}
		if ((bool)AMFNEGKKOBL && KPJCBDPPAOP.Length < 1)
		{
			KPJCBDPPAOP = AMFNEGKKOBL.sharedMaterials;
		}
		if (POAAELKFHKN != null && JFDBEBMJNEE >= 0 && (bool)AMFNEGKKOBL && KPJCBDPPAOP.Length > JFDBEBMJNEE)
		{
			AMFNEGKKOBL.GetPropertyBlock(POAAELKFHKN, JFDBEBMJNEE);
		}
	}

	public void LHPNBMNJLGC(Camera FIDKFDAAMKD)
	{
		if (castFromRenderer == null)
		{
			return;
		}
		if (NKNDDKOMJBK == null)
		{
			NKNDDKOMJBK = new MaterialPropertyBlock();
		}
		bool flag = false;
		if (FIDKFDAAMKD.cameraType == CameraType.Reflection || (FIDKFDAAMKD.cameraType == CameraType.Game && FIDKFDAAMKD.gameObject.hideFlags != HideFlags.None))
		{
			flag = true;
		}
		for (int i = 0; i < castReflection.Length; i++)
		{
			MaterialPropertyBlock POAAELKFHKN = NKNDDKOMJBK;
			DLFGNEGDMOJ(ref POAAELKFHKN, i);
			Texture texture = null;
			if (SRPMode)
			{
				if (FIDKFDAAMKD.cameraType == CameraType.Game && castFromRenderer.gameReflectors.ContainsKey(FIDKFDAAMKD))
				{
					if ((bool)castFromRenderer.gameReflectors.get_Item(FIDKFDAAMKD).refCamera)
					{
						texture = castFromRenderer.gameReflectors.get_Item(FIDKFDAAMKD).refCamera.targetTexture;
					}
				}
				else
				{
					if (FIDKFDAAMKD.cameraType != CameraType.SceneView || !castFromRenderer.sceneViewReflector.refCamera)
					{
						POAAELKFHKN.SetTexture("_BlurReflectionTex", Texture2D.blackTexture);
						POAAELKFHKN.SetTexture("_ReflectionTex", Texture2D.blackTexture);
						FFAFOPBEBNE(POAAELKFHKN, i);
						break;
					}
					texture = castFromRenderer.sceneViewReflector.refCamera.targetTexture;
				}
			}
			else
			{
				texture = castFromRenderer.ADOBPNLHACN;
			}
			if (blurSettings[i].useBlur && castReflection[i] && (bool)texture && BlurMaterial != null)
			{
				if (FIDKFDAAMKD.cameraType != CameraType.Reflection)
				{
					RenderTextureDescriptor desc = new RenderTextureDescriptor(texture.width / blurSettings[i].blurDownscale, texture.height / blurSettings[i].blurDownscale);
					desc.sRGB = false;
					if (!blurSettings[i].blurredMap)
					{
						blurSettings[i].blurredMap = RenderTexture.GetTemporary(desc);
					}
					else if (blurSettings[i].blurredMap.width != texture.width / blurSettings[i].blurDownscale || blurSettings[i].blurredMap.height != texture.height / blurSettings[i].blurDownscale)
					{
						RenderTexture.ReleaseTemporary(blurSettings[i].blurredMap);
						blurSettings[i].blurredMap = RenderTexture.GetTemporary(desc);
					}
					BlurMaterial.SetFloat("_Radius", (blurSettings[i].blurRadius + 0.01f) * 8f);
					RenderTexture temporary = RenderTexture.GetTemporary(desc);
					Graphics.Blit(texture, blurSettings[i].blurredMap, BlurMaterial);
					Graphics.Blit(blurSettings[i].blurredMap, temporary, BlurMaterial);
					Graphics.Blit(temporary, blurSettings[i].blurredMap, BlurMaterial);
					RenderTexture.ReleaseTemporary(temporary);
				}
				if (blurSettings[i].blurPassMode == 0)
				{
					POAAELKFHKN.SetTexture("_ReflectionTex", (!flag) ? ((Texture)blurSettings[i].blurredMap) : ((Texture)Texture2D.blackTexture));
				}
				else
				{
					POAAELKFHKN.SetTexture("_BlurReflectionTex", (!flag) ? ((Texture)blurSettings[i].blurredMap) : ((Texture)Texture2D.blackTexture));
					POAAELKFHKN.SetTexture("_ReflectionTex", ((bool)texture && castReflection[i] && !flag) ? texture : Texture2D.blackTexture);
				}
			}
			else
			{
				POAAELKFHKN.SetTexture("_BlurReflectionTex", Texture2D.blackTexture);
				POAAELKFHKN.SetTexture("_ReflectionTex", ((bool)texture && castReflection[i] && !flag) ? texture : Texture2D.blackTexture);
			}
			POAAELKFHKN.SetTexture("_ReflectionDepth", ((bool)castFromRenderer.FJFJNCKBDHI && castDepth[i] && !flag) ? ((Texture)castFromRenderer.FJFJNCKBDHI) : ((Texture)Texture2D.whiteTexture));
			FFAFOPBEBNE(POAAELKFHKN, i);
		}
	}

	public void PMLDFJEBPMJ(ScriptableRenderContext LBAGFFMFJLC, Camera MJLGDEDMFMM)
	{
		LHPNBMNJLGC(MJLGDEDMFMM);
	}

	public bool AIEGBDOFEKP(Camera NBKOHMKKJII)
	{
		if (!AMFNEGKKOBL)
		{
			return false;
		}
		return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(NBKOHMKKJII), AMFNEGKKOBL.bounds);
	}

	[IteratorStateMachine(typeof(BGMBFBHIHLA))]
	public IEnumerator Start()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BGMBFBHIHLA(0)
		{
			_003C_003E4__this = this
		};
	}

	public void OnDisable()
	{
		for (int i = 0; i < blurSettings.Length; i++)
		{
			RenderTexture.ReleaseTemporary(blurSettings[i].blurredMap);
		}
		if (SRPMode)
		{
			RenderPipelineManager.beginCameraRendering -= JGNGPODMEJG;
			RenderPipelineManager.beginCameraRendering -= PMLDFJEBPMJ;
			RenderPipelineManager.endCameraRendering -= CKCJHMBFIMI;
		}
		else
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(DLNKBDGHBIB));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(LHPNBMNJLGC));
		}
	}

	private void FFAFOPBEBNE(MaterialPropertyBlock POAAELKFHKN, int JFDBEBMJNEE)
	{
		if (!AMFNEGKKOBL)
		{
			AMFNEGKKOBL = GetComponent<Renderer>();
		}
		if ((bool)AMFNEGKKOBL && KPJCBDPPAOP.Length < 1)
		{
			KPJCBDPPAOP = AMFNEGKKOBL.sharedMaterials;
		}
		if (POAAELKFHKN != null && JFDBEBMJNEE >= 0 && (bool)AMFNEGKKOBL && KPJCBDPPAOP.Length > JFDBEBMJNEE)
		{
			AMFNEGKKOBL.SetPropertyBlock(POAAELKFHKN, JFDBEBMJNEE);
		}
	}

	public void DLNKBDGHBIB(Camera FIDKFDAAMKD)
	{
		if ((bool)castFromRenderer && AIEGBDOFEKP(FIDKFDAAMKD))
		{
			castFromRenderer.castersActive = true;
		}
	}

	public void CKCJHMBFIMI(ScriptableRenderContext LBAGFFMFJLC, Camera MJLGDEDMFMM)
	{
		if (NKNDDKOMJBK == null)
		{
			NKNDDKOMJBK = new MaterialPropertyBlock();
		}
		for (int i = 0; i < castReflection.Length; i++)
		{
			MaterialPropertyBlock nKNDDKOMJBK = NKNDDKOMJBK;
			nKNDDKOMJBK.SetTexture("_BlurReflectionTex", Texture2D.blackTexture);
			nKNDDKOMJBK.SetTexture("_ReflectionTex", Texture2D.blackTexture);
			FFAFOPBEBNE(nKNDDKOMJBK, i);
		}
	}
}
