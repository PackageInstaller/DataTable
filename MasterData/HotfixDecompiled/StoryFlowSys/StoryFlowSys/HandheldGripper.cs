namespace StoryFlowSys
{
	[ExecuteAlways]
	public class HandheldGripper : MonoBehaviour
	{
		private Animator _animator;

		private CharacterPerformGraph _characterPerformGraph;

		private int _index = -1;

		public void TransToAnim(int index, CharacterPerformGraph characterPerformGraph, SimplePerformConfigMeta config, bool evaluateImmediately)
		{
					goto __obf_state_71_default;
			__obf_state_71_3:
				_animator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<Animator>();
				goto IL_00a6;
			__obf_state_71_default:
				_animator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<Animator>();
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_71_3;
				}
				goto IL_00a6;
			__obf_state_71_4:
				_characterPerformGraph = characterPerformGraph;
				if (!(UnityEngine.Object)(_characterPerformGraph) == (UnityEngine.Object)(null))
				{
					goto __obf_state_71_2;
				}
				return;
			__obf_state_71_2:
				if (!(UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_71_1;
				}
				return;
			__obf_state_71_1:
				{
					_index = index;
					((CharacterPerformGraph)(_characterPerformGraph)).TransHandHeldAnim((index), (Animator)(_animator), (SimplePerformConfigMeta)(config), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_00a6:
				goto __obf_state_71_4;


		}

		public bool SystemValid()
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((_index < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					num = ((UnityEngine.Object)(_animator) ? 0 : 4);
					break;
				case 0:
					num = ((UnityEngine.Object)(_characterPerformGraph) ? 2 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return ((CharacterPerformGraph)(_characterPerformGraph)).HandHeldGraphValid((_index));
				}
			}
		}

		private void OnDestroy()
		{
			((HandheldGripper)(this)).DestroyHandHeld();
		}

		public void DestroyHandHeld()
		{
					goto __obf_state_72_default;
			__obf_state_72_0:
				if (_index < 0)
				{
					return;
				}
				goto __obf_state_72_2;
			__obf_state_72_default:
				if (!(UnityEngine.Object)(_characterPerformGraph) == (UnityEngine.Object)(null))
				{
					goto __obf_state_72_0;
				}
				return;
			__obf_state_72_2:
				((CharacterPerformGraph)(_characterPerformGraph)).DestroyHandHeldGraph((_index));
				return;


		}
	}
}
