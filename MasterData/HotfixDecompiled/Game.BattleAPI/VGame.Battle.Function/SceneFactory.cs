namespace VGame.Battle.Function
{
	public static class SceneFactory
	{
		public static Scene CreateClientScene(int zone, string name)
		{
			Scene scene = EntitySceneFactory.CreateScene((zone), (SceneType)(1), (string)(name), (Entity)(ClientSceneManagerComponent.Instance));
			((Entity)(scene)).AddComponent<CurrentScenesComponent>((((byte)(0))) != 0);
			((Entity)(scene)).AddComponent<SceneComponent>((((byte)(0))) != 0);
			EventDispatcher eventDispatcher = ((EventDispatcherComponent)(((Entity)(scene)).AddComponent<EventDispatcherComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Dispatcher;
			((EventDispatcherSystem)(EventDispatcherSystem.Instance)).Init((EventDispatcher)(eventDispatcher));
			((Entity)(scene)).AddComponent<RouterAddressComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(((Entity)(scene)).AddComponent<TeamPresetComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (default));
			return scene;
		}

		public static Scene CreateCurrentScene(long id, int zone, string name, CurrentScenesComponent currentScenesComponent, ISceneEntrySetup entrySetup = null)
		{
			Scene scene = default;
						goto __obf_state_11_default;
			__obf_state_11_1:
				((ISceneEntrySetup)(entrySetup)).Initialize((Scene)(scene));
				goto IL_001a;
			__obf_state_11_default:
				scene = EntitySceneFactory.CreateScene((id), (((IdGenerater)(Singleton<IdGenerater>.Instance)).GenerateInstanceId()), (zone), (SceneType)(2), (string)(name), (Entity)(currentScenesComponent));
				((CurrentScenesComponent)(currentScenesComponent)).Scene = (Scene)(scene);
				if (entrySetup != null)
				{
					goto __obf_state_11_1;
				}
				goto IL_001a;
			__obf_state_11_0:
				{
					((Entity)(scene)).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
					((Entity)(scene)).AddComponent<TimeScaleComponent>((((byte)(0))) != 0);
					((Entity)(scene)).AddComponent<SceneAIComponent>((((byte)(0))) != 0);
					((Entity)(scene)).AddComponent<TerrainComponent>((((byte)(0))) != 0);
					((Entity)(scene)).AddComponent<UnitComponent>((((byte)(0))) != 0);
					((Entity)(scene)).AddComponent<TeamComponent>((((byte)(0))) != 0);
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (default));
					return scene;
				}
			IL_001a:
				goto __obf_state_11_0;


		}
	}
}
