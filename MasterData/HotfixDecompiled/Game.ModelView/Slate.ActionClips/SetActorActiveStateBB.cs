namespace Slate.ActionClips
{
	public class SetActorActiveStateBB : SetActorActiveState
	{
		public string BlackboardKey;

		public bool ReverseCondition;

		protected override bool ActiveCondition()
		{
			int num = 2;
			bool flag = default;
			Cutscene cutscene = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					flag = (byte)ExprUtility.And((((CutsceneBlackboard)(cutscene.Blackboard)).GetBool((string)(BlackboardKey), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) ? 1 : 0), (flag2 ? 1 : 0)) != 0;
					if (ReverseCondition)
					{
						num = 1;
						continue;
					}
					return flag;
				case 1:
					return (flag ? 1 : 0) == 0;
				}
				flag2 = ((Slate.ActionClips.SetActorActiveState)(this)).ActiveCondition();
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return flag2;
			}
		}
	}
}
