namespace VGame.RenderCore
{
	public class VGameSceneManager
	{
		private static VGameSceneManager _instance;

		[CompilerGenerated]
		private Action<VGameScene> m_CurrentSceneChanged;

		private List<VGameScene> _scenes = new List<VGameScene>();

		private VGameScene _currentScene;

		public static VGameSceneManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new VGameSceneManager();
				}
				return _instance;
			}
		}

		public event Action<VGameScene> CurrentSceneChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<VGameScene> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_CurrentSceneChanged;
						break;
					case 0:
					{
						Action<VGameScene> action = action2;
						Action<VGameScene> value2 = (Action<VGameScene>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_CurrentSceneChanged, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<VGameScene> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<VGameScene> action2 = action;
						Action<VGameScene> value2 = (Action<VGameScene>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_CurrentSceneChanged, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_CurrentSceneChanged;
						break;
					}
					num = 1;
				}
			}
		}

		public VGameScene GetCurrentScene()
		{
			return _currentScene;
		}

		public void RegistScene(VGameScene scene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_scenes.Contains(scene))
					{
						return;
					}
					break;
				case 1:
					_scenes.Add(scene);
					((VGameSceneManager)(this)).UpdateScene();
					return;
				}
				num = 1;
			}
		}

		public void UnRegistScene(VGameScene scene)
		{
			_scenes.Remove(scene);
			((VGameSceneManager)(this)).UpdateScene();
		}

		private void UpdateScene()
		{
			int num = 4;
			int num2 = default;
			VGameScene vGameScene = default;
			Action<VGameScene> action = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (num2 < 0)
					{
						return;
					}
					num = 6;
					break;
				default:
					num = ((_scenes.Count == 0) ? 10 : 1);
					break;
				case 9:
					((VGameScene)(vGameScene)).Disable();
					goto IL_003a;
				case 10:
					_currentScene = null;
					return;
				case 6:
					vGameScene = _scenes[num2];
					if (!(UnityEngine.Object)(_currentScene) == (UnityEngine.Object)(vGameScene))
					{
						num = 9;
						break;
					}
					goto IL_003a;
				case 2:
					num = 0;
					break;
				case 5:
				{
					((VGameScene)(vGameScene)).Enable();
					_currentScene = vGameScene;
					Action<VGameScene> action2 = this.m_CurrentSceneChanged;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 3;
					}
					break;
				}
				case 0:
					num2 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e8;
				case 1:
					num3 = _scenes.Count - (1);
					vGameScene = _scenes[num3];
					if ((UnityEngine.Object)(_currentScene) != (UnityEngine.Object)(vGameScene))
					{
						num = 5;
						break;
					}
					goto case 2;
				case 7:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00e8;
				case 3:
					{
						action(_currentScene);
						goto case 2;
					}
					IL_00e8:
					num = 8;
					break;
					IL_003a:
					num = 7;
					break;
				}
			}
		}
	}
}
