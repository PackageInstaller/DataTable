namespace VGame.UniScript.Impl
{
	public class CLIP_BatchScriptsHandler : AActionClipHandler<CLIP_BatchScripts>
	{
		public override void OnViewUpdate(CLIP_BatchScripts clip, FP time)
		{
			Log.Error((string)("CLIP_BatchScripts OnViewUpdate"));
		}

		public override void OnEnter(CLIP_BatchScripts clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0104;
			IL_0104:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			SkillGraph skillGraph = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 8:
					SimpleTask.ExecuteList((List<SimpleTask>)(clip.actionList), (IUniAgent)(unit), (ActionClip)(clip), (Graph)(skillGraph));
					return;
				case 9:
					if (clip.conditions != null)
					{
						num = 6;
						continue;
					}
					goto IL_010f;
				case 2:
					if (((SkillComponent)(skillComponent)).SkillList.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						continue;
					}
					goto IL_012f;
				case 7:
					skillGraph = ((SkillComponent)(skillComponent)).SkillList[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_012f;
				case 4:
					skillGraph = ((SkillComponent)(skillComponent)).CurrentSkill;
					if (skillGraph == null)
					{
						num = 2;
						continue;
					}
					goto IL_012f;
				case 3:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					{
						if (!TaskExtension.EvaulteConditionTaskList((IUniAgent)(unit), (List<ConditionTask>)(clip.conditions)))
						{
							return;
						}
						goto IL_010f;
					}
					IL_010f:
					num = 8;
					continue;
					IL_012f:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((29817686));
			goto IL_0104;
		}
	}
}
