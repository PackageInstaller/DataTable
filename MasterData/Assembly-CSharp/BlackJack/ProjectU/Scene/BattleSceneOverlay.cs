using BlackJack.ProjectU.Common;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[ExecuteInEditMode]
public class BattleSceneOverlay : MonoBehaviour
{
	private static bool mbInitShaderID;

	private static int _Global_SColor;

	private static int _GlobalSHRatio;

	private static int _AttenColor;

	private static int _AttenIntensity;

	private static int _Global_LightColor;

	private static int _Global_LightIntensity;

	private static int _LightStrengthForProjectU;

	private static int _Global_SIntensity;

	private static int _SceneColor;

	private static int _Global_LightDir;

	private static int _Face_LightDir;

	private static int _Global_ExtraShadowAmbientColor;

	private static int _Global_LightAmbientColor;

	private static int _Global_ShadowAmbientColor;

	private static int _Global_RimIntensity;

	private static int _Global_LightContrast;

	public bool m_enableGUI;

	private Tweener m_colorTweener;

	private Tweener m_fogTweener;

	public Color mDestColor = new Color32(64, 64, 64, byte.MaxValue);

	public Color mDestFogColor = new Color32(64, 64, 64, byte.MaxValue);

	public float mfIntensity = 1f;

	public float mfInTime = 0.3f;

	public float mfOutTime = 0.3f;

	private Color mColorTick;

	private Color mFogTick;

	public Color mFogReserveColor;

	private ShadowmaskMode mReserveShadowMode;

	private float mfReserveFogStart;

	private float mfReserveFogEnd;

	private MapType meCurrentScene;

	[Header("角色球谐差值色")]
	public Color mSHOffsetColor = Color.white;

	[Header("角色球谐权重")]
	public float mSHRatio;

	[Header("角色半影强度(影响SSSTex)")]
	public float mShadowIntensity = 1f;

	[Header("角色阴影深度(ShadowMap阴影的强度)")]
	public float mAttenIntensity;

	[Header("角色阴影颜色(ShadowMap阴影的颜色)")]
	public Color mAttenColor = Color.white;

	[Header("角色灯光颜色")]
	public Color mLightColor = Color.white;

	[Header("角色灯光强度")]
	public float mLightIntensity;

	[Header("新角色材质灯光强度")]
	public float mLightStrength = 1f;

	[Header("角色灯光方向")]
	public Transform mLightTrm;

	[Header("二三阶影额外环境光")]
	public Color mExtraShadowAmbientColor = new Color(1f, 1f, 1f);

	[Header("亮部环境光")]
	public Color mLightAmbientColor = new Color(0.5f, 0.5f, 0.5f);

	[Header("暗部环境光")]
	public Color mShadowAmbientColor = new Color(0.5f, 0.5f, 0.5f);

	[Header("角色边缘光强度")]
	[Range(0f, 1f)]
	public float mRimIntensity;

	[Header("角色亮暗面对比度")]
	[Range(-1f, 1f)]
	public float mLightContrast;

	[Header("ShadowMask Mode")]
	public ShadowmaskMode mShadowMode = ShadowmaskMode.DistanceShadowmask;

	private CWindManager mWindManager;

	private BattleSceneOverlayLight mLightCompo;

	private Vector3 mPreLightDir;

	public bool m_isUnitySceneCamera = true;

	[Header("危险范围材质路径 (空值为默认材质)")]
	public string m_gridMatPathOfDangerRange = string.Empty;

	public bool IsFadeIn { get; private set; }

