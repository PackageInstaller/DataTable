using UnityEngine;
using UnityEngine.Profiling;

namespace XGPUParticle;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class XGPUParticlePlayer : MonoBehaviour
{
	public XGPUParticleData GPUParticleData;

	public Material[] RandomMaterials;

	public bool PlayOnAwake = true;

	public int SimulateFramerate = 60;

	public float TimeScale = 1f;

	public bool IsLoop;

	public float LoopInterval;

	public int SkipFrameCount;

	public float StartWaitTime;

	private bool FNLIOIBFDFH = true;

	private FANAIDNKFJF AGJGCDIDOIH = FANAIDNKFJF.Stopped;

	private MeshFilter FJFJAOFCPHN;

	private MeshRenderer KHGBLHKHELF;

	private float DAJCDMAMFBD;

	private float HPIHJEBNDCC;

	private float HFGHGKMAADF;

	private float CKEFLDCPIBP;

	private float GPBABPCGFLG;

	private float CGOBFDLIMCG;

	private Material KPLPJDBALIG;

	private int KCPLOLPBHGH;

	private void JDNLAOGINGC()
	{
		if (!Application.isPlaying)
		{
			GPBABPCGFLG = Mathf.Clamp(Time.realtimeSinceStartup - CGOBFDLIMCG, 0f, 1f / 60f);
		}
		GPBABPCGFLG *= Time.timeScale * TimeScale;
		CGOBFDLIMCG = Time.realtimeSinceStartup;
		if (AGJGCDIDOIH == FANAIDNKFJF.Playing)
		{
			CKEFLDCPIBP += GPBABPCGFLG;
		}
	}

	public void Reset(bool ABIFNFEAIOP = false)
	{
		FJFJAOFCPHN.sharedMesh = null;
		DAJCDMAMFBD = 0f;
		HPIHJEBNDCC = 0f;
		FNLIOIBFDFH = !ABIFNFEAIOP;
		HFGHGKMAADF = 0f;
	}

	private void Start()
	{
		FJFJAOFCPHN = GetComponent<MeshFilter>();
		KHGBLHKHELF = GetComponent<MeshRenderer>();
	}

	private void Update()
	{
		HBBCDMFFPAK();
	}

	private void HBBCDMFFPAK()
	{
		if (AGJGCDIDOIH != FANAIDNKFJF.Playing || RandomMaterials == null)
		{
			return;
		}
		int num = RandomMaterials.Length;
		float num2 = Time.deltaTime * Time.timeScale * TimeScale;
		float num3 = (FNLIOIBFDFH ? (DAJCDMAMFBD - StartWaitTime) : DAJCDMAMFBD);
		if (num3 >= 0f && GPUParticleData != null && num > 0 && KHGBLHKHELF != null && FJFJAOFCPHN != null)
		{
			int num4 = Mathf.FloorToInt(num3 * (float)SimulateFramerate);
			float num5 = (float)GPUParticleData.AllParticleInfos.Count / GPUParticleData.bakeTime / (float)SimulateFramerate;
			int num6 = Mathf.FloorToInt((float)num4 * num5);
			float value = (float)num4 * num5 - (float)num6;
			if (num6 >= GPUParticleData.StartFrame + SkipFrameCount && num6 < GPUParticleData.EndFrame)
			{
				XGPUParticleInfo xGPUParticleInfo = NMIMIMJALBO(num6);
				if (xGPUParticleInfo != null)
				{
					int num7 = Random.Range(0, num - 1);
					Material source = RandomMaterials[num7];
					if (KPLPJDBALIG == null || KCPLOLPBHGH != num7)
					{
						KPLPJDBALIG = new Material(source);
					}
					KHGBLHKHELF.material = KPLPJDBALIG;
					KCPLOLPBHGH = num7;
					FPGNECLLGIH(KPLPJDBALIG, GPUParticleData.BlendMode);
					BDOENEBHOOK(KPLPJDBALIG, GPUParticleData.ParticleType, GPUParticleData.UseMainTex);
					KPLPJDBALIG.SetFloat("_ColorIntensity", GPUParticleData.ColorIntensity);
					KPLPJDBALIG.SetFloat("_VelocityScale", GPUParticleData.VelocityScale);
					KPLPJDBALIG.SetFloat("_AspectRatio", GPUParticleData.AspectRatio);
					KPLPJDBALIG.SetFloat("_Progress", value);
					Mesh mesh = xGPUParticleInfo.Mesh;
					FJFJAOFCPHN.sharedMesh = mesh;
				}
			}
			else
			{
				HPIHJEBNDCC += num2;
				if (IsLoop)
				{
					if (HPIHJEBNDCC >= LoopInterval)
					{
						HBGHGKJEBNF(ABIFNFEAIOP: true);
					}
				}
				else
				{
					OFCHJEBIIKP();
				}
			}
		}
		DAJCDMAMFBD += num2;
	}

