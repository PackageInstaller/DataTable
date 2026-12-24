namespace VGame.ModelView.UniScript.Timeline
{
	public static class ActorUtility
	{
		[StaticField]
		public static Func<Entity, Entity> ViewOf;

		public static GameObject GameObject(this IActor actor)
		{
			if (actor == null)
			{
				return null;
			}
			int num = 0;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				default:
					entity = ((IActor)(actor)).Agent as Entity;
					if (entity != null)
					{
						break;
					}
					return null;
				case 1:
					return ((Entity)(entity)).GameObject();
				}
				num = 1;
			}
		}

		public static GameObject GameObject(this Entity unit)
		{
			GameObjectComponent gameObjectComponent = default;
			Func<Entity, Entity> func = default;
			object obj4 = default;
			object obj = default;
			while (unit != null)
			{
				int num = 2;
				while (true)
				{
					object obj2;
					object obj3;
					switch (num)
					{
					case 4:
						return ((GameObjectComponent)(gameObjectComponent)).GameObject;
					default:
					{
						Func<Entity, Entity> viewOf = ViewOf;
						if (viewOf == null)
						{
							func = viewOf;
							num = 1;
						}
						else
						{
							func = viewOf;
							num = 7;
						}
						continue;
					}
					case 5:
						goto end_IL_0008;
					case 0:
						obj2 = obj4;
						if (obj2 == null)
						{
							obj = obj2;
							num = 3;
							continue;
						}
						break;
					case 7:
						obj3 = func(unit);
						goto IL_00b8;
					case 1:
						obj3 = null;
						goto IL_00b8;
					case 3:
						obj2 = unit;
						break;
					case 6:
						{
							gameObjectComponent = ((Entity)(obj)).GetComponent<GameObjectComponent>();
							num = ((gameObjectComponent == null) ? 5 : 4);
							continue;
						}
						IL_00b8:
						obj4 = obj3;
						num = 0;
						continue;
					}
					obj = obj2;
					num = 6;
					continue;
					end_IL_0008:
					break;
				}
				unit = ((Entity)(unit)).Parent;
			}
			return null;
		}
	}
}
