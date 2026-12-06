using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace GF.DarKov.AVG;

public sealed class DarKovAVGPresentation : MonoBehaviour
{
	private sealed class NHCDEHJKDEM
	{
		private readonly float NNGMBEAHCCB;

		private readonly Action<float> IGCCBODOPME;

		private float APMIMDDJENN;

		public void IBNGOMEDHEE()
		{
			APMIMDDJENN = NNGMBEAHCCB;
			IGCCBODOPME(1f);
		}

		public NHCDEHJKDEM(float MKLGCENPBKL, Action<float> GHMDDJNJGPG)
		{
			NNGMBEAHCCB = Mathf.Max(0.0001f, MKLGCENPBKL);
			IGCCBODOPME = GHMDDJNJGPG;
			IGCCBODOPME(0f);
		}

		public bool OKLKJLAPMGP(float PHLIBECGKMO)
		{
			APMIMDDJENN += Mathf.Max(0f, PHLIBECGKMO);
			float num = Mathf.Clamp01(APMIMDDJENN / NNGMBEAHCCB);
			IGCCBODOPME(Mathf.SmoothStep(0f, 1f, num));
			return num < 1f;
		}
	}

	private sealed class MHIEEOPEOOA
	{
		private readonly Transform GDLEOKDBOJD;

		private readonly Vector3 PDDOKJLBCOJ;

		private readonly float EJNICNDDGMH;

		private readonly float CCADLKGCBPI;

		private readonly float PJMLNHPOBJO;

		private float KCDHABCBIFB;

		private float CMIHLAGPDPK;

		public MHIEEOPEOOA(Transform IEELGIJIDAL, float MKLGCENPBKL, float FIKGBNBAOAI, float POCDAAGHMCP, float JHEENGKIABB, int GAEBINCMKIO)
		{
			GDLEOKDBOJD = IEELGIJIDAL;
			PDDOKJLBCOJ = IEELGIJIDAL.localPosition;
			EJNICNDDGMH = Mathf.Max(0.016f, FIKGBNBAOAI);
			CCADLKGCBPI = Mathf.Abs(POCDAAGHMCP);
			PJMLNHPOBJO = Mathf.Abs(JHEENGKIABB);
			KCDHABCBIFB = ((GAEBINCMKIO <= 0) ? float.PositiveInfinity : (Mathf.Max(0.01f, MKLGCENPBKL) * (float)GAEBINCMKIO));
		}

		public void OFCHJEBIIKP()
		{
			if (GDLEOKDBOJD != null)
			{
				GDLEOKDBOJD.localPosition = PDDOKJLBCOJ;
			}
		}

		public bool OKLKJLAPMGP(float PHLIBECGKMO)
		{
			if (GDLEOKDBOJD == null)
			{
				return false;
			}
			if (!float.IsPositiveInfinity(KCDHABCBIFB))
			{
				KCDHABCBIFB -= PHLIBECGKMO;
				if (KCDHABCBIFB <= 0f)
				{
					OFCHJEBIIKP();
					return false;
				}
			}
			CMIHLAGPDPK -= PHLIBECGKMO;
			if (CMIHLAGPDPK <= 0f)
			{
				CMIHLAGPDPK = EJNICNDDGMH;
				GDLEOKDBOJD.localPosition = PDDOKJLBCOJ + new Vector3(UnityEngine.Random.Range(0f - CCADLKGCBPI, CCADLKGCBPI), UnityEngine.Random.Range(0f - PJMLNHPOBJO, PJMLNHPOBJO), 0f);
			}
			return true;
		}
	}

	private sealed class KFNLHAKHMDG
	{
		public readonly RectTransform MEEDMDMIPFM;

		public Vector2 BMPKMJAHGJB;

		public int NHPBMHOLNIJ;

		public KFNLHAKHMDG(RectTransform IIHMKDNGOAA, Vector2 OPADFCOKLIM, int CJNEODFGAGP)
		{
			MEEDMDMIPFM = IIHMKDNGOAA;
			BMPKMJAHGJB = OPADFCOKLIM;
			NHPBMHOLNIJ = CJNEODFGAGP;
		}
	}

	[CompilerGenerated]
	private sealed class BOPIPOAHNMD
	{
		public Graphic graphic;

		public float from;

		public float alpha;

		public BOPIPOAHNMD()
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

		internal void DECEHPDHIKK(float value)
		{
			if (!(graphic == null))
			{
				Color color = graphic.color;
				color.a = Mathf.Lerp(from, Mathf.Clamp01(alpha), value);
				graphic.color = color;
			}
		}
	}

	[CompilerGenerated]
	private sealed class IPNAMJHPFGN
	{
		public Graphic graphic;

		public float from;

		public float to;

		internal void ECKBEGKBABA(float value)
		{
			if (!(graphic == null))
			{
				Color color = graphic.color;
				color.a = Mathf.Lerp(from, to, value);
				graphic.color = color;
			}
		}

		public IPNAMJHPFGN()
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
	private sealed class LEDILOPKHEJ
	{
		public Transform transform;

		public Vector2 fromPosition;

		public Vector2 position;

		public Vector3 fromScale;

		public Vector3 toScale;

		internal void GONFIOLIIEI(float value)
		{
			if (!(transform == null))
			{
				if (transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition = Vector2.Lerp(fromPosition, position, value);
				}
				else
				{
					transform.localPosition = Vector2.Lerp(fromPosition, position, value);
				}
				transform.localScale = Vector3.Lerp(fromScale, toScale, value);
			}
		}

		public LEDILOPKHEJ()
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
	private sealed class FCFLFKCIKFC
	{
		public Transform transform;

		public Vector2 fromPosition;

		public Vector2 position;

		public FCFLFKCIKFC()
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