	public static void InitShaderID()
	{
		if (!mbInitShaderID)
		{
			mbInitShaderID = true;
			_Global_SColor = Shader.PropertyToID("_Global_SColor");
			_GlobalSHRatio = Shader.PropertyToID("_GlobalSHRatio");
			_AttenColor = Shader.PropertyToID("_AttenColor");
			_AttenIntensity = Shader.PropertyToID("_AttenIntensity");
			_Global_LightColor = Shader.PropertyToID("_Global_LightColor");
			_Global_LightIntensity = Shader.PropertyToID("_Global_LightIntensity");
			_LightStrengthForProjectU = Shader.PropertyToID("_LightStrengthForProjectU");
			_Global_SIntensity = Shader.PropertyToID("_Global_SIntensity");
			_SceneColor = Shader.PropertyToID("_SceneColor");
			_Global_LightDir = Shader.PropertyToID("_Global_LightDir");
			_Face_LightDir = Shader.PropertyToID("_Face_LightDir");
			_Global_ExtraShadowAmbientColor = Shader.PropertyToID("_Global_ExtraShadowAmbientColor");
			_Global_LightAmbientColor = Shader.PropertyToID("_Global_LightAmbientColor");
			_Global_ShadowAmbientColor = Shader.PropertyToID("_Global_ShadowAmbientColor");
			_Global_LightContrast = Shader.PropertyToID("_Global_LightContrast");
			_Global_RimIntensity = Shader.PropertyToID("_Global_RimIntensity");
		}
	}

	public static void ClearSceneColorShader()
	{
		Shader.SetGlobalColor(_SceneColor, Color.black);
		Shader.DisableKeyword("_SHADERSH_ON");
	}

