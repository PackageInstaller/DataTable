namespace VGame.UniScript.Impl
{
	public class AT_DestroyAllBattleItemHandler : ASimpleTaskHandler<AT_DestroyAllBattleItem>
	{
		protected unsafe override void OnExecute(AT_DestroyAllBattleItem task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				UnitComponent unitComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Unit>())).CurrentScene())).GetComponent<UnitComponent>();
				DeterministicDictionary<int, Unit>.ValueEnumerator enumerator = ((DeterministicDictionary<int, Unit>)(((UnitComponent)(unitComponent)).AllUnits)).Values.GetEnumerator();
				try
				{
					Unit unit = default;
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								unit = ((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->Current;
								if (((Unit)(unit)).Type == (EEntityType)2)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (!((DeterministicDictionary<int, Unit>.ValueEnumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
								BattleUtil.RoundEnd((Unit)(unit));
								BattleUtil.AttackEnd((Unit)(unit));
								((UnitComponent)(unitComponent)).RecycleUnit((((Unit)(unit)).ConfigId), (Unit)(unit));
								break;
							}
							break;
						}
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
			}
			}
			TraceRt.E0((82460817));
			goto IL_0023;
		}
	}
}
