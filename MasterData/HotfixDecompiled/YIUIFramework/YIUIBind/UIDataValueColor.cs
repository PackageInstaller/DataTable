namespace YIUIBind
{
	[Serializable]
	public class UIDataValueColor : UIDataValueBase<Color>, IEquatable<UIDataValueColor>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(918))
				{
					return WrappersManagerImpl.GetPatch(918).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Color;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(919))
				{
					return WrappersManagerImpl.GetPatch(919).__Gen_Wrap_237(this);
				}
				return typeof(Color);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(917))
			{
				return WrappersManagerImpl.GetPatch(917).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		public UIDataValueColor()
		{
			SetValue(Color.white);
		}

		[IDTag(0)]
		public bool Equals(UIDataValueColor other)
		{
			if (WrappersManagerImpl.IsPatched(920))
			{
				return WrappersManagerImpl.GetPatch(920).__Gen_Wrap_226(this, other);
			}
			if ((object)other == null)
			{
				return false;
			}
			if ((object)this == other)
			{
				return true;
			}
			if (GetType() != other.GetType())
			{
				return false;
			}
			return GetValue() == other.GetValue();
		}

		protected override bool EqualsValue(Color value)
		{
			if (WrappersManagerImpl.IsPatched(921))
			{
				return WrappersManagerImpl.GetPatch(921).__Gen_Wrap_240(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(922))
			{
				return WrappersManagerImpl.GetPatch(922).__Gen_Wrap_226(this, obj);
			}
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != UIDataValueType)
			{
				return false;
			}
			return GetValue() == (Color)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(923))
			{
				return WrappersManagerImpl.GetPatch(923).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueColor lhs, UIDataValueColor rhs)
		{
			if (WrappersManagerImpl.IsPatched(924))
			{
				return WrappersManagerImpl.GetPatch(924).__Gen_Wrap_226(lhs, rhs);
			}
			if ((object)lhs == null)
			{
				if ((object)rhs == null)
				{
					return true;
				}
				return false;
			}
			return lhs.Equals(rhs);
		}

		public static bool operator !=(UIDataValueColor lhs, UIDataValueColor rhs)
		{
			if (WrappersManagerImpl.IsPatched(925))
			{
				return WrappersManagerImpl.GetPatch(925).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueColor lhs, UIDataValueColor rhs)
		{
			if (WrappersManagerImpl.IsPatched(926))
			{
				return WrappersManagerImpl.GetPatch(926).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError($"请不要比较这个类型 {EUIBindDataType.Color}");
			return false;
		}

		public static bool operator <(UIDataValueColor lhs, UIDataValueColor rhs)
		{
			if (WrappersManagerImpl.IsPatched(927))
			{
				return WrappersManagerImpl.GetPatch(927).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError($"请不要比较这个类型 {EUIBindDataType.Color}");
			return false;
		}

		public static bool operator >=(UIDataValueColor lhs, UIDataValueColor rhs)
		{
			if (WrappersManagerImpl.IsPatched(928))
			{
				return WrappersManagerImpl.GetPatch(928).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError($"请不要比较这个类型 {EUIBindDataType.Color}");
			return false;
		}

		public static bool operator <=(UIDataValueColor lhs, UIDataValueColor rhs)
		{
			if (WrappersManagerImpl.IsPatched(929))
			{
				return WrappersManagerImpl.GetPatch(929).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError($"请不要比较这个类型 {EUIBindDataType.Color}");
			return false;
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}

		public EUIBindDataType <>iFixBaseProxy_get_UIBindDataType()
		{
			return base.UIBindDataType;
		}

		public Type <>iFixBaseProxy_get_UIDataValueType()
		{
			return base.UIDataValueType;
		}

		public bool <>iFixBaseProxy_Equals(object P0)
		{
			return base.Equals(P0);
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
