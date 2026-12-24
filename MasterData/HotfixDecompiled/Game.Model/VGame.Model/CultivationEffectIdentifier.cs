namespace VGame.Model
{
	public readonly struct CultivationEffectIdentifier : IComparable<CultivationEffectIdentifier>, IEquatable<CultivationEffectIdentifier>
	{
		private readonly CultivationEffectSource _source;

		private readonly int _categoryID;

		private readonly CultivationEffectData _effect;

		public cfg.ip_character.IPCharacterEnum Owner => _source.Owner;

		public CultivationEffectData Data => _effect;

		public CultivationEffectBase Effect => _effect.Effect;

		public CultivationEffectIdentifier(CultivationEffectSource source, int categoryID, CultivationEffectData effect)
		{
			_source = source;
			_categoryID = categoryID;
			_effect = effect;
		}

		public unsafe int CompareTo(CultivationEffectIdentifier other)
		{
						goto __obf_state_1186_default;
			__obf_state_1186_default:
				{
					int num2 = ((CultivationEffectSource*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _source)))->CompareTo((other._source));
					if (num2 == 0)
					{
						goto __obf_state_1186_2;
					}
					return num2;
				}
			__obf_state_1186_2:
				{
					int categoryID = _categoryID;
					int num2 = categoryID.CompareTo(other._categoryID);
					if (num2 == 0)
					{
						goto __obf_state_1186_1;
					}
					return num2;
				}
			__obf_state_1186_1:
				return _effect.GetHashCode().CompareTo(other._effect.GetHashCode());


		}

		public unsafe bool Equals(CultivationEffectIdentifier other)
		{
						goto __obf_state_1187_default;
			__obf_state_1187_2:
				if (_categoryID == other._categoryID)
				{
					goto __obf_state_1187_3;
				}
				goto IL_001e;
			__obf_state_1187_3:
				return object.Equals(_effect, other._effect);
			__obf_state_1187_default:
				if (((CultivationEffectSource*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _source)))->Equals((other._source)))
				{
					goto __obf_state_1187_2;
				}
				goto IL_001e;
			__obf_state_1187_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_001e:
				goto __obf_state_1187_1;


		}
	}
}
