using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class UIEffectAnimationMaskable : UIEffectAnimation
{
	public new Material Mat;

	public new bool InstantiateThisMat;

	private Material COFMJNMJHHC;

	private bool HEGPCEOJOGL;

	public new bool m_Override;

	private UIEffectAnimationManager OPNGEMKLNCN;

	public new string _Color0Prop;

	public new Color _Color0 = Color.white;

	private int OGMINKONACG;

	public new string _Color1Prop;

	public new Color _Color1 = Color.white;

	private int HNKGGJAIHNP;

	public new string _Color2Prop;

	public new Color _Color2 = Color.white;

	private int NEJDOGBDEOP;

	public new string _Vector0Prop;

	public new Vector4 _Vector0;

	private int AGJNCILNGPF;

	public new string _Vector1Prop;

	public new Vector4 _Vector1;

	private int GKHHPMOKDIL;

	public new string _Vector2Prop;

	public new Vector4 _Vector2;

	private int KEJNIBBILHB;

	public new string _Float0Prop;

	public new float _Float0;

	private int LELDKJFIKLF;

	public new string _Float1Prop;

	public new float _Float1;

	private int MMBPEDLHBJC;

	public new string _Float2Prop;

	public new float _Float2;

	private int GHGCNJNPPMD;

	public new string _Float3Prop;

	public new float _Float3;

	private int EHAGJAGBCFJ;

	private Material LDIDPAECKMA;

	private Graphic IEELGIJIDAL;

	private bool KJFELBNOLJG;

	private int NONMFLFIAFN;

	private const int KECPAHFGCEE = 5;

	private void BLBAAEPIJBK()
	{
		KJFELBNOLJG = true;
		NONMFLFIAFN = 0;
	}

	private void OnDisable()
	{
		IEELGIJIDAL?.UnregisterDirtyMaterialCallback(BLBAAEPIJBK);
	}

	private void PMICLEJBHFK()
	{
		if (!KJFELBNOLJG)
		{
			return;
		}
		IEELGIJIDAL = GetComponent<Graphic>();
		if (!(IEELGIJIDAL != null))
		{
			return;
		}
		Material materialForRendering = IEELGIJIDAL.materialForRendering;
		if (materialForRendering != LDIDPAECKMA)
		{
			if (materialForRendering == IEELGIJIDAL.defaultMaterial)
			{
				LDIDPAECKMA = new Material(materialForRendering);
			}
			else
			{
				LDIDPAECKMA = materialForRendering;
			}
			IEELGIJIDAL.material = LDIDPAECKMA;
			KJFELBNOLJG = false;
			NONMFLFIAFN = 0;
		}
		else
		{
			NONMFLFIAFN++;
			if (NONMFLFIAFN >= 5)
			{
				KJFELBNOLJG = false;
			}
		}
	}

	private int KLEKANJCLIG(string POKNDDHCEIF)
	{
		if (!string.IsNullOrWhiteSpace(POKNDDHCEIF))
		{
			return Shader.PropertyToID(POKNDDHCEIF);
		}
		return -1;
	}

	private void HNNMKFJNEHH()
	{
		if (OGMINKONACG != -1)
		{
			LDIDPAECKMA.SetColor(OGMINKONACG, _Color0);
		}
		if (HNKGGJAIHNP != -1)
		{
			LDIDPAECKMA.SetColor(HNKGGJAIHNP, _Color1);
		}
		if (NEJDOGBDEOP != -1)
		{
			LDIDPAECKMA.SetColor(NEJDOGBDEOP, _Color2);
		}
		if (AGJNCILNGPF != -1)
		{
			LDIDPAECKMA.SetVector(AGJNCILNGPF, _Vector0);
		}
		if (GKHHPMOKDIL != -1)
		{
			LDIDPAECKMA.SetVector(GKHHPMOKDIL, _Vector1);
		}
		if (KEJNIBBILHB != -1)
		{
			LDIDPAECKMA.SetVector(KEJNIBBILHB, _Vector2);
		}
		if (LELDKJFIKLF != -1)
		{
			LDIDPAECKMA.SetFloat(LELDKJFIKLF, _Float0);
		}
		if (MMBPEDLHBJC != -1)
		{
			LDIDPAECKMA.SetFloat(MMBPEDLHBJC, _Float1);
		}
		if (GHGCNJNPPMD != -1)
		{
			LDIDPAECKMA.SetFloat(GHGCNJNPPMD, _Float2);
		}
		if (EHAGJAGBCFJ != -1)
		{
			LDIDPAECKMA.SetFloat(EHAGJAGBCFJ, _Float3);
		}
	}

	private void LateUpdate()
	{
		if (!(null == Mat) && !m_Override)
		{
			PMICLEJBHFK();
			HNNMKFJNEHH();
		}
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
		LDIDPAECKMA = Mat;
		IEELGIJIDAL = gameObject.GetComponent<Graphic>();
		IEELGIJIDAL?.RegisterDirtyMaterialCallback(BLBAAEPIJBK);
	}
}
