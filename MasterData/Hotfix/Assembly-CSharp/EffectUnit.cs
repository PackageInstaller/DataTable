using Ara;
using UnityEngine;

public class EffectUnit : MonoBehaviour
{
	public enum EDDFDCPHBKD
	{
		ParticleSystem = 1,
		TrailRender = 2,
		LineRender = 4,
		ScaleParticle = 8
	}

	public enum JNDCDKPHJJP
	{
		None,
		Material,
		TextureSheetAnimation,
		GameOjectActive
	}

	[HideInInspector]
	[SerializeField]
	private int _effectType;

	private TrailRenderer[] KPOLILDIKGA;

	private AraTrail[] GFMHNILCDBJ;

	private HNJBJEIAAKK[] AAFAAOIICLD;

	[HideInInspector]
	public float ScaleRatio = 1f;

	private Renderer BOBFEPCDDKD;

	[SerializeField]
	[HideInInspector]
	private JNDCDKPHJJP _counterType;

	[HideInInspector]
	public Object[] counterObject;

	public static int CountMatKey = Shader.PropertyToID("_Count");

	public AraTrail[] NMPKIEMHMHK => GFMHNILCDBJ;

	public HNJBJEIAAKK[] KPFPDKLBIJA => AAFAAOIICLD;

	public Renderer GCHAJGGNACH
	{
		get
		{
			if (BOBFEPCDDKD == null)
			{
				BOBFEPCDDKD = gameObject.GetComponent<Renderer>();
			}
			return BOBFEPCDDKD;
		}
	}

	public void HHGEHNDAANL(Vector3 IELCECJECBE, Vector3 AFEANGCIHIP)
	{
		if (CGIPBGJIIME(EDDFDCPHBKD.LineRender) && AAFAAOIICLD != null)
		{
			for (int i = 0; i < AAFAAOIICLD.Length; i++)
			{
				AAFAAOIICLD[i].HHGEHNDAANL(IELCECJECBE, AFEANGCIHIP);
			}
		}
		else
		{
			Debug.LogErrorFormat("特效脚本没有选择LineRender模式，或者特效中的LineEffect组件不存在,{0}", gameObject.name);
		}
	}

	public void ONKCBOEGJHL(bool ECACABAAFDJ)
	{
		switch (_counterType)
		{
		case JNDCDKPHJJP.Material:
		case JNDCDKPHJJP.TextureSheetAnimation:
		{
			Object[] array = counterObject;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is Component component)
				{
					component.gameObject.SetActive(ECACABAAFDJ);
				}
			}
			break;
		}
		case JNDCDKPHJJP.GameOjectActive:
		{
			Object[] array = counterObject;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is GameObject gameObject)
				{
					gameObject.SetActive(ECACABAAFDJ);
				}
			}
			break;
		}
		case JNDCDKPHJJP.None:
			break;
		}
	}

	public bool CGIPBGJIIME(EDDFDCPHBKD PAPJDGEPNMB)
	{
		return ((uint)_effectType & (uint)PAPJDGEPNMB) != 0;
	}

	private void Awake()
	{
		if (CGIPBGJIIME(EDDFDCPHBKD.TrailRender))
		{
			KPOLILDIKGA = GetComponentsInChildren<TrailRenderer>();
			GFMHNILCDBJ = GetComponentsInChildren<AraTrail>();
		}
		if (CGIPBGJIIME(EDDFDCPHBKD.LineRender))
		{
			AAFAAOIICLD = GetComponentsInChildren<HNJBJEIAAKK>();
		}
	}

	public void FCHMONJOOKD(int JFDBEBMJNEE, bool ECACABAAFDJ)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= counterObject.Length)
		{
			Debug.LogError("EffectUnit SetCountActive Static detection of array bounds,index:" + JFDBEBMJNEE);
			return;
		}
		Object obj = counterObject[JFDBEBMJNEE];
		switch (_counterType)
		{
		case JNDCDKPHJJP.Material:
		case JNDCDKPHJJP.TextureSheetAnimation:
			if (obj is Component component)
			{
				component.gameObject.SetActive(ECACABAAFDJ);
			}
			break;
		case JNDCDKPHJJP.GameOjectActive:
			if (obj is GameObject gameObject)
			{
				gameObject.SetActive(ECACABAAFDJ);
			}
			break;
		case JNDCDKPHJJP.None:
			break;
		}
	}

	public virtual void OCBNBFJDIHI(int NLEPJEHDPIN)
	{
		if (!(transform == null))
		{
			float num = (float)NLEPJEHDPIN * ScaleRatio;
			if (transform.localScale.x != num)
			{
				transform.localScale = new Vector3(num, num, num);
			}
		}
	}

	public void KIFAJOGAGAO(float IMBDBDFDNLH)
	{
		switch (_counterType)
		{
		case JNDCDKPHJJP.Material:
		{
			Object[] array = counterObject;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is Renderer renderer)
				{
					renderer.material.SetFloat(CountMatKey, IMBDBDFDNLH);
				}
			}
			break;
		}
		case JNDCDKPHJJP.TextureSheetAnimation:
		{
			Object[] array = counterObject;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is ParticleSystem { textureSheetAnimation: var textureSheetAnimation })
				{
					textureSheetAnimation.startFrame = IMBDBDFDNLH / (float)(textureSheetAnimation.numTilesX * textureSheetAnimation.numTilesY);
				}
			}
			break;
		}
		}
	}

	public virtual void HHGEHNDAANL(Transform CONEILLICCH, Transform IEELGIJIDAL)
	{
		if (CGIPBGJIIME(EDDFDCPHBKD.LineRender) && AAFAAOIICLD != null)
		{
			for (int i = 0; i < AAFAAOIICLD.Length; i++)
			{
				AAFAAOIICLD[i].HHGEHNDAANL(CONEILLICCH, IEELGIJIDAL);
			}
		}
		else
		{
			Debug.LogErrorFormat("特效脚本没有选择LineRender模式，或者特效中的LineEffect组件不存在,{0}", gameObject.name);
		}
	}

	public virtual void NBDIBENMLOH()
	{
		if (!CGIPBGJIIME(EDDFDCPHBKD.TrailRender) || KPOLILDIKGA == null)
		{
			return;
		}
		if (KPOLILDIKGA != null)
		{
			for (int i = 0; i < KPOLILDIKGA.Length; i++)
			{
				KPOLILDIKGA[i].Clear();
			}
		}
		if (GFMHNILCDBJ != null)
		{
			for (int j = 0; j < GFMHNILCDBJ.Length; j++)
			{
				GFMHNILCDBJ[j].NIJCKENBIHJ();
			}
		}
	}
}
