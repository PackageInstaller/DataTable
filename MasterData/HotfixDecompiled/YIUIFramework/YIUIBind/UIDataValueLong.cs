namespace YIUIBind
{
	[Serializable]
	public class UIDataValueLong : UIDataValueBase<long>, IEquatable<UIDataValueLong>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(991))
				{
					return WrappersManagerImpl.GetPatch(991).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Long;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(992))
				{
					return WrappersManagerImpl.GetPatch(992).__Gen_Wrap_237(this);
				}
				return typeof(long);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(990))
			{
				return WrappersManagerImpl.GetPatch(990).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		[IDTag(0)]
		public bool Equals(UIDataValueLong other)
		{
			if (WrappersManagerImpl.IsPatched(993))
			{
				return WrappersManagerImpl.GetPatch(993).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(long value)
		{
			if (WrappersManagerImpl.IsPatched(994))
			{
				return WrappersManagerImpl.GetPatch(994).__Gen_Wrap_244(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(995))
			{
				return WrappersManagerImpl.GetPatch(995).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (long)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(996))
			{
				return WrappersManagerImpl.GetPatch(996).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueLong lhs, UIDataValueLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(997))
			{
				return WrappersManagerImpl.GetPatch(997).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueLong lhs, UIDataValueLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(998))
			{
				return WrappersManagerImpl.GetPatch(998).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueLong lhs, UIDataValueLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(999))
			{
				return WrappersManagerImpl.GetPatch(999).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() > rhs.GetValue();
		}

		public static bool operator <(UIDataValueLong lhs, UIDataValueLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(1000))
			{
				return WrappersManagerImpl.GetPatch(1000).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() < rhs.GetValue();
		}

		public static bool operator >=(UIDataValueLong lhs, UIDataValueLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(1001))
			{
				return WrappersManagerImpl.GetPatch(1001).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() >= rhs.GetValue();
		}

		public static bool operator <=(UIDataValueLong lhs, UIDataValueLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(1002))
			{
				return WrappersManagerImpl.GetPatch(1002).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() <= rhs.GetValue();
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
