using UnityEngine;

namespace BlackJack.ShaderLibrary;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class TraditionalCelRenderingSimple : MonoBehaviour
{
	public TraditionalCelShadingEnv m_actorShadingEnv;

	public bool m_autoDetectSpecialMat;

	public Transform[] m_includeNodes;

	public Transform m_face;

	public Material m_faceMaterial;

	private void Awake()
	{
		Init();
	}

	private void OnEnable()
	{
		if (m_actorShadingEnv.NeedReInit)
		{
			Init();
		}
	}

	public void Update()
	{
		if (m_actorShadingEnv.NeedReInit)
		{
			Init();
		}
		m_actorShadingEnv.UpdateKeyWord();
		m_actorShadingEnv.UpdateShadingEnv();
		m_actorShadingEnv.UpdatePropblocks();
		m_actorShadingEnv.SetRenderList();
		if (m_face != null && m_faceMaterial != null && m_faceMaterial.HasProperty("_TraditionalCelForProjectUHeadForward"))
		{
			m_faceMaterial.SetVector("_TraditionalCelForProjectUHeadForward", m_face.up);
		}
	}

	private void OnDisable()
	{
		m_actorShadingEnv.UpdateKeyWord();
		m_actorShadingEnv.UpdateShadingEnv();
		m_actorShadingEnv.UpdatePropblocks();
		m_actorShadingEnv.SetRenderList();
	}

	public void Init()
	{
		if (m_includeNodes != null)
		{
			m_actorShadingEnv.InitRenderList(gameObject, m_includeNodes);
		}
	}

	protected void OnValidate()
	{
		if (m_actorShadingEnv.NeedReInit)
		{
			Init();
		}
		m_actorShadingEnv.UpdateKeyWord();
		m_actorShadingEnv.UpdateShadingEnv();
		m_actorShadingEnv.UpdatePropblocks();
		m_actorShadingEnv.SetRenderList();
	}
}
