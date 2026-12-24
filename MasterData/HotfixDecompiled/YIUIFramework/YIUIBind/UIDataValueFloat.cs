namespace YIUIBind
{
	[Serializable]
	public class UIDataValueFloat : UIDataValueBase<float>, IEquatable<UIDataValueFloat>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(931))
				{
					return WrappersManagerImpl.GetPatch(931).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.Float;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(932))
				{
					return WrappersManagerImpl.GetPatch(932).__Gen_Wrap_237(this);
				}
				return typeof(float);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(930))
			{
				return WrappersManagerImpl.GetPatch(930).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		[IDTag(0)]
		public bool Equals(UIDataValueFloat other)
		{
			if (WrappersManagerImpl.IsPatched(933))
			{
				return WrappersManagerImpl.GetPatch(933).__Gen_Wrap_226(this, other);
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
			return Math.Abs(GetValue() - other.GetValue()) < 0.0001f;
		}

		protected override bool EqualsValue(float value)
		{
			if (WrappersManagerImpl.IsPatched(934))
			{
				return WrappersManagerImpl.GetPatch(934).__Gen_Wrap_241(this, value);
			}
			return Math.Abs(GetValue() - value) < 0.0001f;
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(935))
			{
				return WrappersManagerImpl.GetPatch(935).__Gen_Wrap_226(this, obj);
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
			return Math.Abs(GetValue() - (float)obj) < 0.0001f;
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(936))
			{
				return WrappersManagerImpl.GetPatch(936).__Gen_Wrap_88(this);
			}
			return GetValue().GetHashCode();
		}

		public static bool operator ==(UIDataValueFloat lhs, UIDataValueFloat rhs)
		{
			if (WrappersManagerImpl.IsPatched(937))
			{
				return WrappersManagerImpl.GetPatch(937).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueFloat lhs, UIDataValueFloat rhs)
		{
			if (WrappersManagerImpl.IsPatched(938))
			{
				return WrappersManagerImpl.GetPatch(938).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueFloat lhs, UIDataValueFloat rhs)
		{
			if (WrappersManagerImpl.IsPatched(939))
			{
				return WrappersManagerImpl.GetPatch(939).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() > rhs.GetValue();
		}

		public static bool operator <(UIDataValueFloat lhs, UIDataValueFloat rhs)
		{
			if (WrappersManagerImpl.IsPatched(940))
			{
				return WrappersManagerImpl.GetPatch(940).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() < rhs.GetValue();
		}

		public static bool operator >=(UIDataValueFloat lhs, UIDataValueFloat rhs)
		{
			if (WrappersManagerImpl.IsPatched(941))
			{
				return WrappersManagerImpl.GetPatch(941).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue() >= rhs.GetValue();
		}

		public static bool operator <=(UIDataValueFloat lhs, UIDataValueFloat rhs)
		{
			if (WrappersManagerImpl.IsPatched(942))
			{
				return WrappersManagerImpl.GetPatch(942).__Gen_Wrap_226(lhs, rhs);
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