		internal void FNPOAOCPAAC(float value)
		{
			if (!(transform == null))
			{
				if (transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition = Vector2.Lerp(fromPosition, position, value);
				}
				else
				{
					transform.localPosition = Vector2.Lerp(fromPosition, position, value);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class AOJOGOPOFKP
	{
		public Transform transform;

		public Vector2 position;

		public Vector2 to;

		internal void BCNHDHKBKNL(float value)
		{
			if (!(transform == null))
			{
				if (transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition = Vector2.Lerp(position, to, value);
				}
				else
				{
					transform.localPosition = Vector2.Lerp(position, to, value);
				}
			}
		}

		public AOJOGOPOFKP()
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
	private sealed class AJNJCDFNPIK
	{
		public Transform transform;

		public Vector3 fromScale;

		public Vector3 toScale;

		public AJNJCDFNPIK()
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

		internal void LEGFFBKLKEE(float value)
		{
			if (transform != null)
			{
				transform.localScale = Vector3.Lerp(fromScale, toScale, value);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HIHDFPMOEKO
	{
		public Transform transform;

		public Vector3 from;

		public Vector3 to;

		internal void KDAKDDHGPGJ(float value)
		{
			if (transform != null)
			{
				transform.localScale = Vector3.Lerp(from, to, value);
			}
		}

		public HIHDFPMOEKO()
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
	private sealed class EJBKPIFBLDI : IEnumerable<GameObject>, IEnumerable, IEnumerator<GameObject>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GameObject _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string name;

		public string _003C_003E3__name;

		public DarKovAVGPresentation _003C_003E4__this;

		private bool _003Call_003E5__2;

		private Dictionary<string, GameObject>.ValueCollection.Enumerator _003C_003E7__wrap2;

		unsafe GameObject IEnumerator<GameObject>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(byte*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB0*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(byte*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB0*/;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GameObject>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<GameObject> IEnumerable<GameObject>.GetEnumerator()
		{
			EJBKPIFBLDI eJBKPIFBLDI;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				eJBKPIFBLDI = this;
			}
			else
			{
				eJBKPIFBLDI = new EJBKPIFBLDI(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			eJBKPIFBLDI.name = _003C_003E3__name;
			return eJBKPIFBLDI;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 3)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}

		[DebuggerHidden]
		public EJBKPIFBLDI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DarKovAVGPresentation darKovAVGPresentation = _003C_003E4__this;
				GameObject value;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					_003Call_003E5__2 = string.Equals(name, "All", StringComparison.OrdinalIgnoreCase) || name == "全部";
					bool flag = string.Equals(name, "AllBgObjects", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "AllBgLayers", StringComparison.OrdinalIgnoreCase);
					if ((_003Call_003E5__2 | flag) || name == "背景" || string.Equals(name, "Background", StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrEmpty(darKovAVGPresentation.BJNPIGJPLCC) && string.Equals(name, darKovAVGPresentation.BJNPIGJPLCC, StringComparison.OrdinalIgnoreCase)))
					{
						if (darKovAVGPresentation.IPCIEHBENOB != null)
						{
							_003C_003E2__current = darKovAVGPresentation.IPCIEHBENOB;
							_003C_003E1__state = 1;
							return true;
						}
						if (darKovAVGPresentation.PMPBDDFOKEE != null && darKovAVGPresentation.PMPBDDFOKEE.texture != null)
						{
							_003C_003E2__current = darKovAVGPresentation.PMPBDDFOKEE.gameObject;
							_003C_003E1__state = 2;
							return true;
						}
						goto IL_0158;
					}
					goto IL_0167;
				}
				case 1:
					_003C_003E1__state = -1;
					goto IL_0158;
				case 2:
					_003C_003E1__state = -1;
					goto IL_0158;
				case 3:
					_003C_003E1__state = -3;
					goto IL_01d3;
				case 4:
					{
						_003C_003E1__state = -1;
						break;
					}
					IL_01d3:
					while (_003C_003E7__wrap2.MoveNext())
					{
						GameObject current = _003C_003E7__wrap2.Current;
						if (current != null && !darKovAVGPresentation.BNMICLBFLEC.Contains(current))
						{
							_003C_003E2__current = current;
							_003C_003E1__state = 3;
							return true;
						}
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap2 = default;
					break;
					IL_0158:
					if (!_003Call_003E5__2)
					{
						return false;
					}
					goto IL_0167;
					IL_0167:
					if (_003Call_003E5__2)
					{
						_003C_003E7__wrap2 = darKovAVGPresentation.IFKLGJPBMOM.Values.GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_01d3;
					}
					if (darKovAVGPresentation.IFKLGJPBMOM.TryGetValue(name ?? string.Empty, out value) && value != null)
					{
						_003C_003E2__current = value;
						_003C_003E1__state = 4;
						return true;
					}
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}
	}

	[CompilerGenerated]
	private sealed class GFGBDLOBDHN
	{
		public List<Material> materials;

		public string property;

		public Color from;

		public Color to;

		public GFGBDLOBDHN()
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

		internal void FOIGDAPJKMI(float value)
		{
			foreach (Material item in materials)
			{
				if (item != null)
				{
					item.SetColor(property, Color.Lerp(from, to, value));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class JMLLIBIIGOF
	{
		public DarKovAVGPresentation _003C_003E4__this;

		public Color from;

		public Color to;

		public JMLLIBIIGOF()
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

		internal void CCKLLJJBENJ(float value)
		{
			if (!(_003C_003E4__this.OMIFGNEEOPI == null))
			{
				_003C_003E4__this.OMIFGNEEOPI.color = Color.Lerp(from, to, value);
				if (value >= 1f && to.a <= 0.001f)
				{
					_003C_003E4__this.OMIFGNEEOPI.gameObject.SetActive(value: false);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class CNOBBEMDNHN
	{
		public DarKovAVGPresentation _003C_003E4__this;

		public Vector3 fromScale;

		public Vector3 toScale;

		public Vector2 fromOffset;

		public Vector2 offset;

		public CNOBBEMDNHN()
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

		internal void JAALMEIHKDP(float value)
		{
			if (!(_003C_003E4__this.AOOLMFOBPJA == null))
			{
				_003C_003E4__this.AOOLMFOBPJA.localScale = Vector3.Lerp(fromScale, toScale, value);
				_003C_003E4__this.AOOLMFOBPJA.anchoredPosition = Vector2.Lerp(fromOffset, offset, value);
			}
		}
	}

	[CompilerGenerated]
	private sealed class DKMADENDAFJ
	{
		public Action<int> selected;

		public DKMADENDAFJ()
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
	private sealed class IKPJIMBDNLB
	{
		public int index;

		public DKMADENDAFJ CS_0024_003C_003E8__locals1;

		internal void JKJLEMCDEJC()
		{
			CS_0024_003C_003E8__locals1.selected?.Invoke(index);
		}

		public IKPJIMBDNLB()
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
	private sealed class JNMPMAFMLJP
	{
		public string property;

		internal bool CNJBFCPHEMG(Material material)
		{
			if (material != null)
			{
				return material.HasProperty(property);
			}
			return false;
		}

		public JNMPMAFMLJP()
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

	private RectTransform AOOLMFOBPJA;

	private RectTransform EILNGONPAIC;

	private RawImage PMPBDDFOKEE;

	private GameObject IPCIEHBENOB;

	private string BJNPIGJPLCC;

	private RectTransform OHMHKKGHKEC;

	private Image OMIFGNEEOPI;

	private RectTransform BFGHBBNLEHP;

	private Text DFCAIBLIKJB;

	private readonly Dictionary<string, GameObject> IFKLGJPBMOM = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<GameObject, GameObject> KMCCGHPCIDF = new Dictionary<GameObject, GameObject>();

	private readonly Dictionary<string, KFNLHAKHMDG> JEBNMFCFNIO = new Dictionary<string, KFNLHAKHMDG>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<GameObject> BNMICLBFLEC = new HashSet<GameObject>();

	private readonly Dictionary<Transform, MHIEEOPEOOA> KCNNOLIDKOK = new Dictionary<Transform, MHIEEOPEOOA>();

	private readonly List<NHCDEHJKDEM> EJEACMMFOAA = new List<NHCDEHJKDEM>();

	private bool EHGBJDGIILL;

	private Transform FDPFIFHMNDK
	{
		get
		{
			if (!(IPCIEHBENOB != null))
			{
				return PMPBDDFOKEE.rectTransform;
			}
			return IPCIEHBENOB.transform;
		}
	}

	private RectTransform NJELGNFMNCE(string ILCCKGIIDBC, Vector2 OPADFCOKLIM, int CJNEODFGAGP)
	{
		string key = (string.IsNullOrWhiteSpace(ILCCKGIIDBC) ? "Item" : ILCCKGIIDBC.Trim());
		if (JEBNMFCFNIO.TryGetValue(key, out var value) && value?.MEEDMDMIPFM != null)
		{
			value.BMPKMJAHGJB = OPADFCOKLIM;
			value.NHPBMHOLNIJ = CJNEODFGAGP;
			value.MEEDMDMIPFM.anchoredPosition = OPADFCOKLIM;
			BFBADCOFBBE(value.MEEDMDMIPFM.gameObject, OHMHKKGHKEC.gameObject.layer);
			ICCLEJHCJMK();
			return value.MEEDMDMIPFM;
		}
		RectTransform component = new GameObject(key, typeof(RectTransform)).GetComponent<RectTransform>();
		component.gameObject.layer = OHMHKKGHKEC.gameObject.layer;
		component.SetParent(OHMHKKGHKEC, worldPositionStays: false);
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0.5f));
		component.anchorMin = anchorMin;
		component.pivot = new Vector2(0.5f, 0.5f);
		component.sizeDelta = Vector2.zero;
		component.anchoredPosition = OPADFCOKLIM;
		JEBNMFCFNIO.set_Item(key, new KFNLHAKHMDG(component, OPADFCOKLIM, CJNEODFGAGP));
		ICCLEJHCJMK();
		return component;
	}

	public bool IMNCDBMCHJP(string LOFOELMBDBM, bool ECACABAAFDJ)
	{
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || value == null)
		{
			return false;
		}
		value.SetActive(ECACABAAFDJ);
		return true;
	}

	private static void NPNALBMDEMA(GameObject PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO == null)
		{
			return;
		}
		try
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PJIBLJBPEAO);
		}
		catch
		{
			UnityEngine.Object.Destroy(PJIBLJBPEAO);
		}
	}

	private void LCDPGLOIAGK()
	{
		Canvas canvas = ((EILNGONPAIC != null) ? EILNGONPAIC.GetComponentsInParent<Canvas>(includeInactive: true).FirstOrDefault((Canvas item) => !item.overrideSorting) : null);
		Canvas canvas2 = base.gameObject.AddComponent<Canvas>();
		if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
		{
			canvas2.renderMode = RenderMode.ScreenSpaceCamera;
			canvas2.worldCamera = canvas.worldCamera;
			canvas2.planeDistance = canvas.planeDistance;
			canvas2.sortingOrder = ((!EHGBJDGIILL) ? 50 : 0);
		}
		else
		{
			canvas2.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas2.sortingOrder = ((!EHGBJDGIILL) ? 31900 : 0);
		}
		CanvasScaler canvasScaler = base.gameObject.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
		canvasScaler.matchWidthOrHeight = 1f;
		base.gameObject.AddComponent<GraphicRaycaster>();
		AOOLMFOBPJA = OHOFBEEOMIJ("VisualRoot", transform);
		PMPBDDFOKEE = OHOFBEEOMIJ("Background", AOOLMFOBPJA).gameObject.AddComponent<RawImage>();
		PMPBDDFOKEE.raycastTarget = false;
		PMPBDDFOKEE.gameObject.SetActive(value: false);
		OHMHKKGHKEC = ((EILNGONPAIC != null) ? EILNGONPAIC : OHOFBEEOMIJ("Item", AOOLMFOBPJA));
		Transform nMMILDIJDLE = ((EHGBJDGIILL && transform.parent != null) ? transform.parent : transform);
		OMIFGNEEOPI = OHOFBEEOMIJ("GlobalTransition", nMMILDIJDLE).gameObject.AddComponent<Image>();
		OMIFGNEEOPI.raycastTarget = false;
		OMIFGNEEOPI.gameObject.SetActive(value: false);
		if (EHGBJDGIILL)
		{
			OMIFGNEEOPI.transform.SetAsLastSibling();
			DarKovAVGDebugOverlay.BCPNPINKPAA(OMIFGNEEOPI.gameObject, (canvas != null) ? canvas.worldCamera : null, 400, BJOMCKIBMOB: true);
		}
		else
		{
			Canvas canvas3 = OMIFGNEEOPI.gameObject.AddComponent<Canvas>();
			canvas3.overrideSorting = true;
			canvas3.sortingOrder = ((canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? 2000 : 32100);
		}
		BFGHBBNLEHP = new GameObject("Selection", typeof(RectTransform), typeof(VerticalLayoutGroup)).GetComponent<RectTransform>();
		BFGHBBNLEHP.SetParent(transform, worldPositionStays: false);
		RectTransform bFGHBBNLEHP = BFGHBBNLEHP;
		Vector2 anchorMin = (BFGHBBNLEHP.anchorMax = new Vector2(1f, 0.5f));
		bFGHBBNLEHP.anchorMin = anchorMin;
		BFGHBBNLEHP.pivot = new Vector2(1f, 0.5f);
		BFGHBBNLEHP.anchoredPosition = new Vector2(-70f, 0f);
		BFGHBBNLEHP.sizeDelta = new Vector2(430f, 0f);
		VerticalLayoutGroup component = BFGHBBNLEHP.GetComponent<VerticalLayoutGroup>();
		component.spacing = 12f;
		component.childControlHeight = true;
		component.childControlWidth = true;
		BFGHBBNLEHP.gameObject.SetActive(value: false);
		GameObject gameObject = new GameObject("Communication", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 1f));
		rectTransform.anchorMin = anchorMin;
		rectTransform.pivot = new Vector2(0.5f, 1f);
		rectTransform.anchoredPosition = new Vector2(0f, -50f);
		rectTransform.sizeDelta = new Vector2(520f, 64f);
		gameObject.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.05f, 0.88f);
		GameObject gameObject2 = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		RectTransform rectTransform2 = (RectTransform)gameObject2.transform;
		rectTransform2.anchorMin = Vector2.zero;
		rectTransform2.anchorMax = Vector2.one;
		rectTransform2.offsetMin = new Vector2(16f, 8f);
		rectTransform2.offsetMax = new Vector2(-16f, -8f);
		DFCAIBLIKJB = gameObject2.GetComponent<Text>();
		DFCAIBLIKJB.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		DFCAIBLIKJB.fontSize = 24;
		DFCAIBLIKJB.alignment = TextAnchor.MiddleCenter;
		DFCAIBLIKJB.color = Color.white;
		gameObject.SetActive(value: false);
	}

	private bool JHBMJCJBEFF(string LOFOELMBDBM, out Graphic GMJCMGJNLKM)
	{
		GMJCMGJNLKM = null;
		GameObject value;
		if (string.Equals(LOFOELMBDBM, "背景", StringComparison.OrdinalIgnoreCase) || string.Equals(LOFOELMBDBM, "Background", StringComparison.OrdinalIgnoreCase))
		{
			GMJCMGJNLKM = ((IPCIEHBENOB != null) ? IPCIEHBENOB.GetComponentInChildren<Graphic>(includeInactive: true) : PMPBDDFOKEE);
		}
		else if (IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out value) && value != null)
		{
			GMJCMGJNLKM = value.GetComponentInChildren<Graphic>(includeInactive: true);
		}
		return GMJCMGJNLKM != null;
	}

	public void CDGALEINJKB(float NLEPJEHDPIN, Vector2 MKEMAJFGGCH, float MKLGCENPBKL)
	{
		CNOBBEMDNHN CS_0024_003C_003E8__locals12 = new CNOBBEMDNHN();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.offset = MKEMAJFGGCH;
		CS_0024_003C_003E8__locals12.fromScale = AOOLMFOBPJA.localScale;
		CS_0024_003C_003E8__locals12.toScale = Vector3.one * Mathf.Max(0.01f, NLEPJEHDPIN);
		CS_0024_003C_003E8__locals12.fromOffset = AOOLMFOBPJA.anchoredPosition;
		BHMDPPFOCGH(MKLGCENPBKL, (float value) =>
		{
			if (!(CS_0024_003C_003E8__locals12._003C_003E4__this.AOOLMFOBPJA == null))
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.AOOLMFOBPJA.localScale = Vector3.Lerp(CS_0024_003C_003E8__locals12.fromScale, CS_0024_003C_003E8__locals12.toScale, value);
				CS_0024_003C_003E8__locals12._003C_003E4__this.AOOLMFOBPJA.anchoredPosition = Vector2.Lerp(CS_0024_003C_003E8__locals12.fromOffset, CS_0024_003C_003E8__locals12.offset, value);
			}
		});
	}

	public void FEGHLMAHFOF(string DCNCKLOKFJM, string KNKKOKLLMCC)
	{
		DFCAIBLIKJB.text = (string.IsNullOrWhiteSpace(KNKKOKLLMCC) ? DCNCKLOKFJM : (DCNCKLOKFJM + "  " + KNKKOKLLMCC));
		DFCAIBLIKJB.transform.parent.gameObject.SetActive(!string.Equals(DCNCKLOKFJM, "End", StringComparison.OrdinalIgnoreCase));
	}

	public bool OCEOOCFHGLB(string LOFOELMBDBM, float NCAKKBGLALN, float MKLGCENPBKL)
	{
		IPNAMJHPFGN CS_0024_003C_003E8__locals12 = new IPNAMJHPFGN();
		if (!JHBMJCJBEFF(LOFOELMBDBM, out CS_0024_003C_003E8__locals12.graphic))
		{
			return false;
		}
		CS_0024_003C_003E8__locals12.to = CS_0024_003C_003E8__locals12.graphic.color.a;
		CS_0024_003C_003E8__locals12.from = Mathf.Clamp01(NCAKKBGLALN);
		Color color = CS_0024_003C_003E8__locals12.graphic.color;
		color.a = CS_0024_003C_003E8__locals12.from;
		CS_0024_003C_003E8__locals12.graphic.color = color;
		BHMDPPFOCGH(MKLGCENPBKL, (float value) =>
		{
			if (!(CS_0024_003C_003E8__locals12.graphic == null))
			{
				Color color2 = CS_0024_003C_003E8__locals12.graphic.color;
				color2.a = Mathf.Lerp(CS_0024_003C_003E8__locals12.from, CS_0024_003C_003E8__locals12.to, value);
				CS_0024_003C_003E8__locals12.graphic.color = color2;
			}
		});
		return true;
	}

	public bool AJDNIGPHKAC(string LOFOELMBDBM, string EFKLPICPEEE, Color FEJNILNCPEL, Color BHPNAHLMIHE, float MKLGCENPBKL)
	{
		GFGBDLOBDHN CS_0024_003C_003E8__locals10 = new GFGBDLOBDHN();
		CS_0024_003C_003E8__locals10.property = EFKLPICPEEE;
		CS_0024_003C_003E8__locals10.from = FEJNILNCPEL;
		CS_0024_003C_003E8__locals10.to = BHPNAHLMIHE;
		CS_0024_003C_003E8__locals10.materials = NKLEHCLDDIG(LOFOELMBDBM, CS_0024_003C_003E8__locals10.property).ToList();
		if (CS_0024_003C_003E8__locals10.materials.Count == 0)
		{
			return false;
		}
		BHMDPPFOCGH(MKLGCENPBKL, (float value) =>
		{
			foreach (Material item in CS_0024_003C_003E8__locals10.materials)
			{
				if (item != null)
				{
					item.SetColor(CS_0024_003C_003E8__locals10.property, Color.Lerp(CS_0024_003C_003E8__locals10.from, CS_0024_003C_003E8__locals10.to, value));
				}
			}
		});
		return true;
	}

	private void Update()
	{
		for (int num = EJEACMMFOAA.Count - 1; num >= 0; num--)
		{
			if (!EJEACMMFOAA.get_Item(num).OKLKJLAPMGP(Time.unscaledDeltaTime))
			{
				EJEACMMFOAA.RemoveAt(num);
			}
		}
		if (KCNNOLIDKOK.Count == 0)
		{
			return;
		}
		List<Transform> list = new List<Transform>();
		foreach (KeyValuePair<Transform, MHIEEOPEOOA> item in KCNNOLIDKOK)
		{
			if (!item.Value.OKLKJLAPMGP(Time.unscaledDeltaTime))
			{
				list.Add(item.Key);
			}
		}
		foreach (Transform item2 in list)
		{
			KCNNOLIDKOK.Remove(item2);
		}
	}

	public void KGGMMKFDBLG(string LOFOELMBDBM)
	{
		if (!string.IsNullOrEmpty(LOFOELMBDBM) && IFKLGJPBMOM.TryGetValue(LOFOELMBDBM, out var value))
		{
			AMEMLICPEJL(value);
			IFKLGJPBMOM.Remove(LOFOELMBDBM);
		}
	}

	public void OKBGKKEHCIA(string LOFOELMBDBM, string EFKLPICPEEE, Color IMBDBDFDNLH)
	{
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || string.IsNullOrWhiteSpace(EFKLPICPEEE))
		{
			return;
		}
		Graphic[] componentsInChildren = value.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (graphic.material != null && graphic.material.HasProperty(EFKLPICPEEE))
			{
				graphic.material.SetColor(EFKLPICPEEE, IMBDBDFDNLH);
			}
		}
	}

	public void FKBEHNIDJED()
	{
		KGMHJINBNED();
		foreach (KFNLHAKHMDG value in JEBNMFCFNIO.Values)
		{
			if (value?.MEEDMDMIPFM != null)
			{
				UnityEngine.Object.Destroy(value.MEEDMDMIPFM.gameObject);
			}
		}
		JEBNMFCFNIO.Clear();
		if (EHGBJDGIILL && OMIFGNEEOPI != null)
		{
			UnityEngine.Object.Destroy(OMIFGNEEOPI.gameObject);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	[IteratorStateMachine(typeof(EJBKPIFBLDI))]
	internal IEnumerable<GameObject> HHFOKILAPHL(string LOFOELMBDBM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EJBKPIFBLDI(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__name = LOFOELMBDBM
		};
	}

	public void LBLDLGMGLDM()
	{
		if (!(BFGHBBNLEHP == null))
		{
			for (int num = BFGHBBNLEHP.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(BFGHBBNLEHP.GetChild(num).gameObject);
			}
			BFGHBBNLEHP.gameObject.SetActive(value: false);
		}
	}

	public bool CMICDNJOMGJ(string LOFOELMBDBM, Vector2 OPADFCOKLIM, float NLEPJEHDPIN)
	{
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value))
		{
			return false;
		}
		if (value.transform is RectTransform rectTransform)
		{
			rectTransform.anchoredPosition = OPADFCOKLIM;
		}
		value.transform.localScale = Vector3.one * Mathf.Max(0.01f, NLEPJEHDPIN);
		return true;
	}

	public void NHDLLDILEED(Color DEMILDDLMBN, float NCAKKBGLALN, float MKLGCENPBKL)
	{
		JMLLIBIIGOF CS_0024_003C_003E8__locals10 = new JMLLIBIIGOF();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.from = OMIFGNEEOPI.color;
		CS_0024_003C_003E8__locals10.to = DEMILDDLMBN;
		CS_0024_003C_003E8__locals10.to.a = Mathf.Clamp01(NCAKKBGLALN);
		OMIFGNEEOPI.gameObject.SetActive(value: true);
		BHMDPPFOCGH(MKLGCENPBKL, (float value) =>
		{
			if (!(CS_0024_003C_003E8__locals10._003C_003E4__this.OMIFGNEEOPI == null))
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.OMIFGNEEOPI.color = Color.Lerp(CS_0024_003C_003E8__locals10.from, CS_0024_003C_003E8__locals10.to, value);
				if (value >= 1f && CS_0024_003C_003E8__locals10.to.a <= 0.001f)
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.OMIFGNEEOPI.gameObject.SetActive(value: false);
				}
			}
		});
	}

	public bool LCADCPBFPPK(string LOFOELMBDBM, string EFKLPICPEEE, float IMBDBDFDNLH)
	{
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || string.IsNullOrWhiteSpace(EFKLPICPEEE))
		{
			return false;
		}
		bool result = false;
		Graphic[] componentsInChildren = value.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (graphic.material != null && graphic.material.HasProperty(EFKLPICPEEE))
			{
				graphic.material.SetFloat(EFKLPICPEEE, IMBDBDFDNLH);
				result = true;
			}
		}
		return result;
	}

	private void ICCLEJHCJMK()
	{
		int num = 0;
		foreach (KFNLHAKHMDG item in (from value in JEBNMFCFNIO.Values
			where value?.MEEDMDMIPFM != null
			orderby value.NHPBMHOLNIJ
			select value).ThenBy((KFNLHAKHMDG value) => value.MEEDMDMIPFM.name, StringComparer.OrdinalIgnoreCase))
		{
			item.MEEDMDMIPFM.SetSiblingIndex(num++);
		}
	}

	public bool JFDFLNNAEHD(string LOFOELMBDBM, string AIAFJJENNMK, bool GMMOMGEMNBG, Vector2 OPADFCOKLIM, out string PGJKIKKCAPJ)
	{
		return JFDFLNNAEHD(LOFOELMBDBM, AIAFJJENNMK, GMMOMGEMNBG, OPADFCOKLIM, string.Empty, Vector2.zero, 0, out PGJKIKKCAPJ);
	}

	private static void BBLEJNMGHKJ(GameObject BJNGHCLFJAL, int JCFLHOFHHJD)
	{
		if (!(BJNGHCLFJAL == null) && JCFLHOFHHJD != 0)
		{
			ParticleSystemRenderer[] componentsInChildren = BJNGHCLFJAL.GetComponentsInChildren<ParticleSystemRenderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sortingOrder += JCFLHOFHHJD;
			}
		}
	}

	public bool HBEJLGMIBMD(string LOFOELMBDBM, string AIAFJJENNMK, out string PGJKIKKCAPJ)
	{
		if (!string.IsNullOrWhiteSpace(AIAFJJENNMK) && AIAFJJENNMK.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
		{
			PGJKIKKCAPJ = string.Empty;
			try
			{
				NGBEMLFJFPM();
				IPCIEHBENOB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AIAFJJENNMK, AOOLMFOBPJA);
				if (IPCIEHBENOB == null)
				{
					PGJKIKKCAPJ = "AVG 背景 Prefab 加载失败 path=" + AIAFJJENNMK;
					return false;
				}
				IPCIEHBENOB.name = (string.IsNullOrWhiteSpace(LOFOELMBDBM) ? "BackgroundPrefab" : LOFOELMBDBM);
				BJNPIGJPLCC = LOFOELMBDBM;
				IPCIEHBENOB.transform.SetSiblingIndex(PMPBDDFOKEE.transform.GetSiblingIndex() + 1);
				if (IPCIEHBENOB.transform is RectTransform rectTransform)
				{
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
				return true;
			}
			catch (Exception ex)
			{
				NGBEMLFJFPM();
				PGJKIKKCAPJ = "AVG 背景 Prefab 加载异常 path=" + AIAFJJENNMK + ": " + ex.Message;
				return false;
			}
		}
		NGBEMLFJFPM();
		return JFDFLNNAEHD(LOFOELMBDBM, AIAFJJENNMK, GMMOMGEMNBG: true, Vector2.zero, out PGJKIKKCAPJ);
	}

	public void NGBEMLFJFPM()
	{
		BJNPIGJPLCC = null;
		DarKovAVGShaderTween.ECLACEIMMMJ(PMPBDDFOKEE.gameObject);
		if (IPCIEHBENOB != null)
		{
			DarKovAVGShaderTween.ECLACEIMMMJ(IPCIEHBENOB);
			NPNALBMDEMA(IPCIEHBENOB);
			IPCIEHBENOB = null;
		}
		PMPBDDFOKEE.texture = null;
		PMPBDDFOKEE.gameObject.SetActive(value: false);
	}

	public bool HAHEOJMIAFE(string LOFOELMBDBM, string AIAFJJENNMK, out string PGJKIKKCAPJ)
	{
		return HAHEOJMIAFE(LOFOELMBDBM, AIAFJJENNMK, string.Empty, Vector2.zero, 0, null, out PGJKIKKCAPJ);
	}

	public bool JFDFLNNAEHD(string LOFOELMBDBM, string AIAFJJENNMK, bool GMMOMGEMNBG, Vector2 OPADFCOKLIM, string ILCCKGIIDBC, Vector2 NKJFMHFMHEM, int JCFLHOFHHJD, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrWhiteSpace(AIAFJJENNMK))
		{
			PGJKIKKCAPJ = "AVG 图像资源未解析 name=" + LOFOELMBDBM;
			return false;
		}
		try
		{
			Texture texture = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture>(AIAFJJENNMK);
			if (texture == null)
			{
				PGJKIKKCAPJ = "AVG 图像加载失败 path=" + AIAFJJENNMK;
				return false;
			}
			if (GMMOMGEMNBG)
			{
				DarKovAVGShaderTween.ECLACEIMMMJ(PMPBDDFOKEE.gameObject);
				BJNPIGJPLCC = LOFOELMBDBM;
				PMPBDDFOKEE.texture = texture;
				PMPBDDFOKEE.gameObject.SetActive(value: true);
				return true;
			}
			KGGMMKFDBLG(LOFOELMBDBM);
			GameObject gameObject = new GameObject(string.IsNullOrEmpty(LOFOELMBDBM) ? "Item" : LOFOELMBDBM, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
			RectTransform rectTransform = NJELGNFMNCE(ILCCKGIIDBC, NKJFMHFMHEM, JCFLHOFHHJD);
			gameObject.layer = rectTransform.gameObject.layer;
			gameObject.transform.SetParent(rectTransform, worldPositionStays: false);
			RectTransform rectTransform2 = (RectTransform)gameObject.transform;
			Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform2.anchorMin = anchorMin;
			rectTransform2.sizeDelta = new Vector2(texture.width, texture.height);
			rectTransform2.anchoredPosition = OPADFCOKLIM;
			gameObject.GetComponent<RawImage>().texture = texture;
			IFKLGJPBMOM.set_Item(LOFOELMBDBM ?? string.Empty, gameObject);
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "AVG 图像加载异常 path=" + AIAFJJENNMK + ": " + ex.Message;
			return false;
		}
	}

	public void FDNEIHLKGGJ()
	{
		foreach (GameObject item in HHFOKILAPHL("All"))
		{
			DarKovAVGShaderTween.ONDBKMNLPHI(item);
		}
		foreach (NHCDEHJKDEM item2 in EJEACMMFOAA)
		{
			item2.IBNGOMEDHEE();
		}
		EJEACMMFOAA.Clear();
	}

	public void EACIFHPMAPI(float NLEPJEHDPIN, Vector2 MKEMAJFGGCH)
	{
		AOOLMFOBPJA.localScale = Vector3.one * Mathf.Max(0.01f, NLEPJEHDPIN);
		AOOLMFOBPJA.anchoredPosition = MKEMAJFGGCH;
	}

	public bool JFBFMKHAOMO(string LOFOELMBDBM, Vector2 OPADFCOKLIM, float MKLGCENPBKL)
	{
		AOJOGOPOFKP CS_0024_003C_003E8__locals16 = new AOJOGOPOFKP();
		CS_0024_003C_003E8__locals16.position = OPADFCOKLIM;
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || value == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals16.transform = value.transform;
		CS_0024_003C_003E8__locals16.to = ((CS_0024_003C_003E8__locals16.transform is RectTransform rectTransform) ? rectTransform.anchoredPosition : ((Vector2)CS_0024_003C_003E8__locals16.transform.localPosition));
		if (CS_0024_003C_003E8__locals16.transform is RectTransform rectTransform2)
		{
			rectTransform2.anchoredPosition = CS_0024_003C_003E8__locals16.position;
		}
		else
		{
			CS_0024_003C_003E8__locals16.transform.localPosition = CS_0024_003C_003E8__locals16.position;
		}
		BHMDPPFOCGH(MKLGCENPBKL, (float t) =>
		{
			if (!(CS_0024_003C_003E8__locals16.transform == null))
			{
				if (CS_0024_003C_003E8__locals16.transform is RectTransform rectTransform3)
				{
					rectTransform3.anchoredPosition = Vector2.Lerp(CS_0024_003C_003E8__locals16.position, CS_0024_003C_003E8__locals16.to, t);
				}
				else
				{
					CS_0024_003C_003E8__locals16.transform.localPosition = Vector2.Lerp(CS_0024_003C_003E8__locals16.position, CS_0024_003C_003E8__locals16.to, t);
				}
			}
		});
		return true;
	}

	public bool BPBOHGOIJPA(string LOFOELMBDBM, float NCAKKBGLALN, float MKLGCENPBKL)
	{
		BOPIPOAHNMD CS_0024_003C_003E8__locals9 = new BOPIPOAHNMD();
		CS_0024_003C_003E8__locals9.alpha = NCAKKBGLALN;
		if (!JHBMJCJBEFF(LOFOELMBDBM, out CS_0024_003C_003E8__locals9.graphic))
		{
			return false;
		}
		CS_0024_003C_003E8__locals9.from = CS_0024_003C_003E8__locals9.graphic.color.a;
		BHMDPPFOCGH(MKLGCENPBKL, (float value) =>
		{
			if (!(CS_0024_003C_003E8__locals9.graphic == null))
			{
				Color color = CS_0024_003C_003E8__locals9.graphic.color;
				color.a = Mathf.Lerp(CS_0024_003C_003E8__locals9.from, Mathf.Clamp01(CS_0024_003C_003E8__locals9.alpha), value);
				CS_0024_003C_003E8__locals9.graphic.color = color;
			}
		});
		return true;
	}

	private static RectTransform OHOFBEEOMIJ(string LOFOELMBDBM, Transform NMMILDIJDLE)
	{
		RectTransform component = new GameObject(LOFOELMBDBM, typeof(RectTransform)).GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		Vector2 offsetMin = (component.offsetMax = Vector2.zero);
		component.offsetMin = offsetMin;
		return component;
	}

	public void JPDOEHNCOCN(string LOFOELMBDBM, float NCAKKBGLALN)
	{
		if (IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value))
		{
			Graphic componentInChildren = value.GetComponentInChildren<Graphic>(includeInactive: true);
			if (!(componentInChildren == null))
			{
				Color color = componentInChildren.color;
				color.a = Mathf.Clamp01(NCAKKBGLALN);
				componentInChildren.color = color;
			}
		}
	}

	private void BHMDPPFOCGH(float MKLGCENPBKL, Action<float> GHMDDJNJGPG)
	{
		if (MKLGCENPBKL <= 0f)
		{
			GHMDDJNJGPG(1f);
		}
		else
		{
			EJEACMMFOAA.Add(new NHCDEHJKDEM(MKLGCENPBKL, GHMDDJNJGPG));
		}
	}

	public void DEOLLNNHLHF(Color DEMILDDLMBN, float NCAKKBGLALN)
	{
		DEMILDDLMBN.a = Mathf.Clamp01(NCAKKBGLALN);
		OMIFGNEEOPI.color = DEMILDDLMBN;
		OMIFGNEEOPI.gameObject.SetActive(DEMILDDLMBN.a > 0.001f);
	}

	public bool GKODDJLCCEA(string LOFOELMBDBM, string EFKLPICPEEE, float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL)
	{
		bool result = false;
		foreach (GameObject item in HHFOKILAPHL(LOFOELMBDBM))
		{
			if (!DarKovAVGShaderTween.AEHJKHEBCMB(item, EFKLPICPEEE, FEJNILNCPEL, BHPNAHLMIHE, MKLGCENPBKL, out var _))
			{
				return false;
			}
			result = true;
		}
		return result;
	}

	private IEnumerable<Material> NKLEHCLDDIG(string LOFOELMBDBM, string EFKLPICPEEE)
	{
		JNMPMAFMLJP CS_0024_003C_003E8__locals2 = new JNMPMAFMLJP();
		CS_0024_003C_003E8__locals2.property = EFKLPICPEEE;
		List<Graphic> list = new List<Graphic>();
		Graphic GMJCMGJNLKM;
		if (string.Equals(LOFOELMBDBM, "All", StringComparison.OrdinalIgnoreCase) || string.Equals(LOFOELMBDBM, "全部", StringComparison.OrdinalIgnoreCase))
		{
			if (IPCIEHBENOB != null)
			{
				list.AddRange(IPCIEHBENOB.GetComponentsInChildren<Graphic>(includeInactive: true));
			}
			else if (PMPBDDFOKEE != null)
			{
				list.Add(PMPBDDFOKEE);
			}
			list.AddRange(IFKLGJPBMOM.Values.Where((GameObject go) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ != -63)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}).SelectMany((GameObject go) => go.GetComponentsInChildren<Graphic>(includeInactive: true)));
		}
		else if (JHBMJCJBEFF(LOFOELMBDBM, out GMJCMGJNLKM))
		{
			list.Add(GMJCMGJNLKM);
		}
		return (from item in list
			select item.material into material
			where material != null && material.HasProperty(CS_0024_003C_003E8__locals2.property)
			select material).Distinct();
	}

	public bool NGNFANHPOLD(string LOFOELMBDBM, bool KHDMIEMOGPJ)
	{
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value))
		{
			return false;
		}
		if (KHDMIEMOGPJ)
		{
			value.transform.SetAsLastSibling();
		}
		else
		{
			value.transform.SetAsFirstSibling();
		}
		return true;
	}