	public long MOIHCMNEMLG()
	{
		long num = 0L;
		if (GPUParticleData != null)
		{
			foreach (XGPUParticleInfo allParticleInfo in GPUParticleData.AllParticleInfos)
			{
				num += Profiler.GetRuntimeMemorySizeLong(allParticleInfo.Mesh);
			}
		}
		return num;
	}

	public void FPHPIGPBFAB()
	{
		if (AGJGCDIDOIH == FANAIDNKFJF.Playing)
		{
			AGJGCDIDOIH = FANAIDNKFJF.Paused;
		}
	}

	private void OnEnable()
	{
		if (PlayOnAwake)
		{
			PADJHECFOCO();
		}
	}

	private void FPGNECLLGIH(Material DJJEAPHOLIM, NBCAAPFHIGL ONPKJKDBPOO)
	{
		if (!(DJJEAPHOLIM == null))
		{
			switch (ONPKJKDBPOO)
			{
			case NBCAAPFHIGL.Alpha:
				DJJEAPHOLIM.SetInt("_SrcBlend", 5);
				DJJEAPHOLIM.SetInt("_DstBlend", 10);
				break;
			case NBCAAPFHIGL.Additive:
				DJJEAPHOLIM.SetInt("_SrcBlend", 1);
				DJJEAPHOLIM.SetInt("_DstBlend", 1);
				break;
			case NBCAAPFHIGL.Screen:
				DJJEAPHOLIM.SetInt("_SrcBlend", 2);
				DJJEAPHOLIM.SetInt("_DstBlend", 1);
				break;
			case NBCAAPFHIGL.Premultiplied:
				DJJEAPHOLIM.SetInt("_SrcBlend", 1);
				DJJEAPHOLIM.SetInt("_DstBlend", 10);
				break;
			case NBCAAPFHIGL.Subtractive:
				DJJEAPHOLIM.SetInt("_SrcBlend", 5);
				DJJEAPHOLIM.SetInt("_DstBlend", 10);
				break;
			case NBCAAPFHIGL.Multiply:
				DJJEAPHOLIM.SetInt("_SrcBlend", 2);
				DJJEAPHOLIM.SetInt("_DstBlend", 10);
				break;
			case NBCAAPFHIGL.CutOff:
			case NBCAAPFHIGL.Opaque:
				break;
			}
		}
	}

	public void OFCHJEBIIKP(bool ABIFNFEAIOP = false)
	{
		AGJGCDIDOIH = FANAIDNKFJF.Stopped;
		Reset(ABIFNFEAIOP);
	}

	private XGPUParticleInfo NMIMIMJALBO(int PMPFKPHJBBP)
	{
		foreach (XGPUParticleInfo allParticleInfo in GPUParticleData.AllParticleInfos)
		{
			if (PMPFKPHJBBP >= allParticleInfo.StartFrame && PMPFKPHJBBP < allParticleInfo.EndFrame)
			{
				return allParticleInfo;
			}
		}
		return null;
	}

	public int CMGLOGDGKJE()
	{
		if (FJFJAOFCPHN != null && FJFJAOFCPHN.sharedMesh != null)
		{
			int vertexCount = FJFJAOFCPHN.sharedMesh.vertexCount;
			switch (GPUParticleData.ParticleType)
			{
			case KKHJNEPPNPC.Triangle:
				return vertexCount / 3;
			case KKHJNEPPNPC.Billboard:
			case KKHJNEPPNPC.HorizontalBillboard:
			case KKHJNEPPNPC.StretchedBillboard:
				return vertexCount / 4 * 2;
			case KKHJNEPPNPC.StretchedTail:
				return vertexCount / 5 * 3;
			default:
				Debug.LogError("暂不支持该类型的粒子：" + GPUParticleData.ParticleType);
				return 0;
			}
		}
		return 0;
	}

