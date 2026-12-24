[DisallowMultipleRendererFeature(null)]
public class CapsuleAORenderFeature : ScriptableRendererFeature
{
	public CapsuleAOSettings settings = new CapsuleAOSettings();

	private CapsuleAOPass capsuleAOPass;

	private Material material;

	private static readonly string shaderPath = "Hidden/CapsuleAO";

	public override void Create()
	{
				goto __obf_state_12_default;
		__obf_state_12_default:
			if (capsuleAOPass == null)
			{
				goto __obf_state_12_2;
			}
			goto IL_0048;
		__obf_state_12_1:
			settings.Shader = Shader.Find((string)(shaderPath));
			goto IL_0075;
		__obf_state_12_2:
			capsuleAOPass = new CapsuleAOPass();
			goto IL_0048;
		__obf_state_12_3:
			if ((UnityEngine.Object)(settings.Shader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_12_1;
			}
			goto IL_0075;
		__obf_state_12_0:
			{
				((CapsuleAORenderFeature)(this)).GetMaterial();
				return;
			}
		IL_0048:
			goto __obf_state_12_3;
		IL_0075:
			goto __obf_state_12_0;


	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
				goto __obf_state_13_default;
		__obf_state_13_2:
			if (((CapsuleAORenderFeature)(this)).GetMaterial())
			{
				goto __obf_state_13_3;
			}
			return;
		__obf_state_13_default:
			if (settings == null)
			{
				return;
			}
			goto __obf_state_13_4;
		__obf_state_13_4:
			if (!(UnityEngine.Object)(settings.Shader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_13_0;
			}
			return;
		__obf_state_13_0:
			if (settings.enable)
			{
				goto __obf_state_13_2;
			}
			return;
		__obf_state_13_3:
			((CapsuleAOPass)(capsuleAOPass)).Setup((ScriptableRenderer)(renderer), (CapsuleAOSettings)(settings), (Material)(material));
			((ScriptableRenderPass)(capsuleAOPass)).ConfigureInput((ScriptableRenderPassInput)(2));
			((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(capsuleAOPass));
			return;


	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy((UnityEngine.Object)(material));
	}

	private bool GetMaterial()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 4:
				return (byte)(1) != 0;
			default:
				num = ((!(UnityEngine.Object)(material) != (UnityEngine.Object)(null)) ? 2 : 4);
				break;
			case 2:
				num = ((UnityEngine.Object)(settings.Shader) == (UnityEngine.Object)(null) ? 3 : 0);
				break;
			case 3:
				return (byte)(0) != 0;
			case 0:
				material = CoreUtils.CreateEngineMaterial((Shader)(settings.Shader));
				return (UnityEngine.Object)(material) != (UnityEngine.Object)(null);
			}
		}
	}
}
