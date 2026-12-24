public class ScanLineFeature : ScriptableRendererFeature
{
	public enum ScanLineType
	{
		DefaultSphere,
		Texture
	}

	[Serializable]
	public class ScanLineSetting
	{
		public bool enable;

		[ColorUsage(true, true)]
		public Color tint = Color.blue;

		public float scanLineControl = -2031466497;

		public float scanLineLength = -1170281751;

		public float scannedBrightness = -1530698754;

		[Header("Scan Line Shape")]
		public ScanLineType scanLineType;

		public float sphereTilling = -599366940;

		public float sphereMaskLength = -705878598;

		public Texture2D scanLineShapeTex;

		public Vector2 scanLineShapePanner;

		[Header("Mask")]
		public Texture2D sphereMask;

		public float maskTillingX = 1908845755;

		public float maskTillingY = 1908845755;

		public RenderPassEvent _event = (RenderPassEvent)500;

		public Shader scanLineShader;
	}

	public ScanLineSetting _Setting = new ScanLineSetting();

	private ScanLinePass _scanLinePass;

	public static void SafeDestroy(UnityEngine.Object o)
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				num = ((!Application.isPlaying) ? 3 : 2);
				continue;
			case 2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(o));
				return;
			case 3:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(o));
				return;
			}
			if ((UnityEngine.Object)(o) == (UnityEngine.Object)(null))
			{
				return;
			}
			num = 1;
		}
	}

	private void OnDestroy()
	{
		int num = 2;
		ScanLinePass scanLinePass = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				((ScanLinePass)(scanLinePass)).Dispose();
				return;
			}
			ScanLinePass scanLinePass2 = _scanLinePass;
			if (scanLinePass2 == null)
			{
				scanLinePass = scanLinePass2;
				num = 0;
			}
			else
			{
				scanLinePass = scanLinePass2;
				num = 1;
			}
		}
	}

	public override void Create()
	{
				goto __obf_state_36_default;
		__obf_state_36_0:
			_Setting.scanLineShader = Shader.Find((string)("VGame/ScanLine"));
			goto IL_001a;
		__obf_state_36_default:
			if ((UnityEngine.Object)(_Setting.scanLineShader) == (UnityEngine.Object)(null))
			{
				goto __obf_state_36_0;
			}
			goto IL_001a;
		__obf_state_36_2:
			{
				_scanLinePass = new ScanLinePass();
				return;
			}
		IL_001a:
			goto __obf_state_36_2;


	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
				goto __obf_state_37_default;
		__obf_state_37_default:
			if (!_Setting.enable)
			{
				return;
			}
			goto __obf_state_37_2;
		__obf_state_37_0:
			if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)16)
			{
				return;
			}
			goto __obf_state_37_1;
		__obf_state_37_2:
			if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)ExprUtility.Add((2018297415), (-2018297411)))
			{
				return;
			}
			goto __obf_state_37_0;
		__obf_state_37_1:
			((ScanLinePass)(_scanLinePass)).Setup((ScanLineFeature.ScanLineSetting)(_Setting), (ScriptableRenderer)(renderer));
			((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_scanLinePass));
			return;


	}
}
