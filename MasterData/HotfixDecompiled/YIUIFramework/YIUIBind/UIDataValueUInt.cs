namespace YIUIBind
{
	[Serializable]
	public class UIDataValueUInt : UIDataValueBase<uint>, IEquatable<UIDataValueUInt>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1017))
				{
					return WrappersManagerImpl.GetPatch(1017).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Uint;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1018))
				{
					return WrappersManagerImpl.GetPatch(1018).__Gen_Wrap_237(this);
				}
				return typeof(uint);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(1016))
			{
				return WrappersManagerImpl.GetPatch(1016).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		[IDTag(0)]
		public bool Equals(UIDataValueUInt other)
		{
			if (WrappersManagerImpl.IsPatched(1019))
			{
				return WrappersManagerImpl.GetPatch(1019).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(uint value)
		{
			if (WrappersManagerImpl.IsPatched(1020))
			{
				return WrappersManagerImpl.GetPatch(1020).__Gen_Wrap_245(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1021))
			{
				return WrappersManagerImpl.GetPatch(1021).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (uint)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1022))
			{
				return WrappersManagerImpl.GetPatch(1022).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueUInt lhs, UIDataValueUInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(1023))
			{
				return WrappersManagerImpl.GetPatch(1023).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueUInt lhs, UIDataValueUInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(1024))
			{
				return WrappersManagerImpl.GetPatch(1024).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueUInt lhs, UIDataValueUInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(1025))
			{
				return WrappersManagerImpl.GetPatch(1025).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() > rhs.GetValue();
		}

		public static bool operator <(UIDataValueUInt lhs, UIDataValueUInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(1026))
			{
				return WrappersManagerImpl.GetPatch(1026).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() < rhs.GetValue();
		}

		public static bool operator >=(UIDataValueUInt lhs, UIDataValueUInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(1027))
			{
				return WrappersManagerImpl.GetPatch(1027).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() >= rhs.GetValue();
		}

		public static bool operator <=(UIDataValueUInt lhs, UIDataValueUInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(1028))
			{
				return WrappersManagerImpl.GetPatch(1028).__Gen_Wrap_226(lhs, rhs);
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
