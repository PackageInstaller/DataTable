namespace VGame.UniScript.Impl
{
	public class CLIP_SkillPoseRangeHandler : AActionClipHandler<CLIP_SkillPoseRange>
	{
		public override void OnEnter(CLIP_SkillPoseRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00d5;
			IL_00d5:
			num = 4;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((SkillComponent)(skillComponent)).PoseDirection = (EPoseDirection)((int)clip.poseDirection);
					return;
				case 4:
					((AActionClipHandler<CLIP_SkillPoseRange>)(this)).OnEnter((CLIP_SkillPoseRange)(clip));
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-981534721), (1395779805))));
			goto IL_00d5;
		}

		public override void OnUpdate(CLIP_SkillPoseRange clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 5;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					((SkillComponent)(skillComponent)).PoseDirection = (EPoseDirection)(0);
					return;
				case 2:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					((AActionClipHandler<CLIP_SkillPoseRange>)(this)).OnUpdate((CLIP_SkillPoseRange)(clip), (time));
					if (((time) + (((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).BattleFixedDeltaTime())) >= (((ActionClip)(clip)).length))
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
			}
			int num2 = 327287820;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0099;
		}

		public override void OnExit(CLIP_SkillPoseRange clip)
		{
			((AActionClipHandler<CLIP_SkillPoseRange>)(this)).OnExit((CLIP_SkillPoseRange)(clip));
		}
	}
}
