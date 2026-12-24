namespace VGame.FunctionView
{
	public class DisplayCameraBrainNodeHandler : AExecTriggerNodeHandler<DisplayCameraBrainNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void Exec(Flow flow, DisplayCameraBrainNode node)
		{
			int num = 4;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (node.blendOverridden)
					{
						num = 5;
						continue;
					}
					goto IL_003c;
				case 3:
					if (!node.blendOverridden)
					{
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 1:
					node.originalBlendStyle = cinemachineBrain.m_DefaultBlend.m_Style;
					node.overriddenBrain = cinemachineBrain;
					node.blendOverridden = (byte)(1) != 0;
					goto IL_00e9;
				case 5:
					if ((UnityEngine.Object)(node.overriddenBrain) != (UnityEngine.Object)(cinemachineBrain))
					{
						num = 0;
						continue;
					}
					goto IL_003c;
				case 0:
					DisplayCameraBrainNodeHandler.RestoreBlend((DisplayCameraBrainNode)(node));
					goto IL_003c;
				case 6:
					{
						cinemachineBrain.m_DefaultBlend.m_Style = node.blendStyle;
						return;
					}
					IL_00e9:
					num = 6;
					continue;
					IL_003c:
					num = 3;
					continue;
				}
				cinemachineBrain = DisplayCameraBrainNodeHandler.ResolveBrain();
				if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		public override void OnGraphStoped(DisplayCameraBrainNode node)
		{
			DisplayCameraBrainNodeHandler.RestoreBlend((DisplayCameraBrainNode)(node));
		}

		private static void RestoreBlend(DisplayCameraBrainNode node)
		{
			CinemachineBrain overriddenBrain = default;
						goto __obf_state_184_default;
			__obf_state_184_3:
				overriddenBrain = node.overriddenBrain;
				if ((UnityEngine.Object)(overriddenBrain) != (UnityEngine.Object)(null))
				{
					goto __obf_state_184_2;
				}
				goto IL_008e;
			__obf_state_184_default:
				if (!node.blendOverridden)
				{
					return;
				}
				goto __obf_state_184_3;
			__obf_state_184_1:
				overriddenBrain.m_DefaultBlend.m_Style = node.originalBlendStyle;
				goto IL_008e;
			__obf_state_184_2:
				if (overriddenBrain.m_DefaultBlend.m_Style == node.blendStyle)
				{
					goto __obf_state_184_1;
				}
				goto IL_008e;
			__obf_state_184_0:
				{
					node.overriddenBrain = null;
					node.originalBlendStyle = (CinemachineBlendDefinition.Style)(0);
					node.blendOverridden = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_008e:
				goto __obf_state_184_0;


		}

		private unsafe static CinemachineBrain ResolveBrain()
		{
			int num = 3;
			UICameraMgr uICameraMgr2 = default;
			Camera camera2 = default;
			CinemachineBrain result2 = default;
			Camera camera = default;
			object obj = default;
			CinemachineBrain result = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_00f2;
				case 4:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					if (uICameraMgr == null)
					{
						uICameraMgr2 = uICameraMgr;
						num = 2;
					}
					else
					{
						uICameraMgr2 = uICameraMgr;
						num = 6;
					}
					continue;
				}
				case 5:
					if (((UnityEngine.Component)(camera2)).TryGetComponent(out *(CinemachineBrain*)((UIntPtr)(&result2))))
					{
						return result2;
					}
					break;
				case 6:
					obj2 = ((UICameraMgr)(uICameraMgr2)).GetMainCamera();
					goto IL_00f2;
				default:
					camera = Camera.main;
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0035;
				case 0:
					camera2 = (Camera)obj;
					if ((UnityEngine.Object)(camera2) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					{
						if (((UnityEngine.Component)(camera)).TryGetComponent(out *(CinemachineBrain*)((UIntPtr)(&result))))
						{
							return result;
						}
						goto IL_0035;
					}
					IL_00f2:
					obj = obj2;
					num = 0;
					continue;
					IL_0035:
					num = 4;
					continue;
				}
				break;
			}
			return null;
		}
	}
}
