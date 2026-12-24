namespace StoryFlowSequencer
{
	public readonly struct StoryFlowProceduralBlinkSwitches
	{
		public readonly bool blinkOnBodySwitch;

		public readonly bool blinkOnFaceUpperSwitch;

		public readonly bool blinkOnLookAtTargetSwitch;

		public readonly bool blinkOnFastHeadRotate;

		public bool anyBlinkEventEnabled
		{
			get
			{
								goto __obf_state_214_default;
				__obf_state_214_0:
					if (!blinkOnLookAtTargetSwitch)
					{
						goto __obf_state_214_3;
					}
					goto IL_0067;
				__obf_state_214_default:
					if (!blinkOnBodySwitch)
					{
						goto __obf_state_214_2;
					}
					goto IL_0067;
				__obf_state_214_2:
					if (!blinkOnFaceUpperSwitch)
					{
						goto __obf_state_214_0;
					}
					goto IL_0067;
				__obf_state_214_3:
					return blinkOnFastHeadRotate;
				__obf_state_214_4:
					{
						return (byte)(1) != 0;
					}
				IL_0067:
					goto __obf_state_214_4;


			}
		}

		public StoryFlowProceduralBlinkSwitches(bool blinkOnBodySwitch, bool blinkOnFaceUpperSwitch, bool blinkOnLookAtTargetSwitch, bool blinkOnFastHeadRotate)
		{
			this.blinkOnBodySwitch = blinkOnBodySwitch;
			this.blinkOnFaceUpperSwitch = blinkOnFaceUpperSwitch;
			this.blinkOnLookAtTargetSwitch = blinkOnLookAtTargetSwitch;
			this.blinkOnFastHeadRotate = blinkOnFastHeadRotate;
		}

		public bool EqualsSwitches(in StoryFlowProceduralBlinkSwitches other)
		{
						goto __obf_state_215_default;
			__obf_state_215_4:
				if (blinkOnLookAtTargetSwitch == other.blinkOnLookAtTargetSwitch)
				{
					goto __obf_state_215_3;
				}
				goto IL_0081;
			__obf_state_215_default:
				if (blinkOnBodySwitch == other.blinkOnBodySwitch)
				{
					goto __obf_state_215_0;
				}
				goto IL_0081;
			__obf_state_215_0:
				if (blinkOnFaceUpperSwitch == other.blinkOnFaceUpperSwitch)
				{
					goto __obf_state_215_4;
				}
				goto IL_0081;
			__obf_state_215_3:
				return blinkOnFastHeadRotate == other.blinkOnFastHeadRotate;
			__obf_state_215_2:
				{
					return (byte)(0) != 0;
				}
			IL_0081:
				goto __obf_state_215_2;


		}
	}
}
