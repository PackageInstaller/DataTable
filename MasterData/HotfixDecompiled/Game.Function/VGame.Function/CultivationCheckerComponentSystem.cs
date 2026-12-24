namespace VGame.Function
{
	[FriendOf(typeof(CultivationCheckerComponent))]
	public static class CultivationCheckerComponentSystem
	{
		internal static bool TryGetCharacterChecker(this CultivationCheckerComponent self, ECultivationCharacterPropertyType propertyType, out ICultivationCharacterPropertyChecker checker)
		{
			int num = 2;
			int key = default;
			CultivationCheckerComponent cultivationCheckerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 0:
					checker = CultivationCheckerComponentSystem.CreateCharacterChecker((CultivationCheckerComponent)(self), (ECultivationCharacterPropertyType)((int)propertyType));
					num = ((checker == null) ? 5 : 1);
					break;
				case 6:
					key = (int)propertyType;
					num = (self.CharacterCheckers.TryGetValue(key, out checker) ? 3 : 0);
					break;
				case 4:
					cultivationCheckerComponent.CharacterCheckers = new Dictionary<int, ICultivationCharacterPropertyChecker>();
					goto IL_00ad;
				case 3:
					return checker != null;
				default:
					cultivationCheckerComponent = self;
					if (cultivationCheckerComponent.CharacterCheckers == null)
					{
						num = 4;
						break;
					}
					goto IL_00ad;
				case 1:
					{
						self.CharacterCheckers.Add(key, checker);
						return (byte)(1) != 0;
					}
					IL_00ad:
					num = 6;
					break;
				}
			}
		}

		private unsafe static ICultivationCharacterPropertyChecker CreateCharacterChecker(this CultivationCheckerComponent self, ECultivationCharacterPropertyType type)
		{
			int num = 2;
			ICultivationCharacterPropertyChecker cultivationCharacterPropertyChecker = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cultivationCharacterPropertyChecker = Activator.CreateInstance(type2) as ICultivationCharacterPropertyChecker;
					num = ((cultivationCharacterPropertyChecker != null) ? 4 : 3);
					break;
				case 0:
					Log.LogError((string)("[Cultivation][Checker] 角色属性检查器 {0} 未注册，无法创建实例"), (ECultivationCharacterPropertyType)((int)type));
					return null;
				case 3:
					Log.LogError((string)("[Cultivation][Checker] 角色属性检查器 {0} 绑定的 {1} 创建失败"), (ECultivationCharacterPropertyType)((int)type), (System.Type)(type2));
					return null;
				default:
					num = (((CultivationComponent)(((CultivationCheckerComponent)(self)).CultivationComp())).TryGetCharacterCheckerBinding((ECultivationCharacterPropertyType)((int)type), out *(System.Type*)((UIntPtr)(&type2))) ? 1 : 0);
					break;
				case 4:
					((ICultivationCharacterPropertyChecker)(cultivationCharacterPropertyChecker)).Owner = (CultivationCheckerComponent)(self);
					return cultivationCharacterPropertyChecker;
				}
			}
		}

		internal static bool TryGetTeamChecker(this CultivationCheckerComponent self, ECultivationTeamPropertyType propertyType, out ICultivationTeamPropertyChecker checker)
		{
			int num = 2;
			int key = default;
			CultivationCheckerComponent cultivationCheckerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					checker = CultivationCheckerComponentSystem.CreateTeamChecker((CultivationCheckerComponent)(self), (ECultivationTeamPropertyType)((int)propertyType));
					num = ((checker == null) ? 4 : 3);
					break;
				case 1:
					key = (int)propertyType;
					num = (self.TeamCheckers.TryGetValue(key, out checker) ? 6 : 0);
					break;
				case 5:
					cultivationCheckerComponent.TeamCheckers = new Dictionary<int, ICultivationTeamPropertyChecker>();
					goto IL_0076;
				default:
					cultivationCheckerComponent = self;
					if (cultivationCheckerComponent.TeamCheckers == null)
					{
						num = 5;
						break;
					}
					goto IL_0076;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return checker != null;
				case 3:
					{
						self.TeamCheckers.Add(key, checker);
						return (byte)(1) != 0;
					}
					IL_0076:
					num = 1;
					break;
				}
			}
		}

		private unsafe static ICultivationTeamPropertyChecker CreateTeamChecker(this CultivationCheckerComponent self, ECultivationTeamPropertyType type)
		{
			int num = 1;
			ICultivationTeamPropertyChecker cultivationTeamPropertyChecker = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					cultivationTeamPropertyChecker = Activator.CreateInstance(type2) as ICultivationTeamPropertyChecker;
					num = ((cultivationTeamPropertyChecker != null) ? 3 : 4);
					break;
				case 2:
					Log.LogError((string)("[Cultivation][Checker] 队伍属性检查器 {0} 未注册，无法创建实例"), (ECultivationTeamPropertyType)((int)type));
					return null;
				default:
					num = (((CultivationComponent)(((CultivationCheckerComponent)(self)).CultivationComp())).TryGetTeamCheckerBinding((ECultivationTeamPropertyType)((int)type), out *(System.Type*)((UIntPtr)(&type2))) ? 0 : 2);
					break;
				case 4:
					Log.LogError((string)("[Cultivation][Checker] 队伍属性检查器 {0} 绑定的 {1} 创建失败"), (ECultivationTeamPropertyType)((int)type), (System.Type)(type2));
					return null;
				case 3:
					((ICultivationTeamPropertyChecker)(cultivationTeamPropertyChecker)).Owner = (CultivationCheckerComponent)(self);
					return cultivationTeamPropertyChecker;
				}
			}
		}
	}
}
