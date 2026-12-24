namespace VGame.Function
{
	public static class TriggerGroupSystem
	{
		public class TriggerGroupAwakeSystem : AwakeSystem<TriggerGroup, TriggerGroupInfo>
		{
			protected override void Awake(TriggerGroup self, TriggerGroupInfo info)
			{
				((TriggerGroup)(self)).GroupInfo = (TriggerGroupInfo)(info);
			}
		}

		public class TriggerGroupDestroySystem : DestroySystem<TriggerGroup>
		{
			protected override void Destroy(TriggerGroup self)
			{
				switch (0)
				{
				default:
				{
					List<TriggerGraph>.Enumerator enumerator = ((TriggerGroup)(self)).TriggerGraphs.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							_ = enumerator.Current;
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
			}
		}
	}
}
