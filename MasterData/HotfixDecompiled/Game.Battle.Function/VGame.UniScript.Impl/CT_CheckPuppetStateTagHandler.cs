namespace VGame.UniScript.Impl
{
	public class CT_CheckPuppetStateTagHandler : AConditionTaskHandler<CT_CheckPuppetStateTag>
	{
		protected override bool OnCheck(CT_CheckPuppetStateTag task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0077;
			IL_0077:
			num = 3;
			goto IL_0009;
			IL_0009:
			PuppetOwnerComponent puppetOwnerComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_015e;
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_015e;
				case 1:
					{
						List<EStateTag>.Enumerator enumerator = task.state.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00be:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_009e;
										}
										num = 1;
										continue;
									case 0:
										return (byte)(1) != 0;
									}
									EStateTag current = enumerator.Current;
									if (((PuppetOwnerComponent)(puppetOwnerComponent)).IsPuppetInState((string)(task.key), (EStateTag)((int)current)))
									{
										num = 0;
										continue;
									}
									goto IL_00be;
									continue;
									end_IL_009e:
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
						goto IL_015e;
					}
					IL_015e:
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				break;
			}
			TraceRt.E0((422236596));
			goto IL_0077;
		}
	}
}