	public bool NDEPLDIBLCL(string LOFOELMBDBM)
	{
		Transform transform = null;
		if (IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value))
		{
			transform = value.transform;
		}
		else if (string.Equals(LOFOELMBDBM, "背景", StringComparison.OrdinalIgnoreCase) || string.Equals(LOFOELMBDBM, "Background", StringComparison.OrdinalIgnoreCase))
		{
			transform = FDPFIFHMNDK;
		}
		if (transform == null || !KCNNOLIDKOK.TryGetValue(transform, out var value2))
		{
			return false;
		}
		value2.OFCHJEBIIKP();
		KCNNOLIDKOK.Remove(transform);
		return true;
	}

	private static void BFBADCOFBBE(GameObject IIHMKDNGOAA, int MOOIAKONNFG)
	{
		if (IIHMKDNGOAA == null)
		{
			return;
		}
		IIHMKDNGOAA.layer = MOOIAKONNFG;
		foreach (Transform item in IIHMKDNGOAA.transform)
		{
			BFBADCOFBBE(item.gameObject, MOOIAKONNFG);
		}
	}

	public bool LCBCDHHELOD(string LOFOELMBDBM, Vector2 OPADFCOKLIM, float NLEPJEHDPIN, float MKLGCENPBKL)
	{
		LEDILOPKHEJ CS_0024_003C_003E8__locals18 = new LEDILOPKHEJ();
		CS_0024_003C_003E8__locals18.position = OPADFCOKLIM;
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || value == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals18.transform = value.transform;
		CS_0024_003C_003E8__locals18.fromPosition = ((CS_0024_003C_003E8__locals18.transform is RectTransform rectTransform) ? rectTransform.anchoredPosition : ((Vector2)CS_0024_003C_003E8__locals18.transform.localPosition));
		CS_0024_003C_003E8__locals18.fromScale = CS_0024_003C_003E8__locals18.transform.localScale;
		CS_0024_003C_003E8__locals18.toScale = Vector3.one * Mathf.Max(0.01f, NLEPJEHDPIN);
		BHMDPPFOCGH(MKLGCENPBKL, (float t) =>
		{
			if (!(CS_0024_003C_003E8__locals18.transform == null))
			{
				if (CS_0024_003C_003E8__locals18.transform is RectTransform rectTransform2)
				{
					rectTransform2.anchoredPosition = Vector2.Lerp(CS_0024_003C_003E8__locals18.fromPosition, CS_0024_003C_003E8__locals18.position, t);
				}
				else
				{
					CS_0024_003C_003E8__locals18.transform.localPosition = Vector2.Lerp(CS_0024_003C_003E8__locals18.fromPosition, CS_0024_003C_003E8__locals18.position, t);
				}
				CS_0024_003C_003E8__locals18.transform.localScale = Vector3.Lerp(CS_0024_003C_003E8__locals18.fromScale, CS_0024_003C_003E8__locals18.toScale, t);
			}
		});
		return true;
	}

