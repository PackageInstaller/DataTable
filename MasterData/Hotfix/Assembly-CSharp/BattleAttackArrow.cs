using System;
using UnityEngine;
using UnityEngine.Rendering;

public class BattleAttackArrow : MonoBehaviour
{
	private Renderer NOAGMBDKLDL;

	private float GPODLGPMLAP;

	private bool HFDDEBCPLMF = true;

	private const int CGOOEAMJFEO = 6;

	private Color OEIJJJMPDFH;

	private KKBEGBNPCPP ODDAALLOFMC;

	private float MPFNMCEBGGL;

	private float CIAHPMGOGEO;

	public float m_GradientTime = 0.4f;

	public float m_GradientFadeTime = 0.6f;

	public float m_GradientCrossTime = 1.5f;

	public float m_GradientCd = 2f;

	public float m_GradientCrossCd = 1f;

	public float m_LineWidth = 0.3f;

	public float m_LineHigh = 0.1f;

	public float m_AlphaStart = 0.5f;

	public float m_AlphaEnd = 0.8f;

	public float m_GradientStartTime = 0.4f;

	private bool ECBINBBIEAP;

	private bool HFCGNGJIOKD;

	private bool GCNBDNECNJN;

	private bool AKMCLFGBOGK;

	public static readonly int shaderGradient = Shader.PropertyToID("_Gradient");

	public static readonly int shaderAdditionalAlpha = Shader.PropertyToID("_AdditionalAlpha");

	private static GradientAlphaKey[] MCDOFGOBOKI = new GradientAlphaKey[4];

	private static GradientColorKey[] GHDIAMJLJAH = new GradientColorKey[2];

	private const int GLCBGLAJOAB = 5;

	private static Vector3[] FJOIBCOKLEK = new Vector3[15];

	private static Vector3[] KNANCDJJPLL = new Vector3[3];

	private static Vector3[] FGBEADDLAML = new Vector3[3];

