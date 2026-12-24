namespace YIUIBind
{
	[Serializable]
	public class UIDataValueInt : UIDataValueBase<int>, IEquatable<UIDataValueInt>
	{
		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(944))
				{
					return WrappersManagerImpl.GetPatch(944).__Gen_Wrap_237(this);
				}
				return typeof(int);
			}
		}

		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(945))
				{
					return WrappersManagerImpl.GetPatch(945).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Int;
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(943))
			{
				return WrappersManagerImpl.GetPatch(943).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		[IDTag(0)]
		public bool Equals(UIDataValueInt other)
		{
			if (WrappersManagerImpl.IsPatched(946))
			{
				return WrappersManagerImpl.GetPatch(946).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(int value)
		{
			if (WrappersManagerImpl.IsPatched(947))
			{
				return WrappersManagerImpl.GetPatch(947).__Gen_Wrap_223(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(948))
			{
				return WrappersManagerImpl.GetPatch(948).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (int)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(949))
			{
				return WrappersManagerImpl.GetPatch(949).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueInt lhs, UIDataValueInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(950))
			{
				return WrappersManagerImpl.GetPatch(950).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueInt lhs, UIDataValueInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(951))
			{
				return WrappersManagerImpl.GetPatch(951).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueInt lhs, UIDataValueInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(952))
			{
				return WrappersManagerImpl.GetPatch(952).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() > rhs.GetValue();
		}

		public static bool operator <(UIDataValueInt lhs, UIDataValueInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(953))
			{
				return WrappersManagerImpl.GetPatch(953).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() < rhs.GetValue();
		}

		public static bool operator >=(UIDataValueInt lhs, UIDataValueInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(954))
			{
				return WrappersManagerImpl.GetPatch(954).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() >= rhs.GetValue();
		}

		public static bool operator <=(UIDataValueInt lhs, UIDataValueInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(955))
			{
				return WrappersManagerImpl.GetPatch(955).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() <= rhs.GetValue();
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}

		public Type <>iFixBaseProxy_get_UIDataValueType()
		{
			return base.UIDataValueType;
		}

		public EUIBindDataType <>iFixBaseProxy_get_UIBindDataType()
		{
			return base.UIBindDataType;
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
