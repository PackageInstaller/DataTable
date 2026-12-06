using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace GF.DarKov.AVG;

[DisallowMultipleComponent]
public sealed class DarKovAVGShaderTween : MonoBehaviour
{
	private sealed class HHMBNLODDCD
	{
		public Graphic JIBIECDPJEN;

		public Material EHCENLGKDKM;

		public Material IMEHFOJFKKB;

		public bool AEEHCMNINHJ;

		public HHMBNLODDCD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class NMKHKEHMNEB
	{
		public List<Material> materials;

		public string property;

		public float from;

		public float to;

		public NMKHKEHMNEB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void BJLBODPMGAB(float t)
		{
			foreach (Material item in materials)
			{
				if (item != null)
				{
					item.SetFloat(property, Mathf.Lerp(from, to, t));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class GHLBHHJPCJI
	{
		public Graphic graphic;

		internal bool FEIMLMLPLJE(HHMBNLODDCD item)
		{
			return item.JIBIECDPJEN == graphic;
		}

		public GHLBHHJPCJI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class MIADNBPEINE : IEnumerable<Graphic>, IEnumerable, IEnumerator<Graphic>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Graphic _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private GameObject target;

		public GameObject _003C_003E3__target;

		private Graphic[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		Graphic IEnumerator<Graphic>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public MIADNBPEINE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				Graphic component = target.GetComponent<Graphic>();
				if (component != null)
				{
					_003C_003E2__current = component;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E7__wrap1 = target.GetComponentsInChildren<Graphic>(includeInactive: true);
				_003C_003E7__wrap2 = 0;
				goto IL_009e;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				{
					_003C_003E1__state = -1;
					_003C_003E7__wrap2++;
					goto IL_009e;
				}
				IL_009e:
				if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
				{
					Graphic graphic = _003C_003E7__wrap1[_003C_003E7__wrap2];
					_003C_003E2__current = graphic;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E7__wrap1 = null;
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
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<Graphic> IEnumerable<Graphic>.GetEnumerator()
		{
			MIADNBPEINE mIADNBPEINE;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				mIADNBPEINE = this;
			}
			else
			{
				mIADNBPEINE = new MIADNBPEINE(0);
			}
			mIADNBPEINE.target = _003C_003E3__target;
			return mIADNBPEINE;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Graphic>)this).GetEnumerator();
		}
	}

	public const string DarkRampProperty = "_DarkRampMask";

	public const string MaskHeightProperty = "_MaskHeight";

	public const string ShaderResourcePath = "Utage-Shader/RendetTexture/Utage_RenderTextureExt";

	private readonly List<HHMBNLODDCD> KOGOKBBHJBM = new List<HHMBNLODDCD>();

	private Action<float> IGCCBODOPME;

	private float NNGMBEAHCCB;

	private float APMIMDDJENN;

	private void OnDestroy()
	{
		NIJCKENBIHJ();
	}

	public static bool AEHJKHEBCMB(GameObject IEELGIJIDAL, string EFKLPICPEEE, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL, out string PGJKIKKCAPJ)
	{
		NMKHKEHMNEB CS_0024_003C_003E8__locals10 = new NMKHKEHMNEB();
		CS_0024_003C_003E8__locals10.property = EFKLPICPEEE;
		CS_0024_003C_003E8__locals10.from = FEJNILNCPEL;
		CS_0024_003C_003E8__locals10.to = BHPNAHLMIHE;
		PGJKIKKCAPJ = string.Empty;
		if (IEELGIJIDAL == null || string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals10.property))
		{
			PGJKIKKCAPJ = "Shader 指令目标或属性为空";
			return false;
		}
		DarKovAVGShaderTween darKovAVGShaderTween = IEELGIJIDAL.GetComponent<DarKovAVGShaderTween>() ?? IEELGIJIDAL.AddComponent<DarKovAVGShaderTween>();
		if (!darKovAVGShaderTween.DKCBAFGPKIJ(CS_0024_003C_003E8__locals10.property, out CS_0024_003C_003E8__locals10.materials, out PGJKIKKCAPJ))
		{
			return false;
		}
		darKovAVGShaderTween.DPKIFEBIKEK(MKLGCENPBKL, (float t) =>
		{
			foreach (Material item in CS_0024_003C_003E8__locals10.materials)
			{
				if (item != null)
				{
					item.SetFloat(CS_0024_003C_003E8__locals10.property, Mathf.Lerp(CS_0024_003C_003E8__locals10.from, CS_0024_003C_003E8__locals10.to, t));
				}
			}
		});
		return true;
	}

	internal void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (IGCCBODOPME != null)
		{
			APMIMDDJENN += Mathf.Max(0f, PHLIBECGKMO);
			if (APMIMDDJENN >= NNGMBEAHCCB)
			{
				IBNGOMEDHEE();
			}
			else
			{
				IGCCBODOPME(APMIMDDJENN / NNGMBEAHCCB);
			}
		}
	}

	private void DPKIFEBIKEK(float MKLGCENPBKL, Action<float> GHMDDJNJGPG)
	{
		IBNGOMEDHEE();
		NNGMBEAHCCB = Mathf.Max(0f, MKLGCENPBKL);
		APMIMDDJENN = 0f;
		IGCCBODOPME = GHMDDJNJGPG;
		if (NNGMBEAHCCB <= 0f)
		{
			IBNGOMEDHEE();
		}
		else
		{
			IGCCBODOPME(0f);
		}
	}

	private void Update()
	{
		OKLKJLAPMGP(Time.unscaledDeltaTime);
	}

	private bool DKCBAFGPKIJ(string EFKLPICPEEE, out List<Material> BENLCAGKOJI, out string PGJKIKKCAPJ)
	{
		BENLCAGKOJI = new List<Material>();
		PGJKIKKCAPJ = string.Empty;
		bool flag = EFKLPICPEEE == "_DarkRampMask" || EFKLPICPEEE == "_MaskHeight";
		List<Graphic> list = new List<Graphic>();
		Shader shader = null;
		foreach (Graphic item in MBDFKOOLMEK(gameObject))
		{
			Material material = item.material;
			if (material != null && material.HasProperty(EFKLPICPEEE))
			{
				list.Add(item);
			}
			else if (flag)
			{
				if (material != Graphic.defaultGraphicMaterial)
				{
					PGJKIKKCAPJ = "压暗目标材质不支持属性 name=" + name + ", graphic=" + item.name + ", property=" + EFKLPICPEEE + ", material=" + material?.name;
					return false;
				}
				if (shader == null)
				{
					shader = Resources.Load<Shader>("Utage-Shader/RendetTexture/Utage_RenderTextureExt");
				}
				if (shader == null || !shader.isSupported)
				{
					PGJKIKKCAPJ = "压暗 Shader 不可用 Resources/Utage-Shader/RendetTexture/Utage_RenderTextureExt";
					return false;
				}
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			PGJKIKKCAPJ = "Shader 指令未找到支持属性的图像 name=" + name + ", property=" + EFKLPICPEEE;
			return false;
		}
		using (List<Graphic>.Enumerator enumerator2 = list.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				GHLBHHJPCJI CS_0024_003C_003E8__locals5 = new GHLBHHJPCJI();
				CS_0024_003C_003E8__locals5.graphic = enumerator2.Current;
				HHMBNLODDCD hHMBNLODDCD = KOGOKBBHJBM.Find((HHMBNLODDCD item) => item.JIBIECDPJEN == CS_0024_003C_003E8__locals5.graphic);
				if (hHMBNLODDCD == null)
				{
					Material material2 = CS_0024_003C_003E8__locals5.graphic.material;
					Material material3 = (material2.HasProperty(EFKLPICPEEE) ? new Material(material2) : new Material(shader));
					material3.name = material2.name + "_" + name + "_AVGInstance";
					material3.hideFlags = HideFlags.DontSave;
					hHMBNLODDCD = new HHMBNLODDCD
					{
						JIBIECDPJEN = CS_0024_003C_003E8__locals5.graphic,
						EHCENLGKDKM = material2,
						IMEHFOJFKKB = material3,
						AEEHCMNINHJ = (material2 == Graphic.defaultGraphicMaterial)
					};
					KOGOKBBHJBM.Add(hHMBNLODDCD);
					CS_0024_003C_003E8__locals5.graphic.material = material3;
				}
				BENLCAGKOJI.Add(hHMBNLODDCD.IMEHFOJFKKB);
			}
		}
		DEHJGNMJBOP();
		return true;
	}

	public static void ECLACEIMMMJ(GameObject IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			DarKovAVGShaderTween[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<DarKovAVGShaderTween>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].NIJCKENBIHJ();
			}
		}
	}

