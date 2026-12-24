namespace StoryFlowSys
{
	public class NodeDescription
	{
		public readonly LogicNodeType NodeType;

		public ClipConfig Clipcfg { get; set; }

		public ControllerConfig ControllerCfg { get; set; }

		public MixerConfig MixerCfg { get; set; }

		public bool IsAdditive { get; set; }

		public AvatarMask Mask { get; set; }

		public NodeDescription(LogicNodeType nodeType)
		{
			NodeType = nodeType;
			((NodeDescription)(this)).Clipcfg = (ClipConfig)(null);
			((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(null);
			((NodeDescription)(this)).MixerCfg = (MixerConfig)(null);
		}

		public NodeDescription(LogicNodeType nodeType, PlayableOutput output)
		{
			NodeType = nodeType;
			((NodeDescription)(this)).Clipcfg = (ClipConfig)(null);
			((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(null);
			((NodeDescription)(this)).MixerCfg = (MixerConfig)(null);
		}

		public NodeDescription(LogicNodeType nodeType, int layerNum, bool isDynamicLayerMixer)
		{
			NodeType = nodeType;
			((NodeDescription)(this)).Clipcfg = (ClipConfig)(null);
			((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(null);
			((NodeDescription)(this)).MixerCfg = (MixerConfig)(new MixerConfig(layerNum, isDynamicLayerMixer));
		}

		public NodeDescription(LogicNodeType nodeType, AnimationClip animationClip)
		{
			NodeType = nodeType;
			((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(null);
			((NodeDescription)(this)).MixerCfg = (MixerConfig)(null);
			((NodeDescription)(this)).Clipcfg = (ClipConfig)(new ClipConfig());
			((ClipConfig)(((NodeDescription)(this)).Clipcfg)).SetAnimationClip((AnimationClip)(animationClip));
		}

		public NodeDescription(LogicNodeType nodeType, RuntimeAnimatorController controller, string controllerStateName, int controllerClipLayer, string controllerTempClipName, string controllerTimeParamName, string controllerMirrorParamName, AnimationClip clip)
		{
			NodeType = nodeType;
			((NodeDescription)(this)).Clipcfg = (ClipConfig)(null);
			((NodeDescription)(this)).MixerCfg = (MixerConfig)(null);
			((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(new ControllerConfig());
			((ControllerConfig)(((NodeDescription)(this)).ControllerCfg)).SetControllerInfo((RuntimeAnimatorController)(controller), (string)(controllerStateName), (controllerClipLayer), (string)(controllerTempClipName), (string)(controllerTimeParamName), (string)(controllerMirrorParamName));
			((ControllerConfig)(((NodeDescription)(this)).ControllerCfg)).SetAnimationClip((AnimationClip)(clip));
			((NodeDescription)(this)).ControllerCfg.IsOutSideAnimLogic = (byte)(0) != 0;
		}

		public NodeDescription(LogicNodeType nodeType, RuntimeAnimatorController controller)
		{
			NodeType = nodeType;
			((NodeDescription)(this)).Clipcfg = (ClipConfig)(null);
			((NodeDescription)(this)).MixerCfg = (MixerConfig)(null);
			((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(new ControllerConfig());
			((ControllerConfig)(((NodeDescription)(this)).ControllerCfg)).SetControllerInfo((RuntimeAnimatorController)(controller));
			((NodeDescription)(this)).ControllerCfg.IsOutSideAnimLogic = (byte)(1) != 0;
		}

		public void Destroy()
		{
					goto __obf_state_6_default;
			__obf_state_6_2:
				((ControllerConfig)(((NodeDescription)(this)).ControllerCfg)).SetAnimationClip((AnimationClip)(null));
				((ControllerConfig)(((NodeDescription)(this)).ControllerCfg)).SetControllerInfo((RuntimeAnimatorController)(null), (string)(null), (ExprUtility.Multiply((-1691519837), (0))), (string)(null), (string)(null), (string)(null));
				((NodeDescription)(this)).ControllerCfg = (ControllerConfig)(null);
				goto IL_00f4;
			__obf_state_6_1:
				((NodeDescription)(this)).MixerCfg = (MixerConfig)(null);
				return;
			__obf_state_6_0:
				if (((NodeDescription)(this)).MixerCfg != null)
				{
					goto __obf_state_6_1;
				}
				return;
			__obf_state_6_3:
				((ClipConfig)(((NodeDescription)(this)).Clipcfg)).SetAnimationClip((AnimationClip)(null));
				((NodeDescription)(this)).Clipcfg = (ClipConfig)(null);
				goto IL_0083;
			__obf_state_6_5:
				if (((NodeDescription)(this)).ControllerCfg != null)
				{
					goto __obf_state_6_2;
				}
				goto IL_00f4;
			__obf_state_6_default:
				{
					if (((NodeDescription)(this)).Clipcfg != null)
					{
						goto __obf_state_6_3;
					}
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_6_5;
			IL_00f4:
				goto __obf_state_6_0;


		}
	}
}
