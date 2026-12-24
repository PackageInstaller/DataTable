namespace VGame.FunctionView
{
	[FriendOf(typeof(GlobalComponent))]
	public class GlobalComponentAwakeSystem : AwakeSystem<GlobalComponent>
	{
		protected override void Awake(GlobalComponent self)
		{
			GlobalComponent.Instance = self;
			((GlobalComponent)(self)).Global = (Transform)(((GlobalComponentAwakeSystem)(this)).EnsureGlobalRoot());
			((GlobalComponent)(self)).Scene = (Transform)(((GlobalComponentAwakeSystem)(this)).EnsureChild((Transform)(((GlobalComponent)(self)).Global), (string)("Scene")));
			((GlobalComponent)(self)).Unit = (Transform)(((GlobalComponentAwakeSystem)(this)).EnsureChild((Transform)(((GlobalComponent)(self)).Global), (string)("Unit")));
			((GlobalComponent)(self)).Dialogue = (Transform)(((GlobalComponentAwakeSystem)(this)).EnsureChild((Transform)(((GlobalComponent)(self)).Global), (string)("Dialogue")));
			Func<string, string> tipsTextPreprocessor = EscapeCharUtil.ToEscape;
			TraceRt.ViewDirect((32604722));
			UIHelper.TipsTextPreprocessor = tipsTextPreprocessor;
		}

		private Transform EnsureGlobalRoot()
		{
			int num = 0;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			Transform transform2 = default;
			while (true)
			{
				Transform transform3;
				switch (num)
				{
				default:
					gameObject2 = GameObject.Find((string)("/Index/Global"));
					num = ((!(UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 5:
					return ((GameObject)(gameObject2)).transform;
				case 1:
					transform3 = ((GameObject)(gameObject)).transform;
					goto IL_00c6;
				case 3:
					gameObject = GameObject.Find((string)("/Index"));
					num = ((!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				case 4:
					transform3 = ((GameObject)(new GameObject("Index"))).transform;
					goto IL_00c6;
				case 2:
					{
						Transform transform = transform2;
						return ((GlobalComponentAwakeSystem)(this)).EnsureChild((Transform)(transform), (string)("Global"));
					}
					IL_00c6:
					transform2 = transform3;
					num = 2;
					break;
				}
			}
		}

		private Transform EnsureChild(Transform parent, string nodeName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Transform transform = ((Transform)(parent)).Find((string)(nodeName));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return transform;
					}
					break;
				}
				case 1:
				{
					GameObject gameObject = new GameObject(nodeName);
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
					return ((GameObject)(gameObject)).transform;
				}
				}
				num = 1;
			}
		}
	}
}
