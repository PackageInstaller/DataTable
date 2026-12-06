using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/Lib/UI/AdvBgTransition")]
public class AdvBgTransition : MonoBehaviour, IMaterialModifier, IMeshModifier
{
	[CompilerGenerated]
	private sealed class JGLGLOFEGMK
	{
		public AdvBgTransition _003C_003E4__this;

		public float multi;

		public Action onComplete;

		internal void PBBKMLCOCDJ(Timer x)
		{
			_003C_003E4__this.KKGEHCPMFDC.material = _003C_003E4__this.DPDFFCDAAGB;
			UnityEngine.Object.Destroy(_003C_003E4__this.FPBLDEELLAG);
			_003C_003E4__this.FPBLDEELLAG = null;
			onComplete();
		}

		internal void MKGFPMACHJJ(Timer x)
		{
			_003C_003E4__this.LBBFPOCHJFM = x.Time01Inverse * multi;
			_003C_003E4__this.KKGEHCPMFDC.material.SetFloat(_003C_003E4__this.CLFBDJOLNMH, _003C_003E4__this.LBBFPOCHJFM);
		}

		public JGLGLOFEGMK()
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
	private sealed class BKEPNEFEKOG
	{
		public AdvBgTransition _003C_003E4__this;

		public float multi;

		public Action onComplete;

		public BKEPNEFEKOG()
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

		internal void OKAALAKJBDE(Timer x)
		{
			_003C_003E4__this.KKGEHCPMFDC.material = _003C_003E4__this.DPDFFCDAAGB;
			UnityEngine.Object.Destroy(_003C_003E4__this.FPBLDEELLAG);
			_003C_003E4__this.FPBLDEELLAG = null;
			onComplete();
		}

		internal void BADICPDELAE(Timer x)
		{
			_003C_003E4__this.LBBFPOCHJFM = x.Time01 * multi;
			_003C_003E4__this.KKGEHCPMFDC.material.SetFloat(_003C_003E4__this.CLFBDJOLNMH, _003C_003E4__this.LBBFPOCHJFM);
		}
	}

	private MaskableGraphic IEELGIJIDAL;

	[SerializeField]
	private Texture ruleTexture;

	[Range(0f, 1f)]
	[SerializeField]
	private float strengh;

	[SerializeField]
	private bool unscaledTime;

	private string CLFBDJOLNMH;

	[CompilerGenerated]
	private bool JKKFNNICINN__BackingField;

	[CompilerGenerated]
	private Material PHBAHNELHMJ__BackingField;

	[CompilerGenerated]
	private Timer JDHADKPIAFA__BackingField;

	public MaskableGraphic KKGEHCPMFDC
	{
		get
		{
			if (IEELGIJIDAL == null)
			{
				KKGEHCPMFDC = GetComponentInChildren<MaskableGraphic>(includeInactive: true);
			}
			if (IEELGIJIDAL == null)
			{
				KKGEHCPMFDC = GetComponent<MaskableGraphic>();
			}
			return IEELGIJIDAL;
		}
		set
		{
			IEELGIJIDAL = value;
			DPDFFCDAAGB = IEELGIJIDAL.material;
			KKGEHCPMFDC.SetMaterialDirty();
		}
	}

	public float LBBFPOCHJFM
	{
		get
		{
			return strengh;
		}
		set
		{
			if (!Mathf.Approximately(strengh, value))
			{
				strengh = value;
				KKGEHCPMFDC.SetMaterialDirty();
			}
		}
	}

	public bool DHHDKOGNDKF
	{
		get
		{
			return unscaledTime;
		}
		set
		{
			unscaledTime = value;
		}
	}

	public bool MIOANMEJPLO
	{
		[CompilerGenerated]
		get
		{
			return JKKFNNICINN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JKKFNNICINN__BackingField = value;
		}
	}

	private Material DPDFFCDAAGB
	{
		[CompilerGenerated]
		get
		{
			return PHBAHNELHMJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PHBAHNELHMJ__BackingField = value;
		}
	}

	private Timer FPBLDEELLAG
	{
		[CompilerGenerated]
		get
		{
			return JDHADKPIAFA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JDHADKPIAFA__BackingField = value;
		}
	}

	public void EIMPFKIJNNH()
	{
		if (!(FPBLDEELLAG == null))
		{
			FPBLDEELLAG.SkipToEnd();
		}
	}

	public void COLHMLNDJJL(Material GBHHJDCNCLH, string CLFBDJOLNMH, float LMPKNNDBFFF, float LDFDKFBCNIF, float IKDMCMAJABG, Action NBMEINEPCOJ)
	{
		if (GBHHJDCNCLH != null)
		{
			KKGEHCPMFDC.material = GBHHJDCNCLH;
		}
		this.CLFBDJOLNMH = CLFBDJOLNMH;
		COLHMLNDJJL(LMPKNNDBFFF, LDFDKFBCNIF, IKDMCMAJABG, NBMEINEPCOJ);
	}

