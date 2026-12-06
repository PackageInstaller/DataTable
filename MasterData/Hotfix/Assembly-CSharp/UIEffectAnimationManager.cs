using System.Collections.Generic;
using UnityEngine;

public class UIEffectAnimationManager : MonoBehaviour
{
	public static List<UIEffectAnimationManager> managers = new List<UIEffectAnimationManager>();

	public bool m_Override;

	private bool HHCOIDBDJDE;

	public List<UIEffectAnimation> uiEffectAnimations = new List<UIEffectAnimation>();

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

	private void Awake()
	{
		managers.Add(this);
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
		managers.Remove(this);
	}

	private void LMBJOOKJEAB(bool DOIKELMHJOD)
	{
		foreach (UIEffectAnimation uiEffectAnimation in uiEffectAnimations)
		{
			uiEffectAnimation.m_Override = DOIKELMHJOD;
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
		foreach (UIEffectAnimation uiEffectAnimation in uiEffectAnimations)
		{
			Material mat = uiEffectAnimation.Mat;
			if ((bool)mat)
			{
				if (OGMINKONACG != -1)
				{
					mat.SetColor(OGMINKONACG, _Color0);
				}
				if (HNKGGJAIHNP != -1)
				{
					mat.SetColor(HNKGGJAIHNP, _Color1);
				}
				if (NEJDOGBDEOP != -1)
				{
					mat.SetColor(NEJDOGBDEOP, _Color2);
				}
				if (AGJNCILNGPF != -1)
				{
					mat.SetVector(AGJNCILNGPF, _Vector0);
				}
				if (GKHHPMOKDIL != -1)
				{
					mat.SetVector(GKHHPMOKDIL, _Vector1);
				}
				if (KEJNIBBILHB != -1)
				{
					mat.SetVector(KEJNIBBILHB, _Vector2);
				}
				if (LELDKJFIKLF != -1)
				{
					mat.SetFloat(LELDKJFIKLF, _Float0);
				}
				if (MMBPEDLHBJC != -1)
				{
					mat.SetFloat(MMBPEDLHBJC, _Float1);
				}
				if (GHGCNJNPPMD != -1)
				{
					mat.SetFloat(GHGCNJNPPMD, _Float2);
				}
				if (EHAGJAGBCFJ != -1)
				{
					mat.SetFloat(EHAGJAGBCFJ, _Float3);
				}
			}
		}
	}

	private void Update()
	{
		if (HHCOIDBDJDE != m_Override)
		{
			HHCOIDBDJDE = m_Override;
			LMBJOOKJEAB(HHCOIDBDJDE);
		}
		if (HHCOIDBDJDE)
		{
			HNNMKFJNEHH();
		}
	}
}
