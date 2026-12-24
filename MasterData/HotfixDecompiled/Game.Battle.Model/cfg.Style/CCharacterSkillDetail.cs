namespace cfg.Style
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterSkillDetail : BeanBase
	{
		[fsSerializeAs("configID")]
		[LubanName("configID")]
		private int __configID;

		[fsSerializeAs("SkillID")]
		[LubanName("SkillID")]
		private int __SkillID;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("UnlockLevel")]
		[LubanName("UnlockLevel")]
		private int __UnlockLevel;

		[fsSerializeAs("PSkillID")]
		[LubanName("PSkillID")]
		private int __PSkillID;

		[fsSerializeAs("PSkillLv")]
		[LubanName("PSkillLv")]
		private int __PSkillLv;

		[fsSerializeAs("Correction")]
		[LubanName("Correction")]
		private List<NumericCorrection> __Correction;

		public const int __ID__ = 1856163679;

		public int ConfigID
		{
			get
			{
				return __configID;
			}
			set
			{
				__configID = value;
			}
		}

		public int SkillID
		{
			get
			{
				return __SkillID;
			}
			set
			{
				__SkillID = value;
			}
		}

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
			}
		}

		public int UnlockLevel
		{
			get
			{
				return __UnlockLevel;
			}
			set
			{
				__UnlockLevel = value;
			}
		}

		public int PSkillID
		{
			get
			{
				return __PSkillID;
			}
			set
			{
				__PSkillID = value;
			}
		}

		public int PSkillLv
		{
			get
			{
				return __PSkillLv;
			}
			set
			{
				__PSkillLv = value;
			}
		}

		public List<NumericCorrection> Correction
		{
			get
			{
				return __Correction;
			}
			set
			{
				__Correction = value;
			}
		}

		public CCharacterSkillDetail(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1521_default;
			__obf_state_1521_0:
				{
					NumericCorrection item = NumericCorrection.DeserializeNumericCorrection((ByteBuf)(_buf));
					((CCharacterSkillDetail)(this)).Correction.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0058;
				}
			__obf_state_1521_1:
				if (num3 < num2)
				{
					goto __obf_state_1521_0;
				}
				return;
			__obf_state_1521_default:
				{
					base..ctor();
					((CCharacterSkillDetail)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).UnlockLevel = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).PSkillLv = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterSkillDetail)(this)).Correction = (List<NumericCorrection>)(new List<NumericCorrection>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_1521_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1522_default;
			__obf_state_1522_2:
				{
					NumericCorrection item = NumericCorrection.DeserializeNumericCorrection((ByteBuf)(_buf));
					((CCharacterSkillDetail)(this)).Correction.Add(item);
					num3 += 1;
					goto IL_004f;
				}
			__obf_state_1522_0:
				if (num3 < num2)
				{
					goto __obf_state_1522_2;
				}
				return;
			__obf_state_1522_default:
				{
					((CCharacterSkillDetail)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).UnlockLevel = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterSkillDetail)(this)).PSkillLv = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterSkillDetail)(this)).Correction = (List<NumericCorrection>)(new List<NumericCorrection>(num2));
					num3 = 0;
					goto IL_004f;
				}
			IL_004f:
				goto __obf_state_1522_0;


		}

		public static CCharacterSkillDetail DeserializeCCharacterSkillDetail(ByteBuf _buf)
		{
			return new CCharacterSkillDetail(_buf);
		}

		public override int GetTypeId()
		{
			return 1856163679;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<NumericCorrection>.Enumerator enumerator = ((CCharacterSkillDetail)(this)).Correction.GetEnumerator();
				try
				{
					NumericCorrection numericCorrection = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								break;
							default:
							{
								NumericCorrection current = enumerator.Current;
								if (current == null)
								{
									numericCorrection = current;
									num = 0;
								}
								else
								{
									numericCorrection = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((NumericCorrection)(numericCorrection)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<NumericCorrection>.Enumerator enumerator = ((CCharacterSkillDetail)(this)).Correction.GetEnumerator();
				try
				{
					NumericCorrection numericCorrection = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 2:
								((NumericCorrection)(numericCorrection)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								NumericCorrection current = enumerator.Current;
								if (current == null)
								{
									numericCorrection = current;
									num = 0;
								}
								else
								{
									numericCorrection = current;
									num = 2;
								}
								continue;
							}
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ConfigID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CCharacterSkillDetail)(this)).ConfigID.ToString();
			array[2] = ",SkillID:";
			array[3] = ((CCharacterSkillDetail)(this)).SkillID.ToString();
			array[4] = ",Level:";
			array[5] = ((CCharacterSkillDetail)(this)).Level.ToString();
			array[6] = ",UnlockLevel:";
			array[7] = ((CCharacterSkillDetail)(this)).UnlockLevel.ToString();
			array[8] = ",PSkillID:";
			array[9] = ((CCharacterSkillDetail)(this)).PSkillID.ToString();
			array[10] = ",PSkillLv:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CCharacterSkillDetail)(this)).PSkillLv.ToString();
			array[12] = ",Correction:";
			array[13] = StringUtil.CollectionToString((IEnumerable<NumericCorrection>)(((CCharacterSkillDetail)(this)).Correction));
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