	public void FFHIKPPMJHA(float LMPKNNDBFFF, float LDFDKFBCNIF, float IKDMCMAJABG, Action NBMEINEPCOJ)
	{
		JGLGLOFEGMK CS_0024_003C_003E8__locals13 = new JGLGLOFEGMK();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.multi = IKDMCMAJABG;
		CS_0024_003C_003E8__locals13.onComplete = NBMEINEPCOJ;
		if (FPBLDEELLAG != null)
		{
			Debug.LogError("MultipleFade");
		}
		FPBLDEELLAG = gameObject.AddComponent<Timer>();
		FPBLDEELLAG.StartTimer(LMPKNNDBFFF, DHHDKOGNDKF, null, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.LBBFPOCHJFM = x.Time01Inverse * CS_0024_003C_003E8__locals13.multi;
			CS_0024_003C_003E8__locals13._003C_003E4__this.KKGEHCPMFDC.material.SetFloat(CS_0024_003C_003E8__locals13._003C_003E4__this.CLFBDJOLNMH, CS_0024_003C_003E8__locals13._003C_003E4__this.LBBFPOCHJFM);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.KKGEHCPMFDC.material = CS_0024_003C_003E8__locals13._003C_003E4__this.DPDFFCDAAGB;
			UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals13._003C_003E4__this.FPBLDEELLAG);
			CS_0024_003C_003E8__locals13._003C_003E4__this.FPBLDEELLAG = null;
			CS_0024_003C_003E8__locals13.onComplete();
		});
	}

	public Material GetModifiedMaterial(Material CDKKFAKPFEM)
	{
		CDKKFAKPFEM.SetFloat(CLFBDJOLNMH, LBBFPOCHJFM);
		return CDKKFAKPFEM;
	}

	public void FFHIKPPMJHA(Material GBHHJDCNCLH, string CLFBDJOLNMH, float LMPKNNDBFFF, float LDFDKFBCNIF, float IKDMCMAJABG, Action NBMEINEPCOJ)
	{
		if (GBHHJDCNCLH != null)
		{
			KKGEHCPMFDC.material = GBHHJDCNCLH;
		}
		this.CLFBDJOLNMH = CLFBDJOLNMH;
		FFHIKPPMJHA(LMPKNNDBFFF, LDFDKFBCNIF, IKDMCMAJABG, NBMEINEPCOJ);
	}

	public void COLHMLNDJJL(float LMPKNNDBFFF, float LDFDKFBCNIF, float IKDMCMAJABG, Action NBMEINEPCOJ)
	{
		BKEPNEFEKOG CS_0024_003C_003E8__locals13 = new BKEPNEFEKOG();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.multi = IKDMCMAJABG;
		CS_0024_003C_003E8__locals13.onComplete = NBMEINEPCOJ;
		if (FPBLDEELLAG != null)
		{
			Debug.LogError("MultipleFade");
		}
		FPBLDEELLAG = gameObject.AddComponent<Timer>();
		FPBLDEELLAG.StartTimer(LMPKNNDBFFF, DHHDKOGNDKF, null, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.LBBFPOCHJFM = x.Time01 * CS_0024_003C_003E8__locals13.multi;
			CS_0024_003C_003E8__locals13._003C_003E4__this.KKGEHCPMFDC.material.SetFloat(CS_0024_003C_003E8__locals13._003C_003E4__this.CLFBDJOLNMH, CS_0024_003C_003E8__locals13._003C_003E4__this.LBBFPOCHJFM);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.KKGEHCPMFDC.material = CS_0024_003C_003E8__locals13._003C_003E4__this.DPDFFCDAAGB;
			UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals13._003C_003E4__this.FPBLDEELLAG);
			CS_0024_003C_003E8__locals13._003C_003E4__this.FPBLDEELLAG = null;
			CS_0024_003C_003E8__locals13.onComplete();
		}, LDFDKFBCNIF);
	}

	public void ModifyMesh(VertexHelper IMKMEEMFBJP)
	{
		if (enabled)
		{
			Rect rect = KKGEHCPMFDC.rectTransform.rect;
			Vector2 pivot = KKGEHCPMFDC.rectTransform.pivot;
			float width = rect.width;
			float height = rect.height;
			UIVertex vertex = default;
			for (int i = 0; i < IMKMEEMFBJP.currentVertCount; i++)
			{
				IMKMEEMFBJP.PopulateUIVertex(ref vertex, i);
				vertex.uv1 = new Vector2(vertex.position.x / width + pivot.x, vertex.position.y / height + pivot.y);
				IMKMEEMFBJP.SetUIVertex(vertex, i);
			}
		}
	}

	public AdvBgTransition()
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

	public void ModifyMesh(Mesh CEMFPDKCEDH)
	{
		using VertexHelper vertexHelper = new VertexHelper(CEMFPDKCEDH);
		ModifyMesh(vertexHelper);
		vertexHelper.FillMesh(CEMFPDKCEDH);
	}

	private void Awake()
	{
		KKGEHCPMFDC.SetAllDirty();
	}
}
