namespace VGame.UniScript.Impl
{
	public class CT_CheckRoundSceneFeatureHandler : AConditionTaskHandler<CT_CheckRoundSceneFeature>
	{
		protected override bool OnCheck(CT_CheckRoundSceneFeature task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00c9;
			IL_00c9:
			num = 3;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					int num2 = ((BattleScriptComponent)(battleScriptComponent)).CurRound;
					int num3 = ((BattleScriptComponent)(battleScriptComponent)).GetSceneRoundFeature((num2));
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num3), (1));
					if (passiveSkill != null)
					{
						num = 2;
						continue;
					}
					goto IL_01d1;
				}
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 1;
						continue;
					}
					goto IL_01d1;
				case 2:
					{
						List<EPSkillTag>.Enumerator enumerator = task.Tags.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0100;
										}
										num = 1;
										continue;
									case 2:
										return (byte)(0) != 0;
									}
									EPSkillTag current = enumerator.Current;
									if (!((PassiveSkill)(passiveSkill)).Tags.Contains(current))
									{
										num = 2;
										continue;
									}
									goto IL_014a;
									continue;
									end_IL_0100:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						goto IL_019f;
					}
					IL_019f:
					return num switch
					{
						1 => (byte)(0) != 0, 
						_ => (byte)(1) != 0, 
					};
					IL_01d1:
					num = 1;
					goto IL_019f;
				}
				break;
			}
			TraceRt.E0((0x6278DA51 ^ 1863564943));
			goto IL_00c9;
		}
	}
}
