namespace YIUIBind
{
	[Serializable]
	public class UIDataValueListInt : UIDataValueBase<List<int>>, IEquatable<UIDataValueListInt>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(957))
				{
					return WrappersManagerImpl.GetPatch(957).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.List_Int;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(958))
				{
					return WrappersManagerImpl.GetPatch(958).__Gen_Wrap_237(this);
				}
				return typeof(List<int>);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(956))
			{
				return WrappersManagerImpl.GetPatch(956).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		public UIDataValueListInt()
		{
			if (GetValue() == null)
			{
				SetValue(new List<int>());
			}
		}

		protected override void SetValueFrom(List<int> value)
		{
			if (WrappersManagerImpl.IsPatched(959))
			{
				WrappersManagerImpl.GetPatch(959).__Gen_Wrap_12(this, value);
				return;
			}
			if (GetValue() == null)
			{
				base.SetValueFrom(value);
				return;
			}
			GetValue().Clear();
			GetValue().AddRange(value);
		}

		private bool EqualsList(List<int> value)
		{
			if (WrappersManagerImpl.IsPatched(960))
			{
				return WrappersManagerImpl.GetPatch(960).__Gen_Wrap_226(this, value);
			}
			List<int> value2 = value;
			if (GetValue()?.Count != value2.Count)
			{
				return false;
			}
			return !GetValue().Where((int t, int i) => t != value2[i]).Any();
		}

		[IDTag(0)]
		public bool Equals(UIDataValueListInt other)
		{
			if (WrappersManagerImpl.IsPatched(963))
			{
				return WrappersManagerImpl.GetPatch(963).__Gen_Wrap_226(this, other);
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
			return EqualsList(other.GetValue());
		}

		protected override bool EqualsValue(List<int> value)
		{
			if (WrappersManagerImpl.IsPatched(964))
			{
				return WrappersManagerImpl.GetPatch(964).__Gen_Wrap_226(this, value);
			}
			return EqualsList(value);
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(965))
			{
				return WrappersManagerImpl.GetPatch(965).__Gen_Wrap_226(this, obj);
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
			List<int> value = (List<int>)obj;
			return EqualsList(value);
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(966))
			{
				return WrappersManagerImpl.GetPatch(966).__Gen_Wrap_88(this);
			}
			return GetValue()?.GetHashCode() ?? 0;
		}

		public static bool operator ==(UIDataValueListInt lhs, UIDataValueListInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(967))
			{
				return WrappersManagerImpl.GetPatch(967).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueListInt lhs, UIDataValueListInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(968))
			{
				return WrappersManagerImpl.GetPatch(968).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueListInt lhs, UIDataValueListInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(969))
			{
				return WrappersManagerImpl.GetPatch(969).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count > rhs.GetValue().Count;
		}

		public static bool operator <(UIDataValueListInt lhs, UIDataValueListInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(970))
			{
				return WrappersManagerImpl.GetPatch(970).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count < rhs.GetValue().Count;
		}

		public static bool operator >=(UIDataValueListInt lhs, UIDataValueListInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(971))
			{
				return WrappersManagerImpl.GetPatch(971).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count >= rhs.GetValue().Count;
		}

		public static bool operator <=(UIDataValueListInt lhs, UIDataValueListInt rhs)
		{
			if (WrappersManagerImpl.IsPatched(972))
			{
				return WrappersManagerImpl.GetPatch(972).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count <= rhs.GetValue().Count;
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
