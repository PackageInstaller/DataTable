namespace VGame.Battle.API
{
	[FriendOf(typeof(CrossDomainStagingComponent))]
	public static class CrossDomainStagingComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_CrossDomainStagingComponent_AwakeSystem : AwakeSystem<CrossDomainStagingComponent>
		{
			protected override void Awake(CrossDomainStagingComponent self)
			{
				CrossDomainStagingComponentSystem.Awake((CrossDomainStagingComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this CrossDomainStagingComponent self)
		{
			self.DomainType = (ESystemDomainType)-1;
		}

		public static void BeginStaging(this CrossDomainStagingComponent self, ESystemDomainType domainType)
		{
			self.DomainType = domainType;
		}

		internal static bool IsStaging(this CrossDomainStagingComponent self, ESystemDomainType domainType)
		{
			return self.DomainType == domainType;
		}

		internal unsafe static void CommitStaging(this CrossDomainStagingComponent self, CrossDomainComponent crossDomainComp)
		{
			switch (0)
			{
			}
			List<Entity> list = default;
			PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
			try
			{
				switch (0)
				{
				}
				list.AddRange(((Entity)(self)).Components.Values);
				List<Entity>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00ab:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_006d;
								}
								num = 1;
								continue;
							}
							Entity current = enumerator.Current;
							((Entity)(crossDomainComp)).AddComponent((Entity)(current));
							goto IL_00ab;
							continue;
							end_IL_006d:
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
				switch (0)
				{
				}
				self.DomainType = (ESystemDomainType)-1;
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		internal unsafe static void ClearStaging(this CrossDomainStagingComponent self)
		{
			switch (0)
			{
			}
			List<Entity> list = default;
			PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
			try
			{
				switch (0)
				{
				}
				list.AddRange(((Entity)(self)).Components.Values);
				List<Entity>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0089:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_006d;
								}
								num = 1;
								continue;
							}
							Entity current = enumerator.Current;
							((Entity)(self)).RemoveComponent((Entity)(current));
							goto IL_0089;
							continue;
							end_IL_006d:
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
				switch (0)
				{
				}
				self.DomainType = (ESystemDomainType)-1;
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}
	}
}
