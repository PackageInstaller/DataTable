namespace VGame.Model
{
	public class GameSettingPropertyManager
	{
		private static GameSettingPropertyManager _Singleton;

		[CompilerGenerated]
		private Action<GameSettingProperty> m_PropertyUpdated;

		protected Dictionary<string, GameSettingProperty> m_PropertyNamesMap = new Dictionary<string, GameSettingProperty>();

		public static GameSettingPropertyManager Singleton
		{
			get
			{
				if (_Singleton == null)
				{
					_Singleton = new GameSettingPropertyManager();
				}
				return _Singleton;
			}
		}

		public ICollection<string> PropertyNames => m_PropertyNamesMap.Keys;

		public event Action<GameSettingProperty> PropertyUpdated
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<GameSettingProperty> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<GameSettingProperty> action2 = action;
						Action<GameSettingProperty> value2 = (Action<GameSettingProperty>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_PropertyUpdated, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_PropertyUpdated;
						break;
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<GameSettingProperty> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<GameSettingProperty> action2 = action;
						Action<GameSettingProperty> value2 = (Action<GameSettingProperty>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_PropertyUpdated, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_PropertyUpdated;
						break;
					}
					num = 1;
				}
			}
		}

		public void RegisterProperty(GameSettingProperty property, object defaultValue)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((GameSettingPropertyManager)(this)).RegisterProperty((GameSettingProperty)(property)))
					{
						return;
					}
					num = 1;
					break;
				case 2:
					if (this.m_PropertyUpdated != null)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					this.m_PropertyUpdated(property);
					return;
				case 1:
					if (((GameSettingProperty)(property)).IsPersistent)
					{
						num = 0;
						break;
					}
					goto IL_0118;
				case 6:
					((GameSettingProperty)(property)).FloatValue = (PlayerPrefs.GetFloat((string)(((GameSettingProperty)(property)).Name), ((float)defaultValue)));
					goto IL_0118;
				case 5:
					((GameSettingProperty)(property)).IntegerValue = (PlayerPrefs.GetInt((string)(((GameSettingProperty)(property)).Name), ((int)defaultValue)));
					goto IL_0118;
				case 0:
					switch (((GameSettingProperty)(property)).Type)
					{
					case GameSettingPropertyType.Float:
						num = 6;
						goto end_IL_0007;
					case GameSettingPropertyType.Integer:
						num = 5;
						goto end_IL_0007;
					case GameSettingPropertyType.String:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_0118;
				case 4:
					{
						((GameSettingProperty)(property)).StringValue = (string)(PlayerPrefs.GetString((string)(((GameSettingProperty)(property)).Name), (string)((string)defaultValue)));
						goto IL_0118;
					}
					IL_0118:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public void UnregisterProperty(string name)
		{
			m_PropertyNamesMap.Remove(name);
		}

		private bool RegisterProperty(GameSettingProperty property)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					object[] array = new object[1];
					array[0] = ((GameSettingProperty)(property)).Name;
					UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettings]</b> There is already a property named \"{0}\" registered."), (array));
					return (byte)(0) != 0;
				}
				default:
					num = ((!m_PropertyNamesMap.ContainsKey(((GameSettingProperty)(property)).Name)) ? 0 : 2);
					break;
				case 0:
					m_PropertyNamesMap.Add(((GameSettingProperty)(property)).Name, property);
					((GameSettingProperty)(property)).Updated += (Action<GameSettingProperty>)(new Action<GameSettingProperty>(OnPropertyUpdated));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public GameSettingProperty FindProperty(string name)
		{
			GameSettingProperty value = null;
			m_PropertyNamesMap.TryGetValue(name, out value);
			return value;
		}

		private void OnPropertyUpdated(GameSettingProperty property)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 6:
					PlayerPrefs.SetString((string)(((GameSettingProperty)(property)).Name), (string)((GameSettingProperty)(property)));
					return;
				case 0:
					switch (((GameSettingProperty)(property)).Type)
					{
					default:
						return;
					case GameSettingPropertyType.Integer:
						num = 5;
						break;
					case GameSettingPropertyType.Float:
						num = 3;
						break;
					case GameSettingPropertyType.String:
						num = 6;
						break;
					}
					break;
				case 5:
					PlayerPrefs.SetInt((string)(((GameSettingProperty)(property)).Name), ((GameSettingProperty)(property)));
					return;
				case 2:
					this.m_PropertyUpdated(property);
					goto IL_0121;
				case 1:
					if (((GameSettingProperty)(property)).IsPersistent)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					PlayerPrefs.SetFloat((string)(((GameSettingProperty)(property)).Name), ((GameSettingProperty)(property)));
					return;
				default:
					{
						if (this.m_PropertyUpdated != null)
						{
							num = 2;
							break;
						}
						goto IL_0121;
					}
					IL_0121:
					num = 1;
					break;
				}
			}
		}

		public void SavePersistentProperties()
		{
			PlayerPrefs.Save();
		}
	}
}
