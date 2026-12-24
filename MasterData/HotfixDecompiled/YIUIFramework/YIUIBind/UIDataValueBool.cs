namespace YIUIBind
{
	[Serializable]
	public class UIDataValueBool : UIDataValueBase<bool>, IEquatable<UIDataValueBool>
	{
		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(904))
				{
					return WrappersManagerImpl.GetPatch(904).__Gen_Wrap_237(this);
				}
				return typeof(bool);
			}
		}

		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(905))
				{
					return WrappersManagerImpl.GetPatch(905).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Bool;
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(903))
			{
				return WrappersManagerImpl.GetPatch(903).__Gen_Wrap_229(this);
			}
			if (!GetValue())
			{
				return "False";
			}
			return "True";
		}

		[IDTag(0)]
		public bool Equals(UIDataValueBool other)
		{
			if (WrappersManagerImpl.IsPatched(906))
			{
				return WrappersManagerImpl.GetPatch(906).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(bool value)
		{
			if (WrappersManagerImpl.IsPatched(907))
			{
				return WrappersManagerImpl.GetPatch(907).__Gen_Wrap_239(this, value);
			}
			return GetValue() == value;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(908))
			{
				return WrappersManagerImpl.GetPatch(908).__Gen_Wrap_226(this, obj);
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
			return GetValue() == (bool)obj;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(910))
			{
				return WrappersManagerImpl.GetPatch(910).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueBool lhs, UIDataValueBool rhs)
		{
			if (WrappersManagerImpl.IsPatched(911))
			{
				return WrappersManagerImpl.GetPatch(911).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueBool lhs, UIDataValueBool rhs)
		{
			if (WrappersManagerImpl.IsPatched(912))
			{
				return WrappersManagerImpl.GetPatch(912).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueBool lhs, UIDataValueBool rhs)
		{
			if (WrappersManagerImpl.IsPatched(913))
			{
				return WrappersManagerImpl.GetPatch(913).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError("注意你正在对比2个bool的 大小 >");
			return false;
		}

		public static bool operator <(UIDataValueBool lhs, UIDataValueBool rhs)
		{
			if (WrappersManagerImpl.IsPatched(914))
			{
				return WrappersManagerImpl.GetPatch(914).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError("注意你正在对比2个bool的 大小 <");
			return false;
		}

		public static bool operator >=(UIDataValueBool lhs, UIDataValueBool rhs)
		{
			if (WrappersManagerImpl.IsPatched(915))
			{
				return WrappersManagerImpl.GetPatch(915).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError("注意你正在对比2个bool的 大小 >=");
			return false;
		}

		public static bool operator <=(UIDataValueBool lhs, UIDataValueBool rhs)
		{
			if (WrappersManagerImpl.IsPatched(916))
			{
				return WrappersManagerImpl.GetPatch(916).__Gen_Wrap_226(lhs, rhs);
			}
			YIUIFramework.Logger.LogError("注意你正在对比2个bool的 大小 <=");
			return false;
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
