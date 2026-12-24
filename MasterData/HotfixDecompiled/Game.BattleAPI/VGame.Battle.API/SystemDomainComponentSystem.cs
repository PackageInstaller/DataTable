namespace VGame.Battle.API
{
	[FriendOf(typeof(SystemDomainComponent))]
	public static class SystemDomainComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_SystemDomainComponent_AwakeSystem : AwakeSystem<SystemDomainComponent>
		{
			protected override void Awake(SystemDomainComponent self)
			{
				SystemDomainComponentSystem.Awake((SystemDomainComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this SystemDomainComponent self)
		{
			self.SwitchableHandlers = new Dictionary<int, ISwitchableSystemDomainHandler>();
			self.EnteredDomains = new List<ESystemDomainType>();
		}

		public static bool IsDomainActive(this SystemDomainComponent self, ESystemDomainType domain)
		{
			return ((SystemDomainComponent)(self)).GetActiveDomain() == domain;
		}

		public static bool IsDomainEntered(this SystemDomainComponent self, ESystemDomainType domain)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.EnteredDomains.Contains(domain);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((self.EnteredDomains == null) ? 2 : 0);
			}
		}

		public static bool IsDomainSuspended(this SystemDomainComponent self, ESystemDomainType domain)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (((SystemDomainComponent)(self)).IsDomainActive((ESystemDomainType)((int)domain)) ? 1 : 0) == 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = (((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)((int)domain)) ? 2 : 0);
			}
		}

		internal unsafe static ESystemDomainCategory GetActiveCategory(this SystemDomainComponent self)
		{
			int num = 2;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ESystemDomainCategory)(0);
				case 0:
					return ((ISystemDomainHandler)(switchableSystemDomainHandler)).DomainCategory;
				}
				num = (((SystemDomainComponent)(self)).TryGetSwitchableHandler((ESystemDomainType)((int)((SystemDomainComponent)(self)).GetActiveDomain()), out *(ISwitchableSystemDomainHandler*)((UIntPtr)(&switchableSystemDomainHandler))) ? 0 : 1);
			}
		}

		internal static ESystemDomainType GetActiveDomain(this SystemDomainComponent self)
		{
						goto __obf_state_113_default;
			__obf_state_113_2:
				if (self.EnteredDomains.Count == 0)
				{
					goto IL_0043;
				}
				goto __obf_state_113_1;
			__obf_state_113_default:
				if (self.EnteredDomains != null)
				{
					goto __obf_state_113_2;
				}
				goto IL_0043;
			__obf_state_113_1:
				{
					List<ESystemDomainType> enteredDomains = self.EnteredDomains;
					return enteredDomains[enteredDomains.Count - (1)];
				}
			IL_0043:
				return (ESystemDomainType)-1;


		}

		internal static bool HasBaseDomain(this SystemDomainComponent self)
		{
			int num = 1;
			ISwitchableSystemDomainHandler value = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return ((ISystemDomainHandler)(value)).DomainCategory == (ESystemDomainCategory)(0);
				default:
					if (self.EnteredDomains != null)
					{
						num = 0;
						break;
					}
					goto IL_00e5;
				case 0:
					if (self.EnteredDomains.Count != 0)
					{
						num = 3;
						break;
					}
					goto IL_00e5;
				case 3:
					if (self.SwitchableHandlers.TryGetValue((int)self.EnteredDomains[0], out value))
					{
						num = ((value != null) ? 5 : 2);
					}
					else
					{
						num = 4;
					}
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00e5:
					num = 6;
					break;
				}
			}
		}

		internal static int GetEnteredDomainCount(this SystemDomainComponent self)
		{
			int num = 2;
			List<ESystemDomainType> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return list.Count;
				}
				List<ESystemDomainType> enteredDomains = self.EnteredDomains;
				if (enteredDomains == null)
				{
					list = enteredDomains;
					num = 1;
				}
				else
				{
					list = enteredDomains;
					num = 0;
				}
			}
		}

		internal static int IndexOfEnteredDomain(this SystemDomainComponent self, ESystemDomainType domain)
		{
			int num = 1;
			List<ESystemDomainType> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return -1;
				case 0:
					return list.IndexOf(domain);
				}
				List<ESystemDomainType> enteredDomains = self.EnteredDomains;
				if (enteredDomains == null)
				{
					list = enteredDomains;
					num = 2;
				}
				else
				{
					list = enteredDomains;
					num = 0;
				}
			}
		}

		internal static void PushDomain(this SystemDomainComponent self, ESystemDomainType domain)
		{
			SystemDomainComponent systemDomainComponent = default;
						goto __obf_state_114_default;
			__obf_state_114_1:
				systemDomainComponent.EnteredDomains = new List<ESystemDomainType>();
				goto IL_0043;
			__obf_state_114_default:
				systemDomainComponent = self;
				if (systemDomainComponent.EnteredDomains == null)
				{
					goto __obf_state_114_1;
				}
				goto IL_0043;
			__obf_state_114_0:
				{
					self.EnteredDomains.Add(domain);
					return;
				}
			IL_0043:
				goto __obf_state_114_0;


		}

		internal static ESystemDomainType PopDomain(this SystemDomainComponent self)
		{
						goto __obf_state_115_default;
			__obf_state_115_default:
				if (self.EnteredDomains != null)
				{
					goto __obf_state_115_2;
				}
				goto IL_0034;
			__obf_state_115_2:
				if (self.EnteredDomains.Count == 0)
				{
					goto IL_0034;
				}
				goto __obf_state_115_0;
			__obf_state_115_0:
				{
					List<ESystemDomainType> enteredDomains = self.EnteredDomains;
					ESystemDomainType result = enteredDomains[enteredDomains.Count - ExprUtility.Xor((-2097817526), (-2097817525))];
					self.EnteredDomains.RemoveAt(self.EnteredDomains.Count - (1));
					return result;
				}
			IL_0034:
				return (ESystemDomainType)-1;


		}

		internal static bool TryGetSwitchableHandler(this SystemDomainComponent self, ESystemDomainType domain, out ISwitchableSystemDomainHandler handler)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = (self.SwitchableHandlers.TryGetValue((int)domain, out handler) ? 4 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					handler = null;
					num = ((self.SwitchableHandlers == null) ? 1 : 0);
					break;
				case 4:
					return handler != null;
				}
			}
		}

		internal static ISwitchableSystemDomainHandler GetSwitchableHandler(this SystemDomainComponent self, ESystemDomainType domain)
		{
			int num = 1;
			Dictionary<int, ISwitchableSystemDomainHandler> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return dictionary.GetValueOrDefault((int)domain);
				}
				Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers = self.SwitchableHandlers;
				if (switchableHandlers == null)
				{
					dictionary = switchableHandlers;
					num = 0;
				}
				else
				{
					dictionary = switchableHandlers;
					num = 2;
				}
			}
		}

		internal static ESystemDomainSwitchType GetSwitchType(this SystemDomainComponent self, ESystemDomainCategory targetCategory)
		{
			int num = 2;
			ESystemDomainCategory eSystemDomainCategory = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (targetCategory == (ESystemDomainCategory)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						if (eSystemDomainCategory == ESystemDomainCategory.Base)
						{
							return (ESystemDomainSwitchType)2;
						}
						num = 6;
						break;
					}
					goto IL_00b8;
				case 0:
					if (eSystemDomainCategory != (ESystemDomainCategory)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_00b8;
					}
					return (ESystemDomainSwitchType)3;
				case 6:
					if (eSystemDomainCategory != (ESystemDomainCategory)(1))
					{
						goto IL_00b8;
					}
					num = 5;
					break;
				default:
					eSystemDomainCategory = ((SystemDomainComponent)(self)).GetActiveCategory();
					if (targetCategory != ESystemDomainCategory.Base)
					{
						num = 3;
					}
					else
					{
						num = ((eSystemDomainCategory != ESystemDomainCategory.Base) ? 0 : 4);
					}
					break;
				case 5:
					return (ESystemDomainSwitchType)(4);
				case 4:
					return (ESystemDomainSwitchType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					{
						return (ESystemDomainSwitchType)(0);
					}
					IL_00b8:
					num = 1;
					break;
				}
			}
		}

		internal static bool TryBeginSwitching(this SystemDomainComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((!((SystemDomainComponent)(self)).IsSwitching) ? 1 : 0);
					break;
				case 1:
					((SystemDomainComponent)(self)).IsSwitching = (((byte)(1))) != 0;
					return (byte)(1) != 0;
				}
			}
		}

		internal static void EndSwitching(this SystemDomainComponent self)
		{
			((SystemDomainComponent)(self)).IsSwitching = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		public static T GetCrossComponent<T>(this SystemDomainComponent self, ESystemDomainType domain) where T : Entity
		{
			CrossDomainStagingComponent crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
			if (((CrossDomainStagingComponent)(crossDomainStagingComponent)).IsStaging((ESystemDomainType)((int)domain)))
			{
				return crossDomainStagingComponent.GetComponent<T>();
			}
			if (!((SystemDomainComponent)(self)).IsDomainActive((ESystemDomainType)((int)domain)))
			{
				return null;
			}
			return ((Entity)(self)).CrossDomainComp().GetComponent<T>();
		}

		internal static void CommitCrossStaging(this SystemDomainComponent self, ESystemDomainType domain)
		{
			int num = 1;
			CrossDomainStagingComponent crossDomainStagingComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
					if (((CrossDomainStagingComponent)(crossDomainStagingComponent)).IsStaging((ESystemDomainType)((int)domain)))
					{
						break;
					}
					return;
				case 0:
					((CrossDomainStagingComponent)(crossDomainStagingComponent)).CommitStaging((CrossDomainComponent)(((Entity)(self)).CrossDomainComp()));
					return;
				}
				num = 0;
			}
		}

		internal static void DiscardCrossStaging(this SystemDomainComponent self, ESystemDomainType domain)
		{
			int num = 0;
			CrossDomainStagingComponent crossDomainStagingComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
					if (((CrossDomainStagingComponent)(crossDomainStagingComponent)).IsStaging((ESystemDomainType)((int)domain)))
					{
						break;
					}
					return;
				case 1:
					((CrossDomainStagingComponent)(crossDomainStagingComponent)).ClearStaging();
					return;
				}
				num = 1;
			}
		}

		public static void ForceResetDomains(this SystemDomainComponent self)
		{
			int num = 1;
			SwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.SwitchableHandlers != null)
					{
						goto IL_0023;
					}
					break;
				case 0:
				{
					Dictionary<int, ISwitchableSystemDomainHandler>.ValueCollection.Enumerator enumerator = self.SwitchableHandlers.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0060:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									switchableSystemDomainHandler = enumerator.Current as SwitchableSystemDomainHandler;
									if (switchableSystemDomainHandler != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									((SwitchableSystemDomainHandler)(switchableSystemDomainHandler)).ForceDisassembleComponents();
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_004c;
									}
									num = 2;
									continue;
								}
								goto IL_0060;
								continue;
								end_IL_004c:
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
					break;
				}
				}
				break;
				IL_0023:
				num = 0;
			}
			num = 0;
			List<ESystemDomainType> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					list.Clear();
					return;
				}
				((CrossDomainStagingComponent)(((Entity)(self)).CrossDomainStagingComp())).ClearStaging();
				List<ESystemDomainType> enteredDomains = self.EnteredDomains;
				if (enteredDomains == null)
				{
					list = enteredDomains;
					num = 1;
				}
				else
				{
					list = enteredDomains;
					num = 2;
				}
			}
		}
	}
}
