namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ClearUnitFxEvent : AEvent<Evt_ClearUnitFx>
	{
		protected override void Run(Scene scene, Evt_ClearUnitFx a)
		{
			int num = 9;
			GameObjectComponent gameObjectComponent = default;
			object obj2 = default;
			UnitView unitView = default;
			CharacterEffect characterEffect = default;
			object obj4 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 2:
					gameObjectComponent = (GameObjectComponent)obj2;
					if (gameObjectComponent == null)
					{
						obj3 = null;
						goto IL_010e;
					}
					num = 7;
					break;
				default:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((a.UnitId));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 5;
					}
					else
					{
						unitView = unitView2;
						num = 4;
					}
					break;
				}
				case 6:
				{
					CharacterEffect characterEffect2 = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).GetComponentInChildren<CharacterEffect>();
					if ((object)characterEffect2 == null)
					{
						characterEffect = characterEffect2;
						num = 8;
					}
					else
					{
						characterEffect = characterEffect2;
						num = 1;
					}
					break;
				}
				case 0:
					if ((UnityEngine.Object)(obj4) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto case 8;
				case 7:
					obj3 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_010e;
				case 8:
					num = 3;
					break;
				case 1:
					((CharacterEffect)(characterEffect)).ClearAllEffects();
					goto case 8;
				case 5:
					obj = null;
					goto IL_0102;
				case 4:
					obj = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					goto IL_0102;
				case 3:
					{
						((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).ClearFxByOwner((a.UnitId));
						return;
					}
					IL_0102:
					obj2 = obj;
					num = 2;
					break;
					IL_010e:
					obj4 = obj3;
					num = 0;
					break;
				}
			}
		}
	}
}
