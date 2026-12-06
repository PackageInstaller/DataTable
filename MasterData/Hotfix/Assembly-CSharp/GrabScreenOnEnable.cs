using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
[DisallowMultipleComponent]
public class GrabScreenOnEnable : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NACKKEOJIBJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GrabScreenOnEnable _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NACKKEOJIBJ(int _003C_003E1__state)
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
			GrabScreenOnEnable grabScreenOnEnable = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSecondsRealtime(grabScreenOnEnable.grabDelay);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (grabScreenOnEnable.isActiveAndEnabled)
				{
					grabScreenOnEnable.PGJNHMECHEM();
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
	private sealed class MACGKDIMEEA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GrabScreenOnEnable _003C_003E4__this;

		public Action onAnimationComplete;

		public Action onGrabComplete;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MACGKDIMEEA(int _003C_003E1__state)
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
			GrabScreenOnEnable grabScreenOnEnable = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (grabScreenOnEnable.IHAJOKDMAAE != null)
				{
					grabScreenOnEnable.IHAJOKDMAAE.enabled = false;
				}
				grabScreenOnEnable.GLMJBMPJFNK();
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (!grabScreenOnEnable.isActiveAndEnabled)
				{
					grabScreenOnEnable.LMAGJEFANHD();
					if (grabScreenOnEnable.IHAJOKDMAAE != null)
					{
						grabScreenOnEnable.IHAJOKDMAAE.enabled = grabScreenOnEnable.ECKKLFJMKFB;
					}
					grabScreenOnEnable.JEAACHDFDLM = null;
					return false;
				}
				grabScreenOnEnable.JEAACHDFDLM = null;
				grabScreenOnEnable.LLLNODHELLJ(ref grabScreenOnEnable.FEKFBHKPGJG, Screen.width, Screen.height, $"GrabOutput_{Screen.width}x{Screen.height}");
				grabScreenOnEnable.LLLNODHELLJ(ref grabScreenOnEnable.INDGONEMOEK, Screen.width, Screen.height, $"GrabSrc_{Screen.width}x{Screen.height}");
				Graphics.Blit(RenderTexture.active, grabScreenOnEnable.INDGONEMOEK);
				grabScreenOnEnable.LMAGJEFANHD();
				if (grabScreenOnEnable.IHAJOKDMAAE != null)
				{
					grabScreenOnEnable.IHAJOKDMAAE.enabled = grabScreenOnEnable.ECKKLFJMKFB;
				}
				if (grabScreenOnEnable.HMOKMBHHEBJ != null)
				{
					if (grabScreenOnEnable.blurTime > 0.001f)
					{
						grabScreenOnEnable.MBGIMAMDNNA = grabScreenOnEnable.StartCoroutine(grabScreenOnEnable.HHDLGDFINCE(grabScreenOnEnable.blurTime, onAnimationComplete));
					}
					else
					{
						grabScreenOnEnable.MKICFKFCIEK(grabScreenOnEnable.maxBlurRadius);
						if (grabScreenOnEnable.IHAJOKDMAAE != null)
						{
							grabScreenOnEnable.IHAJOKDMAAE.texture = grabScreenOnEnable.FEKFBHKPGJG;
						}
						grabScreenOnEnable.GHKFILINDKN();
						grabScreenOnEnable.NJCDJKCOEMK();
						onAnimationComplete?.Invoke();
					}
				}
				else
				{
					grabScreenOnEnable.MLMOKDEEFJO(grabScreenOnEnable.INDGONEMOEK);
					if (grabScreenOnEnable.IHAJOKDMAAE != null)
					{
						grabScreenOnEnable.IHAJOKDMAAE.texture = grabScreenOnEnable.FEKFBHKPGJG;
					}
					grabScreenOnEnable.GHKFILINDKN();
					grabScreenOnEnable.NJCDJKCOEMK();
					onAnimationComplete?.Invoke();
				}
				onGrabComplete?.Invoke();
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
	private sealed class GEHBCDIDMIN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GrabScreenOnEnable _003C_003E4__this;

		public float duration;

		public Action onAnimationComplete;

		private float _003Celapsed_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/])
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GEHBCDIDMIN(int _003C_003E1__state)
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
			GrabScreenOnEnable grabScreenOnEnable = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				grabScreenOnEnable.GHKFILINDKN();
				_003Celapsed_003E5__2 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Celapsed_003E5__2 < duration)
			{
				_003Celapsed_003E5__2 += Time.deltaTime;
				float t = Mathf.Clamp01(_003Celapsed_003E5__2 / duration);
				float kKLLNAOJDIL = Mathf.Lerp(0f, grabScreenOnEnable.maxBlurRadius, t);
				grabScreenOnEnable.MKICFKFCIEK(kKLLNAOJDIL);
				if (grabScreenOnEnable.IHAJOKDMAAE != null && grabScreenOnEnable.IHAJOKDMAAE.texture != grabScreenOnEnable.FEKFBHKPGJG)
				{
					grabScreenOnEnable.IHAJOKDMAAE.texture = grabScreenOnEnable.FEKFBHKPGJG;
				}
				if (grabScreenOnEnable.HJIJBFFCPCP())
				{
					Shader.SetGlobalTexture(KOAMGAMHLPN, grabScreenOnEnable.FEKFBHKPGJG);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			grabScreenOnEnable.NJCDJKCOEMK();
			grabScreenOnEnable.MBGIMAMDNNA = null;
			onAnimationComplete?.Invoke();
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

	[Tooltip("模糊动画时长: 0一步到位, >0渐入动画")]
	[Min(0f)]
	[Header("模糊设置")]
	public float blurTime;

	[Tooltip("最大模糊半径")]
	[Min(0f)]
	public float maxBlurRadius;

	[Tooltip("使用圆形Bokeh模糊(效果更好，性能略低)")]
	public bool circularBlur;

	[Min(0f)]
	[Tooltip("OnEnable 后自动截屏的延时（实时秒，不受 timeScale 影响）: 0=立即截（仍等一帧），>0=等待后再截")]
	[Header("截帧设置")]
	public float grabDelay;

	[NonSerialized]
	[Tooltip("截屏时是否隐藏所有子节点，避免子节点 UI 被截入背景")]
	public bool m_HideChildrenOnGrab = true;

	[NonSerialized]
	[Tooltip("OnEnable 时是否自动截屏一次")]
	public bool m_GrabOnEnable = true;

	[NonSerialized]
	[Tooltip("降低分辨率以提高模糊性能，值越大分辨率越低")]
	public int downSample = 2;

	private RawImage IHAJOKDMAAE;

	private static readonly int ICBJHDJBDHD = Shader.PropertyToID("_BlurDirection");

	private List<GameObject> KMACMFMGHGC = new List<GameObject>();

	private RenderTexture INDGONEMOEK;

	private RenderTexture KEDLLKEJCMC;

	private RenderTexture FEKFBHKPGJG;

	private Coroutine MBGIMAMDNNA;

	private Coroutine JEAACHDFDLM;

	private bool ECKKLFJMKFB;

	private static readonly int KOAMGAMHLPN = Shader.PropertyToID("_GrabScreenTex");

	private static Texture2D PMOLNPJCNNH;

	private static readonly List<GrabScreenOnEnable> JJBMKFNHLHM = new List<GrabScreenOnEnable>();

	private Material LLHLPNAKDAM;

	private Shader EEINNEAAMKL;

	private Shader OODGKIDJEHP;

	private Material HMOKMBHHEBJ;

	[IteratorStateMachine(typeof(NACKKEOJIBJ))]
	private IEnumerator LLJEMPEHBKO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NACKKEOJIBJ(0)
		{
			_003C_003E4__this = this
		};
	}

	private void GNCHLMIOCBK()
	{
		if (JJBMKFNHLHM.Remove(this))
		{
			GrabScreenOnEnable grabScreenOnEnable = ((JJBMKFNHLHM.Count > 0) ? JJBMKFNHLHM.get_Item(JJBMKFNHLHM.Count - 1) : null);
			Texture value = ((grabScreenOnEnable != null && grabScreenOnEnable.FEKFBHKPGJG != null) ? ((Texture)grabScreenOnEnable.FEKFBHKPGJG) : ((Texture)PMOLNPJCNNH));
			Shader.SetGlobalTexture(KOAMGAMHLPN, value);
		}
	}

	[IteratorStateMachine(typeof(MACGKDIMEEA))]
	private IEnumerator BJGFJCMPFEB(Action BMENJNNIALE, Action NPEGAOCFGDA)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MACGKDIMEEA(0)
		{
			_003C_003E4__this = this,
			onGrabComplete = BMENJNNIALE,
			onAnimationComplete = NPEGAOCFGDA
		};
	}

	[IteratorStateMachine(typeof(GEHBCDIDMIN))]
	private IEnumerator HHDLGDFINCE(float MKLGCENPBKL, Action NPEGAOCFGDA = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GEHBCDIDMIN(0)
		{
			_003C_003E4__this = this,
			duration = MKLGCENPBKL,
			onAnimationComplete = NPEGAOCFGDA
		};
	}

	private void OnDisable()
	{
		if (MBGIMAMDNNA != null)
		{
			StopCoroutine(MBGIMAMDNNA);
			MBGIMAMDNNA = null;
		}
		LCANFIBMJDE();
		GNCHLMIOCBK();
		NJCDJKCOEMK();
		PCFJIBLGIBO();
	}

	private void PCFJIBLGIBO()
	{
		if (FEKFBHKPGJG != null)
		{
			RenderTexture.ReleaseTemporary(FEKFBHKPGJG);
			FEKFBHKPGJG = null;
		}
	}

	private void EMHLPJAJKEL(float KKLLNAOJDIL)
	{
		if (circularBlur)
		{
			BEGEFFKNANH(KKLLNAOJDIL);
		}
		else
		{
			ELPIHAIHJKM(KKLLNAOJDIL);
		}
	}

	private void GLMJBMPJFNK()
	{
		if (!m_HideChildrenOnGrab)
		{
			return;
		}
		KMACMFMGHGC.Clear();
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if ((bool)child && child.gameObject.activeSelf)
			{
				child.gameObject.SetActive(value: false);
				KMACMFMGHGC.Add(child.gameObject);
			}
		}
	}

	private void OnEnable()
	{
		if (m_GrabOnEnable)
		{
			if (grabDelay > 0f)
			{
				StartCoroutine(LLJEMPEHBKO());
			}
			else
			{
				PGJNHMECHEM();
			}
		}
	}

	private void OnDestroy()
	{
		if (MBGIMAMDNNA != null)
		{
			StopCoroutine(MBGIMAMDNNA);
			MBGIMAMDNNA = null;
		}
		IHAJOKDMAAE = null;
		if (FEKFBHKPGJG != null)
		{
			RenderTexture.ReleaseTemporary(FEKFBHKPGJG);
		}
		if (INDGONEMOEK != null)
		{
			RenderTexture.ReleaseTemporary(INDGONEMOEK);
		}
		if (KEDLLKEJCMC != null)
		{
			RenderTexture.ReleaseTemporary(KEDLLKEJCMC);
		}
		if (LLHLPNAKDAM != null)
		{
			UnityEngine.Object.Destroy(LLHLPNAKDAM);
		}
		if (HMOKMBHHEBJ != null)
		{
			UnityEngine.Object.Destroy(HMOKMBHHEBJ);
		}
		if (EEINNEAAMKL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EEINNEAAMKL);
		}
		if (OODGKIDJEHP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OODGKIDJEHP);
		}
		GNCHLMIOCBK();
	}

	private void Awake()
	{
		IHAJOKDMAAE = GetComponent<RawImage>();
		if (PMOLNPJCNNH == null)
		{
			PMOLNPJCNNH = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false);
			PMOLNPJCNNH.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
			PMOLNPJCNNH.Apply();
		}
		if (JJBMKFNHLHM.Count == 0)
		{
			Shader.SetGlobalTexture(KOAMGAMHLPN, PMOLNPJCNNH);
		}
		EEINNEAAMKL = EEAJPHHICHB("ui/Blit.shader", "UI/Blit");
		if (EEINNEAAMKL != null)
		{
			LLHLPNAKDAM = new Material(EEINNEAAMKL);
		}
		OODGKIDJEHP = EEAJPHHICHB("ui/Blur.shader", "UI/Blur");
		if (OODGKIDJEHP != null)
		{
			HMOKMBHHEBJ = new Material(OODGKIDJEHP);
		}
	}

	private bool HJIJBFFCPCP()
	{
		if (JJBMKFNHLHM.Count > 0)
		{
			return JJBMKFNHLHM.get_Item(JJBMKFNHLHM.Count - 1) == this;
		}
		return false;
	}

	private void ELPIHAIHJKM(float KKLLNAOJDIL)
	{
		int width = KEDLLKEJCMC.width;
		int height = KEDLLKEJCMC.height;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.Default);
		HMOKMBHHEBJ.SetFloat("_BlurRadius", KKLLNAOJDIL);
		Graphics.Blit(KEDLLKEJCMC, temporary, HMOKMBHHEBJ, 1);
		Graphics.Blit(temporary, KEDLLKEJCMC, HMOKMBHHEBJ, 2);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void MLMOKDEEFJO(RenderTexture IKFIGPANENK)
	{
		if (LLHLPNAKDAM != null)
		{
			Graphics.Blit(IKFIGPANENK, FEKFBHKPGJG, LLHLPNAKDAM, 0);
		}
	}

	private void GHKFILINDKN()
	{
		JJBMKFNHLHM.Remove(this);
		JJBMKFNHLHM.Add(this);
		Shader.SetGlobalTexture(KOAMGAMHLPN, FEKFBHKPGJG);
	}

	public void PGJNHMECHEM(Action BMENJNNIALE = null, Action NPEGAOCFGDA = null)
	{
		if (MBGIMAMDNNA != null)
		{
			StopCoroutine(MBGIMAMDNNA);
			MBGIMAMDNNA = null;
		}
		LCANFIBMJDE();
		ECKKLFJMKFB = IHAJOKDMAAE != null && IHAJOKDMAAE.enabled;
		JEAACHDFDLM = StartCoroutine(BJGFJCMPFEB(BMENJNNIALE, NPEGAOCFGDA));
	}

	private void MKICFKFCIEK(float KKLLNAOJDIL)
	{
		if (KKLLNAOJDIL <= 0f)
		{
			MLMOKDEEFJO(INDGONEMOEK);
			return;
		}
		int num = Screen.width >> downSample;
		int num2 = Screen.height >> downSample;
		LLLNODHELLJ(ref KEDLLKEJCMC, num, num2, $"GrabWork_{num}x{num2}");
		Graphics.Blit(INDGONEMOEK, KEDLLKEJCMC);
		EMHLPJAJKEL(KKLLNAOJDIL);
		MLMOKDEEFJO(KEDLLKEJCMC);
	}

	private void NJCDJKCOEMK()
	{
		if (INDGONEMOEK != null)
		{
			RenderTexture.ReleaseTemporary(INDGONEMOEK);
			INDGONEMOEK = null;
		}
		if (KEDLLKEJCMC != null)
		{
			RenderTexture.ReleaseTemporary(KEDLLKEJCMC);
			KEDLLKEJCMC = null;
		}
	}

	private void LLLNODHELLJ(ref RenderTexture APGDOBGPBLP, int FGCMPAFPBJP, int KLCPEBDGJAM, string LOFOELMBDBM = null)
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

	private void BEGEFFKNANH(float KKLLNAOJDIL)
	{
		int width = KEDLLKEJCMC.width;
		int height = KEDLLKEJCMC.height;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.Default);
		RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.Default);
		RenderTexture temporary3 = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.RG16);
		HMOKMBHHEBJ.SetVector(ICBJHDJBDHD, new Vector4(0f, KKLLNAOJDIL, 0f, 0f));
		Graphics.Blit(KEDLLKEJCMC, temporary);
		Graphics.Blit(temporary, temporary2, HMOKMBHHEBJ, 3);
		Graphics.Blit(temporary, temporary3, HMOKMBHHEBJ, 4);
		HMOKMBHHEBJ.SetTexture("_RedGreenTexture", temporary2);
		HMOKMBHHEBJ.SetTexture("_BlueTexture", temporary3);
		HMOKMBHHEBJ.SetVector(ICBJHDJBDHD, new Vector4(KKLLNAOJDIL, 0f, 0f, 0f));
		Graphics.Blit(temporary, KEDLLKEJCMC, HMOKMBHHEBJ, 5);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		RenderTexture.ReleaseTemporary(temporary3);
	}

	private void LMAGJEFANHD()
	{
		if (!m_HideChildrenOnGrab)
		{
			return;
		}
		foreach (GameObject item in KMACMFMGHGC)
		{
			if (item != null)
			{
				item.SetActive(value: true);
			}
		}
		KMACMFMGHGC.Clear();
	}

	private void LCANFIBMJDE()
	{
		if (JEAACHDFDLM != null)
		{
			StopCoroutine(JEAACHDFDLM);
			JEAACHDFDLM = null;
			LMAGJEFANHD();
			if (IHAJOKDMAAE != null)
			{
				IHAJOKDMAAE.enabled = ECKKLFJMKFB;
			}
		}
	}

	private Shader EEAJPHHICHB(string AKNDKFHDPIL, string DKHGBAMAFGN)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/" + AKNDKFHDPIL);
	}
}
