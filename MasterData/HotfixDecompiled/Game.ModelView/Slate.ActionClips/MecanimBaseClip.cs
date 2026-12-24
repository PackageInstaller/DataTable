namespace Slate.ActionClips
{
	[Attachable(new System.Type[] { typeof(MecanimTrack) })]
	public abstract class MecanimBaseClip : ActorActionClip<Animator>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public string name;

			internal bool <HasParameter>b__0(AnimatorControllerParameter p)
			{
				return ((AnimatorControllerParameter)(p)).name == name;
			}
		}

		public override bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (UnityEngine.Object)(((Animator)(((ActorActionClip<Animator>)(this)).actor)).runtimeAnimatorController) != (UnityEngine.Object)(null);
					case 0:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(((ActorActionClip<Animator>)(this)).actor) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		protected unsafe bool HasParameter(string name)
		{
			int num = 6;
			AnimatorControllerParameter[] array = default;
			<>c__DisplayClass2_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					array = ((Animator)(((ActorActionClip<Animator>)(this)).actor)).parameters;
					num = ((array == null) ? 2 : 9);
					break;
				case 8:
				{
					bool flag = ((GameObject)(((UnityEngine.Component)(((ActorActionClip<Animator>)(this)).actor)).gameObject)).activeSelf;
					((GameObject)(((UnityEngine.Component)(((ActorActionClip<Animator>)(this)).actor)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((ActorActionClip<Animator>)(this)).actor)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01aa;
				}
				case 0:
				{
					AnimatorStateInfo animatorStateInfo = ((Animator)(((ActorActionClip<Animator>)(this)).actor)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->length == 1913848805)
					{
						num = 8;
						break;
					}
					goto IL_01aa;
				}
				case 5:
					if ((UnityEngine.Object)(((Animator)(((ActorActionClip<Animator>)(this)).actor)).runtimeAnimatorController) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_01aa;
				case 9:
					return ((IEnumerable<AnimatorControllerParameter>)(array)).FirstOrDefault((Func<AnimatorControllerParameter, bool>)(new Func<AnimatorControllerParameter, bool>(obj.<HasParameter>b__0))) != null;
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = ((!((Animator)(((ActorActionClip<Animator>)(this)).actor)).isInitialized) ? 1 : 5);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					obj = new <>c__DisplayClass2_0();
					obj.name = name;
					num = ((!(UnityEngine.Object)(((ActorActionClip<Animator>)(this)).actor) == (UnityEngine.Object)(null)) ? 3 : 7);
					break;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01aa:
					num = 4;
					break;
				}
			}
		}
	}
}
