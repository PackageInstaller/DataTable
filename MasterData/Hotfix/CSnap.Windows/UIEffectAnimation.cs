using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class UIEffectAnimation : MonoBehaviour
{
	public Animator animator;

	public Animation anim;

	public bool bIsAnimControl;

	private Material Mat;

	[SerializeField]
	private bool InstantiateThisMat;

	private Material InstantiateMat;

	private bool Instantiated;

	public bool m_Override;

	private bool m_IsMaskable;

	private Image m_Image;

	public string _Color0Prop;

	public Color _Color0 = Color.white;

	private int _Color0ID;

	public string _Color1Prop;

	public Color _Color1 = Color.white;

	private int _Color1ID;

	public string _Color2Prop;

	public Color _Color2 = Color.white;

	private int _Color2ID;

	public string _Vector0Prop;

	public Vector4 _Vector0;

	private int _Vector0ID;

	public string _Vector1Prop;

	public Vector4 _Vector1;

	private int _Vector1ID;

	public string _Vector2Prop;

	public Vector4 _Vector2;

	private int _Vector2ID;

	public string _Float0Prop;

	public float _Float0;

	private int _Float0ID;

	public string _Float1Prop;

	public float _Float1;

	private int _Float1ID;

	public string _Float2Prop;

	public float _Float2;

	private int _Float2ID;

	public string _Float3Prop;

	public float _Float3;

	private int _Float3ID;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		if ((bool)InstantiateMat)
		{
			Object.Destroy(InstantiateMat);
		}
	}

	private void OnEnable()
	{
		if (null == Mat)
		{
			Mat = GetComponent<Graphic>()?.material;
		}
		RunInstantiateMat();
		if (null == Mat)
		{
			Debug.LogError(gameObject.name + "用于UI动画的材质球不能为空");
		}
		GetPorpIDs();
		if (bIsAnimControl)
		{
			if (anim == null)
			{
				anim = GetComponentInParent<Animation>();
			}
			if (animator == null)
			{
				animator = GetComponentInParent<Animator>();
			}
		}
	}

	private void RunInstantiateMat()
	{
		if (!InstantiateThisMat || Mat == null || Instantiated)
		{
			return;
		}
		Instantiated = true;
		InstantiateMat = new Material(Mat);
		Graphic component = gameObject.GetComponent<Graphic>();
		if ((bool)component)
		{
			component.material = InstantiateMat;
			if (component is Image)
			{
				m_Image = component as Image;
				if (m_Image.maskable)
				{
					m_IsMaskable = true;
				}
			}
		}
		Mat = InstantiateMat;
	}

	private void GetPorpIDs()
	{
		_Color0ID = GetPorpID(_Color0Prop);
		_Color1ID = GetPorpID(_Color1Prop);
		_Color2ID = GetPorpID(_Color2Prop);
		_Vector0ID = GetPorpID(_Vector0Prop);
		_Vector1ID = GetPorpID(_Vector1Prop);
		_Vector2ID = GetPorpID(_Vector2Prop);
		_Float0ID = GetPorpID(_Float0Prop);
		_Float1ID = GetPorpID(_Float1Prop);
		_Float2ID = GetPorpID(_Float2Prop);
		_Float3ID = GetPorpID(_Float3Prop);
	}

	private int GetPorpID(string propProp)
	{
		if (!string.IsNullOrWhiteSpace(propProp))
		{
			return Shader.PropertyToID(propProp);
		}
		return -1;
	}

	private void UpdatePropRuntime()
	{
		if (m_IsMaskable)
		{
			if (_Color0ID != -1)
			{
				m_Image.materialForRendering.SetColor(_Color0ID, _Color0);
			}
			if (_Color1ID != -1)
			{
				m_Image.materialForRendering.SetColor(_Color1ID, _Color1);
			}
			if (_Color2ID != -1)
			{
				m_Image.materialForRendering.SetColor(_Color2ID, _Color2);
			}
			if (_Vector0ID != -1)
			{
				m_Image.materialForRendering.SetVector(_Vector0ID, _Vector0);
			}
			if (_Vector1ID != -1)
			{
				m_Image.materialForRendering.SetVector(_Vector1ID, _Vector1);
			}
			if (_Vector2ID != -1)
			{
				m_Image.materialForRendering.SetVector(_Vector2ID, _Vector2);
			}
			if (_Float0ID != -1)
			{
				m_Image.materialForRendering.SetFloat(_Float0ID, _Float0);
			}
			if (_Float1ID != -1)
			{
				m_Image.materialForRendering.SetFloat(_Float1ID, _Float1);
			}
			if (_Float2ID != -1)
			{
				m_Image.materialForRendering.SetFloat(_Float2ID, _Float2);
			}
			if (_Float3ID != -1)
			{
				m_Image.materialForRendering.SetFloat(_Float3ID, _Float3);
			}
		}
		else
		{
			if (_Color0ID != -1)
			{
				Mat.SetColor(_Color0ID, _Color0);
			}
			if (_Color1ID != -1)
			{
				Mat.SetColor(_Color1ID, _Color1);
			}
			if (_Color2ID != -1)
			{
				Mat.SetColor(_Color2ID, _Color2);
			}
			if (_Vector0ID != -1)
			{
				Mat.SetVector(_Vector0ID, _Vector0);
			}
			if (_Vector1ID != -1)
			{
				Mat.SetVector(_Vector1ID, _Vector1);
			}
			if (_Vector2ID != -1)
			{
				Mat.SetVector(_Vector2ID, _Vector2);
			}
			if (_Float0ID != -1)
			{
				Mat.SetFloat(_Float0ID, _Float0);
			}
			if (_Float1ID != -1)
			{
				Mat.SetFloat(_Float1ID, _Float1);
			}
			if (_Float2ID != -1)
			{
				Mat.SetFloat(_Float2ID, _Float2);
			}
			if (_Float3ID != -1)
			{
				Mat.SetFloat(_Float3ID, _Float3);
			}
		}
	}

	public void DoUpdate()
	{
		if (null == Mat)
		{
			Mat = GetComponent<Graphic>().material;
		}
		if (!(null == Mat) && !m_Override)
		{
			UpdatePropRuntime();
		}
	}

	private void Update()
	{
		if (bIsAnimControl)
		{
			if (anim != null && anim.isPlaying)
			{
				DoUpdate();
			}
			else if (animator != null && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
			{
				DoUpdate();
			}
		}
		else
		{
			DoUpdate();
		}
	}
}