	protected void Awake()
	{
		InitShaderID();
		mReserveShadowMode = QualitySettings.shadowmaskMode;
		QualitySettings.shadowmaskMode = mShadowMode;
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Quality_Change, OnQualityChange);
		if (mLightTrm != null)
		{
			mPreLightDir = mLightTrm.localEulerAngles;
			mLightCompo = mLightTrm.gameObject.GetOrAddComponent<BattleSceneOverlayLight>();
		}
		if (mLightCompo != null)
		{
			mLightCompo.actionOnTick = OnLightTick;
		}
	}

	protected void OnEnable()
	{
		InitShaderID();
		mDestColor = new Color32(64, 64, 64, byte.MaxValue);
		mDestFogColor = new Color32(64, 64, 64, byte.MaxValue);
		mColorTick = Color.white;
		mFogTick = RenderSettings.fogColor;
		if (m_isUnitySceneCamera)
		{
			mWindManager = new CWindManager(1, 1, 0, 0, 0);
			UpdateSceneGlobalParam();
		}
	}

	protected void LateUpdate()
	{
		if (m_isUnitySceneCamera && mWindManager != null)
		{
			mWindManager.Update();
		}
	}

	protected void Update()
	{
	}

	protected void OnValidate()
	{
		InitShaderID();
		UpdateSceneGlobalParam();
	}

	protected void OnDestroy()
	{
		if (Application.isPlaying)
		{
			Singleton<EventManager>.Instance._0024tNb<MapType>(EventID.Change_BattleScene, OnChangeScene);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.Quality_Change, OnQualityChange);
			QualitySettings.shadowmaskMode = mReserveShadowMode;
		}
	}

	protected void OnGUI()
	{
	}

	public void Init()
	{
		mFogReserveColor = RenderSettings.fogColor;
		Singleton<EventManager>.Instance._0024QNb<MapType>(EventID.Change_BattleScene, OnChangeScene);
	}

	public void FadeIn()
	{
		if (m_colorTweener != null)
		{
			m_colorTweener.Kill();
		}
		m_colorTweener = DOTween.To(() => mColorTick, (Color color) =>
		{
			mColorTick = color;
		}, mDestColor * mfIntensity, mfInTime).OnUpdate(SetColorGlobalReverse).SetUpdate(isIndependentUpdate: true);
		if (m_fogTweener != null)
		{
			m_fogTweener.Kill();
		}
		m_fogTweener = DOTween.To(() => mFogTick, (Color color) =>
		{
			mFogTick = color;
		}, mDestFogColor, mfInTime).OnUpdate(SetFogColor).SetUpdate(isIndependentUpdate: true);
		IsFadeIn = true;
	}

	public void FadeOut()
	{
		if (m_colorTweener != null)
		{
			m_colorTweener.Kill();
		}
		m_colorTweener = DOTween.To(() => mColorTick, (Color color) =>
		{
			mColorTick = color;
		}, Color.white, mfOutTime).OnUpdate(SetColorGlobalReverse).SetUpdate(isIndependentUpdate: true);
		if (m_fogTweener != null)
		{
			m_fogTweener.Kill();
		}
		m_fogTweener = DOTween.To(() => mFogTick, (Color color) =>
		{
			mFogTick = color;
		}, mFogReserveColor, mfOutTime).OnUpdate(SetFogColor).SetUpdate(isIndependentUpdate: true);
		IsFadeIn = false;
	}

	public void UpdateSceneGlobalParam()
	{
		Shader.SetGlobalColor(_Global_SColor, mSHOffsetColor);
		Shader.SetGlobalFloat(_GlobalSHRatio, mSHRatio);
		Shader.SetGlobalColor(_AttenColor, mAttenColor);
		Shader.SetGlobalFloat(_AttenIntensity, mAttenIntensity);
		Shader.SetGlobalColor(_Global_LightColor, mLightColor);
		Shader.SetGlobalFloat(_Global_LightIntensity, mLightIntensity);
		Shader.SetGlobalFloat(_LightStrengthForProjectU, mLightStrength);
		Shader.SetGlobalFloat(_Global_SIntensity, mShadowIntensity);
		if (!(mLightTrm == null))
		{
			SetGlobalLightDir(-mLightTrm.forward);
			SetFaceLightDir(-FaceDir(mLightTrm));
			Shader.SetGlobalFloat("gAmbientRatio", 0f);
			Shader.SetGlobalColor(_Global_ExtraShadowAmbientColor, mExtraShadowAmbientColor);
			Shader.SetGlobalColor(_Global_LightAmbientColor, mLightAmbientColor);
			Shader.SetGlobalColor(_Global_ShadowAmbientColor, mShadowAmbientColor);
			Shader.SetGlobalFloat(_Global_LightContrast, mLightContrast);
			Shader.SetGlobalFloat(_Global_RimIntensity, mRimIntensity);
		}
	}

	public void Reset()
	{
		if (m_colorTweener != null)
		{
			m_colorTweener.Kill();
		}
		if (m_fogTweener != null)
		{
			m_fogTweener.Kill();
		}
		mColorTick = Color.white;
		SetColorGlobalReverse();
		mFogTick = mFogReserveColor;
		SetFogColor();
	}

	public void StartChangeLightDir(Vector3 _1, float _1)
	{
		if (mLightCompo != null)
		{
			mLightCompo.StartChangeDir(_1, _1);
		}
	}

	public void StartResetLightDir(Vector3 _1, float _1)
	{
		if (mLightCompo != null)
		{
			mLightCompo.StartResetDir(_1);
		}
	}

	public void ResetLightDir()
	{
		if (mLightCompo != null)
		{
			mLightCompo.ResetDir();
		}
	}

	private void OnLightTick()
	{
		SetGlobalLightDir(-mLightTrm.forward);
		SetFaceLightDir(-FaceDir(mLightTrm));
	}

	private void SetGlobalLightDir(Vector3 _1)
	{
		Shader.SetGlobalVector(_Global_LightDir, _1);
	}

	private void SetFaceLightDir(Vector3 _1)
	{
		Shader.SetGlobalVector(_Face_LightDir, _1);
	}

	private void OnQualityChange(int _1)
	{
		QualitySettings.shadowmaskMode = mShadowMode;
	}

	private Vector3 FaceDir(Transform _1)
	{
		return Quaternion.Euler(new Vector3(0f, _1.eulerAngles.y, _1.eulerAngles.z)) * Vector3.forward;
	}

	private void SetColorGlobalReverse()
	{
		Shader.SetGlobalColor(_SceneColor, Color.white - mColorTick);
	}

	private void SetFogColor()
	{
		RenderSettings.fogColor = mFogTick;
	}

	private void OnChangeScene(MapType _1)
	{
		if (meCurrentScene != _1)
		{
			meCurrentScene = _1;
		}
	}
}
