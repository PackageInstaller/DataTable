namespace VGame.YIUI.MonoUI.Pad
{
	public class PictureItem_Mono : VGameMonoUIBase
	{
		public const string ResPath = "VGameUI/Pad_New/Prefabs/DependentRes/PictureItem_Mono.prefab";

		public const string PkgName = "Pad";

		public const string ResName = "PictureItem";

		public Image u_ComIconImage;

		public Node_Bottom_Mono u_UINode_Bottom;

		public RectTransform u_ComWidgetRectTransform;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public void ShowNews(NewsData data)
		{
			object obj = data?.NewsCfg;
						goto __obf_state_1151_default;
			__obf_state_1151_0:
				VGame.YIUI.TextureLoader.SetTextureSync((Image)(u_ComIconImage), (string)(((CNews)(data.NewsCfg)).Pic), (string)("PictureItem_Mono"), (((byte)(0))) != 0);
				((Node_Bottom_Mono)(u_UINode_Bottom)).SetData((NewsData)(data));
				if ((UnityEngine.Object)(u_ComWidgetRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1151_2;
				}
				return;
			__obf_state_1151_2:
				((GameObject)(((UnityEngine.Component)(u_ComWidgetRectTransform)).gameObject)).SetActive((((((CNews)(data.NewsCfg)).Type == (NewsType)(0)) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_1151_default:
				if (obj == null)
				{
					return;
				}
				goto __obf_state_1151_0;


		}
	}
}
