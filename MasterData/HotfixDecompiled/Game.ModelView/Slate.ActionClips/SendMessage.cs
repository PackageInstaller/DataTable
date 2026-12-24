namespace Slate.ActionClips
{
	public abstract class SendMessage<T> : SendMessage
	{
		[Tooltip("The parameter value to use when calling the method")]
		public T value;

		public override string info => string.Format("Message\n{0}({1})", message, (value != null) ? value.ToString() : "null");

		public override bool isValid => (string.IsNullOrEmpty(message) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		public override System.Type parameterType => typeof(T);

		protected override void OnEnter()
		{
			UnityEngine.Debug.Log(($"<b>({((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name}) Actor Message Send:</b> '{message}'"));
			bool flag = (byte)(0) != 0;
			string[] array = message.Split((char)(46), (StringSplitOptions)(0));
			System.Type type2 = ((array.Length == 2) ? Slate.ReflectionTools.GetType((string)(array[0])) : typeof(UnityEngine.Component));
			if (type2 == null)
			{
				UnityEngine.Debug.LogError(("Component Type Not Found"));
				return;
			}
			UnityEngine.Component[] array2 = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponents((System.Type)(type2));
			for (int num = 0; num < array2.Length; num = ExprUtility.Add((num), (1)))
			{
				if (componentIndex <= -1 || componentIndex == num)
				{
					UnityEngine.Component component = array2[num];
					string text = ((array.Length == 2) ? array[1] : array[0]);
					MethodInfo methodInfo = Slate.ReflectionTools.RTGetMethod((System.Type)(component.GetType()), (string)(text));
					if (methodInfo != null && methodInfo.GetParameters().Length == ExprUtility.Xor((-2097817526), (-2097817525)) && ((IEnumerable<ParameterInfo>)(methodInfo.GetParameters())).First().ParameterType == ((SendMessage)(this)).parameterType)
					{
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						object[] array3 = new object[1];
						array3[0] = value;
						methodInfo.Invoke(component, array3);
					}
				}
			}
			if (!flag)
			{
				UnityEngine.Debug.LogError(("Message had no receiver"));
			}
		}
	}
}
