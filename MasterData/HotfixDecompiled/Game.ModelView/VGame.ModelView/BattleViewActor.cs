namespace VGame.ModelView
{
	public static class BattleViewActor
	{
		public static ET.Scene Scene
		{
			get
			{
				int num = 1;
				BattleViewWorldComponent battleViewWorldComponent = default;
				while (true)
				{
					switch (num)
					{
					default:
						battleViewWorldComponent = UnitViewRegistry.Current;
						if (battleViewWorldComponent != null)
						{
							num = 2;
							continue;
						}
						break;
					case 0:
						return ((Entity)(battleViewWorldComponent)).DomainScene();
					case 2:
						if (!((Entity)(battleViewWorldComponent)).IsDisposed)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
				return null;
			}
		}

		public static int IdOf(IActor actor)
		{
			int num = 2;
			SerializableUnit serializableUnit2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				default:
					serializableUnit2 = actor as SerializableUnit;
					num = ((serializableUnit2 == null) ? 0 : 1);
					break;
				case 1:
				{
					SerializableUnit serializableUnit = serializableUnit2;
					TraceRt.ViewEnter((ExprUtility.Add((-1615480270), (1890659927))));
					int result = ((SerializableUnit)(serializableUnit)).LogicId;
					TraceRt.ViewExit();
					return result;
				}
				}
			}
		}

		public static int ParentIdOf(IActor actor)
		{
			int num = 1;
			SerializableUnit serializableUnit2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				default:
					serializableUnit2 = actor as SerializableUnit;
					num = ((serializableUnit2 != null) ? 2 : 0);
					break;
				case 2:
				{
					SerializableUnit serializableUnit = serializableUnit2;
					TraceRt.ViewEnter((501660232));
					int result = ((SerializableUnit)(serializableUnit)).ParentLogicId;
					TraceRt.ViewExit();
					return result;
				}
				}
			}
		}

		public static UnitView ViewOf(IActor actor)
		{
			return UnitViewRegistry.ViewOf((BattleViewActor.IdOf((IActor)(actor))));
		}

		public static UnitView ParentViewOf(IActor actor)
		{
			return UnitViewRegistry.ViewOf((BattleViewActor.ParentIdOf((IActor)(actor))));
		}

		public unsafe static int UnitIdOf(IUniAgent agent)
		{
			int num = 2;
			IViewMirrorSource viewMirrorSource = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 3:
					viewMirrorSource = agent as IViewMirrorSource;
					num = ((viewMirrorSource == null) ? 0 : 1);
					continue;
				case 1:
					return ((IViewMirrorSource)(viewMirrorSource)).ViewId;
				}
				if (ViewAgentReplay.TryGet((agent), out *(int*)((UIntPtr)(&result))))
				{
					return result;
				}
				num = 3;
			}
		}

		public static int TeamIdOf(IUniAgent agent)
		{
			int num = 1;
			ITeamIdSource teamIdSource = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return ((ITeamIdSource)(teamIdSource)).TeamId;
				}
				teamIdSource = agent as ITeamIdSource;
				num = ((teamIdSource == null) ? 2 : 0);
			}
		}

		public static void OwnerIdsOf(Entity owner, out int unitId, out int teamId)
		{
			int num = 3;
			IViewMirrorSource viewMirrorSource = default;
			Entity entity = default;
			ITeamIdSource teamIdSource = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					viewMirrorSource = entity as IViewMirrorSource;
					num = ((viewMirrorSource != null) ? 2 : 1);
					break;
				case 1:
					entity = ((Entity)(entity)).Parent;
					goto IL_00a0;
				case 2:
					unitId = ((IViewMirrorSource)(viewMirrorSource)).ViewId;
					return;
				case 0:
					teamIdSource = entity as ITeamIdSource;
					num = ((teamIdSource == null) ? 4 : 5);
					break;
				default:
					unitId = 0;
					teamId = 0;
					entity = owner;
					goto IL_00a0;
				case 5:
					{
						teamId = ((ITeamIdSource)(teamIdSource)).TeamId;
						return;
					}
					IL_00a0:
					if (entity != null)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		public static UnitView ViewOf(IUniAgent agent)
		{
			return UnitViewRegistry.ViewOf((BattleViewActor.UnitIdOf((IUniAgent)(agent))));
		}
	}
}
