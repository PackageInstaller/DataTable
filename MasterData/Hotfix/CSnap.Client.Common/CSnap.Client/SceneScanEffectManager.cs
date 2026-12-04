using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class SceneScanEffectManager : MonoSingleton<SceneScanEffectManager>
{
	public enum ColorType
	{
		Blue,
		Red,
		GridBlue,
		GridRed
	}

	private Material m_Material;

	public Texture2D m_IceTexture;

	private GameObject m_Go;

	public bool IsActive;

	private static readonly int m_CharacterPosID = Shader.PropertyToID("_CharacterPos");

	private static readonly int m_TimeStampID = Shader.PropertyToID("_TimeStamp");

	private static readonly int m_RimSpeedID = Shader.PropertyToID("_RimSpeed");

	private static readonly int m_ColorTypeID = Shader.PropertyToID("_ColorType");

	private float m_SpecialTimeStamps;

	private float[] m_TimeStamps;

	private float[] m_Speed;

	private Vector4[] m_CenterPos;

	private float[] m_ColorType;

	private const int MAX_EFFECTS = 6;

	private const int MAX_SHOWTIME = 8;

	private const int MAX_LIFETIME = 10;

	private bool m_HasInitConfig;

	private Vector3 pos;

	private Vector3 forwardDir;

	private float speed = 6.5f;

	private float width = 5f;

	private float height = 5f;

	private float dist = 25f;

	private void InitData()
	{
		m_TimeStamps = new float[6];
		m_Speed = new float[6];
		m_CenterPos = new Vector4[6];
		m_ColorType = new float[6];
		ResetData();
		UpdateShaderParameters();
	}

	private void ResetData()
	{
		for (int i = 0; i < 6; i++)
		{
			m_TimeStamps[i] = -1f;
			m_Speed[i] = 6.5f;
			m_CenterPos[i] = Vector4.zero;
			m_ColorType[i] = 0f;
		}
		m_SpecialTimeStamps = -1f;
	}

	private void UpdateShaderParameters()
	{
		if (m_Material != null)
		{
			m_Material.SetVectorArray(m_CharacterPosID, m_CenterPos);
			m_Material.SetFloatArray(m_RimSpeedID, m_Speed);
			m_Material.SetFloatArray(m_TimeStampID, m_TimeStamps);
			m_Material.SetFloatArray(m_ColorTypeID, m_ColorType);
		}
	}

	protected override void Init()
	{
		if (!m_HasInitConfig)
		{
			m_Go = AssetFacade4Battle.InstantiateGameObject("GlobalSceneScanEffect", Camera.main?.transform);
			_ = m_Go == null;
			SetActive(active: true);
			m_Material = m_Go?.GetComponent<MeshRenderer>().material;
			if (m_Material == null)
			{
				m_HasInitConfig = true;
				return;
			}
			m_IceTexture = AssetFacade4Battle.LoadAsset<Texture2D>("Assets/GameRes/GameResMobile/Common/Vfx/Texture/T_IceTexture.jpg");
			InitData();
			m_HasInitConfig = true;
		}
	}

	public int StartEffect(Vector3 pos, float speed = 6.5f, ColorType colorType = ColorType.Blue)
	{
		Init();
		SetActive(active: true);
		int num = -1;
		for (int i = 0; i < 6; i++)
		{
			if (m_TimeStamps[i] < 0f || Time.time - m_TimeStamps[i] > 8f)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			float num2 = -1f;
			for (int j = 0; j < 6; j++)
			{
				if (num2 < 0f || num2 > m_TimeStamps[j])
				{
					num2 = m_TimeStamps[j];
					num = j;
				}
			}
		}
		m_TimeStamps[num] = Time.time;
		m_Speed[num] = speed;
		m_CenterPos[num] = pos;
		m_ColorType[num] = (float)colorType;
		UpdateShaderParameters();
		return num;
	}

	public void EndEffect(int index)
	{
	}

	[ContextMenu("StartSpecialScanEffect")]
	public void StartSpecialScanEffect()
	{
		StartSpecialScanEffect(pos, forwardDir, Color.blue, speed, width, height, dist);
	}

	public void StartSpecialScanEffect(Vector3 pos, Vector3 forwardDir, Color color, float speed = 6.5f, float width = 5f, float height = 5f, float dist = 25f)
	{
		SetActive(active: true);
		m_SpecialTimeStamps = Time.time;
		Shader.EnableKeyword("_SCAN_EFFECT");
		if (!Shader.IsKeywordEnabled("_LOWLEVELSHADER0"))
		{
			Shader.SetGlobalFloat("_EnvEffect_TimeStamp", Time.time);
			Shader.SetGlobalFloat("_EnvEffect_RimSpeed", speed);
			Shader.SetGlobalFloat("_EnvEffect_RimWidth", 0.64f);
			Shader.SetGlobalVector("_EnvEffect_CharacterPos", pos);
			Shader.SetGlobalVector("_EnvEffect_RimColor", new Vector4(color.r, color.g, color.b, color.a));
			Shader.SetGlobalVector("_EnvEffect_Border", new Vector4(width, height, dist, 1f));
			Shader.SetGlobalTexture("_IceTexture", m_IceTexture);
			Shader.SetGlobalVector("_EnvEffect_ForwardDirWS", forwardDir);
			Shader.EnableKeyword("_SCAN_EFFECT_ENV");
		}
	}

	public void ShutDown()
	{
		Dispose();
	}

	public void Update()
	{
		if (!IsActive)
		{
			return;
		}
		float time = Time.time;
		float[] timeStamps = m_TimeStamps;
		foreach (float num in timeStamps)
		{
			if (time - num < 10f)
			{
				return;
			}
		}
		if (!(time - m_SpecialTimeStamps < 10f))
		{
			SetActive(active: false);
		}
	}

	private void SetActive(bool active)
	{
		if (IsActive != active)
		{
			IsActive = active;
			if ((bool)m_Go)
			{
				m_Go.gameObject.SetActive(active);
			}
		}
	}

	protected override void Dispose()
	{
		Shader.DisableKeyword("_SCAN_EFFECT");
		ResetData();
		Object.DestroyImmediate(m_Go);
		m_Go = null;
		m_Material = null;
		m_HasInitConfig = false;
	}
}
