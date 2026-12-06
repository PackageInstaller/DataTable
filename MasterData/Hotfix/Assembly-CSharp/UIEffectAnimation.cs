using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class UIEffectAnimation : MonoBehaviour
{
	public Material Mat;

	public bool InstantiateThisMat;

	private Material COFMJNMJHHC;

	private bool HEGPCEOJOGL;

	public bool m_Override;

	private UIEffectAnimationManager OPNGEMKLNCN;

	public string _Color0Prop;

	public Color _Color0 = Color.white;

	private int OGMINKONACG;

	public string _Color1Prop;

	public Color _Color1 = Color.white;

	private int HNKGGJAIHNP;

	public string _Color2Prop;

	public Color _Color2 = Color.white;

	private int NEJDOGBDEOP;

	public string _Vector0Prop;

	public Vector4 _Vector0;

	private int AGJNCILNGPF;

	public string _Vector1Prop;

	public Vector4 _Vector1;

	private int GKHHPMOKDIL;

	public string _Vector2Prop;

	public Vector4 _Vector2;

	private int KEJNIBBILHB;

	public string _Float0Prop;

	public float _Float0;

	private int LELDKJFIKLF;

	public string _Float1Prop;

	public float _Float1;

	private int MMBPEDLHBJC;

	public string _Float2Prop;

	public float _Float2;

	private int GHGCNJNPPMD;

	public string _Float3Prop;

	public float _Float3;

	private int EHAGJAGBCFJ;

	private void OnDestroy()
	{
		if ((bool)OPNGEMKLNCN)
		{
			OPNGEMKLNCN.uiEffectAnimations.Remove(this);
		}
		if ((bool)COFMJNMJHHC)
		{
			Object.Destroy(COFMJNMJHHC);
		}
	}

	private void LateUpdate()
	{
		if (!(null == Mat) && !m_Override)
		{
			HNNMKFJNEHH();
		}
	}

	private void Awake()
	{
		foreach (UIEffectAnimationManager manager in UIEffectAnimationManager.managers)
		{
			if (transform.IsChildOf(manager.transform))
			{
				OPNGEMKLNCN = manager;
				OPNGEMKLNCN.uiEffectAnimations.Add(this);
				break;
			}
		}
	}

	private void OnEnable()
	{
		LEHEKJHHDBB();
		if (null == Mat)
		{
			Debug.LogError(gameObject.name + "用于UI动画的材质球不能为空");
		}
		HODPGHCMKGJ();
	}

	private void HNNMKFJNEHH()
	{
		if (OGMINKONACG != -1)
		{
			Mat.SetColor(OGMINKONACG, _Color0);
		}
		if (HNKGGJAIHNP != -1)
		{
			Mat.SetColor(HNKGGJAIHNP, _Color1);
		}
		if (NEJDOGBDEOP != -1)
		{
			Mat.SetColor(NEJDOGBDEOP, _Color2);
		}
		if (AGJNCILNGPF != -1)
		{
			Mat.SetVector(AGJNCILNGPF, _Vector0);
		}
		if (GKHHPMOKDIL != -1)
		{
			Mat.SetVector(GKHHPMOKDIL, _Vector1);
		}
		if (KEJNIBBILHB != -1)
		{
			Mat.SetVector(KEJNIBBILHB, _Vector2);
		}
		if (LELDKJFIKLF != -1)
		{
			Mat.SetFloat(LELDKJFIKLF, _Float0);
		}
		if (MMBPEDLHBJC != -1)
		{
			Mat.SetFloat(MMBPEDLHBJC, _Float1);
		}
		if (GHGCNJNPPMD != -1)
		{
			Mat.SetFloat(GHGCNJNPPMD, _Float2);
		}
		if (EHAGJAGBCFJ != -1)
		{
			Mat.SetFloat(EHAGJAGBCFJ, _Float3);
		}
	}

	private void HODPGHCMKGJ()
	{
		OGMINKONACG = KLEKANJCLIG(_Color0Prop);
		HNKGGJAIHNP = KLEKANJCLIG(_Color1Prop);
		NEJDOGBDEOP = KLEKANJCLIG(_Color2Prop);
		AGJNCILNGPF = KLEKANJCLIG(_Vector0Prop);
		GKHHPMOKDIL = KLEKANJCLIG(_Vector1Prop);
		KEJNIBBILHB = KLEKANJCLIG(_Vector2Prop);
		LELDKJFIKLF = KLEKANJCLIG(_Float0Prop);
		MMBPEDLHBJC = KLEKANJCLIG(_Float1Prop);
		GHGCNJNPPMD = KLEKANJCLIG(_Float2Prop);
		EHAGJAGBCFJ = KLEKANJCLIG(_Float3Prop);
	}

	private int KLEKANJCLIG(string POKNDDHCEIF)
	{
		if (!string.IsNullOrWhiteSpace(POKNDDHCEIF))
		{
			return Shader.PropertyToID(POKNDDHCEIF);
		}
		return -1;
	}

	private void LEHEKJHHDBB()
	{
		if (InstantiateThisMat && !(Mat == null) && !HEGPCEOJOGL)
		{
			HEGPCEOJOGL = true;
			COFMJNMJHHC = new Material(Mat);
			Graphic component = gameObject.GetComponent<Graphic>();
			if ((bool)component)
			{
				component.material = COFMJNMJHHC;
			}
			Mat = COFMJNMJHHC;
		}
	}
}
