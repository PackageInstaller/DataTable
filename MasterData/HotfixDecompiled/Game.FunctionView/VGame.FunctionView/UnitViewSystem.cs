namespace VGame.FunctionView
{
	public static class UnitViewSystem
	{
		private const int HiddenTraceLimit = 300;

		private static int s_hiddenTraceCount;

		public static void SetHidden(this UnitView self, bool hide)
		{
			int num;
			if (hide)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 5;
			goto IL_0008;
			IL_0008:
			GameObjectComponent gameObjectComponent2 = default;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					UnitViewSystem.LogHiddenTrace((UnitView)(self));
					break;
				case 0:
					obj = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
					goto IL_00e9;
				case 2:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (!((UnitView)(self)).Hidden)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
				{
					((UnitView)(self)).Hidden = ((hide ? ((byte)1) : ((byte)0))) != 0;
					GameObjectComponent gameObjectComponent = ((Entity)(self)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 1;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 0;
					}
					continue;
				}
				case 1:
					obj = null;
					goto IL_00e9;
				case 3:
					{
						((GameObject)(gameObject)).Active(((((hide ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00e9:
					obj2 = obj;
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0056;
		}

		private static void LogHiddenTrace(UnitView self)
		{
			int num = 5;
			GameObjectComponent gameObjectComponent2 = default;
			object obj5 = default;
			int num8 = default;
			int num9 = default;
			object obj4 = default;
			int num5 = default;
			int num7 = default;
			GameObject gameObject = default;
			object obj7 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			object obj2 = default;
			while (true)
			{
				object obj6;
				object obj3;
				int num4;
				int num6;
				string text;
				switch (num)
				{
				case 7:
					obj6 = null;
					goto IL_0128;
				case 9:
					obj6 = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
					goto IL_0128;
				case 0:
					obj3 = obj5;
					num4 = num8;
					num6 = num9;
					text = "off";
					goto IL_0178;
				case 1:
				{
					object obj8 = obj4;
					int num12 = num5;
					int num13 = num7;
					if (!((GameObject)(gameObject)).activeSelf)
					{
						num9 = num13;
						num8 = num12;
						obj5 = obj8;
						num = 0;
					}
					else
					{
						num9 = num13;
						num8 = num12;
						obj5 = obj8;
						num = 6;
					}
					break;
				}
				case 2:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(self)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 7;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 9;
					}
					break;
				}
				case 3:
				{
					gameObject = (GameObject)obj7;
					int num10 = ((UnitView)(self)).LogicId;
					int num11 = ((UnitView)(self)).ConfigId;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num7 = num11;
						num5 = num10;
						obj4 = "[ShowGuard] hide via SetHidden id={0} cfg={1} go={2}";
						num = 1;
					}
					else
					{
						num7 = num11;
						num5 = num10;
						obj4 = "[ShowGuard] hide via SetHidden id={0} cfg={1} go={2}";
						num = 4;
					}
					break;
				}
				default:
					if ((s_hiddenTraceCount += 1) <= 300)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					obj3 = obj5;
					num4 = num8;
					num6 = num9;
					text = "on";
					goto IL_0178;
				case 4:
					obj3 = obj4;
					num4 = num5;
					num6 = num7;
					text = "null";
					goto IL_0178;
				case 8:
					{
						Log.Info((string)(ZString.Format((string)(obj), (num2), (num3), (string)(obj2))));
						return;
					}
					IL_0128:
					obj7 = obj6;
					num = 3;
					break;
					IL_0178:
					obj2 = text;
					num3 = num6;
					num2 = num4;
					obj = obj3;
					num = 8;
					break;
				}
			}
		}
	}
}
