namespace Slate
{
	[Name("C类编辑器_布料轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CharClothTrack : ActionTrack
	{
		public override string info => "C类编辑器_布料轨道";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_布料轨道");
		}

		protected unsafe override void OnEnter()
		{
			GameObject gameObject = default;
			MagClothHandler magClothHandler = default;
						goto __obf_state_379_default;
			__obf_state_379_4:
				if (((CutsceneTrack)(this)).clips == null)
				{
					return;
				}
				goto __obf_state_379_3;
			__obf_state_379_6:
				gameObject = ((CutsceneTrack)(this)).actor;
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_379_7;
				}
				return;
			__obf_state_379_2:
				if (!(((CutsceneTrack)(this)).parent is CharacterActorGroup))
				{
					goto __obf_state_379_6;
				}
				return;
			__obf_state_379_7:
				if (((GameObject)(gameObject)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
				{
					goto __obf_state_379_5;
				}
				return;
			__obf_state_379_3:
				if (((CutsceneTrack)(this)).clips.Count != 0)
				{
					goto __obf_state_379_2;
				}
				return;
			__obf_state_379_default:
				((CutsceneTrack)(this)).OnEnter();
				if (Application.isPlaying)
				{
					goto __obf_state_379_4;
				}
				return;
			__obf_state_379_1:
				((MagClothHandler)(magClothHandler)).PrepareForCutsceneSpawn();
				return;
			__obf_state_379_5:
				if (((MagClothHandler)(magClothHandler)).LifecycleState == EClothLifecycleState.Disabled)
				{
					goto __obf_state_379_1;
				}
				return;


		}
	}
}