	[IteratorStateMachine(typeof(MIADNBPEINE))]
	internal static IEnumerable<Graphic> MBDFKOOLMEK(GameObject IEELGIJIDAL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MIADNBPEINE(-2)
		{
			_003C_003E3__target = IEELGIJIDAL
		};
	}

	private void DEHJGNMJBOP()
	{
		foreach (HHMBNLODDCD item in KOGOKBBHJBM)
		{
			if (item.AEEHCMNINHJ && !(item.JIBIECDPJEN == null) && !(item.IMEHFOJFKKB == null) && !(item.JIBIECDPJEN.material != item.IMEHFOJFKKB))
			{
				CanvasRenderer canvasRenderer = item.JIBIECDPJEN.canvasRenderer;
				Color value = item.JIBIECDPJEN.color * canvasRenderer.GetColor();
				value.a = item.JIBIECDPJEN.color.a * canvasRenderer.GetInheritedAlpha();
				item.IMEHFOJFKKB.SetColor("_Color", value);
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		IGCCBODOPME = null;
		foreach (HHMBNLODDCD item in KOGOKBBHJBM)
		{
			if (item.JIBIECDPJEN != null && item.JIBIECDPJEN.material == item.IMEHFOJFKKB)
			{
				item.JIBIECDPJEN.material = item.EHCENLGKDKM;
			}
			if (!(item.IMEHFOJFKKB == null))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(item.IMEHFOJFKKB);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(item.IMEHFOJFKKB);
				}
			}
		}
		KOGOKBBHJBM.Clear();
	}

	private void OnDisable()
	{
		Canvas.willRenderCanvases -= DEHJGNMJBOP;
	}

	private void OnEnable()
	{
		Canvas.willRenderCanvases += DEHJGNMJBOP;
	}

	public void IBNGOMEDHEE()
	{
		Action<float> iGCCBODOPME = IGCCBODOPME;
		IGCCBODOPME = null;
		iGCCBODOPME?.Invoke(1f);
	}

	public static void ONDBKMNLPHI(GameObject IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			DarKovAVGShaderTween[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<DarKovAVGShaderTween>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].IBNGOMEDHEE();
			}
		}
	}
}
