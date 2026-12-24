namespace cfg.character_postprocess_anim
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCollTable : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("CharacterEnum")]
		[LubanName("CharacterEnum")]
		private cfg.ip_character.IPCharacterEnum __CharacterEnum;

		[fsSerializeAs("BreastOffset")]
		[LubanName("BreastOffset")]
		private Vector __BreastOffset;

		[fsSerializeAs("BreastRadius")]
		[LubanName("BreastRadius")]
		private float __BreastRadius;

		[fsSerializeAs("WaistOffset")]
		[LubanName("WaistOffset")]
		private Vector __WaistOffset;

		[fsSerializeAs("WaistRadius")]
		[LubanName("WaistRadius")]
		private float __WaistRadius;

		[fsSerializeAs("SkirtOffset")]
		[LubanName("SkirtOffset")]
		private Vector __SkirtOffset;

		[fsSerializeAs("SkirtRadius")]
		[LubanName("SkirtRadius")]
		private float __SkirtRadius;

		public const int __ID__ = -430121802;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum CharacterEnum
		{
			get
			{
				return __CharacterEnum;
			}
			set
			{
				__CharacterEnum = value;
			}
		}

		public Vector BreastOffset
		{
			get
			{
				return __BreastOffset;
			}
			set
			{
				__BreastOffset = value;
			}
		}

		public float BreastRadius
		{
			get
			{
				return __BreastRadius;
			}
			set
			{
				__BreastRadius = value;
			}
		}

		public Vector WaistOffset
		{
			get
			{
				return __WaistOffset;
			}
			set
			{
				__WaistOffset = value;
			}
		}

		public float WaistRadius
		{
			get
			{
				return __WaistRadius;
			}
			set
			{
				__WaistRadius = value;
			}
		}

		public Vector SkirtOffset
		{
			get
			{
				return __SkirtOffset;
			}
			set
			{
				__SkirtOffset = value;
			}
		}

		public float SkirtRadius
		{
			get
			{
				return __SkirtRadius;
			}
			set
			{
				__SkirtRadius = value;
			}
		}

		public CCollTable(ByteBuf _buf)
		{
			((CCollTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCollTable)(this)).CharacterEnum = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CCollTable)(this)).BreastOffset = (Vector)(Vector.DeserializeVector((ByteBuf)(_buf)));
			((CCollTable)(this)).BreastRadius = (((ByteBuf)(_buf)).ReadFloat());
			((CCollTable)(this)).WaistOffset = (Vector)(Vector.DeserializeVector((ByteBuf)(_buf)));
			((CCollTable)(this)).WaistRadius = (((ByteBuf)(_buf)).ReadFloat());
			((CCollTable)(this)).SkirtOffset = (Vector)(Vector.DeserializeVector((ByteBuf)(_buf)));
			((CCollTable)(this)).SkirtRadius = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCollTable)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCollTable)(this)).CharacterEnum = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CCollTable)(this)).BreastOffset = (Vector)(Vector.DeserializeVector((ByteBuf)(_buf)));
			((CCollTable)(this)).BreastRadius = (((ByteBuf)(_buf)).ReadFloat());
			((CCollTable)(this)).WaistOffset = (Vector)(Vector.DeserializeVector((ByteBuf)(_buf)));
			((CCollTable)(this)).WaistRadius = (((ByteBuf)(_buf)).ReadFloat());
			((CCollTable)(this)).SkirtOffset = (Vector)(Vector.DeserializeVector((ByteBuf)(_buf)));
			((CCollTable)(this)).SkirtRadius = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static CCollTable DeserializeCCollTable(ByteBuf _buf)
		{
			return new CCollTable(_buf);
		}

		public override int GetTypeId()
		{
			return -430121802;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 4;
			Vector vector5 = default;
			Vector vector2 = default;
			Vector vector = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((Vector)(vector5)).Resolve((Dictionary<string, object>)(_tables));
					goto case 0;
				case 7:
					num = 2;
					break;
				case 2:
				{
					Vector vector4 = ((CCollTable)(this)).WaistOffset;
					if (vector4 == null)
					{
						vector5 = vector4;
						num = 0;
					}
					else
					{
						vector5 = vector4;
						num = 8;
					}
					break;
				}
				case 0:
					num = 3;
					break;
				default:
				{
					Vector vector6 = ((CCollTable)(this)).BreastOffset;
					if (vector6 == null)
					{
						vector2 = vector6;
						num = 7;
					}
					else
					{
						vector2 = vector6;
						num = 5;
					}
					break;
				}
				case 1:
					return;
				case 3:
				{
					Vector vector3 = ((CCollTable)(this)).SkirtOffset;
					if (vector3 == null)
					{
						vector = vector3;
						num = 1;
					}
					else
					{
						vector = vector3;
						num = 6;
					}
					break;
				}
				case 5:
					((Vector)(vector2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 7;
				case 6:
					((Vector)(vector)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			Vector vector3 = default;
			Vector vector = default;
			Vector vector5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Vector)(vector3)).TranslateText((Func<string, string, string>)(translator));
					goto case 6;
				case 2:
					return;
				case 6:
					num = 5;
					break;
				case 5:
				{
					Vector vector4 = ((CCollTable)(this)).SkirtOffset;
					if (vector4 == null)
					{
						vector = vector4;
						num = 2;
					}
					else
					{
						vector = vector4;
						num = 7;
					}
					break;
				}
				default:
				{
					Vector vector6 = ((CCollTable)(this)).BreastOffset;
					if (vector6 == null)
					{
						vector5 = vector6;
						num = 8;
					}
					else
					{
						vector5 = vector6;
						num = 3;
					}
					break;
				}
				case 3:
					((Vector)(vector5)).TranslateText((Func<string, string, string>)(translator));
					goto case 8;
				case 1:
				{
					Vector vector2 = ((CCollTable)(this)).WaistOffset;
					if (vector2 == null)
					{
						vector3 = vector2;
						num = 6;
					}
					else
					{
						vector3 = vector2;
						num = 4;
					}
					break;
				}
				case 8:
					num = 1;
					break;
				case 7:
					((Vector)(vector)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
			}
		}

		public override string ToString()
		{
			int num = 5;
			string[] array15 = default;
			string[] array14 = default;
			int num9 = default;
			string[] array12 = default;
			string[] array13 = default;
			int num7 = default;
			object obj4 = default;
			Vector vector4 = default;
			string[] array8 = default;
			string[] array7 = default;
			int num5 = default;
			Vector vector2 = default;
			string[] array17 = default;
			string[] array19 = default;
			int num11 = default;
			Vector vector5 = default;
			string[] array5 = default;
			string[] array6 = default;
			int num3 = default;
			object obj2 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array10;
				string[] array9;
				int num6;
				object obj3;
				string[] array20;
				string[] array21;
				int num12;
				object obj6;
				string[] array16;
				string[] array18;
				int num10;
				object obj5;
				switch (num)
				{
				case 6:
					array10 = array15;
					array9 = array14;
					num6 = num9;
					obj3 = null;
					goto IL_0271;
				case 0:
				{
					string[] array11 = array12;
					array13[num7] = (string)obj4;
					array11[6] = ",BreastRadius:";
					array11[7] = ((CCollTable)(this)).BreastRadius.ToString();
					array11[8] = ",WaistOffset:";
					int num8 = 9;
					Vector vector3 = ((CCollTable)(this)).WaistOffset;
					if (vector3 == null)
					{
						vector4 = vector3;
						num9 = num8;
						array14 = array11;
						array15 = array11;
						num = 6;
					}
					else
					{
						vector4 = vector3;
						num9 = num8;
						array14 = array11;
						array15 = array11;
						num = 8;
					}
					continue;
				}
				case 2:
					array20 = array8;
					array21 = array7;
					num12 = num5;
					obj6 = null;
					goto IL_02aa;
				case 7:
					array20 = array8;
					array21 = array7;
					num12 = num5;
					obj6 = vector2.ToString();
					goto IL_02aa;
				case 4:
					array16 = array17;
					array18 = array19;
					num10 = num11;
					obj5 = null;
					goto IL_0238;
				case 9:
					array16 = array17;
					array18 = array19;
					num10 = num11;
					obj5 = vector5.ToString();
					goto IL_0238;
				case 8:
					array10 = array15;
					array9 = array14;
					num6 = num9;
					obj3 = vector4.ToString();
					goto IL_0271;
				case 1:
				{
					string[] array4 = array5;
					array6[num3] = (string)obj2;
					array4[10] = ",WaistRadius:";
					array4[11] = ((CCollTable)(this)).WaistRadius.ToString();
					array4[ExprUtility.Xor((-2121671537), (-2121671549))] = ",SkirtOffset:";
					int num4 = 13;
					Vector vector = ((CCollTable)(this)).SkirtOffset;
					if (vector == null)
					{
						vector2 = vector;
						num5 = num4;
						array7 = array4;
						array8 = array4;
						num = 2;
					}
					else
					{
						vector2 = vector;
						num5 = num4;
						array7 = array4;
						array8 = array4;
						num = 7;
					}
					continue;
				}
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[ExprUtility.Add((1343776737), (-1343776723))] = ",SkirtRadius:";
						array[0x7FE0CA88 ^ 2145438343] = ((CCollTable)(this)).SkirtRadius.ToString();
						array[16] = ",}";
						return string.Concat(array);
					}
					IL_0271:
					obj2 = obj3;
					num3 = num6;
					array6 = array9;
					array5 = array10;
					num = 1;
					continue;
					IL_0238:
					obj4 = obj5;
					num7 = num10;
					array13 = array18;
					array12 = array16;
					num = 0;
					continue;
					IL_02aa:
					obj = obj6;
					num2 = num12;
					array3 = array21;
					array2 = array20;
					num = 3;
					continue;
				}
				string[] array22 = new string[17];
				array22[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
				array22[1] = ((CCollTable)(this)).ID.ToString();
				array22[2] = ",CharacterEnum:";
				array22[3] = ((CCollTable)(this)).CharacterEnum.ToString();
				array22[ExprUtility.Add((2018297415), (-2018297411))] = ",BreastOffset:";
				int num13 = 5;
				Vector vector6 = ((CCollTable)(this)).BreastOffset;
				if (vector6 == null)
				{
					vector5 = vector6;
					num11 = num13;
					array19 = array22;
					array17 = array22;
					num = 4;
				}
				else
				{
					vector5 = vector6;
					num11 = num13;
					array19 = array22;
					array17 = array22;
					num = 9;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
