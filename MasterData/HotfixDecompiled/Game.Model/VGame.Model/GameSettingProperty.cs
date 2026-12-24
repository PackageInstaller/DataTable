namespace VGame.Model
{
	public class GameSettingProperty
	{
		private struct Variant
		{
			public float FloatValue;

			public int IntegerValue;

			public string StringValue;
		}

		private string m_Name;

		private Variant m_Value;

		private GameSettingPropertyType m_Type;

		private bool m_IsPersistent;

		[CompilerGenerated]
		private Action<GameSettingProperty> m_Updated;

		public string Name => m_Name;

		public bool IsPersistent => m_IsPersistent;

		public GameSettingPropertyType Type => m_Type;

		public object Value
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						return m_Value.FloatValue;
					case 2:
						return m_Value.IntegerValue;
					case 0:
						return m_Value.StringValue;
					}
					switch (((GameSettingProperty)(this)).Type)
					{
					case GameSettingPropertyType.Float:
						num = 3;
						break;
					case GameSettingPropertyType.String:
						num = 0;
						break;
					case GameSettingPropertyType.Integer:
						num = 2;
						break;
					default:
						return null;
					}
				}
			}
			set
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						m_Value.IntegerValue = (int)value;
						return;
					case 0:
						m_Value.FloatValue = (float)value;
						return;
					case 1:
						m_Value.StringValue = (string)value;
						return;
					}
					switch (((GameSettingProperty)(this)).Type)
					{
					default:
						return;
					case GameSettingPropertyType.Float:
						num = 0;
						break;
					case GameSettingPropertyType.String:
						num = 1;
						break;
					case GameSettingPropertyType.Integer:
						num = 3;
						break;
					}
				}
			}
		}

		public float FloatValue
		{
			get
			{
				return (GameSettingProperty)(this);
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						switch (((GameSettingProperty)(this)).Type)
						{
						case GameSettingPropertyType.Float:
							num = 0;
							goto end_IL_0007;
						case GameSettingPropertyType.Integer:
							num = 4;
							goto end_IL_0007;
						case GameSettingPropertyType.String:
							num = 2;
							goto end_IL_0007;
						}
						goto IL_0085;
					case 2:
						m_Value.StringValue = value.ToString();
						goto IL_0085;
					case 0:
						m_Value.FloatValue = value;
						goto IL_0085;
					case 4:
						m_Value.IntegerValue = (int)value;
						goto IL_0085;
					case 3:
						{
							((GameSettingProperty)(this)).NotifyUpdate();
							return;
						}
						IL_0085:
						num = 3;
						break;
						end_IL_0007:
						break;
					}
				}
			}
		}

		public int IntegerValue
		{
			get
			{
				return (GameSettingProperty)(this);
			}
			set
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						m_Value.IntegerValue = value;
						goto IL_0022;
					case 4:
						m_Value.FloatValue = value;
						goto IL_0022;
					case 1:
						m_Value.StringValue = value.ToString();
						goto IL_0022;
					default:
						switch (((GameSettingProperty)(this)).Type)
						{
						case GameSettingPropertyType.String:
							num = 1;
							goto end_IL_0007;
						case GameSettingPropertyType.Integer:
							num = 2;
							goto end_IL_0007;
						case GameSettingPropertyType.Float:
							num = 4;
							goto end_IL_0007;
						}
						goto IL_0022;
					case 0:
						{
							((GameSettingProperty)(this)).NotifyUpdate();
							return;
						}
						IL_0022:
						num = 0;
						break;
						end_IL_0007:
						break;
					}
				}
			}
		}

		public string StringValue
		{
			get
			{
				return (GameSettingProperty)(this);
			}
			set
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						m_Value.StringValue = value;
						goto IL_002a;
					default:
						switch (((GameSettingProperty)(this)).Type)
						{
						case GameSettingPropertyType.Integer:
							num = 0;
							goto end_IL_0007;
						case GameSettingPropertyType.Float:
							num = 6;
							goto end_IL_0007;
						case GameSettingPropertyType.String:
							num = 1;
							goto end_IL_0007;
						}
						goto IL_002a;
					case 5:
					{
						object[] array2 = new object[1];
						array2[ExprUtility.Multiply((-1691519837), (0))] = value;
						UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> Can't convert string property \"{0}\" to float."), (array2));
						goto IL_002a;
					}
					case 2:
					{
						object[] array = new object[1];
						array[0] = value;
						UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> Can't convert string property \"{0}\" to integer."), (array));
						goto IL_002a;
					}
					case 0:
						if (!int.TryParse(value, out m_Value.IntegerValue))
						{
							num = 2;
							break;
						}
						goto IL_002a;
					case 6:
						if (!float.TryParse(value, out m_Value.FloatValue))
						{
							num = 5;
							break;
						}
						goto IL_002a;
					case 4:
						{
							((GameSettingProperty)(this)).NotifyUpdate();
							return;
						}
						IL_002a:
						num = 4;
						break;
						end_IL_0007:
						break;
					}
				}
			}
		}

		public event Action<GameSettingProperty> Updated
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<GameSettingProperty> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_Updated;
						break;
					case 0:
					{
						Action<GameSettingProperty> action = action2;
						Action<GameSettingProperty> value2 = (Action<GameSettingProperty>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_Updated, value2, action);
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
				Action<GameSettingProperty> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_Updated;
						break;
					case 1:
					{
						Action<GameSettingProperty> action = action2;
						Action<GameSettingProperty> value2 = (Action<GameSettingProperty>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_Updated, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		public static GameSettingProperty Create(string name, float defaultValue, bool isPersistent)
		{
			int num = 0;
			GameSettingProperty gameSettingProperty = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((GameSettingProperty)(gameSettingProperty)).Type == GameSettingPropertyType.Float)
					{
						return gameSettingProperty;
					}
					num = 2;
					break;
				default:
					gameSettingProperty = ((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).FindProperty((string)(name));
					num = ((!(GameSettingProperty)(gameSettingProperty) != (GameSettingProperty)(null)) ? 1 : 3);
					break;
				case 2:
				{
					object[] array = new object[2];
					array[0] = name;
					array[1] = ((GameSettingProperty)(gameSettingProperty)).Type;
					UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> There is already a property of name \"{0}\" registered, but it's type is {1}."), (array));
					return null;
				}
				case 1:
					gameSettingProperty = new GameSettingProperty(name, defaultValue, isPersistent);
					((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).RegisterProperty((GameSettingProperty)(gameSettingProperty), (defaultValue));
					return gameSettingProperty;
				}
			}
		}

		public static GameSettingProperty Create(string name, int defaultValue, bool isPersistent)
		{
			int num = 2;
			GameSettingProperty gameSettingProperty = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((GameSettingProperty)(gameSettingProperty)).Type != (GameSettingPropertyType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					return gameSettingProperty;
				case 0:
				{
					object[] array = new object[2];
					array[ExprUtility.Multiply((-1691519837), (0))] = name;
					array[1] = ((GameSettingProperty)(gameSettingProperty)).Type;
					UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> There is already a property of name \"{0}\" registered, but it's type is {1}."), (array));
					return null;
				}
				default:
					gameSettingProperty = ((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).FindProperty((string)(name));
					num = ((!(GameSettingProperty)(gameSettingProperty) != (GameSettingProperty)(null)) ? 1 : 3);
					break;
				case 1:
					gameSettingProperty = new GameSettingProperty(name, defaultValue, isPersistent);
					((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).RegisterProperty((GameSettingProperty)(gameSettingProperty), (defaultValue));
					return gameSettingProperty;
				}
			}
		}

		public static GameSettingProperty Create(string name, string defaultValue, bool isPersistent)
		{
			int num = 2;
			GameSettingProperty gameSettingProperty = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((GameSettingProperty)(gameSettingProperty)).Type != (GameSettingPropertyType)2)
					{
						num = 3;
						break;
					}
					return gameSettingProperty;
				default:
					gameSettingProperty = ((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).FindProperty((string)(name));
					num = ((GameSettingProperty)(gameSettingProperty) != (GameSettingProperty)(null) ? 0 : 1);
					break;
				case 3:
				{
					object[] array = new object[2];
					array[0] = name;
					array[1] = ((GameSettingProperty)(gameSettingProperty)).Type;
					UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> There is already a property of name \"{0}\" registered, but it's type is {1}."), (array));
					return null;
				}
				case 1:
					gameSettingProperty = new GameSettingProperty(name, defaultValue, isPersistent);
					((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).RegisterProperty((GameSettingProperty)(gameSettingProperty), (defaultValue));
					return gameSettingProperty;
				}
			}
		}

		public static GameSettingProperty Create(string name, GameSettingPropertyType type, object defaultValue, bool isPersistent)
		{
			int num;
			switch (type)
			{
			case GameSettingPropertyType.Float:
				num = 2;
				goto IL_0008;
			case GameSettingPropertyType.Integer:
				num = 1;
				goto IL_0008;
			case GameSettingPropertyType.String:
				num = 0;
				goto IL_0008;
			default:
				{
					return null;
				}
				IL_0008:
				return num switch
				{
					0 => GameSettingProperty.Create((string)(name), (string)((string)defaultValue), ((isPersistent ? ((byte)1) : ((byte)0))) != 0), 
					1 => GameSettingProperty.Create((string)(name), ((int)defaultValue), ((isPersistent ? ((byte)1) : ((byte)0))) != 0), 
					_ => GameSettingProperty.Create((string)(name), ((float)defaultValue), ((isPersistent ? ((byte)1) : ((byte)0))) != 0), 
				};
			}
		}

		public static GameSettingProperty Find(string name)
		{
			return ((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).FindProperty((string)(name));
		}

		private GameSettingProperty(string name, float defaultValue, bool isPersistent)
		{
			m_Name = name;
			m_Value.FloatValue = defaultValue;
			m_Type = (GameSettingPropertyType)(0);
			m_IsPersistent = isPersistent;
		}

		private GameSettingProperty(string name, int defaultValue, bool isPersistent)
		{
			m_Name = name;
			m_Value.IntegerValue = defaultValue;
			m_Type = (GameSettingPropertyType)(1);
			m_IsPersistent = isPersistent;
		}

		private GameSettingProperty(string name, string defaultValue, bool isPersistent)
		{
			m_Name = name;
			m_Value.StringValue = defaultValue;
			m_Type = (GameSettingPropertyType)2;
			m_IsPersistent = isPersistent;
		}

		public void UnregisterSelf()
		{
			((GameSettingPropertyManager)(GameSettingPropertyManager.Singleton)).UnregisterProperty((string)(((GameSettingProperty)(this)).Name));
		}

		private void NotifyUpdate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (this.m_Updated != null)
					{
						break;
					}
					return;
				case 0:
					this.m_Updated(this);
					return;
				}
				num = 0;
			}
		}

		public override string ToString()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return m_Value.FloatValue.ToString();
				case 2:
					return m_Value.IntegerValue.ToString();
				case 3:
					return m_Value.StringValue;
				}
				switch (((GameSettingProperty)(this)).Type)
				{
				case GameSettingPropertyType.Float:
					num = 0;
					break;
				case GameSettingPropertyType.Integer:
					num = 2;
					break;
				case GameSettingPropertyType.String:
					num = 3;
					break;
				default:
					return "";
				}
			}
		}

		public override int GetHashCode()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					return m_Value.IntegerValue.GetHashCode();
				case 4:
					UnityEngine.Debug.LogError(("<b>[GameSettingProperty]</b> String value is null."));
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return m_Value.StringValue.GetHashCode();
				case 0:
					num = ((m_Value.StringValue != null) ? 2 : 4);
					continue;
				case 1:
					return m_Value.FloatValue.GetHashCode();
				case 6:
					return 0;
				}
				num = ((GameSettingProperty)(this)).Type switch
				{
					GameSettingPropertyType.Integer => 3, 
					GameSettingPropertyType.String => 0, 
					GameSettingPropertyType.Float => 1, 
					_ => 6, 
				};
			}
		}

		public static implicit operator float(GameSettingProperty property)
		{
			int num = 2;
			while (true)
			{
				float result;
				switch (num)
				{
				case 0:
					result = 1913848805;
					if (!string.IsNullOrEmpty(property.m_Value.StringValue))
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				case 1:
					return property.m_Value.FloatValue;
				case 3:
				{
					result = -1957450635;
					object[] array = new object[1];
					array[0] = property.m_Value.StringValue;
					UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> Can't convert string property \"{0}\" to float."), (array));
					goto IL_0081;
				}
				case 5:
					return property.m_Value.IntegerValue;
				case 4:
					{
						if (!float.TryParse(property.m_Value.StringValue, out result))
						{
							num = 3;
							continue;
						}
						goto IL_0081;
					}
					IL_0081:
					return result;
				}
				switch (((GameSettingProperty)(property)).Type)
				{
				case GameSettingPropertyType.Float:
					num = 1;
					break;
				case GameSettingPropertyType.Integer:
					num = 5;
					break;
				case GameSettingPropertyType.String:
					num = 0;
					break;
				default:
					return 1913848805;
				}
			}
		}

		public static implicit operator int(GameSettingProperty property)
		{
			int num = 6;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!int.TryParse(property.m_Value.StringValue, out result))
					{
						num = 0;
						break;
					}
					goto IL_0053;
				default:
					num = ((GameSettingProperty)(property)).Type switch
					{
						GameSettingPropertyType.Float => 2, 
						GameSettingPropertyType.Integer => 5, 
						GameSettingPropertyType.String => 3, 
						_ => 1, 
					};
					break;
				case 3:
					result = 0;
					if (!string.IsNullOrEmpty(property.m_Value.StringValue))
					{
						num = 4;
						break;
					}
					goto IL_0053;
				case 5:
					return property.m_Value.IntegerValue;
				case 2:
					return (int)property.m_Value.FloatValue;
				case 0:
				{
					object[] array = new object[1];
					array[0] = property.m_Value.StringValue;
					UnityEngine.Debug.LogErrorFormat((string)("<b>[GameSettingProperty]</b> Can't convert string property \"{0}\" to integer."), (array));
					goto IL_0053;
				}
				case 1:
					{
						return 0;
					}
					IL_0053:
					return result;
				}
			}
		}

		public static implicit operator string(GameSettingProperty property)
		{
			return property.ToString();
		}

		public static bool operator ==(GameSettingProperty prop1, GameSettingProperty prop2)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((GameSettingProperty)(prop1)).Type != ((GameSettingProperty)(prop2)).Type) ? 0 : 5);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(((GameSettingProperty)(prop1)).Value, ((GameSettingProperty)(prop2)).Value);
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
				if ((object)prop1 != prop2)
				{
					num = (((object)prop1 == null || (object)prop2 == null) ? 3 : 1);
				}
				else
				{
					num = 4;
				}
			}
		}

		public static bool operator !=(GameSettingProperty prop1, GameSettingProperty prop2)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((GameSettingProperty)(prop1)).Type != ((GameSettingProperty)(prop2)).Type) ? 5 : 1);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
					return (object.Equals(((GameSettingProperty)(prop1)).Value, ((GameSettingProperty)(prop2)).Value) ? 1 : 0) == 0;
				case 5:
					return (byte)(1) != 0;
				}
				if ((object)prop1 == prop2)
				{
					num = 3;
				}
				else
				{
					num = (((object)prop1 == null || (object)prop2 == null) ? 4 : 2);
				}
			}
		}

		public override bool Equals(object obj)
		{
			return (GameSettingProperty)(this) == (GameSettingProperty)(obj as GameSettingProperty);
		}
	}
}
