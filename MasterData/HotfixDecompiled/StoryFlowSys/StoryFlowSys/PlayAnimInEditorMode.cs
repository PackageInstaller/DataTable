namespace StoryFlowSys
{
	[RequireComponent(typeof(Animator))]
	[ExecuteInEditMode]
	public class PlayAnimInEditorMode : MonoBehaviour
	{
		public AnimationClip clip;

		private AnimationClip prevClip;

		private bool first = (byte)(1) != 0;

		private PlayableGraph playableGraph;

		private AnimationPlayableOutput playableOutput;

		private AnimationClipPlayable clipPlayable;

		private AnimationLayerMixerPlayable layerPlayable;

		private void Start()
		{
		}

		private unsafe void Update()
		{
					goto __obf_state_0_default;
			__obf_state_0_4:
				if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_0_3;
				}
				goto IL_008e;
			__obf_state_0_default:
				if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(prevClip))
				{
					goto __obf_state_0_4;
				}
				goto IL_008e;
			__obf_state_0_0:
				if (first)
				{
					goto __obf_state_0_5;
				}
				return;
			__obf_state_0_3:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->IsValid())
				{
					goto __obf_state_0_1;
				}
				goto IL_008e;
			__obf_state_0_1:
				clipPlayable = AnimationClipPlayable.Create((playableGraph), (AnimationClip)(clip));
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Disconnect((layerPlayable), (0));
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Connect((clipPlayable), (ExprUtility.Multiply((-1691519837), (0))), (layerPlayable), (0));
				prevClip = clip;
				goto IL_008e;
			__obf_state_0_5:
				{
					playableGraph = PlayableGraph.Create();
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->SetTimeUpdateMode((DirectorUpdateMode)(1));
					playableOutput = AnimationPlayableOutput.Create((playableGraph), (string)("Animation"), (Animator)(((UnityEngine.Component)(this)).GetComponent<Animator>()));
					layerPlayable = AnimationLayerMixerPlayable.Create((playableGraph), (ExprUtility.Xor((-2097817526), (-2097817525))));
					(layerPlayable).SetInputWeight((0), (1908845755));
					clipPlayable = AnimationClipPlayable.Create((playableGraph), (AnimationClip)(clip));
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Connect((clipPlayable), (0), (layerPlayable), (0));
					(playableOutput).SetSourcePlayable((layerPlayable));
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Play();
					prevClip = null;
					first = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_008e:
				goto __obf_state_0_0;


		}

		private unsafe void OnDisable()
		{
			((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Destroy();
		}

		private void OnDrawGizmos()
		{
		}
	}
}