	private static void MIKCCKMIGDI(GameObject IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			ParticleSystem[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			foreach (ParticleSystem obj in componentsInChildren)
			{
				obj.Clear(withChildren: true);
				obj.Play(withChildren: true);
			}
		}
	}

	public bool BNOEJEOFLMI(string LOFOELMBDBM, float MKLGCENPBKL, float FIKGBNBAOAI, float POCDAAGHMCP, float JHEENGKIABB, int GAEBINCMKIO)
	{
		Transform transform = null;
		if (IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value))
		{
			transform = value.transform;
		}
		else if (string.Equals(LOFOELMBDBM, "背景", StringComparison.OrdinalIgnoreCase) || string.Equals(LOFOELMBDBM, "Background", StringComparison.OrdinalIgnoreCase))
		{
			transform = FDPFIFHMNDK;
		}
		if (transform == null)
		{
			return false;
		}
		KCNNOLIDKOK.set_Item(transform, new MHIEEOPEOOA(transform, MKLGCENPBKL, FIKGBNBAOAI, POCDAAGHMCP, JHEENGKIABB, GAEBINCMKIO));
		return true;
	}

	public bool EMNCNMBACCD(string LOFOELMBDBM, float? FBLKFLFEGKO, float? AKLJBIAOCOD, float MKLGCENPBKL)
	{
		AJNJCDFNPIK CS_0024_003C_003E8__locals11 = new AJNJCDFNPIK();
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || value == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals11.transform = value.transform;
		CS_0024_003C_003E8__locals11.fromScale = CS_0024_003C_003E8__locals11.transform.localScale;
		CS_0024_003C_003E8__locals11.toScale = new Vector3(FBLKFLFEGKO.HasValue ? Mathf.Max(0f, FBLKFLFEGKO.Value) : CS_0024_003C_003E8__locals11.fromScale.x, AKLJBIAOCOD.HasValue ? Mathf.Max(0f, AKLJBIAOCOD.Value) : CS_0024_003C_003E8__locals11.fromScale.y, CS_0024_003C_003E8__locals11.fromScale.z);
		BHMDPPFOCGH(MKLGCENPBKL, (float t) =>
		{
			if (CS_0024_003C_003E8__locals11.transform != null)
			{
				CS_0024_003C_003E8__locals11.transform.localScale = Vector3.Lerp(CS_0024_003C_003E8__locals11.fromScale, CS_0024_003C_003E8__locals11.toScale, t);
			}
		});
		return true;
	}

