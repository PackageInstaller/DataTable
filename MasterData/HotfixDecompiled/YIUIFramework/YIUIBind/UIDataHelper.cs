namespace YIUIBind
{
	public static class UIDataHelper
	{
		[IDTag(0)]
		public static UIDataValue GetNewDataValue(EUIBindDataType dataType)
		{
			if (WrappersManagerImpl.IsPatched(867))
			{
				return WrappersManagerImpl.GetPatch(867).__Gen_Wrap_230(dataType);
			}
			switch (dataType)
			{
			case EUIBindDataType.Bool:
				return new UIDataValueBool();
			case EUIBindDataType.String:
				return new UIDataValueString();
			case EUIBindDataType.Int:
				return new UIDataValueInt();
			case EUIBindDataType.Float:
				return new UIDataValueFloat();
			case EUIBindDataType.Vector3:
				return new UIDataValueVector3();
			case EUIBindDataType.List_Int:
				return new UIDataValueListInt();
			case EUIBindDataType.List_Long:
				return new UIDataValueListLong();
			case EUIBindDataType.Long:
				return new UIDataValueLong();
			case EUIBindDataType.Uint:
				return new UIDataValueUInt();
			case EUIBindDataType.Vector2:
				return new UIDataValueVector2();
			case EUIBindDataType.Color:
				return new UIDataValueColor();
			default:
				YIUIFramework.Logger.LogError($"没有实现这个类型 {dataType}");
				return new UIDataValueInt();
			}
		}

		[IDTag(1)]
		public static UIDataValue GetNewDataValue(UIDataValue dataValue)
		{
			if (WrappersManagerImpl.IsPatched(1055))
			{
				return WrappersManagerImpl.GetPatch(1055).__Gen_Wrap_228(dataValue);
			}
			return GetNewDataValue(dataValue.UIBindDataType);
		}

		private static UIDataValueBase<T> GetDataValueBase<T>(this UIDataValue self)
		{
			if (self is UIDataValueBase<T> result)
			{
				return result;
			}
			YIUIFramework.Logger.LogError($"获取值转型失败，当前类型是: {self.UIDataValueType} 不是：{typeof(T)}");
			return null;
		}

		public static T GetValue<T>(this UIData self)
		{
			return self.DataValue.GetValue<T>();
		}

		public static T GetValue<T>(this UIDataValue self)
		{
			UIDataValueBase<T> dataValueBase = self.GetDataValueBase<T>();
			if (dataValueBase == null)
			{
				return default;
			}
			return dataValueBase.GetValue();
		}

		public static T GetValue<T>(this UIData self, T defaultValue)
		{
			return self.DataValue.GetValue(defaultValue);
		}

		public static T GetValue<T>(this UIDataValue self, T defaultValue)
		{
			UIDataValueBase<T> dataValueBase = self.GetDataValueBase<T>();
			if (dataValueBase == null)
			{
				return defaultValue;
			}
			return dataValueBase.GetValue();
		}

		[IDTag(1)]
		public static string GetValueToString(this UIData self)
		{
			if (WrappersManagerImpl.IsPatched(1056))
			{
				return WrappersManagerImpl.GetPatch(1056).__Gen_Wrap_229(self);
			}
			return self.DataValue.GetValueToString();
		}

		[IDTag(0)]
		public static string GetValueToString(this UIDataValue self)
		{
			if (WrappersManagerImpl.IsPatched(1057))
			{
				return WrappersManagerImpl.GetPatch(1057).__Gen_Wrap_229(self);
			}
			return self.ToString();
		}

		[IDTag(1)]
		public static object GetValueObject(this UIData self)
		{
			if (WrappersManagerImpl.IsPatched(1058))
			{
				return WrappersManagerImpl.GetPatch(1058).__Gen_Wrap_248(self);
			}
			return self.DataValue.GetValueObject();
		}

		[IDTag(0)]
		public static object GetValueObject(this UIDataValue self)
		{
			if (WrappersManagerImpl.IsPatched(1059))
			{
				return WrappersManagerImpl.GetPatch(1059).__Gen_Wrap_248(self);
			}
			switch (self.UIBindDataType)
			{
			case EUIBindDataType.Bool:
				return self.GetValue<bool>();
			case EUIBindDataType.String:
				return self.GetValue<string>();
			case EUIBindDataType.Int:
				return self.GetValue<int>();
			case EUIBindDataType.Float:
				return self.GetValue<float>();
			case EUIBindDataType.Vector3:
				return self.GetValue<Vector3>();
			case EUIBindDataType.List_Int:
				return self.GetValue<List<int>>();
			case EUIBindDataType.List_Long:
				return self.GetValue<List<long>>();
			case EUIBindDataType.List_String:
				return self.GetValue<List<string>>();
			case EUIBindDataType.Long:
				return self.GetValue<long>();
			case EUIBindDataType.Uint:
				return self.GetValue<uint>();
			case EUIBindDataType.Ulong:
				return self.GetValue<ulong>();
			case EUIBindDataType.Double:
				return self.GetValue<double>();
			case EUIBindDataType.Vector2:
				return self.GetValue<Vector2>();
			case EUIBindDataType.Color:
				return self.GetValue<Color>();
			default:
				YIUIFramework.Logger.LogError($"此类型未实现 {self.UIBindDataType}");
				return "null";
			}
		}

		public static bool Set<T>(this UIData self, T value, bool force = false)
		{
			return self.DataValue.Set(value, force);
		}

		public static bool Set<T>(this UIDataValue self, T value, bool force = false)
		{
			UIDataValueBase<T> dataValueBase = self.GetDataValueBase<T>();
			if (dataValueBase == null)
			{
				return false;
			}
			dataValueBase.SetValue(value, force);
			return true;
		}

		public static bool SetValueFrom(this UIData self, UIDataValue dataValue)
		{
			if (WrappersManagerImpl.IsPatched(1060))
			{
				return WrappersManagerImpl.GetPatch(1060).__Gen_Wrap_226(self, dataValue);
			}
			return self.DataValue.SetValueFrom(dataValue);
		}

		public static bool SetValueFrom<T>(this UIData self, UIDataValue dataValue, bool force = false)
		{
			return self.DataValue.SetValueFrom<T>(dataValue, force);
		}

		public static bool SetValueFrom<T>(this UIDataValue self, UIDataValue dataValue, bool force = false)
		{
			UIDataValueBase<T> dataValueBase = self.GetDataValueBase<T>();
			if (dataValueBase == null)
			{
				return false;
			}
			dataValueBase.SetValueFrom(dataValue, force);
			return true;
		}

		public static void AddValueChangeAction(this UIData self, Action action)
		{
			if (WrappersManagerImpl.IsPatched(891))
			{
				WrappersManagerImpl.GetPatch(891).__Gen_Wrap_12(self, action);
			}
			else if (self.DataValue == null)
			{
				YIUIFramework.Logger.LogError(self.Name + " 这个数据没有值");
			}
			else
			{
				self.DataValue.AddValueChangeAction(action);
			}
		}

		public static void RemoveValueChangeAction(this UIData self, Action action)
		{
			if (WrappersManagerImpl.IsPatched(896))
			{
				WrappersManagerImpl.GetPatch(896).__Gen_Wrap_12(self, action);
			}
			else if (self.DataValue == null)
			{
				YIUIFramework.Logger.LogError(self.Name + " 这个数据没有值");
			}
			else
			{
				self.DataValue.RemoveValueChangeAction(action);
			}
		}

		public static void AddValueChangeAction<T>(this UIData self, Action<T, T> action) where T : struct
		{
			if (self.DataValue == null)
			{
				YIUIFramework.Logger.LogError(self.Name + " 这个数据没有值");
			}
			else if (self.DataValue is UIDataValueBase<T> uIDataValueBase)
			{
				uIDataValueBase.AddValueChangeAction(action);
			}
			else
			{
				YIUIFramework.Logger.LogError(self.Name + " 这个数据值类型不是 " + typeof(T).Name);
			}
		}

		public static void RemoveValueChangeAction<T>(this UIData self, Action<T, T> action) where T : struct
		{
			if (self.DataValue == null)
			{
				YIUIFramework.Logger.LogError(self.Name + " 这个数据没有值");
			}
			else if (self.DataValue is UIDataValueBase<T> uIDataValueBase)
			{
				uIDataValueBase.RemoveValueChangeAction(action);
			}
			else
			{
				YIUIFramework.Logger.LogError(self.Name + " 这个数据值类型不是 " + typeof(T).Name);
			}
		}
	}
}
