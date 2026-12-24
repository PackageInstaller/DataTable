namespace YIUIBind
{
	[Serializable]
	public class UIDataValueString : UIDataValueBase<string>, IEquatable<UIDataValueString>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1004))
				{
					return WrappersManagerImpl.GetPatch(1004).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.String;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1005))
				{
					return WrappersManagerImpl.GetPatch(1005).__Gen_Wrap_237(this);
				}
				return typeof(string);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(1003))
			{
				return WrappersManagerImpl.GetPatch(1003).__Gen_Wrap_229(this);
			}
			return GetValue() ?? "";
		}

		[IDTag(0)]
		public bool Equals(UIDataValueString other)
		{
			if (WrappersManagerImpl.IsPatched(1006))
			{
				return WrappersManagerImpl.GetPatch(1006).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(string value)
		{
			if (WrappersManagerImpl.IsPatched(1007))
			{
				return WrappersManagerImpl.GetPatch(1007).__Gen_Wrap_226(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1008))
			{
				return WrappersManagerImpl.GetPatch(1008).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (string)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1009))
			{
				return WrappersManagerImpl.GetPatch(1009).__Gen_Wrap_88(this);
			}
			return GetValue()?.GetHashCode() ?? 0;
		}

		public static bool operator ==(UIDataValueString lhs, UIDataValueString rhs)
		{
			if (WrappersManagerImpl.IsPatched(1010))
			{
				return WrappersManagerImpl.GetPatch(1010).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueString lhs, UIDataValueString rhs)
		{
			if (WrappersManagerImpl.IsPatched(1011))
			{
				return WrappersManagerImpl.GetPatch(1011).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueString lhs, UIDataValueString rhs)
		{
			if (WrappersManagerImpl.IsPatched(1012))
			{
				return WrappersManagerImpl.GetPatch(1012).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator <(UIDataValueString lhs, UIDataValueString rhs)
		{
			if (WrappersManagerImpl.IsPatched(1013))
			{
				return WrappersManagerImpl.GetPatch(1013).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator >=(UIDataValueString lhs, UIDataValueString rhs)
		{
			if (WrappersManagerImpl.IsPatched(1014))
			{
				return WrappersManagerImpl.GetPatch(1014).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator <=(UIDataValueString lhs, UIDataValueString rhs)
		{
			if (WrappersManagerImpl.IsPatched(1015))
			{
				return WrappersManagerImpl.GetPatch(1015).__Gen_Wrap_226(lhs, rhs);
			}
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