	public bool AAKBLCPEIDI(string LOFOELMBDBM, Vector2 NLEPJEHDPIN, float MKLGCENPBKL)
	{
		HIHDFPMOEKO CS_0024_003C_003E8__locals11 = new HIHDFPMOEKO();
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || value == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals11.transform = value.transform;
		CS_0024_003C_003E8__locals11.to = CS_0024_003C_003E8__locals11.transform.localScale;
		CS_0024_003C_003E8__locals11.from = new Vector3(Mathf.Max(0f, NLEPJEHDPIN.x), Mathf.Max(0f, NLEPJEHDPIN.y), CS_0024_003C_003E8__locals11.to.z);
		CS_0024_003C_003E8__locals11.transform.localScale = CS_0024_003C_003E8__locals11.from;
		BHMDPPFOCGH(MKLGCENPBKL, (float t) =>
		{
			if (CS_0024_003C_003E8__locals11.transform != null)
			{
				CS_0024_003C_003E8__locals11.transform.localScale = Vector3.Lerp(CS_0024_003C_003E8__locals11.from, CS_0024_003C_003E8__locals11.to, t);
			}
		});
		return true;
	}

	public static DarKovAVGPresentation CPHAJOBJLKL(RectTransform KEDMNFDCKGM = null, Transform OJEGNHLFMIE = null)
	{
		GameObject gameObject = new GameObject("DarKovAVGPresentation", typeof(RectTransform));
		if (OJEGNHLFMIE != null)
		{
			gameObject.transform.SetParent(OJEGNHLFMIE, worldPositionStays: false);
			gameObject.transform.SetAsFirstSibling();
		}
		else
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		DarKovAVGPresentation darKovAVGPresentation = gameObject.AddComponent<DarKovAVGPresentation>();
		darKovAVGPresentation.EILNGONPAIC = KEDMNFDCKGM;
		darKovAVGPresentation.EHGBJDGIILL = OJEGNHLFMIE != null;
		darKovAVGPresentation.LCDPGLOIAGK();
		return darKovAVGPresentation;
	}

