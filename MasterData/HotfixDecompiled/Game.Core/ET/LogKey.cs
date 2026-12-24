namespace ET
{
	public struct LogKey
	{
		public static readonly LogKey DistanceKey = Make("[Distance]");

		public static readonly LogKey ExecutantKey = Make("[Executant]");

		public static readonly LogKey TurnKey = Make("[Turn]");

		public static readonly LogKey DamageKey = Make("[Damage]");

		private string name;

		public static LogKey StateKey(long id)
		{
			if (WrappersManagerImpl.IsPatched(451))
			{
				return WrappersManagerImpl.GetPatch(451).__Gen_Wrap_183(id);
			}
			return Make(id, "[-States-]");
		}

		public static LogKey TokenKey(long id)
		{
			if (WrappersManagerImpl.IsPatched(453))
			{
				return WrappersManagerImpl.GetPatch(453).__Gen_Wrap_183(id);
			}
			return Make(id, "[-Token-]");
		}

		public static LogKey PerformKey(long id)
		{
			if (WrappersManagerImpl.IsPatched(454))
			{
				return WrappersManagerImpl.GetPatch(454).__Gen_Wrap_183(id);
			}
			return Make(id, "[-Perform-]");
		}

		public static LogKey ComboKey(long id)
		{
			if (WrappersManagerImpl.IsPatched(455))
			{
				return WrappersManagerImpl.GetPatch(455).__Gen_Wrap_183(id);
			}
			return Make(id, "[-Combo-]");
		}

		public static LogKey InputKey(long id)
		{
			if (WrappersManagerImpl.IsPatched(456))
			{
				return WrappersManagerImpl.GetPatch(456).__Gen_Wrap_183(id);
			}
			return Make(id, "[-Input-]");
		}

		public static LogKey ChangeDefKey(long id)
		{
			if (WrappersManagerImpl.IsPatched(457))
			{
				return WrappersManagerImpl.GetPatch(457).__Gen_Wrap_183(id);
			}
			return Make(id, "[-ChangeDef-]");
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(441))
			{
				return WrappersManagerImpl.GetPatch(441).__Gen_Wrap_175(ref this);
			}
			return name ?? string.Empty;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(458))
			{
				return WrappersManagerImpl.GetPatch(458).__Gen_Wrap_184(ref this);
			}
			return name.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(459))
			{
				return WrappersManagerImpl.GetPatch(459).__Gen_Wrap_185(ref this, obj);
			}
			return name.Equals(obj);
		}

		[IDTag(1)]
		public static LogKey Make(string name)
		{
			if (WrappersManagerImpl.IsPatched(460))
			{
				return WrappersManagerImpl.GetPatch(460).__Gen_Wrap_186(name);
			}
			if (Log.EnableStateLog)
			{
				return new LogKey
				{
					name = name
				};
			}
			return default;
		}

		[IDTag(0)]
		public static LogKey Make(long id, string name)
		{
			if (WrappersManagerImpl.IsPatched(452))
			{
				return WrappersManagerImpl.GetPatch(452).__Gen_Wrap_182(id, name);
			}
			if (Log.EnableStateLog)
			{
				return new LogKey
				{
					name = ZString.Concat(id, " ", name)
				};
			}
			return default;
		}

		public static LogKey Make<T>(long id, T e)
		{
			if (Log.EnableStateLog)
			{
				return new LogKey
				{
					name = ZString.Concat(id, " ", e)
				};
			}
			return default;
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}

		public bool <>iFixBaseProxy_Equals(object P0)
		{
			return base.Equals(P0);
		}
	}
}
