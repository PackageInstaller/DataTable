using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Renderer))]
public class InteractivePaintTarget : MonoBehaviour
{
	public enum LACPLIEONID
	{
		global,
		separate
	}

	public enum FHKMCEBJLBF
	{
		_64 = 0x40,
		_128 = 0x80,
		_256 = 0x100,
		_512 = 0x200,
		_1024 = 0x400,
		_2048 = 0x800
	}

	[Tooltip("绘制的Mask图尺寸")]
	public FHKMCEBJLBF m_TextureSize = FHKMCEBJLBF._128;

	[Tooltip("对应Renderer中的材质索引[注意不要超出范围!]")]
	public int MaterialIndex;

	[Range(0f, 8f)]
	[Tooltip("扩展边界像素避免UV接缝")]
	public float m_ExtendUVIslandPixel = 1f;

	private RenderTexture EBLEDNMIBFL;

	private RenderTexture KMPCBMBKMGO;

	private Renderer DILPHDJAIMG;

	private bool PLBCECIMPKO;

	public Shader pinterShader;

	public Shader extendShader;

	private CommandBuffer IPGDKGJKDNO;

	private Material OFEEHACLAGG;

	private Material JPPFCKPEIIN;

	private Material IMIGBIAIDHI;

	public RenderTexture NEIGHNDNDKE()
	{
		return EBLEDNMIBFL;
	}

	private void OnDisable()
	{
		NBMKBIPOCDH.IMEHFOJFKKB.BILIFJEMDGA(this);
		if (PLBCECIMPKO)
		{
			IMIGBIAIDHI.DisableKeyword(GGHGJJOLADO.OOLJLHPGDKP);
			ADPDPCHHLEF(0f);
			KMPCBMBKMGO.Release();
			EBLEDNMIBFL.Release();
			PLBCECIMPKO = false;
		}
	}

	public void JJDPBKPJAIG(float MKEMAJFGGCH)
	{
		IMIGBIAIDHI.SetFloat(POFNDIAEJJE.NEPBONAEHJD, MKEMAJFGGCH);
	}

	public void NJMEMJOCFFA(Vector3 HIBJHKBGELE, Color DEMILDDLMBN, float KKLLNAOJDIL = 1f, float HDJBOOBOEOO = 0.5f, float BPDEJAEAEIP = 0.5f)
	{
		if (!PLBCECIMPKO)
		{
			LANNIOKHNDP();
		}
		if (IPGDKGJKDNO != null && !(OFEEHACLAGG == null) && !(IMIGBIAIDHI == null))
		{
			OFEEHACLAGG.SetFloat(POFNDIAEJJE.IDCDLHBNLNF, 0f);
			OFEEHACLAGG.SetVector(POFNDIAEJJE.ENDAKAIFEBL, HIBJHKBGELE);
			OFEEHACLAGG.SetFloat(POFNDIAEJJE.OPOGFGFBILB, HDJBOOBOEOO);
			OFEEHACLAGG.SetFloat(POFNDIAEJJE.HCIIMLKPAND, BPDEJAEAEIP);
			OFEEHACLAGG.SetFloat(POFNDIAEJJE.MFALPFBLOGC, KKLLNAOJDIL);
			OFEEHACLAGG.SetTexture(POFNDIAEJJE.EFKBPIHENMG, EBLEDNMIBFL);
			OFEEHACLAGG.SetColor(POFNDIAEJJE.BNFDEBIACPH, DEMILDDLMBN);
			JPPFCKPEIIN.SetFloat(POFNDIAEJJE.NECPEOAPENE, m_ExtendUVIslandPixel);
			JPPFCKPEIIN.SetTexture(POFNDIAEJJE.EFKBPIHENMG, KMPCBMBKMGO);
			IPGDKGJKDNO.SetRenderTarget(KMPCBMBKMGO);
			IPGDKGJKDNO.DrawRenderer(DILPHDJAIMG, OFEEHACLAGG, 0);
			IPGDKGJKDNO.Blit(KMPCBMBKMGO, EBLEDNMIBFL, JPPFCKPEIIN, 0);
			Graphics.ExecuteCommandBuffer(IPGDKGJKDNO);
			IPGDKGJKDNO.Clear();
		}
	}

	public RenderTexture BJHBIGDCOFG()
	{
		return KMPCBMBKMGO;
	}

	private void Awake()
	{
		if (pinterShader == null)
		{
			pinterShader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/InteractivePaint/TexturePainter.shader");
		}
		if (extendShader == null)
		{
			extendShader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/effect/InteractivePaint/ExtendIslands.shader");
		}
		if (OFEEHACLAGG == null)
		{
			OFEEHACLAGG = new Material(pinterShader);
		}
		if (JPPFCKPEIIN == null)
		{
			JPPFCKPEIIN = new Material(extendShader);
		}
		DILPHDJAIMG = GetComponent<Renderer>();
		Material[] materials = DILPHDJAIMG.materials;
		if (MaterialIndex >= materials.Length || MaterialIndex < 0)
		{
			MaterialIndex = 0;
		}
		IMIGBIAIDHI = materials[MaterialIndex];
		if (IPGDKGJKDNO == null)
		{
			IPGDKGJKDNO = new CommandBuffer();
			IPGDKGJKDNO.name = "CommmandBuffer - " + gameObject.name;
		}
	}

	public Renderer MNEDMFGCKFP()
	{
		return DILPHDJAIMG;
	}

	private void OnEnable()
	{
		NBMKBIPOCDH.IMEHFOJFKKB.OEPAMKNHIDJ(this);
	}

	public void ADPDPCHHLEF(float HFKMIODMPFL)
	{
		IMIGBIAIDHI.SetFloat(POFNDIAEJJE.HBIAMDOLFAB, HFKMIODMPFL);
		JPPFCKPEIIN.SetFloat(POFNDIAEJJE.HBIAMDOLFAB, HFKMIODMPFL);
		if (HFKMIODMPFL > 0f)
		{
			IMIGBIAIDHI.EnableKeyword(GGHGJJOLADO.OOLJLHPGDKP);
		}
	}

	private void LANNIOKHNDP()
	{
		EBLEDNMIBFL = new RenderTexture((int)m_TextureSize, (int)m_TextureSize, 0);
		EBLEDNMIBFL.filterMode = FilterMode.Bilinear;
		KMPCBMBKMGO = new RenderTexture((int)m_TextureSize, (int)m_TextureSize, 0);
		KMPCBMBKMGO.filterMode = FilterMode.Bilinear;
		IMIGBIAIDHI.SetTexture(POFNDIAEJJE.MAKEJOOBALK, EBLEDNMIBFL);
		IMIGBIAIDHI.EnableKeyword(GGHGJJOLADO.OOLJLHPGDKP);
		PLBCECIMPKO = true;
	}

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(pinterShader);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(extendShader);
		Object.Destroy(OFEEHACLAGG);
		Object.Destroy(JPPFCKPEIIN);
	}
}
