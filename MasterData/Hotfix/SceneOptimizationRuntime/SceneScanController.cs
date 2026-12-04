using UnityEngine;

public class SceneScanController : MonoBehaviour
{
	public enum ColorType
	{
		Blue,
		Red,
		GridBlue,
		GridRed
	}

	private Material m_Material;

	private static readonly int m_CharacterPosID = Shader.PropertyToID("_CharacterPos");

	private static readonly int m_TimeStampID = Shader.PropertyToID("_TimeStamp");

	private static readonly int m_RimSpeedID = Shader.PropertyToID("_RimSpeed");

	private static readonly int m_ColorTypeID = Shader.PropertyToID("_ColorType");

	private float[] m_TimeStamps;

	private float[] m_Speed;

	private Vector4[] m_CenterPos;

	private float[] m_ColorType;

	private bool[] m_ActiveEffects;

	private int m_CurrentIndex;

	private const int MAX_EFFECTS = 6;

	public Texture2D m_IceTexture;

	private void Awake()
	{
		m_Material = GetComponent<MeshRenderer>().material;
		m_TimeStamps = new float[6];
		m_Speed = new float[6];
		m_CenterPos = new Vector4[6];
		m_ActiveEffects = new bool[6];
		m_ColorType = new float[6];
		m_CurrentIndex = 0;
		for (int i = 0; i < 6; i++)
		{
			m_TimeStamps[i] = -1f;
			m_Speed[i] = 6.5f;
			m_CenterPos[i] = Vector4.zero;
			m_ActiveEffects[i] = false;
			m_ColorType[i] = 0f;
		}
		UpdateShaderParameters();
	}

	public void StartEffect(Vector3 pos, float speed = 6.5f, ColorType colorType = ColorType.Blue)
	{
		m_TimeStamps[m_CurrentIndex] = Time.time;
		m_Speed[m_CurrentIndex] = speed;
		m_CenterPos[m_CurrentIndex] = pos;
		m_ColorType[m_CurrentIndex] = (float)colorType;
		m_ActiveEffects[m_CurrentIndex] = true;
		m_CurrentIndex = (m_CurrentIndex + 1) % 6;
		UpdateShaderParameters();
	}

	[ContextMenu("Test Special")]
	public void TestSpecialEffect()
	{
		StartSpecialScanEffect(transform.parent.position, transform.parent.forward);
	}

	public void StartSpecialScanEffect(Vector3 pos, Vector3 forwardDir, float speed = 6.5f, float width = 5f, float height = 5f, float dist = 25f)
	{
		Shader.EnableKeyword("_SCAN_EFFECT");
		if (!Shader.IsKeywordEnabled("_LOWLEVELSHADER0"))
		{
			Shader.SetGlobalFloat("_EnvEffect_TimeStamp", Time.time);
			Shader.SetGlobalFloat("_EnvEffect_RimSpeed", speed);
			Shader.SetGlobalFloat("_EnvEffect_RimWidth", 0.64f);
			Shader.SetGlobalVector("_EnvEffect_CharacterPos", pos);
			Shader.SetGlobalVector("_EnvEffect_RimColor", new Vector4(0.15f, 1.4f, 1.67f, 1f));
			Shader.SetGlobalVector("_EnvEffect_Border", new Vector4(width, height, dist, 1f));
			Shader.SetGlobalTexture("_IceTexture", m_IceTexture);
			Shader.SetGlobalVector("_EnvEffect_ForwardDirWS", forwardDir);
			Shader.EnableKeyword("_SCAN_EFFECT_ENV");
		}
	}

	[ContextMenu("Scan Test")]
	private void ScanTest()
	{
		StartEffect(transform.parent.position);
	}

	[ContextMenu("Clear All Effects")]
	private void ClearAllEffects()
	{
		for (int i = 0; i < 6; i++)
		{
			m_TimeStamps[i] = -1f;
			m_ActiveEffects[i] = false;
			m_ColorType[i] = 0f;
		}
		m_CurrentIndex = 0;
		UpdateShaderParameters();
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

	public int GetActiveEffectCount()
	{
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			if (m_ActiveEffects[i] && m_TimeStamps[i] > 0f)
			{
				num++;
			}
		}
		return num;
	}

	private bool IsEffectActive(int index)
	{
		if (!m_ActiveEffects[index] || m_TimeStamps[index] <= 0f)
		{
			return false;
		}
		return Time.time - m_TimeStamps[index] < 10f;
	}
}