	private Material IKFJILNONJP(KKBEGBNPCPP CANCDAMJPBC)
	{
		return CANCDAMJPBC switch
		{
			KKBEGBNPCPP.Normal => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eArrowLine), 
			KKBEGBNPCPP.Highlight => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eArrowLine), 
			KKBEGBNPCPP.Ally => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eTargetLineFriend), 
			KKBEGBNPCPP.AllyHighlight => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eTargetLineFriendHighlight), 
			KKBEGBNPCPP.SuppressFrom => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eSuppressFromHighlight), 
			KKBEGBNPCPP.SuppressTo => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eSuppressToHighlight), 
			KKBEGBNPCPP.UnattackLine => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eUnattackLine), 
			KKBEGBNPCPP.WeakenUnattackLine => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eWeakenUnattackLine), 
			KKBEGBNPCPP.WeakenLine => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eWeakenLine), 
			KKBEGBNPCPP.AllEnemyAttack => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eAllEnemyAttack), 
			KKBEGBNPCPP.FriendSupportAttack => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eFriendSupportAttack), 
			KKBEGBNPCPP.EnemySupportAttack => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eFriendSupportAttack), 
			KKBEGBNPCPP.AttackFirstPlayer1 => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eAttackFirstPlayer1), 
			KKBEGBNPCPP.AttackFirstPlayer2 => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eAttackFirstPlayer2), 
			KKBEGBNPCPP.AttackFirstPlayer3 => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eAttackFirstPlayer3), 
			KKBEGBNPCPP.AttackFirstPlayer4 => APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eAttackFirstPlayer4), 
			_ => null, 
		};
	}

	public bool GMOJKPOMCNN()
	{
		if (ODDAALLOFMC == KKBEGBNPCPP.EnemySupportAttack || ODDAALLOFMC == KKBEGBNPCPP.FriendSupportAttack || ODDAALLOFMC == KKBEGBNPCPP.AllEnemyAttack || ODDAALLOFMC == KKBEGBNPCPP.AttackFirstPlayer1 || ODDAALLOFMC == KKBEGBNPCPP.AttackFirstPlayer2 || ODDAALLOFMC == KKBEGBNPCPP.AttackFirstPlayer3 || ODDAALLOFMC == KKBEGBNPCPP.AttackFirstPlayer4)
		{
			return true;
		}
		return false;
	}

	private void OLKMLNECIPD(bool ACCPPFCJFKG = false)
	{
		if (!(NOAGMBDKLDL != null))
		{
			return;
		}
		CIAHPMGOGEO -= Time.deltaTime;
		if (AKMCLFGBOGK)
		{
			if (!(CIAHPMGOGEO <= 0f))
			{
				return;
			}
			if (ODDAALLOFMC == KKBEGBNPCPP.EnemySupportAttack)
			{
				if (MPFNMCEBGGL > m_GradientCrossTime && MPFNMCEBGGL < m_GradientCrossTime + m_GradientTime + m_GradientFadeTime)
				{
					float num = MPFNMCEBGGL - m_GradientCrossTime;
					if (num <= m_GradientTime)
					{
						MPFNMCEBGGL += Time.deltaTime;
						if (ACCPPFCJFKG)
						{
							NOAGMBDKLDL.material.SetFloat(shaderGradient, num / m_GradientTime);
						}
						else
						{
							NOAGMBDKLDL.material.SetFloat(shaderGradient, 1f - num / m_GradientTime + 1f);
						}
					}
					if (num < m_GradientTime + m_GradientFadeTime && num > m_GradientTime)
					{
						NOAGMBDKLDL.material.SetFloat(shaderAdditionalAlpha, 1f - (num - m_GradientTime) / m_GradientFadeTime);
						MPFNMCEBGGL += Time.deltaTime;
					}
				}
				else
				{
					MPFNMCEBGGL += Time.deltaTime;
					if (MPFNMCEBGGL >= m_GradientTime + m_GradientFadeTime + m_GradientCrossTime)
					{
						CIAHPMGOGEO = m_GradientCrossCd;
						MPFNMCEBGGL = 0f;
						NOAGMBDKLDL.material.SetFloat(shaderGradient, 0f);
						NOAGMBDKLDL.material.SetFloat(shaderAdditionalAlpha, 1f);
					}
				}
			}
			else
			{
				if (ODDAALLOFMC != KKBEGBNPCPP.FriendSupportAttack)
				{
					return;
				}
				if (MPFNMCEBGGL < m_GradientTime + m_GradientFadeTime)
				{
					if (MPFNMCEBGGL <= m_GradientTime)
					{
						MPFNMCEBGGL += Time.deltaTime;
						if (ACCPPFCJFKG)
						{
							NOAGMBDKLDL.material.SetFloat(shaderGradient, MPFNMCEBGGL / m_GradientTime);
						}
						else
						{
							NOAGMBDKLDL.material.SetFloat(shaderGradient, 1f - MPFNMCEBGGL / m_GradientTime + 1f);
						}
					}
					if (MPFNMCEBGGL < m_GradientTime + m_GradientFadeTime && MPFNMCEBGGL > m_GradientTime)
					{
						NOAGMBDKLDL.material.SetFloat(shaderAdditionalAlpha, 1f - (MPFNMCEBGGL - m_GradientTime) / m_GradientFadeTime);
						MPFNMCEBGGL += Time.deltaTime;
					}
				}
				else if (MPFNMCEBGGL >= m_GradientTime + m_GradientFadeTime)
				{
					NOAGMBDKLDL.material.SetFloat(shaderGradient, 0f);
					NOAGMBDKLDL.material.SetFloat(shaderAdditionalAlpha, 1f);
					MPFNMCEBGGL += Time.deltaTime;
					if (MPFNMCEBGGL >= m_GradientTime + m_GradientFadeTime + m_GradientCrossTime)
					{
						CIAHPMGOGEO = m_GradientCrossCd;
						MPFNMCEBGGL = 0f;
					}
				}
			}
		}
		else
		{
			if (!(CIAHPMGOGEO <= 0f))
			{
				return;
			}
			if (MPFNMCEBGGL <= m_GradientTime)
			{
				MPFNMCEBGGL += Time.deltaTime;
				if (ACCPPFCJFKG)
				{
					NOAGMBDKLDL.material.SetFloat(shaderGradient, MPFNMCEBGGL / m_GradientTime);
				}
				else
				{
					NOAGMBDKLDL.material.SetFloat(shaderGradient, 1f - MPFNMCEBGGL / m_GradientTime + 1f);
				}
			}
			if (MPFNMCEBGGL < m_GradientTime + m_GradientFadeTime && MPFNMCEBGGL > m_GradientTime)
			{
				NOAGMBDKLDL.material.SetFloat(shaderAdditionalAlpha, 1f - (MPFNMCEBGGL - m_GradientTime) / m_GradientFadeTime);
				MPFNMCEBGGL += Time.deltaTime;
			}
			if (MPFNMCEBGGL >= m_GradientTime + m_GradientFadeTime)
			{
				CIAHPMGOGEO = m_GradientCd;
				MPFNMCEBGGL = 0f;
				NOAGMBDKLDL.material.SetFloat(shaderGradient, 0f);
				NOAGMBDKLDL.material.SetFloat(shaderAdditionalAlpha, 1f);
			}
		}
	}

	private void Update()
	{
		if (NOAGMBDKLDL != null && HFDDEBCPLMF)
		{
			if (GPODLGPMLAP < 1f)
			{
				GPODLGPMLAP = ((GPODLGPMLAP + 6f * Time.deltaTime > 1f) ? 1f : (GPODLGPMLAP + 6f * Time.deltaTime));
				NOAGMBDKLDL.material.SetFloat("_Progress", Mathf.Pow(GPODLGPMLAP, 0.5f / (GPODLGPMLAP * 1.5f)));
			}
			else
			{
				NOAGMBDKLDL.material.SetFloat("_Progress", 1f);
			}
		}
		if (ECBINBBIEAP)
		{
			bool hFCGNGJIOKD = HFCGNGJIOKD;
			OLKMLNECIPD(hFCGNGJIOKD);
		}
	}

	public void MFHFBJCJIML(bool EPBGDCGFGFC)
	{
		LineRenderer component = GetComponent<LineRenderer>();
		if (EPBGDCGFGFC)
		{
			Color value = new Vector4(OEIJJJMPDFH.r * 4f, OEIJJJMPDFH.g * 4f, OEIJJJMPDFH.b * 4f, 1f);
			component.material.SetColor("_Color", value);
		}
		else
		{
			component.material.SetColor("_Color", OEIJJJMPDFH);
		}
	}

	public void FJLJEGHOFGL(bool LKDOPCMKDKB, bool KJHBGFCCFCE = false)
	{
		MPFNMCEBGGL = 0f;
		CIAHPMGOGEO = m_GradientStartTime;
		ECBINBBIEAP = LKDOPCMKDKB;
		HFCGNGJIOKD = KJHBGFCCFCE;
		GCNBDNECNJN = false;
	}

	public void EDICDHJPMMK(Vector3[] BOAMFMCDCPA, Vector3[] GFLBLPAGEOP)
	{
		int num = BOAMFMCDCPA.Length;
		float num2 = 0f;
		for (int i = 0; i < GFLBLPAGEOP.Length; i++)
		{
			num2 = Mathf.InverseLerp(0f, GFLBLPAGEOP.Length - 1, i);
			Array.Copy(BOAMFMCDCPA, FGBEADDLAML, BOAMFMCDCPA.Length);
			for (int num3 = num - 1; num3 > 0; num3--)
			{
				for (int j = 0; j < num3; j++)
				{
					FGBEADDLAML[j] = (1f - num2) * FGBEADDLAML[j] + num2 * FGBEADDLAML[j + 1];
				}
			}
			GFLBLPAGEOP[i] = FGBEADDLAML[0];
		}
	}

	public void CFMCMHCOLEE(bool CKNOJDNAHBG)
	{
		HFDDEBCPLMF = CKNOJDNAHBG;
	}

	public void LPGHBBNLIFA(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, LineRenderer PAFKJFGCDFD)
	{
		CFMCMHCOLEE(ODDAALLOFMC != KKBEGBNPCPP.SuppressFrom && ODDAALLOFMC != KKBEGBNPCPP.SuppressTo && ODDAALLOFMC != KKBEGBNPCPP.AllEnemyAttack && ODDAALLOFMC != KKBEGBNPCPP.FriendSupportAttack && ODDAALLOFMC != KKBEGBNPCPP.EnemySupportAttack && ODDAALLOFMC != KKBEGBNPCPP.AttackFirstPlayer1 && ODDAALLOFMC != KKBEGBNPCPP.AttackFirstPlayer2 && ODDAALLOFMC != KKBEGBNPCPP.AttackFirstPlayer3 && ODDAALLOFMC != KKBEGBNPCPP.AttackFirstPlayer4);
		NOONBGNMJEH(FEJNILNCPEL, BHPNAHLMIHE, PAFKJFGCDFD, GMOJKPOMCNN());
		FJLJEGHOFGL(GMOJKPOMCNN());
	}

	private void NOONBGNMJEH(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, LineRenderer PAFKJFGCDFD, bool OBMGLMHHGIM)
	{
		Vector3 vector = Vector3.Lerp(FEJNILNCPEL, BHPNAHLMIHE, 0.05f) + new Vector3(0f, 0.1f, 0f);
		Vector3 vector2 = Vector3.Lerp(FEJNILNCPEL, BHPNAHLMIHE, 0.95f) + new Vector3(0f, 0.1f, 0f);
		float magnitude = (vector - vector2).magnitude;
		float num = Mathf.Min(magnitude * 0.7f, 2f);
		if (OBMGLMHHGIM)
		{
			num = ((!(magnitude >= 4.8f)) ? (num * 1.8f) : (num * 2.5f));
		}
		Vector3 vector3 = (vector + vector2) / 2f + new Vector3(0f, num, 0f);
		Vector3[] array;
		if (HFDDEBCPLMF)
		{
			KNANCDJJPLL[0] = vector;
			KNANCDJJPLL[1] = (vector + vector2) * 0.5f;
			KNANCDJJPLL[2] = vector2;
			array = KNANCDJJPLL;
		}
		else
		{
			KNANCDJJPLL[0] = vector;
			KNANCDJJPLL[1] = vector3;
			KNANCDJJPLL[2] = vector2;
			EDICDHJPMMK(KNANCDJJPLL, FJOIBCOKLEK);
			array = FJOIBCOKLEK;
		}
		PAFKJFGCDFD.positionCount = array.Length;
		PAFKJFGCDFD.SetPositions(array);
	}

	private void CEPPPPGCPDB(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, LineRenderer PAFKJFGCDFD)
	{
		PAFKJFGCDFD.positionCount = 2;
		PAFKJFGCDFD.SetPositions(new Vector3[2] { FEJNILNCPEL, BHPNAHLMIHE });
	}

	public void LPGHBBNLIFA(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, GameObject MEKEIOIDMNG, KKBEGBNPCPP CANCDAMJPBC, bool DMFOAMPAFJL = false)
	{
		if (!MEKEIOIDMNG.TryGetComponent<LineRenderer>(out var component))
		{
			component = MEKEIOIDMNG.AddComponent<LineRenderer>();
		}
		ODDAALLOFMC = CANCDAMJPBC;
		AKMCLFGBOGK = DMFOAMPAFJL;
		component.material = IKFJILNONJP(CANCDAMJPBC);
		component.widthMultiplier = 0.03f;
		if (GMOJKPOMCNN())
		{
			component.widthMultiplier = m_LineWidth;
		}
		component.shadowCastingMode = ShadowCastingMode.Off;
		component.receiveShadows = false;
		component.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		component.useWorldSpace = true;
		component.textureMode = ((!GMOJKPOMCNN()) ? LineTextureMode.Tile : LineTextureMode.Stretch);
		component.sortingOrder = 999;
		Gradient gradient = new Gradient
		{
			mode = GradientMode.Blend
		};
		switch (CANCDAMJPBC)
		{
		case KKBEGBNPCPP.WeakenLine:
		case KKBEGBNPCPP.WeakenUnattackLine:
			MCDOFGOBOKI[0] = new GradientAlphaKey(0f, 0f);
			MCDOFGOBOKI[1] = new GradientAlphaKey(0.4f, 0.1f);
			MCDOFGOBOKI[2] = new GradientAlphaKey(0.4f, 0.9f);
			MCDOFGOBOKI[3] = new GradientAlphaKey(0f, 0.4f);
			GHDIAMJLJAH[0] = new GradientColorKey(new Color(1f, 1f, 1f, 0.4f), 0f);
			GHDIAMJLJAH[1] = new GradientColorKey(new Color(1f, 1f, 1f, 0.4f), 1f);
			break;
		case KKBEGBNPCPP.Normal:
		case KKBEGBNPCPP.UnattackLine:
			MCDOFGOBOKI[0] = new GradientAlphaKey(0f, 0f);
			MCDOFGOBOKI[1] = new GradientAlphaKey(1f, 0.35f);
			MCDOFGOBOKI[2] = new GradientAlphaKey(1f, 0.75f);
			MCDOFGOBOKI[3] = new GradientAlphaKey(0f, 1f);
			GHDIAMJLJAH[0] = new GradientColorKey(new Color(1f, 1f, 1f, 0.4f), 0f);
			GHDIAMJLJAH[1] = new GradientColorKey(new Color(1f, 1f, 1f, 0.4f), 1f);
			break;
		case KKBEGBNPCPP.AllEnemyAttack:
			MCDOFGOBOKI[0] = new GradientAlphaKey(0f, 0f);
			MCDOFGOBOKI[1] = new GradientAlphaKey(1f, 0.25f);
			MCDOFGOBOKI[2] = new GradientAlphaKey(1f, 0.75f);
			MCDOFGOBOKI[3] = new GradientAlphaKey(0f, 1f);
			GHDIAMJLJAH[0] = new GradientColorKey(Color.white, 0f);
			GHDIAMJLJAH[1] = new GradientColorKey(Color.white, 1f);
			break;
		case KKBEGBNPCPP.FriendSupportAttack:
			MCDOFGOBOKI[0] = new GradientAlphaKey(0f, 0f);
			MCDOFGOBOKI[1] = new GradientAlphaKey(1f, 0.25f);
			MCDOFGOBOKI[2] = new GradientAlphaKey(1f, 0.75f);
			MCDOFGOBOKI[3] = new GradientAlphaKey(0f, 1f);
			GHDIAMJLJAH[0] = new GradientColorKey(Color.white, 0f);
			GHDIAMJLJAH[1] = new GradientColorKey(Color.white, 1f);
			break;
		case KKBEGBNPCPP.EnemySupportAttack:
			MCDOFGOBOKI[0] = new GradientAlphaKey(0f, 0f);
			MCDOFGOBOKI[1] = new GradientAlphaKey(1f, 0.25f);
			MCDOFGOBOKI[2] = new GradientAlphaKey(1f, 0.75f);
			MCDOFGOBOKI[3] = new GradientAlphaKey(0f, 1f);
			GHDIAMJLJAH[0] = new GradientColorKey(Color.white, 0f);
			GHDIAMJLJAH[1] = new GradientColorKey(Color.white, 1f);
			break;
		default:
			MCDOFGOBOKI[0] = new GradientAlphaKey(0f, 0f);
			MCDOFGOBOKI[1] = new GradientAlphaKey(1f, 0.1f);
			MCDOFGOBOKI[2] = new GradientAlphaKey(1f, 0.9f);
			MCDOFGOBOKI[3] = new GradientAlphaKey(0f, 1f);
			GHDIAMJLJAH[0] = new GradientColorKey(Color.white, 0f);
			GHDIAMJLJAH[1] = new GradientColorKey(Color.white, 1f);
			break;
		}
		gradient.SetKeys(GHDIAMJLJAH, MCDOFGOBOKI);
		component.colorGradient = gradient;
		LPGHBBNLIFA(FEJNILNCPEL, BHPNAHLMIHE, component);
	}

	private void Start()
	{
		NOAGMBDKLDL = gameObject.GetComponent<Renderer>();
	}
}
