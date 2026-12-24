namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class AdaptiveLodMgrDebug : MonoBehaviour
	{
		private static AdaptiveLodMgrDebug _instance;

		public bool showLodDetail;

		public bool showDebugLog;

		public static AdaptiveLodMgrDebug Instance => _instance;

		private void Awake()
		{
			_instance = this;
		}

		private void OnGUI()
		{
			((AdaptiveLodMgrDebug)(this)).PrintInfo();
		}

		private unsafe void PrintInfo()
		{
			int num = 4;
			object obj4 = default;
			int num3 = default;
			bool flag = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text2;
				object obj5;
				switch (num)
				{
				case 3:
					obj3 = obj4;
					text2 = "false";
					goto IL_0234;
				case 5:
					obj3 = obj4;
					text2 = "true";
					goto IL_0234;
				default:
					num3 = Screen.width / 2 + (100);
					obj5 = "自适应lod 开关： {0}";
					if ((UnityEngine.Object)(SingletonMono<AdaptiveLodMgr>.Instance) != (UnityEngine.Object)(null))
					{
						obj4 = obj5;
						num = 0;
						break;
					}
					goto IL_0218;
				case 0:
					obj5 = obj4;
					if (!((AdaptiveLodMgr)(SingletonMono<AdaptiveLodMgr>.Instance)).IsEnableAdaptiveLod())
					{
						goto IL_0218;
					}
					obj4 = obj5;
					num = 5;
					break;
				case 1:
					flag = (byte)(0) != 0;
					if (SingletonMono<AdaptiveLodMgr>.Instance.currentDowingLodTypes != null)
					{
						num = 7;
						break;
					}
					goto IL_0040;
				case 8:
				{
					string text3 = (string)(zstring)(zstring.Format((string)("是否生效中： {0}"), (zstring)((zstring)(((flag ? ((byte)1) : ((byte)0))) != 0))));
					GUI.Label((new Rect(num3, 942803408, Screen.width, Screen.height)), (string)(text3));
					if (SingletonMono<AdaptiveLodMgr>.Instance.currentDowingLodTypes == null)
					{
						return;
					}
					num = 6;
					break;
				}
				case 7:
					flag = ((HashSet<AdaptiveLodConfig>)(SingletonMono<AdaptiveLodMgr>.Instance.currentDowingLodTypes)).Count > 0;
					goto IL_0040;
				case 2:
				{
					string text = (string)(zstring)(zstring.Format((string)(obj), (zstring)((zstring)(string)(obj2))));
					GUI.Label((new Rect(num3, -21897952, Screen.width, Screen.height)), (string)(text));
					if ((UnityEngine.Object)(SingletonMono<AdaptiveLodMgr>.Instance) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				}
				case 6:
					{
						int num2 = 1;
						HashSet<AdaptiveLodConfig>.Enumerator enumerator = SingletonMono<AdaptiveLodMgr>.Instance.currentDowingLodTypes.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((HashSet<AdaptiveLodConfig>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								AdaptiveLodConfig adaptiveLodConfig = ((HashSet<AdaptiveLodConfig>.Enumerator*)((nint)(&enumerator)))->Current;
								GUIStyle gUIStyle = new GUIStyle();
								((GUIStyleState)(((GUIStyle)(gUIStyle)).normal)).textColor = (Color.green);
								GUI.Label((new Rect(num3, ExprUtility.Add((40), (ExprUtility.Multiply((num2), (ExprUtility.Multiply((-875938825), (1760768908)))))), Screen.width, Screen.height)), (string)(((AdaptiveLodConfig)(adaptiveLodConfig)).LodType.ToString()), (GUIStyle)(gUIStyle));
								num2 += 1;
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
					IL_0234:
					obj2 = text2;
					obj = obj3;
					num = 2;
					break;
					IL_0218:
					obj4 = obj5;
					num = 3;
					break;
					IL_0040:
					num = 8;
					break;
				}
			}
		}
	}
}
