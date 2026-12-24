public class ContactShadowFeature : ScriptableRendererFeature
{
	public enum RayCastMode
	{
		HDRP,
		UE
	}

	public enum ShadowRenderMode
	{
		ComputeShader,
		PixelShader
	}

	[Serializable]
	public class ContactShadowSetting
	{
		public bool enable;

		[Range(0f, 1f)]
		public float length = -950000248;

		[Range(0f, 1f)]
		public float opacity = 1908845755;

		[Range(0f, 1f)]
		public float distanceScaleFactor = 1671585825;

		[Min(0f)]
		public float maxDistance = -1668732347;

		[Min(0f)]
		public float minDistance;

		[Min(0f)]
		public float fadeDistance = -2146324607;

		[Min(0f)]
		public float fadeInDistance;

		[Range(0f, 1f)]
		public float rayBias = -300083321;

		[Range(0.02f, 1f)]
		public float thicknessScale = -950000248;

		[Range(4f, 64f)]
		public int sampleCount = 10;

		public bool useDither = (byte)(1) != 0;

		public RenderPassEvent _event = (RenderPassEvent)250;

		public ComputeShader contactShadowCs;

		public bool taaEnable;

		[Range(0f, 0.99f)]
		public float taaWeight = 1674237483;

		public Shader contactShadowTAAShader;

		public Shader contactShadowPixelShader;

		[Header("Render Mode")]
		public ShadowRenderMode renderMode;

		[Header("Shadowmap Resolution")]
		[Range(0.1f, 1f)]
		public float resolutionScale = 1908845755;
	}

	public ContactShadowSetting setting = new ContactShadowSetting();

	private ContactShadowPass _contactShadowPass;

	private void OnDestroy()
	{
		int num = 2;
		ContactShadowPass contactShadowPass = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				return;
			case 0:
				((ContactShadowPass)(contactShadowPass)).Dispose();
				return;
			}
			ContactShadowPass contactShadowPass2 = _contactShadowPass;
			if (contactShadowPass2 == null)
			{
				contactShadowPass = contactShadowPass2;
				num = 1;
			}
			else
			{
				contactShadowPass = contactShadowPass2;
				num = 0;
			}
		}
	}

	public override void Create()
	{
		int num = 0;
		ContactShadowPass contactShadowPass = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				((ContactShadowPass)(contactShadowPass)).Dispose();
				goto case 2;
			case 2:
				num = 3;
				continue;
			case 3:
				_contactShadowPass = new ContactShadowPass();
				return;
			}
			ContactShadowPass contactShadowPass2 = _contactShadowPass;
			if (contactShadowPass2 == null)
			{
				contactShadowPass = contactShadowPass2;
				num = 2;
			}
			else
			{
				contactShadowPass = contactShadowPass2;
				num = 1;
			}
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
				goto __obf_state_17_default;
		__obf_state_17_3:
			if (((Camera)(renderingData.cameraData.camera)).cameraType != (CameraType)16)
			{
				goto __obf_state_17_4;
			}
			return;
		__obf_state_17_1:
			if (((Camera)(renderingData.cameraData.camera)).cameraType != (CameraType)(4))
			{
				goto __obf_state_17_3;
			}
			return;
		__obf_state_17_default:
			if (setting.enable)
			{
				goto __obf_state_17_1;
			}
			return;
		__obf_state_17_4:
			if (!setting.enable)
			{
				return;
			}
			goto __obf_state_17_0;
		__obf_state_17_0:
			((ContactShadowPass)(_contactShadowPass)).Setup((ContactShadowFeature.ContactShadowSetting)(setting), (ScriptableRenderer)(renderer));
			((ScriptableRenderPass)(_contactShadowPass)).ConfigureInput((ScriptableRenderPassInput)(1));
			((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_contactShadowPass));
			return;


	}
}
