namespace Slate.ActionClips
{
	[Name("眨眼配置")]
	[Attachable(new System.Type[] { typeof(CBlinkTrack) })]
	[Category("C类编辑器")]
	public class CBlinkClip : BaseDialogueActorActionClip<CBlinkClipParams>
	{
		private GameObject performer;

		private EyeBlinkManager blinkManager;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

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

		public override string info => "眨眼片段";

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
		}

		private void SetEnter()
		{
						goto __obf_state_615_default;
			__obf_state_615_0:
				if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_615_2;
				}
				return;
			__obf_state_615_2:
				((EyeBlinkManager)(blinkManager)).blinkFrequency = (((BaseDialogueActorActionClip<CBlinkClipParams>)(this)).GetCfg().blinkFrequency);
				((EyeBlinkManager)(blinkManager)).blinkFrequencyRandomStrenght = (((BaseDialogueActorActionClip<CBlinkClipParams>)(this)).GetCfg().blinkFrequencyRandomStrenght);
				((EyeBlinkManager)(blinkManager)).blinkSpeed = (((BaseDialogueActorActionClip<CBlinkClipParams>)(this)).GetCfg().blinkSpeed);
				((EyeBlinkManager)(blinkManager)).blinkSpeedRandomStrenght = (((BaseDialogueActorActionClip<CBlinkClipParams>)(this)).GetCfg().blinkSpeedRandomStrenght);
				((EyeBlinkManager)(blinkManager)).blinkHoldTime = (((BaseDialogueActorActionClip<CBlinkClipParams>)(this)).GetCfg().blinkHoldTime);
				((EyeBlinkManager)(blinkManager)).blinkHoldTimeRandomStrenght = (((BaseDialogueActorActionClip<CBlinkClipParams>)(this)).GetCfg().blinkHoldTimeRandomStrenght);
				return;
			__obf_state_615_default:
				performer = ((Slate.ActionClip)(this)).GetActor();
				blinkManager = ((GameObject)(performer)).GetComponent<EyeBlinkManager>();
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_615_0;
				}
				return;


		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((CBlinkClip)(this)).SetEnter();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((CBlinkClip)(this)).SetEnter();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
						goto __obf_state_616_default;
			__obf_state_616_2:
				((EyeBlinkManager)(blinkManager)).useKeepBlinkControl = (((byte)(1))) != 0;
				((EyeBlinkManager)(blinkManager)).keepBlinkingTrigger = (((byte)(1))) != 0;
				return;
			__obf_state_616_default:
				if ((UnityEngine.Object)(performer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_616_1;
				}
				return;
			__obf_state_616_1:
				if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_616_2;
				}
				return;


		}

		protected override void OnExit()
		{
		}

		protected override void OnReverse()
		{
		}
	}
}
