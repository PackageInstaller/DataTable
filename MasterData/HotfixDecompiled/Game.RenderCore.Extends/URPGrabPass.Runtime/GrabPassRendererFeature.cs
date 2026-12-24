namespace URPGrabPass.Runtime
{
	public class GrabPassRendererFeature : ScriptableRendererFeature
	{
		[Serializable]
		public class GrabPassSetting
		{
			public bool enable = (byte)(1) != 0;

			[Tooltip("When to render distortion objects to RT.")]
			public GrabTiming _timing = (GrabTiming)(1);

			[Tooltip("Texture name of the offscreen RT exposed to shaders.")]
			public string _grabbedTextureName = "_GrabbedTexture";

			[Tooltip("Light Mode of shaders that render to the offscreen RT.")]
			public List<string> _shaderLightModes = new List<string> { "UseColorTexture" };

			[Tooltip("How to sort objects during rendering.")]
			public SortingCriteria _sortingCriteria = (SortingCriteria)23;

			[Tooltip("参与渲染到 RT 的渲染队列范围，默认仅半透明（2000-5000），可缩小渲染剔除/排序成本。")]
			public GrabQueueRange _renderQueueRange = (GrabQueueRange)2;

			[Tooltip("RT 分辨率缩放（相对相机分辨率）。")]
			[Range(0.2f, 1f)]
			public float _grabRTResolutionScale = 1908845755;

			[Tooltip("当场景中不存在任何 GrabPassItem 使用者时，跳过本 Feature（不分配 RT / 不 Draw / 不开启 keyword），零开销。\n关闭此项则始终执行 Pass（用于调试或使用者不通过 GrabPassItem 注册的情况）。")]
			public bool _skipWhenNoUser = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public enum GrabQueueRange
		{
			All,
			Opaque,
			Transparent
		}

		private const string GrabPassOnKeyword = "_GRAB_PASS_ON";

		public GrabPassSetting _Setting = new GrabPassSetting();

		private GrabColorTexturePass _grabColorTexturePass;

		private GlobalKeyword _grabPassGlobalKeyword;

		public override void Create()
		{
			_grabPassGlobalKeyword = GlobalKeyword.Create((string)("_GRAB_PASS_ON"));
			_grabColorTexturePass = new GrabColorTexturePass(_grabPassGlobalKeyword);
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
						goto __obf_state_71_default;
			__obf_state_71_default:
				if (_grabColorTexturePass == null)
				{
					return;
				}
				goto __obf_state_71_3;
			__obf_state_71_4:
				if (((Camera)(renderingData.cameraData.camera)).cameraType == (CameraType)16)
				{
					return;
				}
				goto __obf_state_71_2;
			__obf_state_71_2:
				if (_Setting._skipWhenNoUser)
				{
					goto __obf_state_71_0;
				}
				goto IL_009f;
			__obf_state_71_3:
				if (!_Setting.enable)
				{
					return;
				}
				goto __obf_state_71_4;
			__obf_state_71_0:
				if (((GrabPassManager)(GrabPassManager.Instance)).GetGrabPassItemCount() == 0)
				{
					return;
				}
				goto IL_009f;
			__obf_state_71_5:
				{
					((GrabColorTexturePass)(_grabColorTexturePass)).Setup((GrabTiming)((int)_Setting._timing), (string)(_Setting._grabbedTextureName), (IEnumerable<string>)(_Setting._shaderLightModes), (SortingCriteria)((int)_Setting._sortingCriteria), (_Setting._grabRTResolutionScale), (GrabPassRendererFeature.ToRenderQueueRange((GrabPassRendererFeature.GrabQueueRange)((int)_Setting._renderQueueRange))));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_grabColorTexturePass));
					return;
				}
			IL_009f:
				goto __obf_state_71_5;


		}

		protected override void Dispose(bool disposing)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
					if (disposing)
					{
						break;
					}
					return;
				case 1:
					_grabColorTexturePass = null;
					return;
				}
				num = 1;
			}
		}

		private static RenderQueueRange ToRenderQueueRange(GrabQueueRange range)
		{
			return (range switch
			{
				GrabQueueRange.Opaque => 0, 
				GrabQueueRange.Transparent => 2, 
				_ => 1, 
			}) switch
			{
				2 => RenderQueueRange.transparent, 
				1 => RenderQueueRange.all, 
				_ => RenderQueueRange.opaque, 
			};
		}
	}
}
