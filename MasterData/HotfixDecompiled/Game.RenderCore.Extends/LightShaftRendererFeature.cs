public class LightShaftRendererFeature : ScriptableRendererFeature
{
	public LightShaftSettings settings = new LightShaftSettings();

	private LightShaftPass _lightShaftsPass;

	private void OnDisable()
	{
		int num = 0;
		LightShaftPass lightShaftPass = default;
		while (true)
		{
			switch (num)
			{
			case 3:
			{
				LightShaftPass lightShaftsPass = _lightShaftsPass;
				if (lightShaftsPass == null)
				{
					lightShaftPass = lightShaftsPass;
					num = 1;
				}
				else
				{
					lightShaftPass = lightShaftsPass;
					num = 2;
				}
				break;
			}
			case 1:
				return;
			case 2:
				((LightShaftPass)(lightShaftPass)).Dispose();
				return;
			default:
				if (_lightShaftsPass != null)
				{
					num = 3;
					break;
				}
				return;
			}
		}
	}

	private void OnDestroy()
	{
		int num = 2;
		LightShaftPass lightShaftPass = default;
		while (true)
		{
			switch (num)
			{
			case 1:
			{
				LightShaftPass lightShaftsPass = _lightShaftsPass;
				if (lightShaftsPass == null)
				{
					lightShaftPass = lightShaftsPass;
					num = 0;
				}
				else
				{
					lightShaftPass = lightShaftsPass;
					num = 3;
				}
				break;
			}
			default:
				if (_lightShaftsPass != null)
				{
					num = 1;
					break;
				}
				return;
			case 0:
				return;
			case 3:
				((LightShaftPass)(lightShaftPass)).Dispose();
				return;
			}
		}
	}

	public override void Create()
	{
		_lightShaftsPass = new LightShaftPass();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
				goto __obf_state_4_default;
		__obf_state_4_0:
			if (!(UnityEngine.Object)(settings.lightShaftShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_4_2;
			}
			return;
		__obf_state_4_1:
			if (((Camera)(renderingData.cameraData.camera)).cameraType != (CameraType)16)
			{
				goto __obf_state_4_4;
			}
			return;
		__obf_state_4_default:
			if (settings.enable)
			{
				goto __obf_state_4_0;
			}
			return;
		__obf_state_4_2:
			if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)(4))
			{
				return;
			}
			goto __obf_state_4_1;
		__obf_state_4_4:
			((LightShaftPass)(_lightShaftsPass)).Setup((LightShaftSettings)(settings), (ScriptableRenderer)(renderer));
			((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_lightShaftsPass));
			return;


	}
}