	public void KGMHJINBNED()
	{
		EJEACMMFOAA.Clear();
		foreach (MHIEEOPEOOA value in KCNNOLIDKOK.Values)
		{
			value.OFCHJEBIIKP();
		}
		KCNNOLIDKOK.Clear();
		foreach (KeyValuePair<string, GameObject> item in IFKLGJPBMOM)
		{
			AMEMLICPEJL(item.Value);
		}
		IFKLGJPBMOM.Clear();
		KMCCGHPCIDF.Clear();
		BNMICLBFLEC.Clear();
		NGBEMLFJFPM();
		DEOLLNNHLHF(Color.black, 0f);
		EACIFHPMAPI(1f, Vector2.zero);
		LBLDLGMGLDM();
		FEGHLMAHFOF("End", string.Empty);
		PBFFJGGCJIH.LHLLJJPBAPF();
	}

	public bool DHCEFBGJOEN(string LOFOELMBDBM, float IMBDBDFDNLH)
	{
		string[] array = new string[3] { "_Blur", "_BlurSize", "_Radius" };
		foreach (string eFKLPICPEEE in array)
		{
			List<Material> list = NKLEHCLDDIG(LOFOELMBDBM, eFKLPICPEEE).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			foreach (Material item in list)
			{
				item.SetFloat(eFKLPICPEEE, IMBDBDFDNLH);
			}
			return true;
		}
		return false;
	}

