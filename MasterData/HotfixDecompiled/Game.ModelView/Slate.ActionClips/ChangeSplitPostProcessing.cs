namespace Slate.ActionClips
{
	[Category("PostProcessing")]
	[Description("Use Split PostProcessing.")]
	public class ChangeSplitPostProcessing : ActionClip
	{
		private bool OrignalUse;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		private static string RevertSpiltPostProcess = "RevertSpiltPostProcess";

		private bool needRevert;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		private bool NeedRevert
		{
			get
			{
				return needRevert;
			}
			set
			{
				int num = 0;
				object obj3 = default;
				object obj4 = default;
				object obj = default;
				int num2 = default;
				while (true)
				{
					object obj2;
					int num3;
					switch (num)
					{
					case 4:
						obj2 = obj3;
						num3 = 1;
						goto IL_009d;
					case 5:
						obj2 = obj3;
						num3 = 0;
						goto IL_009d;
					case 2:
					{
						object obj5 = obj4;
						if (!OrignalUse)
						{
							obj3 = obj5;
							num = 5;
						}
						else
						{
							obj3 = obj5;
							num = 4;
						}
						continue;
					}
					case 1:
						obj2 = obj4;
						num3 = -1;
						goto IL_009d;
					case 3:
						{
							PlayerPrefs.SetInt((string)(obj), (num2));
							return;
						}
						IL_009d:
						num2 = num3;
						obj = obj2;
						num = 3;
						continue;
					}
					needRevert = value;
					string revertSpiltPostProcess = RevertSpiltPostProcess;
					if (!needRevert)
					{
						obj4 = revertSpiltPostProcess;
						num = 1;
					}
					else
					{
						obj4 = revertSpiltPostProcess;
						num = 2;
					}
				}
			}
		}

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(UnityEngine.Rendering.Universal.RenderManager.Instance) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((ChangeSplitPostProcessing)(this)).RevertSetting();
					OrignalUse = GraphicsUtils.GetSpiltPostProcessing();
					GraphicsUtils.ToggleSpiltPostProcessing((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ChangeSplitPostProcessing)(this)).NeedRevert = (((byte)(1))) != 0;
					return;
				}
				num = 0;
			}
		}

		protected override void OnExit()
		{
			((ChangeSplitPostProcessing)(this)).RevertSetting();
		}

		protected override void OnRootDisabled()
		{
			((ChangeSplitPostProcessing)(this)).RevertSetting();
		}

		private void RevertSetting()
		{
						goto __obf_state_495_default;
			__obf_state_495_1:
				GraphicsUtils.ToggleSpiltPostProcessing(((OrignalUse ? ((byte)1) : ((byte)0))) != 0);
				((ChangeSplitPostProcessing)(this)).NeedRevert = (((byte)(0))) != 0;
				return;
			__obf_state_495_default:
				if ((UnityEngine.Object)(UnityEngine.Rendering.Universal.RenderManager.Instance) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_495_0;
			__obf_state_495_0:
				if (((ChangeSplitPostProcessing)(this)).NeedRevert)
				{
					goto __obf_state_495_1;
				}
				return;


		}
	}
}
