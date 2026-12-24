namespace VGame.Mono
{
	public class ChangeURPAsset : MonoBehaviour
	{
		public UniversalRenderPipelineAsset asset;

		private void Start()
		{
						goto __obf_state_85_default;
			__obf_state_85_default:
				if ((UnityEngine.Object)(asset) != (UnityEngine.Object)(null))
				{
					goto __obf_state_85_2;
				}
				goto IL_0049;
			__obf_state_85_2:
				GraphicsSettings.renderPipelineAsset = (RenderPipelineAsset)(asset);
				goto IL_0049;
			__obf_state_85_1:
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(this));
					return;
				}
			IL_0049:
				goto __obf_state_85_1;


		}
	}
}
