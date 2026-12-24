namespace VGame.Function
{
	public class CultivationTeamPropertyChangeCheckScope : IDisposable
	{
		private readonly CultivationCheckerComponent _owner;

		private readonly int _notifyCmdID;

		private readonly CultivationEffectInspector _effectInspector;

		private readonly List<ECultivationTeamPropertyType> _properties;

		public CultivationTeamPropertyChangeCheckScope(CultivationCheckerComponent owner, int notifyCmdID, CultivationEffectInspector effectInspector, ECultivationTeamPropertyType properties = ECultivationTeamPropertyType.All)
		{
			_owner = owner;
			_notifyCmdID = notifyCmdID;
			_effectInspector = effectInspector;
			_properties = ((CultivationTeamPropertyChangeCheckScope)(this)).GetSingleProperties((ECultivationTeamPropertyType)((int)properties));
			((CultivationTeamPropertyChangeCheckScope)(this)).Prepare();
		}

		private List<ECultivationTeamPropertyType> GetSingleProperties(ECultivationTeamPropertyType properties)
		{
			switch (0)
			{
			default:
			{
				List<ECultivationTeamPropertyType> list = new List<ECultivationTeamPropertyType>();
				IEnumerator enumerator = Enum.GetValues(typeof(ECultivationTeamPropertyType)).GetEnumerator();
				try
				{
					ECultivationTeamPropertyType eCultivationTeamPropertyType = default;
					object current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (properties.HasFlag(eCultivationTeamPropertyType))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return list;
							default:
								current = enumerator.Current;
								if (current is ECultivationTeamPropertyType)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								list.Add(eCultivationTeamPropertyType);
								break;
							case 5:
								if (eCultivationTeamPropertyType != (ECultivationTeamPropertyType)-1)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								eCultivationTeamPropertyType = (ECultivationTeamPropertyType)current;
								if (eCultivationTeamPropertyType != ECultivationTeamPropertyType.None)
								{
									num = 5;
									continue;
								}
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		public unsafe void Prepare()
		{
			switch (0)
			{
			default:
			{
				List<ECultivationTeamPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
					ICultivationEffectInspectorBinder cultivationEffectInspectorBinder = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								((ICultivationTeamPropertyChecker)(cultivationTeamPropertyChecker)).Prepare();
								cultivationEffectInspectorBinder = cultivationTeamPropertyChecker as ICultivationEffectInspectorBinder;
								if (cultivationEffectInspectorBinder != null)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							default:
							{
								ECultivationTeamPropertyType current = enumerator.Current;
								if (((CultivationCheckerComponent)(_owner)).TryGetTeamChecker((ECultivationTeamPropertyType)((int)current), out *(ICultivationTeamPropertyChecker*)((UIntPtr)(&cultivationTeamPropertyChecker))))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 1:
								((ICultivationEffectInspectorBinder)(cultivationEffectInspectorBinder)).EffectInspector = (ICultivationEffectInspector)(_effectInspector);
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
		}

		public unsafe void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo)
		{
			switch (0)
			{
			default:
			{
				List<ECultivationTeamPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ECultivationTeamPropertyType current = enumerator.Current;
								if (((CultivationCheckerComponent)(_owner)).TryGetTeamChecker((ECultivationTeamPropertyType)((int)current), out *(ICultivationTeamPropertyChecker*)((UIntPtr)(&cultivationTeamPropertyChecker))))
								{
									num = 2;
									continue;
								}
								break;
							}
							case 2:
								((ICultivationTeamPropertyChecker)(cultivationTeamPropertyChecker)).CheckAndApply((ZoneCultivatInfoMsg)(nextTeamInfo), (_notifyCmdID));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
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
		}

		public unsafe void Notify()
		{
			switch (0)
			{
			default:
			{
				List<ECultivationTeamPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								((ICultivationTeamPropertyChecker)(cultivationTeamPropertyChecker)).Notify((_notifyCmdID));
								break;
							default:
							{
								ECultivationTeamPropertyType current = enumerator.Current;
								if (((CultivationCheckerComponent)(_owner)).TryGetTeamChecker((ECultivationTeamPropertyType)((int)current), out *(ICultivationTeamPropertyChecker*)((UIntPtr)(&cultivationTeamPropertyChecker))))
								{
									num = 0;
									continue;
								}
								break;
							}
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
		}

		public void CustomNotify()
		{
			((CultivationTeamPropertyChangeCheckScope)(this)).Notify();
		}

		private unsafe bool IsPropertyChanged(ECultivationTeamPropertyType propertyType)
		{
			int num = 0;
			ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((ICultivationTeamPropertyChecker)(cultivationTeamPropertyChecker)).Changed;
				}
				num = ((!((CultivationCheckerComponent)(_owner)).TryGetTeamChecker((ECultivationTeamPropertyType)((int)propertyType), out *(ICultivationTeamPropertyChecker*)((UIntPtr)(&cultivationTeamPropertyChecker)))) ? 1 : 2);
			}
		}

		private unsafe void NotifyProperty(ECultivationTeamPropertyType propertyType)
		{
			int num = 0;
			ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CultivationCheckerComponent)(_owner)).TryGetTeamChecker((ECultivationTeamPropertyType)((int)propertyType), out *(ICultivationTeamPropertyChecker*)((UIntPtr)(&cultivationTeamPropertyChecker))))
					{
						return;
					}
					break;
				case 1:
					((ICultivationTeamPropertyChecker)(cultivationTeamPropertyChecker)).Notify((_notifyCmdID));
					return;
				}
				num = 1;
			}
		}

		public unsafe void Dispose()
		{
			switch (0)
			{
			default:
			{
				List<ECultivationTeamPropertyType>.Enumerator enumerator = _properties.GetEnumerator();
				try
				{
					ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									goto IL_006f;
								}
								return;
							}
							break;
							IL_006f:
							num = 1;
						}
						ECultivationTeamPropertyType current = enumerator.Current;
						if (((CultivationCheckerComponent)(_owner)).TryGetTeamChecker((ECultivationTeamPropertyType)((int)current), out *(ICultivationTeamPropertyChecker*)((UIntPtr)(&cultivationTeamPropertyChecker))))
						{
							cultivationTeamPropertyChecker.Dispose();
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
		}
	}
}
