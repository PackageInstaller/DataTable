namespace VGame.SGSR2
{
	[CreateAssetMenu(menuName = "VGame/SGSR2/Runtime Resources", fileName = "SGSR2RuntimeResources")]
	public sealed class SGSR2RuntimeResources : ScriptableObject
	{
		private const string ResourcePath = "VGame/SGSR2/SGSR2RuntimeResources";

		[Header("SGSR 2.0 2-Pass FS")]
		public Shader convertShader;

		public Shader upscaleShader;

		[Header("SGSR 2.0 3-Pass CS")]
		public ComputeShader convertCS;

		public ComputeShader activateCS;

		public ComputeShader upscaleCS;

		public ComputeShader sharpenCS;

		public static SGSR2RuntimeResources Create(Shader convertShader, Shader upscaleShader, ComputeShader convertCS, ComputeShader activateCS, ComputeShader upscaleCS, ComputeShader sharpenCS)
		{
			SGSR2RuntimeResources sGSR2RuntimeResources = ScriptableObject.CreateInstance<SGSR2RuntimeResources>();
			sGSR2RuntimeResources.convertShader = convertShader;
			sGSR2RuntimeResources.upscaleShader = upscaleShader;
			sGSR2RuntimeResources.convertCS = convertCS;
			sGSR2RuntimeResources.activateCS = activateCS;
			sGSR2RuntimeResources.upscaleCS = upscaleCS;
			sGSR2RuntimeResources.sharpenCS = sharpenCS;
			return sGSR2RuntimeResources;
		}

		public static SGSR2RuntimeResources LoadDefault()
		{
			return Resources.Load<SGSR2RuntimeResources>("VGame/SGSR2/SGSR2RuntimeResources");
		}
	}
}
