public class GTAORenderFeature : ScriptableRendererFeature
{
	[SerializeField]
	[HideInInspector]
	private Shader m_Shader;

	public GroundTruthAmbientOcclusionSettings m_Settings = new GroundTruthAmbientOcclusionSettings();

	private Material m_Material;

	private GTAOPass m_SSAOPass;

	private const string k_ShaderName = "Hidden/URP Extension/GroundTruthAmbientOcclusion";

	public override void Create()
	{
				goto __obf_state_26_default;
		__obf_state_26_default:
			if (m_SSAOPass == null)
			{
				goto __obf_state_26_0;
			}
			goto IL_001a;
		__obf_state_26_0:
			m_SSAOPass = new GTAOPass();
			goto IL_001a;
		__obf_state_26_1:
			{
				((GTAORenderFeature)(this)).GetMaterial();
				m_SSAOPass.profilerTag = ((UnityEngine.Object)(this)).name;
				return;
			}
		IL_001a:
			goto __obf_state_26_1;


	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 2:
			{
				object[] array = new object[2];
				array[0] = GetType().Name;
				array[1] = m_SSAOPass.profilerTag;
				UnityEngine.Debug.LogErrorFormat((string)("{0}.AddRenderPasses(): Missing material. {1} render pass will not be added. Check for missing reference in the renderer resources."), (array));
				return;
			}
			default:
				num = ((!((GTAORenderFeature)(this)).GetMaterial()) ? 2 : 3);
				break;
			case 0:
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_SSAOPass));
				return;
			case 3:
				if (((GTAOPass)(m_SSAOPass)).Setup((GroundTruthAmbientOcclusionSettings)(m_Settings), (ScriptableRenderer)(renderer)))
				{
					num = 0;
					break;
				}
				return;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		int num = 2;
		GTAOPass gTAOPass = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			{
				GTAOPass sSAOPass = m_SSAOPass;
				if (sSAOPass == null)
				{
					gTAOPass = sSAOPass;
					num = 0;
				}
				else
				{
					gTAOPass = sSAOPass;
					num = 3;
				}
				break;
			}
			default:
				RenderUtility.SafeDestroy((UnityEngine.Object)(m_Material));
				if (disposing)
				{
					num = 1;
					break;
				}
				return;
			case 0:
				return;
			case 3:
				((GTAOPass)(gTAOPass)).Dispose();
				return;
			}
		}
	}

	private bool GetMaterial()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
				m_Shader = Shader.Find((string)("Hidden/URP Extension/GroundTruthAmbientOcclusion"));
				if ((UnityEngine.Object)(m_Shader) == (UnityEngine.Object)(null))
				{
					num = 3;
					break;
				}
				goto IL_00a1;
			case 0:
				if ((UnityEngine.Object)(m_Shader) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				goto IL_00a1;
			case 4:
				return (byte)(1) != 0;
			default:
				num = ((UnityEngine.Object)(m_Material) != (UnityEngine.Object)(null) ? 4 : 0);
				break;
			case 3:
				return (byte)(0) != 0;
			case 5:
				{
					m_Material = new Material(m_Shader);
					m_SSAOPass.material = m_Material;
					return (UnityEngine.Object)(m_Material) != (UnityEngine.Object)(null);
				}
				IL_00a1:
				num = 5;
				break;
			}
		}
	}
}