	public bool CMLLDKOJABO(string LOFOELMBDBM, string MGECHKNIMJO)
	{
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || string.IsNullOrWhiteSpace(MGECHKNIMJO))
		{
			return false;
		}
		Animator componentInChildren = value.GetComponentInChildren<Animator>(includeInactive: true);
		if (componentInChildren == null)
		{
			return false;
		}
		componentInChildren.SetTrigger(MGECHKNIMJO);
		return true;
	}

	public bool PANNDKHIFJE(string LOFOELMBDBM, Vector2 OPADFCOKLIM, float MKLGCENPBKL)
	{
		FCFLFKCIKFC CS_0024_003C_003E8__locals12 = new FCFLFKCIKFC();
		CS_0024_003C_003E8__locals12.position = OPADFCOKLIM;
		if (!IFKLGJPBMOM.TryGetValue(LOFOELMBDBM ?? string.Empty, out var value) || value == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals12.transform = value.transform;
		CS_0024_003C_003E8__locals12.fromPosition = ((CS_0024_003C_003E8__locals12.transform is RectTransform rectTransform) ? rectTransform.anchoredPosition : ((Vector2)CS_0024_003C_003E8__locals12.transform.localPosition));
		BHMDPPFOCGH(MKLGCENPBKL, (float t) =>
		{
			if (!(CS_0024_003C_003E8__locals12.transform == null))
			{
				if (CS_0024_003C_003E8__locals12.transform is RectTransform rectTransform2)
				{
					rectTransform2.anchoredPosition = Vector2.Lerp(CS_0024_003C_003E8__locals12.fromPosition, CS_0024_003C_003E8__locals12.position, t);
				}
				else
				{
					CS_0024_003C_003E8__locals12.transform.localPosition = Vector2.Lerp(CS_0024_003C_003E8__locals12.fromPosition, CS_0024_003C_003E8__locals12.position, t);
				}
			}
		});
		return true;
	}

	private void AMEMLICPEJL(GameObject PJIBLJBPEAO)
	{
		if (!(PJIBLJBPEAO == null))
		{
			DarKovAVGShaderTween.ECLACEIMMMJ(PJIBLJBPEAO);
			BNMICLBFLEC.Remove(PJIBLJBPEAO);
			if (KMCCGHPCIDF.TryGetValue(PJIBLJBPEAO, out var value))
			{
				KMCCGHPCIDF.Remove(PJIBLJBPEAO);
				NPNALBMDEMA(value);
				UnityEngine.Object.Destroy(PJIBLJBPEAO);
			}
			else
			{
				NPNALBMDEMA(PJIBLJBPEAO);
			}
		}
	}

	public void BCDANIFDOMP(DarKovAVGOptionData GMIPMGAEFIL, Action<int> AEGBDPPNNHC)
	{
		DKMADENDAFJ dKMADENDAFJ = new DKMADENDAFJ();
		dKMADENDAFJ.selected = AEGBDPPNNHC;
		LBLDLGMGLDM();
		if (GMIPMGAEFIL?.items == null || GMIPMGAEFIL.items.Count == 0)
		{
			return;
		}
		BFGHBBNLEHP.gameObject.SetActive(value: true);
		for (int i = 0; i < GMIPMGAEFIL.items.Count; i++)
		{
			IKPJIMBDNLB CS_0024_003C_003E8__locals4 = new IKPJIMBDNLB();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = dKMADENDAFJ;
			CS_0024_003C_003E8__locals4.index = i;
			GameObject gameObject = new GameObject($"Option_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
			gameObject.transform.SetParent(BFGHBBNLEHP, worldPositionStays: false);
			gameObject.GetComponent<Image>().color = new Color(0.06f, 0.07f, 0.08f, 0.92f);
			gameObject.GetComponent<LayoutElement>().preferredHeight = 58f;
			gameObject.GetComponent<Button>().onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1.selected?.Invoke(CS_0024_003C_003E8__locals4.index);
			});
			GameObject gameObject2 = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			RectTransform rectTransform = (RectTransform)gameObject2.transform;
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = new Vector2(20f, 8f);
			rectTransform.offsetMax = new Vector2(-20f, -8f);
			Text component = gameObject2.GetComponent<Text>();
			component.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			component.fontSize = 24;
			component.color = Color.white;
			component.alignment = TextAnchor.MiddleLeft;
			component.text = GMIPMGAEFIL.items.get_Item(i).text;
		}
	}

	public bool HAHEOJMIAFE(string LOFOELMBDBM, string AIAFJJENNMK, string ILCCKGIIDBC, Vector2 NKJFMHFMHEM, int JCFLHOFHHJD, float? CAOAPJAAPHP, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrWhiteSpace(AIAFJJENNMK))
		{
			PGJKIKKCAPJ = "AVG Prefab 资源未解析 name=" + LOFOELMBDBM;
			return false;
		}
		GameObject gameObject = null;
		try
		{
			KGGMMKFDBLG(LOFOELMBDBM);
			RectTransform rectTransform = NJELGNFMNCE(ILCCKGIIDBC, NKJFMHFMHEM, JCFLHOFHHJD);
			gameObject = new GameObject(string.IsNullOrEmpty(LOFOELMBDBM) ? "Particle" : LOFOELMBDBM);
			gameObject.layer = rectTransform.gameObject.layer;
			gameObject.transform.SetParent(rectTransform, worldPositionStays: false);
			gameObject.transform.localPosition = (CAOAPJAAPHP.HasValue ? new Vector3(CAOAPJAAPHP.Value - NKJFMHFMHEM.x, 0f, 0f) : Vector3.zero);
			GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AIAFJJENNMK, gameObject.transform);
			if (gameObject2 == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				PGJKIKKCAPJ = "AVG Prefab 加载失败 path=" + AIAFJJENNMK;
				return false;
			}
			BFBADCOFBBE(gameObject2, rectTransform.gameObject.layer);
			BBLEJNMGHKJ(gameObject2, JCFLHOFHHJD);
			IFKLGJPBMOM.set_Item(LOFOELMBDBM ?? string.Empty, gameObject);
			KMCCGHPCIDF.set_Item(gameObject, gameObject2);
			BNMICLBFLEC.Add(gameObject);
			MIKCCKMIGDI(gameObject2);
			return true;
		}
		catch (Exception ex)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			PGJKIKKCAPJ = "AVG Prefab 加载异常 path=" + AIAFJJENNMK + ": " + ex.Message;
			return false;
		}
	}
}