	public void HBGHGKJEBNF(bool ABIFNFEAIOP = false)
	{
		OFCHJEBIIKP(ABIFNFEAIOP);
		PADJHECFOCO();
	}

	private void OnDrawGizmosSelected()
	{
		if (FJFJAOFCPHN != null && FJFJAOFCPHN.sharedMesh != null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireCube(transform.position, FJFJAOFCPHN.sharedMesh.bounds.size);
		}
	}

	private void BDOENEBHOOK(Material DJJEAPHOLIM, KKHJNEPPNPC KLNFMDJPIDN, bool APOMGBKGMCG)
	{
		if (APOMGBKGMCG)
		{
			DJJEAPHOLIM.DisableKeyword("DISABLE_MAIN");
		}
		else
		{
			DJJEAPHOLIM.EnableKeyword("DISABLE_MAIN");
		}
		DJJEAPHOLIM.DisableKeyword("POINT");
		DJJEAPHOLIM.DisableKeyword("TRIANGLE");
		DJJEAPHOLIM.DisableKeyword("BILLBOARD");
		DJJEAPHOLIM.DisableKeyword("H_BILLBORD");
		DJJEAPHOLIM.DisableKeyword("V_BILLBOARD");
		DJJEAPHOLIM.DisableKeyword("TS_BILLBOARD");
		DJJEAPHOLIM.DisableKeyword("S_BILLBOARD");
		DJJEAPHOLIM.DisableKeyword("MESH");
		DJJEAPHOLIM.DisableKeyword("ANIMATED_MESH");
		switch (KLNFMDJPIDN)
		{
		case KKHJNEPPNPC.Point:
			DJJEAPHOLIM.EnableKeyword("POINT");
			break;
		case KKHJNEPPNPC.Triangle:
			DJJEAPHOLIM.EnableKeyword("TRIANGLE");
			break;
		case KKHJNEPPNPC.Billboard:
			DJJEAPHOLIM.EnableKeyword("BILLBOARD");
			break;
		case KKHJNEPPNPC.HorizontalBillboard:
			DJJEAPHOLIM.EnableKeyword("H_BILLBORD");
			break;
		case KKHJNEPPNPC.VerticalBillboard:
			DJJEAPHOLIM.EnableKeyword("V_BILLBOARD");
			break;
		case KKHJNEPPNPC.StretchedTail:
			DJJEAPHOLIM.EnableKeyword("TS_BILLBOARD");
			break;
		case KKHJNEPPNPC.StretchedBillboard:
			DJJEAPHOLIM.EnableKeyword("S_BILLBOARD");
			break;
		case KKHJNEPPNPC.Mesh:
			DJJEAPHOLIM.EnableKeyword("MESH");
			break;
		}
	}

	public int AJHNFLNJPIB()
	{
		if (FJFJAOFCPHN != null && FJFJAOFCPHN.sharedMesh != null)
		{
			int vertexCount = FJFJAOFCPHN.sharedMesh.vertexCount;
			switch (GPUParticleData.ParticleType)
			{
			case KKHJNEPPNPC.Triangle:
				return vertexCount / 3;
			case KKHJNEPPNPC.Billboard:
			case KKHJNEPPNPC.HorizontalBillboard:
			case KKHJNEPPNPC.StretchedBillboard:
				return vertexCount / 4;
			case KKHJNEPPNPC.StretchedTail:
				return vertexCount / 5;
			default:
				Debug.LogError("暂不支持该类型的粒子：" + GPUParticleData.ParticleType);
				return 0;
			}
		}
		return 0;
	}

	public void PADJHECFOCO()
	{
		if (AGJGCDIDOIH == FANAIDNKFJF.Paused)
		{
			AGJGCDIDOIH = FANAIDNKFJF.Playing;
		}
		if (AGJGCDIDOIH == FANAIDNKFJF.Stopped)
		{
			AGJGCDIDOIH = FANAIDNKFJF.Playing;
			HFGHGKMAADF = CKEFLDCPIBP;
		}
	}

	private void OnDisable()
	{
		OFCHJEBIIKP();
	}
}
