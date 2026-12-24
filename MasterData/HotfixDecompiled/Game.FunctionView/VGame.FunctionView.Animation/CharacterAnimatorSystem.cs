namespace VGame.FunctionView.Animation
{
	public static class CharacterAnimatorSystem
	{
		public static CharacterAnimator GetCharacterAnimator(this Entity self)
		{
			int num = 0;
			UnitView unitView2 = default;
			GameObjectComponent gameObjectComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = null;
					goto IL_00af;
				case 2:
					obj2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_00af;
				case 1:
					gameObjectComponent = (GameObjectComponent)obj;
					if (gameObjectComponent != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
				{
					UnitView unitView = ((Entity)(self)).View();
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 4;
					}
					else
					{
						unitView2 = unitView;
						num = 2;
					}
					continue;
				}
				case 3:
					return ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).GetComponentInChildren<CharacterAnimator>();
				case 5:
					{
						if ((UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) != (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00af:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			return null;
		}
	}
}
