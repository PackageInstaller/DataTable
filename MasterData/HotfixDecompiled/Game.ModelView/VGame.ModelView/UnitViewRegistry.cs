namespace VGame.ModelView
{
	[FriendOf(typeof(BattleViewWorldComponent))]
	public static class UnitViewRegistry
	{
		[StaticField]
		private static BattleViewWorldComponent current;

		[StaticField]
		private static readonly Dictionary<int, UnitView> empty = new Dictionary<int, UnitView>();

		public static BattleViewWorldComponent Current => current;

		public static Dictionary<int, UnitView>.ValueCollection All
		{
			get
			{
				int num;
				if (current != null)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0025;
				IL_005b:
				Dictionary<int, UnitView> units;
				Dictionary<int, UnitView> dictionary = units;
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						goto end_IL_0008;
					case 0:
						return dictionary.Values;
					}
					if (!((Entity)(current)).IsDisposed)
					{
						num = 1;
						continue;
					}
					goto IL_0025;
					continue;
					end_IL_0008:
					break;
				}
				units = current.Units;
				goto IL_005b;
				IL_0025:
				units = empty;
				goto IL_005b;
			}
		}

		public static void Bind(BattleViewWorldComponent world)
		{
			current = world;
			ActorUtility.ViewOf = ResolveEntity;
		}

		private static Entity ResolveEntity(Entity entity)
		{
			int num = 1;
			IViewMirrorSource viewMirrorSource = default;
			while (true)
			{
				switch (num)
				{
				default:
					viewMirrorSource = entity as IViewMirrorSource;
					if (viewMirrorSource == null)
					{
						return null;
					}
					break;
				case 0:
					return UnitViewRegistry.ViewOf((((IViewMirrorSource)(viewMirrorSource)).ViewId));
				}
				num = 0;
			}
		}

		public static void Unbind(BattleViewWorldComponent world)
		{
			switch (0)
			{
			}
			if (current == world)
			{
				current = null;
			}
		}

		public static UnitView View(this Entity entity)
		{
			int num = 1;
			IViewMirrorSource viewMirrorSource = default;
			UnitView result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					viewMirrorSource = entity as IViewMirrorSource;
					if (viewMirrorSource == null)
					{
						return null;
					}
					num = 3;
					break;
				default:
					obj = entity as UnitView;
					if (obj == null)
					{
						result = (UnitView)obj;
						num = 0;
						break;
					}
					goto IL_0069;
				case 3:
					obj = UnitViewRegistry.ViewOf((((IViewMirrorSource)(viewMirrorSource)).ViewId));
					goto IL_0069;
				case 2:
					{
						return result;
					}
					IL_0069:
					result = (UnitView)obj;
					num = 2;
					break;
				}
			}
		}

		public static UnitView ViewOf(int logicId)
		{
			BattleViewWorldComponent battleViewWorldComponent = default;
			UnitView value = default;
						goto __obf_state_1059_default;
			__obf_state_1059_1:
				if (!((Entity)(battleViewWorldComponent)).IsDisposed)
				{
					goto __obf_state_1059_3;
				}
				goto IL_007e;
			__obf_state_1059_3:
				if (battleViewWorldComponent.Units.TryGetValue(logicId, out value))
				{
					goto __obf_state_1059_0;
				}
				goto IL_007e;
			__obf_state_1059_0:
				if (((Entity)(value)).IsDisposed)
				{
					goto IL_007e;
				}
				return value;
			__obf_state_1059_default:
				{
					battleViewWorldComponent = current;
					if (logicId != 0 && battleViewWorldComponent != null)
					{
						goto __obf_state_1059_1;
					}
					goto IL_007e;
				}
			IL_007e:
				return null;


		}
	}
}
