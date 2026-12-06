using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class SpineEffectController : MonoBehaviour
{
	public enum NIAPFFGHNHP
	{
		TurnOff,
		Selectable,
		Selected
	}

	[CompilerGenerated]
	private sealed class KPHHICANEJG
	{
		public float time;

		public float lerp;

		public Color color;

		public SpineEffectController _003C_003E4__this;

		internal float ADENJBKHHKK()
		{
			return time;
		}

		public KPHHICANEJG()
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

		internal void ONNECFKJENF(float x)
		{
			time = x;
		}

		internal void FEGEKNPPDCB()
		{
			lerp = 1f - 2f * Math.Abs(0.5f - time);
			color = Color.Lerp(Color.white, _003C_003E4__this.m_AttackedColor, lerp);
			Material[] materials = _003C_003E4__this.LJNHDOOCNNK.materials;
			for (int i = 0; i < materials.Length; i++)
			{
				materials[i].SetColor(_003C_003E4__this.FMPLPDPDCAN, color);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HDFHLCONKKM
	{
		public Color color;

		public SpineEffectController _003C_003E4__this;

		public HDFHLCONKKM()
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

		internal void GHJCLECJDJO(float x)
		{
			color.a = x;
		}

		internal float FPOALFMPFGA()
		{
			return color.a;
		}

		internal void OFIHMNODNKK()
		{
			_003C_003E4__this.HLAPNPDBGII.SetColor(_003C_003E4__this.FMPLPDPDCAN, color);
		}
	}

	private Mesh PMHGDCFPNCA;

	private Material GIDIDJBIHBP;

	private Material HLAPNPDBGII;

	private Material GECDCMFPKGM;

	private InteractiveContourOutliner NGCJKJLHIBP;

	public Color m_AttackedColor = Color.red;

	private Shader DFCOAJGIEEC;

	private Shader MFIKLEIKLCO;

	private Shader COKPHKLPEOP;

	private Color JEBIJGKOLKP = Color.clear;

	private MeshRenderer GMCKKNMAHLB;

	private MeshRenderer LJNHDOOCNNK;

	private bool DGMADCFBCAA;

	private bool GEIAIIMFMHP;

	private bool MBAMFBILLDC;

	private bool KFLOLHPDLPL = true;

	private int GMBKMGNIKND;

	private int JCBBMNBPHPD;

	private int MDNPFDJJPBD;

	private int JLEMBGHJKGC;

	private int MCNJCALECBE;

	private int OAFHGKICKBA;

	private int FMPLPDPDCAN;

	private Shader IMHJJFHNEGO;

	private bool GBEMFFPEMNO;

	private float KFPENCBOHID;

	private float MOODHJBAIGF;

	private float EGPAFLAIMMP;

	private Action<SpineEffectController> HMFAECKMBIO;

	private Action<SpineEffectController> DNNBCNHFHEF;

	private void LHHNLIMKJJO(float GCNNILCAMAF)
	{
		if (GBEMFFPEMNO)
		{
			if (HMFAECKMBIO == null)
			{
				return;
			}
			HMFAECKMBIO(this);
		}
		KFPENCBOHID += GCNNILCAMAF;
		if (KFPENCBOHID - MOODHJBAIGF - EGPAFLAIMMP > 0f)
		{
			GBEMFFPEMNO = true;
		}
		if (DNNBCNHFHEF != null)
		{
			DNNBCNHFHEF(this);
		}
	}

	private void OAMJKKONMHM()
	{
		KFPENCBOHID = 0f;
		EGPAFLAIMMP = 1f;
		DNNBCNHFHEF = (SpineEffectController ACCGGGPIHAM) =>
		{
			NGLJKCEOIAM(OLOGAJCFGGI());
		};
		HMFAECKMBIO = (SpineEffectController ACCGGGPIHAM) =>
		{
			OAMJKKONMHM();
		};
		GBEMFFPEMNO = false;
	}

	[CompilerGenerated]
	private void IBJFGGFPGJC(SpineEffectController ACCGGGPIHAM)
	{
		OAMJKKONMHM();
	}

	public void JIOBDPLJEBO(float MKLGCENPBKL)
	{
		KPHHICANEJG CS_0024_003C_003E8__locals12 = new KPHHICANEJG();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.time = 0f;
		DOTween.To(() => CS_0024_003C_003E8__locals12.time, (float x) =>
		{
			CS_0024_003C_003E8__locals12.time = x;
		}, 1f, MKLGCENPBKL).OnUpdate(() =>
		{
			CS_0024_003C_003E8__locals12.lerp = 1f - 2f * Math.Abs(0.5f - CS_0024_003C_003E8__locals12.time);
			CS_0024_003C_003E8__locals12.color = Color.Lerp(Color.white, CS_0024_003C_003E8__locals12._003C_003E4__this.m_AttackedColor, CS_0024_003C_003E8__locals12.lerp);
			Material[] materials = CS_0024_003C_003E8__locals12._003C_003E4__this.LJNHDOOCNNK.materials;
			for (int i = 0; i < materials.Length; i++)
			{
				materials[i].SetColor(CS_0024_003C_003E8__locals12._003C_003E4__this.FMPLPDPDCAN, CS_0024_003C_003E8__locals12.color);
			}
		}).SetTarget(this);
	}

	[CompilerGenerated]
	private void LMMCLOKKNBC(SpineEffectController ACCGGGPIHAM)
	{
		NGLJKCEOIAM(OLOGAJCFGGI());
	}

	public void LNJKFAHNNBH(NIAPFFGHNHP PAPJDGEPNMB)
	{
		KFLOLHPDLPL = true;
		if (PAPJDGEPNMB == NIAPFFGHNHP.TurnOff)
		{
			FEGDAPOLGMC();
			return;
		}
		Color dEMILDDLMBN = new Color(0.85f, 0.85f, 0.85f);
		if (PAPJDGEPNMB == NIAPFFGHNHP.Selected)
		{
			dEMILDDLMBN = Color.yellow;
		}
		HMEAOPGLGBD(dEMILDDLMBN);
	}

	private void NGLJKCEOIAM(float HNCOOLDLPDC, float JEIEHKDLOCH = 0.35f)
	{
		HNCOOLDLPDC = (0.5f - Mathf.Abs(HNCOOLDLPDC - 0.5f)) * JEIEHKDLOCH * 2f;
		HLAPNPDBGII.SetFloat(OAFHGKICKBA, HNCOOLDLPDC);
	}

	private float OLOGAJCFGGI()
	{
		if (KFPENCBOHID > MOODHJBAIGF)
		{
			return (KFPENCBOHID - MOODHJBAIGF) * 1f / EGPAFLAIMMP;
		}
		return 0f;
	}

	private void Awake()
	{
		if (DFCOAJGIEEC == null)
		{
			DFCOAJGIEEC = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/Spine-Skeleton-OutlineOnly-URP-New.shader");
		}
		MeshFilter component = GetComponent<MeshFilter>();
		if (component != null)
		{
			PMHGDCFPNCA = component.sharedMesh;
			LJNHDOOCNNK = GetComponent<MeshRenderer>();
			HLAPNPDBGII = LJNHDOOCNNK.sharedMaterial;
			GECDCMFPKGM = LJNHDOOCNNK.material;
			GIDIDJBIHBP = UnityEngine.Object.Instantiate(GECDCMFPKGM);
			IMHJJFHNEGO = HLAPNPDBGII.shader;
		}
		GMBKMGNIKND = Shader.PropertyToID("_MainTex");
		JCBBMNBPHPD = Shader.PropertyToID("_OutlineReferenceTexWidth");
		MDNPFDJJPBD = Shader.PropertyToID("_OutlineWidth");
		JLEMBGHJKGC = Shader.PropertyToID("_OutlineColorIntensity");
		MCNJCALECBE = Shader.PropertyToID("_OutlineColor");
		OAFHGKICKBA = Shader.PropertyToID("_FillPhase");
		FMPLPDPDCAN = Shader.PropertyToID("_MainColor");
		DGMADCFBCAA = false;
		MBAMFBILLDC = false;
		MOODHJBAIGF = 0f;
		GBEMFFPEMNO = true;
	}

	private void FixedUpdate()
	{
		LHHNLIMKJJO(Time.fixedDeltaTime);
	}

	public void HMEAOPGLGBD(Color DEMILDDLMBN)
	{
		BBADAMMOCGO();
		if (!KFLOLHPDLPL)
		{
			GIDIDJBIHBP.renderQueue = GECDCMFPKGM.renderQueue - 1;
		}
		if (KFLOLHPDLPL)
		{
			NGCJKJLHIBP.enabled = true;
			return;
		}
		GMCKKNMAHLB.enabled = true;
		GIDIDJBIHBP.SetColor(MCNJCALECBE, DEMILDDLMBN);
	}

	private void OnDestroy()
	{
		if (JEBIJGKOLKP != Color.clear)
		{
			HLAPNPDBGII.SetColor(FMPLPDPDCAN, JEBIJGKOLKP);
		}
		if (DFCOAJGIEEC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DFCOAJGIEEC);
			DFCOAJGIEEC = null;
		}
		if (MFIKLEIKLCO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MFIKLEIKLCO);
			MFIKLEIKLCO = null;
		}
		if (COKPHKLPEOP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(COKPHKLPEOP);
			COKPHKLPEOP = null;
		}
		DOTween.Kill(this);
	}

	public void FKMJHCHEDEK(float MKLGCENPBKL)
	{
		HDFHLCONKKM CS_0024_003C_003E8__locals7 = new HDFHLCONKKM();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		LJNHDOOCNNK.sharedMaterial = HLAPNPDBGII;
		JEBIJGKOLKP = HLAPNPDBGII.GetColor(FMPLPDPDCAN);
		CS_0024_003C_003E8__locals7.color = JEBIJGKOLKP;
		DOTween.To(() => CS_0024_003C_003E8__locals7.color.a, (float x) =>
		{
			CS_0024_003C_003E8__locals7.color.a = x;
		}, 0f, MKLGCENPBKL).OnUpdate(() =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.HLAPNPDBGII.SetColor(CS_0024_003C_003E8__locals7._003C_003E4__this.FMPLPDPDCAN, CS_0024_003C_003E8__locals7.color);
		});
	}

	public void BCKNIOOMPJF(bool NMBFAHLNFFF, Color EOGEDDFNELD)
	{
		KFLOLHPDLPL = false;
		if (NMBFAHLNFFF)
		{
			if (COKPHKLPEOP == null)
			{
				COKPHKLPEOP = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/Spine-Skeleton-URP.shader");
			}
			GECDCMFPKGM.shader = COKPHKLPEOP;
			HMEAOPGLGBD(EOGEDDFNELD);
		}
		else
		{
			FEGDAPOLGMC();
		}
	}

	private void BBADAMMOCGO()
	{
		if (DGMADCFBCAA)
		{
			return;
		}
		if (KFLOLHPDLPL)
		{
			NGCJKJLHIBP = transform.GetComponent<InteractiveContourOutliner>();
			if (NGCJKJLHIBP == null)
			{
				NGCJKJLHIBP = transform.gameObject.AddComponent<InteractiveContourOutliner>();
			}
			NGCJKJLHIBP.enabled = true;
			DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.Spine);
			DGMADCFBCAA = true;
			return;
		}
		GIDIDJBIHBP.shader = DFCOAJGIEEC;
		GameObject gameObject = new GameObject("Outline");
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.AddComponent<MeshFilter>().mesh = PMHGDCFPNCA;
		GMCKKNMAHLB = gameObject.AddComponent<MeshRenderer>();
		GMCKKNMAHLB.material = GIDIDJBIHBP;
		GMCKKNMAHLB.shadowCastingMode = ShadowCastingMode.Off;
		Texture texture = GIDIDJBIHBP.GetTexture(GMBKMGNIKND);
		int value = ((texture.width < texture.height) ? texture.height : texture.width);
		GIDIDJBIHBP.SetInt(JCBBMNBPHPD, value);
		GIDIDJBIHBP.SetFloat(MDNPFDJJPBD, 10f);
		GIDIDJBIHBP.SetFloat(JLEMBGHJKGC, 3.3f);
		GIDIDJBIHBP.SetFloat(MDNPFDJJPBD, 8.5f);
		GIDIDJBIHBP.renderQueue = GECDCMFPKGM.renderQueue - 1;
		DGMADCFBCAA = true;
	}

	public void MGGEBMCELBO(bool NMBFAHLNFFF)
	{
		if (MBAMFBILLDC == NMBFAHLNFFF)
		{
			return;
		}
		MBAMFBILLDC = NMBFAHLNFFF;
		if (!GEIAIIMFMHP)
		{
			if (MFIKLEIKLCO == null)
			{
				MFIKLEIKLCO = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/GamePlayPlugins/Spine/spine-runtime/Runtime/spine-unity/Shaders/Spine-Skeleton-Fill.shader");
			}
			HLAPNPDBGII.SetColor("_FillColor", new Color(0.14f, 0.78f, 0.14f));
			GEIAIIMFMHP = true;
		}
		if (NMBFAHLNFFF)
		{
			HLAPNPDBGII.shader = MFIKLEIKLCO;
			OAMJKKONMHM();
			return;
		}
		HLAPNPDBGII.shader = IMHJJFHNEGO;
		GBEMFFPEMNO = true;
		DNNBCNHFHEF = null;
		HMFAECKMBIO = null;
	}

	public void FEGDAPOLGMC()
	{
		if (DGMADCFBCAA)
		{
			if (KFLOLHPDLPL)
			{
				NGCJKJLHIBP.enabled = false;
				return;
			}
			GECDCMFPKGM.shader = IMHJJFHNEGO;
			GMCKKNMAHLB.enabled = false;
		}
	}
}
