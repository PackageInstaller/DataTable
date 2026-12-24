namespace Slate.ActionClips
{
	[Category("Events")]
	[Description("Raise a Unity Event when the time is moving forwards and another when the time is moving backwards. This is helpfull if you want to use these events with UI to reverse their state, both in runtime and in editor.")]
	public class RaiseUnityEvent : DirectorActionClip
	{
		public string customLabel;

		public UnityEngine.Events.UnityEvent forwardEvent = new UnityEngine.Events.UnityEvent();

		public UnityEngine.Events.UnityEvent reverseEvent = new UnityEngine.Events.UnityEvent();

		public override string info
		{
			get
			{
				int num = 16;
				int num5 = default;
				int num10 = default;
				object obj2 = default;
				int num6 = default;
				string arg2 = default;
				object format2 = default;
				object arg6 = default;
				string arg3 = default;
				string arg = default;
				object format = default;
				object arg5 = default;
				string arg4 = default;
				int num2 = default;
				object obj3 = default;
				int num8 = default;
				object obj8 = default;
				object obj5 = default;
				UnityEngine.Object obj6 = default;
				UnityEngine.Object obj = default;
				while (true)
				{
					int num11;
					string text4;
					object obj7;
					string text3;
					int num3;
					string text;
					object obj4;
					string text2;
					switch (num)
					{
					case 12:
						return customLabel;
					case 5:
						if (num5 > 0)
						{
							num = 7;
							break;
						}
						goto IL_005f;
					case 11:
						num11 = num10;
						text4 = "";
						goto IL_02de;
					case 6:
						obj7 = obj2;
						text3 = "null";
						goto IL_0336;
					case 2:
					{
						int num4 = ((UnityEventBase)(forwardEvent)).GetPersistentEventCount();
						num5 = ((UnityEventBase)(reverseEvent)).GetPersistentEventCount();
						if (num4 <= 0)
						{
							num6 = num4;
							num = 17;
						}
						else
						{
							num6 = num4;
							num = 15;
						}
						break;
					}
					case 17:
						num3 = num6;
						text = "No Event";
						goto IL_02b2;
					case 3:
						arg2 = string.Format((string)format2, arg6, arg3);
						goto IL_005f;
					default:
						num = ((!string.IsNullOrEmpty(customLabel)) ? 12 : 2);
						break;
					case 18:
						arg = string.Format((string)format, arg5, arg4);
						goto IL_0112;
					case 9:
						num11 = num10;
						text4 = "No Event";
						goto IL_02de;
					case 0:
					{
						int num9 = num2;
						arg = (string)obj3;
						if (num5 <= 0)
						{
							num10 = num9;
							num = 9;
						}
						else
						{
							num10 = num9;
							num = 11;
						}
						break;
					}
					case 14:
					{
						int num7 = num8;
						arg2 = (string)obj8;
						if (num7 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 8;
							break;
						}
						goto IL_0112;
					}
					case 15:
						num3 = num6;
						text = "";
						goto IL_02b2;
					case 10:
						obj4 = obj5;
						text2 = "null";
						goto IL_030a;
					case 8:
						obj6 = ((UnityEventBase)(forwardEvent)).GetPersistentTarget((0));
						arg4 = ((UnityEventBase)(forwardEvent)).GetPersistentMethodName((ExprUtility.Multiply((-1691519837), (0))));
						if (!(UnityEngine.Object)(obj6) != (UnityEngine.Object)(null))
						{
							obj5 = "{0}: {1}";
							num = 10;
						}
						else
						{
							obj5 = "{0}: {1}";
							num = 4;
						}
						break;
					case 1:
						obj7 = obj2;
						text3 = ((UnityEngine.Object)(obj)).name;
						goto IL_0336;
					case 4:
						obj4 = obj5;
						text2 = ((UnityEngine.Object)(obj6)).name;
						goto IL_030a;
					case 7:
						obj = ((UnityEventBase)(reverseEvent)).GetPersistentTarget((ExprUtility.Multiply((-1691519837), (0))));
						arg3 = ((UnityEventBase)(reverseEvent)).GetPersistentMethodName((0));
						if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
						{
							obj2 = "{0}: {1}";
							num = 6;
						}
						else
						{
							obj2 = "{0}: {1}";
							num = 1;
						}
						break;
					case 13:
						{
							return $"> {arg}\n< {arg2}";
						}
						IL_02b2:
						obj3 = text;
						num2 = num3;
						num = 0;
						break;
						IL_005f:
						num = 13;
						break;
						IL_030a:
						arg5 = text2;
						format = obj4;
						num = 18;
						break;
						IL_0336:
						arg6 = text3;
						format2 = obj7;
						num = 3;
						break;
						IL_0112:
						num = 5;
						break;
						IL_02de:
						obj8 = text4;
						num8 = num11;
						num = 14;
						break;
					}
				}
			}
		}

		protected override void OnEnter()
		{
			((UnityEngine.Events.UnityEvent)(forwardEvent)).Invoke();
		}

		protected override void OnReverse()
		{
			((UnityEngine.Events.UnityEvent)(reverseEvent)).Invoke();
		}
	}
}
