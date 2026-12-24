namespace YIUIBind
{
	[Serializable]
	public class UIDataValueVector2 : UIDataValueBase<Vector2>, IEquatable<UIDataValueVector2>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1030))
				{
					return WrappersManagerImpl.GetPatch(1030).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Vector2;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1031))
				{
					return WrappersManagerImpl.GetPatch(1031).__Gen_Wrap_237(this);
				}
				return typeof(Vector2);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(1029))
			{
				return WrappersManagerImpl.GetPatch(1029).__Gen_Wrap_229(this);
			}
			Vector2 value = GetValue();
			return $"X:{value.x} Y:{value.y}";
		}

		[IDTag(0)]
		public bool Equals(UIDataValueVector2 other)
		{
			if (WrappersManagerImpl.IsPatched(1032))
			{
				return WrappersManagerImpl.GetPatch(1032).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(Vector2 value)
		{
			if (WrappersManagerImpl.IsPatched(1033))
			{
				return WrappersManagerImpl.GetPatch(1033).__Gen_Wrap_246(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(1034))
			{
				return WrappersManagerImpl.GetPatch(1034).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (Vector2)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1035))
			{
				return WrappersManagerImpl.GetPatch(1035).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueVector2 lhs, UIDataValueVector2 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1036))
			{
				return WrappersManagerImpl.GetPatch(1036).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueVector2 lhs, UIDataValueVector2 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1037))
			{
				return WrappersManagerImpl.GetPatch(1037).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueVector2 lhs, UIDataValueVector2 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1038))
			{
				return WrappersManagerImpl.GetPatch(1038).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator <(UIDataValueVector2 lhs, UIDataValueVector2 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1039))
			{
				return WrappersManagerImpl.GetPatch(1039).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator >=(UIDataValueVector2 lhs, UIDataValueVector2 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1040))
			{
				return WrappersManagerImpl.GetPatch(1040).__Gen_Wrap_226(lhs, rhs);
			}
			return false;
		}

		public static bool operator <=(UIDataValueVector2 lhs, UIDataValueVector2 rhs)
		{
			if (WrappersManagerImpl.IsPatched(1041))
			{
				return WrappersManagerImpl.GetPatch(1041).__Gen_Wrap_226(lhs, rhs);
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
