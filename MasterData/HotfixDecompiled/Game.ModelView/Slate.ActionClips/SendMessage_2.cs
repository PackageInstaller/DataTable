namespace Slate.ActionClips
{
	[Category("Events")]
	[Description("Send a Unity Message to the actor")]
	public class SendMessage : ActorActionClip
	{
		[Required]
		[Tooltip("The method name to call")]
		public string message;

		[Tooltip("If multiple components of the same type exist on gameobject you can specify the index of the component to use here. Leave at -1 to call all found instances")]
		public int componentIndex = -1;

		public override string info => "Message\n" + message;

		public override bool isValid => (string.IsNullOrEmpty(message) ? 1 : 0) == 0;

		public virtual System.Type parameterType => null;

		protected override void OnEnter()
		{
			int num = 11;
			bool flag = default;
			MethodInfo methodInfo = default;
			UnityEngine.Component component = default;
			string[] array2 = default;
			int num2 = default;
			UnityEngine.Component[] array = default;
			object obj = default;
			System.Type type2 = default;
			System.Type type3 = default;
			while (true)
			{
				System.Type type4;
				object obj2;
				switch (num)
				{
				case 5:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					methodInfo.Invoke(component, null);
					goto IL_012e;
				case 6:
					type4 = Slate.ReflectionTools.GetType((string)(array2[0]));
					goto IL_02eb;
				case 13:
					num2 += 1;
					goto IL_0057;
				case 7:
					if (methodInfo.GetParameters().Length == 0)
					{
						num = 5;
						break;
					}
					goto IL_012e;
				case 15:
					if (num2 >= array.Length)
					{
						if (flag)
						{
							return;
						}
						num = 2;
					}
					else
					{
						num = 9;
					}
					break;
				case 3:
					component = array[num2];
					num = ((array2.Length == 2) ? 8 : 10);
					break;
				case 9:
					if (componentIndex > -1)
					{
						num = 0;
						break;
					}
					goto IL_0161;
				case 0:
					if (componentIndex != num2)
					{
						goto IL_012e;
					}
					goto IL_0161;
				case 8:
					obj2 = array2[1];
					goto IL_02f9;
				case 10:
					obj2 = array2[0];
					goto IL_02f9;
				default:
					UnityEngine.Debug.Log(($"<b>({((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name}) Actor Message Send:</b> '{message}'"));
					flag = (byte)(0) != 0;
					array2 = message.Split((char)(46), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num = ((array2.Length == 2) ? 6 : 1);
					break;
				case 1:
					type4 = typeof(UnityEngine.Component);
					goto IL_02eb;
				case 16:
				{
					string text = (string)obj;
					methodInfo = Slate.ReflectionTools.RTGetMethod((System.Type)(component.GetType()), (string)(text));
					if (methodInfo != null)
					{
						num = 7;
						break;
					}
					goto IL_012e;
				}
				case 4:
					UnityEngine.Debug.LogError(("Component Type Not Found"));
					return;
				case 12:
					type2 = type3;
					num = ((type2 == null) ? 4 : 14);
					break;
				case 2:
					UnityEngine.Debug.LogError(("Message had no receiver"));
					return;
				case 14:
					{
						array = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponents((System.Type)(type2));
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0057;
					}
					IL_02eb:
					type3 = type4;
					num = 12;
					break;
					IL_02f9:
					obj = obj2;
					num = 16;
					break;
					IL_012e:
					num = 13;
					break;
					IL_0161:
					num = 3;
					break;
					IL_0057:
					num = 15;
					break;
				}
			}
		}
	}
}
