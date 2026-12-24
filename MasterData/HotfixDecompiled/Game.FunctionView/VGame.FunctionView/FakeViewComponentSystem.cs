namespace VGame.FunctionView
{
	[FriendOf(typeof(FakeViewComponent))]
	public static class FakeViewComponentSystem
	{
		public static void SetFakeViewState(Scene scene, bool value)
		{
			int num = 3;
			FakeViewComponent fakeViewComponent = default;
			GameObjectComponent gameObjectComponent = default;
			UnitView current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (value != fakeViewComponent.bFakeView)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					fakeViewComponent.bFakeView = value;
					if (!value)
					{
						num = 1;
						break;
					}
					return;
				default:
					fakeViewComponent = ((Entity)(scene)).GetComponent<FakeViewComponent>();
					if (fakeViewComponent != null)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					Dictionary<int, UnitView>.ValueCollection.Enumerator enumerator = UnitViewRegistry.All.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((GameObjectComponent)(gameObjectComponent)).ApplyLogicActive();
									((GameObjectComponent)(gameObjectComponent)).SetPosition(((((UnitView)(current)).Position).ToVector3()));
									((GameObjectComponent)(gameObjectComponent)).SetRotation(((((UnitView)(current)).Rotation).ToQuaternion()));
									break;
								case 3:
									if ((UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									gameObjectComponent = ((Entity)(current)).GetComponent<GameObjectComponent>();
									if (gameObjectComponent != null)
									{
										num = 3;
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		public static bool IsFakeView(Scene scene)
		{
			int num = ((scene != null) ? 0 : 3);
			FakeViewComponent fakeViewComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return fakeViewComponent.bFakeView;
				case 3:
					return (byte)(0) != 0;
				}
				FakeViewComponent fakeViewComponent2 = ((Entity)(scene)).GetComponent<FakeViewComponent>();
				if (fakeViewComponent2 == null)
				{
					fakeViewComponent = fakeViewComponent2;
					num = 2;
				}
				else
				{
					fakeViewComponent = fakeViewComponent2;
					num = 1;
				}
			}
		}
	}
}
