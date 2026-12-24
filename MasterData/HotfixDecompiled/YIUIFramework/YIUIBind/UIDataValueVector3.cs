namespace YIUIBind
{
	[Serializable]
	public class UIDataValueVector3 : UIDataValueBase<Vector3>, IEquatable<UIDataValueVector3>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1043))
				{
					return WrappersManagerImpl.GetPatch(1043).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Vector3;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1044))
				{
					return WrappersManagerImpl.GetPatch(1044).__Gen_Wrap_237(this);
				}
				return typeof(Vector3);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(1042))
			{
				return WrappersManagerImpl.GetPatch(1042).__Gen_Wrap_229(this);
			}
			Vector3 value = GetValue();
			return $"X:{value.x} Y:{value.y} Z:{value.z}";
		}

		[IDTag(0)]
		public bool Equals(UIDataValueVector3 other)
		{
			if (WrappersManagerImpl.IsPatched(1045))
			{
				return WrappersManagerImpl.GetPatch(1045).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(Vector3 value)
		{
			if (WrappersManagerImpl.IsPatched(1046))
			{
				return WrappersManagerImpl.GetPatch(1046).__Gen_Wrap_247(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1047))
			{
				return WrappersManagerImpl.GetPatch(1047).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (Vector3)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1048))
			{
				return WrappersManagerImpl.GetPatch(1048).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueVector3 lhs, UIDataValueVector3 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1049))
			{
				return WrappersManagerImpl.GetPatch(1049).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueVector3 lhs, UIDataValueVector3 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1050))
			{
				return WrappersManagerImpl.GetPatch(1050).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueVector3 lhs, UIDataValueVector3 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1051))
			{
				return WrappersManagerImpl.GetPatch(1051).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator <(UIDataValueVector3 lhs, UIDataValueVector3 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1052))
			{
				return WrappersManagerImpl.GetPatch(1052).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator >=(UIDataValueVector3 lhs, UIDataValueVector3 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1053))
			{
				return WrappersManagerImpl.GetPatch(1053).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator <=(UIDataValueVector3 lhs, UIDataValueVector3 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1054))
			{
				return WrappersManagerImpl.GetPatch(1054).__Gen_Wrap_226(lhs, rhs);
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
