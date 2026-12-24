namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class InterruptFxEvent : AEvent<Evt_InterruptFx>
	{
		protected override void Run(Scene scene, Evt_InterruptFx a)
		{
			int num = 3;
			object obj4 = default;
			CharMaterialController charMaterialController = default;
			GameObjectComponent gameObjectComponent = default;
			object obj2 = default;
			UnitView unitView2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 0:
					num = 5;
					break;
				case 2:
					if ((UnityEngine.Object)(obj4) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto case 0;
				case 9:
					((CharMaterialController)(charMaterialController)).InterruptCharacterTimeline();
					goto case 0;
				case 8:
					obj = null;
					goto IL_00ff;
				case 1:
				{
					CharMaterialController charMaterialController2 = ((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).GetComponentInChildren<CharMaterialController>();
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 0;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 9;
					}
					break;
				}
				case 7:
					obj3 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_010b;
				case 6:
					gameObjectComponent = (GameObjectComponent)obj2;
					if (gameObjectComponent != null)
					{
						num = 7;
						break;
					}
					obj3 = null;
					goto IL_010b;
				case 4:
					obj = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_00ff;
				default:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((a.UnitId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 8;
					}
					else
					{
						unitView2 = unitView;
						num = 4;
					}
					break;
				}
				case 5:
					{
						((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).InterruptFx((a.UnitId));
						return;
					}
					IL_00ff:
					obj2 = obj;
					num = 6;
					break;
					IL_010b:
					obj4 = obj3;
					num = 2;
					break;
				}
			}
		}
	}
}
