namespace VGame.Battle.Model
{
	public static class CSubSkillTemplateUtility
	{
		public static CSubSkill GetTimelineBaseSubSkill(CLIP_ModifySubSkillParam clip)
		{
			int num;
			if (clip != null)
			{
				num = 1;
				goto IL_0008;
			}
			object obj = null;
			goto IL_004f;
			IL_0008:
			ModifySubSkillParamTrack modifySubSkillParamTrack = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					modifySubSkillParamTrack = obj2 as ModifySubSkillParamTrack;
					if (modifySubSkillParamTrack != null)
					{
						goto IL_003f;
					}
					return null;
				case 0:
					return ((ModifySubSkillParamTrack)(modifySubSkillParamTrack)).GetBaseSubSkill();
				}
				break;
				IL_003f:
				num = 0;
			}
			obj = ((ActionClip)(clip)).parent;
			goto IL_004f;
			IL_004f:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		public static CSubSkill Clone(CSubSkill source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 2;
			goto IL_0008;
			IL_0008:
			CSubSkill cSubSkill = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CSubSkill)(cSubSkill)).Copy((CSubSkill)(source));
					goto IL_0068;
				case 2:
					{
						cSubSkill = new CSubSkill();
						if (source != null)
						{
							goto IL_003f;
						}
						goto IL_0068;
					}
					IL_0068:
					return cSubSkill;
				}
				break;
				IL_003f:
				num = 1;
			}
			TraceRt.E0((113372190));
			goto IL_0060;
		}
	}
}
