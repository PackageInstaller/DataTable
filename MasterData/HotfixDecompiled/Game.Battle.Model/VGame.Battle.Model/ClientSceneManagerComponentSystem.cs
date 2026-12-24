namespace VGame.Battle.Model
{
	[FriendOf(typeof(ClientSceneManagerComponent))]
	public static class ClientSceneManagerComponentSystem
	{
		public class ClientSceneManagerComponentAwakeSystem : AwakeSystem<ClientSceneManagerComponent>
		{
			protected override void Awake(ClientSceneManagerComponent self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0042;
				IL_0042:
				num = 0;
				goto IL_0008;
				IL_0008:
				ClientSceneManagerComponent clientSceneManagerComponent = default;
				while (true)
				{
					ClientSceneManagerComponent clientSceneManagerComponent2;
					switch (num)
					{
					case 0:
						clientSceneManagerComponent2 = self;
						if (TraceRt.On)
						{
							clientSceneManagerComponent = clientSceneManagerComponent2;
							num = 3;
							continue;
						}
						goto IL_0086;
					case 3:
						clientSceneManagerComponent2 = clientSceneManagerComponent;
						TraceRt.WO((clientSceneManagerComponent2), (ExprUtility.Add((-725843080), (845748199))));
						goto IL_0086;
					case 1:
						{
							ClientSceneManagerComponent.Instance = clientSceneManagerComponent;
							return;
						}
						IL_0086:
						clientSceneManagerComponent = clientSceneManagerComponent2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((446685151));
				goto IL_0042;
			}
		}

		public class ClientSceneManagerComponentDestroySystem : DestroySystem<ClientSceneManagerComponent>
		{
			protected override void Destroy(ClientSceneManagerComponent self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0060;
				IL_0060:
				num = 0;
				goto IL_0008;
				IL_0008:
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 3:
						obj2 = obj;
						TraceRt.WO((obj2), (32910026));
						goto IL_0071;
					case 0:
						obj2 = null;
						if (TraceRt.On)
						{
							obj = obj2;
							num = 3;
							continue;
						}
						goto IL_0071;
					case 2:
						{
							ClientSceneManagerComponent.Instance = (ClientSceneManagerComponent)obj;
							return;
						}
						IL_0071:
						obj = obj2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((335444573));
				goto IL_0060;
			}
		}

		[LogTrackIgnore]
		public static Scene ClientScene(this Entity entity)
		{
			return ((ClientSceneManagerComponent)(ClientSceneManagerComponent.Instance)).Get((((Entity)(entity)).DomainZone()));
		}

		[LogTrackIgnore]
		public static Scene Get(this ClientSceneManagerComponent self, int id)
		{
			return ((Entity)(self)).GetChild<Scene>((id));
		}

		public static void Remove(this ClientSceneManagerComponent self, int id)
		{
			((Entity)(self)).RemoveChild((id));
		}
	}
}
