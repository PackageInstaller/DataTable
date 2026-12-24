namespace VGame.YIUI.Editor
{
	[RequireComponent(typeof(VGame.TranslucentImage.TranslucentImage))]
	public class ImageBlurBindCamera : MonoBehaviour
	{
		[SerializeField]
		private UIImageBlurConfig imageBlurConfig;

		private VGame.TranslucentImage.TranslucentImage translucentImage;

		private void Awake()
		{
			translucentImage = ((UnityEngine.Component)(this)).GetComponent<TranslucentImage>();
		}

		private void Start()
		{
			int num = 2;
			TranslucentImageSource translucentImageSource = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.Error((string)("UICamera has no TranslucentImageSource component"));
					return;
				case 1:
					Log.Error((string)("UICamera is null"));
					return;
				default:
					num = ((UnityEngine.Object)(YIUIFramework.Singleton<PanelMgr>.Inst.UICamera) == (UnityEngine.Object)(null) ? 1 : 3);
					break;
				case 3:
					translucentImageSource = ((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICamera)).GetComponent<TranslucentImageSource>();
					num = ((!(UnityEngine.Object)(translucentImageSource) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 0:
					((TranslucentImage)(translucentImage)).source = (TranslucentImageSource)(translucentImageSource);
					((ImageBlurBindCamera)(this)).ApplyBlurConfig();
					return;
				}
			}
		}

		private void ApplyBlurConfig()
		{
			TranslucentImageSource translucentImageSource = default;
						goto __obf_state_1196_default;
			__obf_state_1196_4:
				((Graphic)(translucentImage)).color = (imageBlurConfig.MatColor);
				if ((UnityEngine.Object)(imageBlurConfig.BlurConfig) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1196_0;
				}
				return;
			__obf_state_1196_default:
				if ((UnityEngine.Object)(imageBlurConfig) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1196_3;
			__obf_state_1196_6:
				((TranslucentImageSource)(translucentImageSource)).BlurConfig = (BlurConfig)(imageBlurConfig.BlurConfig);
				return;
			__obf_state_1196_1:
				((Graphic)(translucentImage)).material = (Material)(imageBlurConfig.ImageMat);
				goto IL_008c;
			__obf_state_1196_0:
				translucentImageSource = ((TranslucentImage)(translucentImage)).source;
				if ((UnityEngine.Object)(translucentImageSource) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1196_6;
				}
				return;
			__obf_state_1196_5:
				((Image)(translucentImage)).sprite = (Sprite)(imageBlurConfig.ImageSprite);
				goto IL_00f6;
			__obf_state_1196_3:
				if ((UnityEngine.Object)(imageBlurConfig.ImageSprite) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1196_5;
				}
				goto IL_00f6;
			__obf_state_1196_7:
				{
					if ((UnityEngine.Object)(imageBlurConfig.ImageMat) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1196_1;
					}
					goto IL_008c;
				}
			IL_00f6:
				goto __obf_state_1196_7;
			IL_008c:
				goto __obf_state_1196_4;


		}
	}
}
