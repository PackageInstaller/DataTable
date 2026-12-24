namespace YIUIBind
{
	[Serializable]
	public class UIDataValueListLong : UIDataValueBase<List<long>>, IEquatable<UIDataValueListLong>
	{
		public override EUIBindDataType UIBindDataType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(974))
				{
					return WrappersManagerImpl.GetPatch(974).__Gen_Wrap_238(this);
				}
				return EUIBindDataType.List_Long;
			}
		}

		public override Type UIDataValueType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(975))
				{
					return WrappersManagerImpl.GetPatch(975).__Gen_Wrap_237(this);
				}
				return typeof(List<long>);
			}
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(973))
			{
				return WrappersManagerImpl.GetPatch(973).__Gen_Wrap_229(this);
			}
			return GetValue().ToString();
		}

		public UIDataValueListLong()
		{
			if (GetValue() == null)
			{
				SetValue(new List<long>());
			}
		}

		protected override void SetValueFrom(List<long> value)
		{
			if (WrappersManagerImpl.IsPatched(976))
			{
				WrappersManagerImpl.GetPatch(976).__Gen_Wrap_12(this, value);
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

		private bool EqualsList(List<long> value)
		{
			if (WrappersManagerImpl.IsPatched(977))
			{
				return WrappersManagerImpl.GetPatch(977).__Gen_Wrap_226(this, value);
			}
			List<long> value2 = value;
			if (GetValue()?.Count != value2.Count)
			{
				return false;
			}
			return !GetValue().Where((long t, int i) => t != value2[i]).Any();
		}

		[IDTag(0)]
		public bool Equals(UIDataValueListLong other)
		{
			if (WrappersManagerImpl.IsPatched(980))
			{
				return WrappersManagerImpl.GetPatch(980).__Gen_Wrap_226(this, other);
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

		protected override bool EqualsValue(List<long> value)
		{
			if (WrappersManagerImpl.IsPatched(981))
			{
				return WrappersManagerImpl.GetPatch(981).__Gen_Wrap_226(this, value);
			}
			return EqualsList(value);
		}

		[IDTag(1)]
		public override bool Equals(object obj)
		{
			if (WrappersManagerImpl.IsPatched(982))
			{
				return WrappersManagerImpl.GetPatch(982).__Gen_Wrap_226(this, obj);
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
			List<long> value = (List<long>)obj;
			return EqualsList(value);
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(983))
			{
				return WrappersManagerImpl.GetPatch(983).__Gen_Wrap_88(this);
			}
			return GetValue()?.GetHashCode() ?? 0;
		}

		public static bool operator ==(UIDataValueListLong lhs, UIDataValueListLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(984))
			{
				return WrappersManagerImpl.GetPatch(984).__Gen_Wrap_226(lhs, rhs);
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

		public static bool operator !=(UIDataValueListLong lhs, UIDataValueListLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(985))
			{
				return WrappersManagerImpl.GetPatch(985).__Gen_Wrap_226(lhs, rhs);
			}
			return !(lhs == rhs);
		}

		public static bool operator >(UIDataValueListLong lhs, UIDataValueListLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(986))
			{
				return WrappersManagerImpl.GetPatch(986).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count > rhs.GetValue().Count;
		}

		public static bool operator <(UIDataValueListLong lhs, UIDataValueListLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(987))
			{
				return WrappersManagerImpl.GetPatch(987).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count < rhs.GetValue().Count;
		}

		public static bool operator >=(UIDataValueListLong lhs, UIDataValueListLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(988))
			{
				return WrappersManagerImpl.GetPatch(988).__Gen_Wrap_226(lhs, rhs);
			}
			return lhs.GetValue().Count >= rhs.GetValue().Count;
		}

		public static bool operator <=(UIDataValueListLong lhs, UIDataValueListLong rhs)
		{
			if (WrappersManagerImpl.IsPatched(989))
			{
				return WrappersManagerImpl.GetPatch(989).__Gen_Wrap_226(lhs, rhs);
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
