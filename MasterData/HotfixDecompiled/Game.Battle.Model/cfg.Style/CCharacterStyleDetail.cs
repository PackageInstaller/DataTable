namespace cfg.Style
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterStyleDetail : BeanBase
	{
		[fsSerializeAs("configID")]
		[LubanName("configID")]
		private int __configID;

		[fsSerializeAs("StyleID")]
		[LubanName("StyleID")]
		private int __StyleID;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("recommend_icon")]
		[LubanName("recommend_icon")]
		private string __recommend_icon;

		[fsSerializeAs("resonance_icon")]
		[LubanName("resonance_icon")]
		private string __resonance_icon;

		[fsSerializeAs("UnlockLevel")]
		[LubanName("UnlockLevel")]
		private int __UnlockLevel;

		[fsSerializeAs("PSkillID")]
		[LubanName("PSkillID")]
		private int __PSkillID;

		[fsSerializeAs("PSkillLv")]
		[LubanName("PSkillLv")]
		private int __PSkillLv;

		[fsSerializeAs("SuperSkillID")]
		[LubanName("SuperSkillID")]
		private int __SuperSkillID;

		[fsSerializeAs("SuperSkillLv")]
		[LubanName("SuperSkillLv")]
		private int __SuperSkillLv;

		[fsSerializeAs("SkillCnt")]
		[LubanName("SkillCnt")]
		private int __SkillCnt;

		[fsSerializeAs("Correction")]
		[LubanName("Correction")]
		private List<NumericCorrection> __Correction;

		public const int __ID__ = -684516673;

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

		public int StyleID
		{
			get
			{
				return __StyleID;
			}
			set
			{
				__StyleID = value;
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

		public string RecommendIcon
		{
			get
			{
				return __recommend_icon;
			}
			set
			{
				__recommend_icon = value;
			}
		}

		public string ResonanceIcon
		{
			get
			{
				return __resonance_icon;
			}
			set
			{
				__resonance_icon = value;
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

		public int SuperSkillID
		{
			get
			{
				return __SuperSkillID;
			}
			set
			{
				__SuperSkillID = value;
			}
		}

		public int SuperSkillLv
		{
			get
			{
				return __SuperSkillLv;
			}
			set
			{
				__SuperSkillLv = value;
			}
		}

		public int SkillCnt
		{
			get
			{
				return __SkillCnt;
			}
			set
			{
				__SkillCnt = value;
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

		public CCharacterStyleDetail(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1523_default;
			__obf_state_1523_default:
				base..ctor();
				((CCharacterStyleDetail)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).RecommendIcon = (string)(((ByteBuf)(_buf)).ReadString());
				((CCharacterStyleDetail)(this)).ResonanceIcon = (string)(((ByteBuf)(_buf)).ReadString());
				((CCharacterStyleDetail)(this)).UnlockLevel = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).PSkillLv = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).SuperSkillID = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).SuperSkillLv = (((ByteBuf)(_buf)).ReadInt());
				((CCharacterStyleDetail)(this)).SkillCnt = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCharacterStyleDetail)(this)).Correction = (List<NumericCorrection>)(new List<NumericCorrection>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1523_0:
				if (num2 < num3)
				{
					goto __obf_state_1523_2;
				}
				return;
			__obf_state_1523_2:
				{
					NumericCorrection item = NumericCorrection.DeserializeNumericCorrection((ByteBuf)(_buf));
					((CCharacterStyleDetail)(this)).Correction.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1523_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1524_default;
			__obf_state_1524_2:
				{
					NumericCorrection item = NumericCorrection.DeserializeNumericCorrection((ByteBuf)(_buf));
					((CCharacterStyleDetail)(this)).Correction.Add(item);
					num3 += 1;
					goto IL_0057;
				}
			__obf_state_1524_0:
				if (num3 < num2)
				{
					goto __obf_state_1524_2;
				}
				return;
			__obf_state_1524_default:
				{
					((CCharacterStyleDetail)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).RecommendIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CCharacterStyleDetail)(this)).ResonanceIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((CCharacterStyleDetail)(this)).UnlockLevel = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).PSkillLv = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).SuperSkillID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).SuperSkillLv = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStyleDetail)(this)).SkillCnt = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterStyleDetail)(this)).Correction = (List<NumericCorrection>)(new List<NumericCorrection>(num2));
					num3 = 0;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_1524_0;


		}

		public static CCharacterStyleDetail DeserializeCCharacterStyleDetail(ByteBuf _buf)
		{
			return new CCharacterStyleDetail(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1678518489), (1106207063));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<NumericCorrection>.Enumerator enumerator = ((CCharacterStyleDetail)(this)).Correction.GetEnumerator();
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
							case 2:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((NumericCorrection)(numericCorrection)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								NumericCorrection current = enumerator.Current;
								if (current == null)
								{
									numericCorrection = current;
									num = 2;
								}
								else
								{
									numericCorrection = current;
									num = 0;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<NumericCorrection>.Enumerator enumerator = ((CCharacterStyleDetail)(this)).Correction.GetEnumerator();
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
			string[] array = new string[ExprUtility.Xor((1470916642), (1470916667))];
			array[0] = "{ ConfigID:";
			array[1] = ((CCharacterStyleDetail)(this)).ConfigID.ToString();
			array[2] = ",StyleID:";
			array[3] = ((CCharacterStyleDetail)(this)).StyleID.ToString();
			array[4] = ",Level:";
			array[5] = ((CCharacterStyleDetail)(this)).Level.ToString();
			array[6] = ",RecommendIcon:";
			array[7] = ((CCharacterStyleDetail)(this)).RecommendIcon;
			array[8] = ",ResonanceIcon:";
			array[9] = ((CCharacterStyleDetail)(this)).ResonanceIcon;
			array[ExprUtility.Add((-201418147), (201418157))] = ",UnlockLevel:";
			array[11] = ((CCharacterStyleDetail)(this)).UnlockLevel.ToString();
			array[12] = ",PSkillID:";
			array[13] = ((CCharacterStyleDetail)(this)).PSkillID.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",PSkillLv:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CCharacterStyleDetail)(this)).PSkillLv.ToString();
			array[16] = ",SuperSkillID:";
			array[17] = ((CCharacterStyleDetail)(this)).SuperSkillID.ToString();
			array[18] = ",SuperSkillLv:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((CCharacterStyleDetail)(this)).SuperSkillLv.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",SkillCnt:";
			array[21] = ((CCharacterStyleDetail)(this)).SkillCnt.ToString();
			array[22] = ",Correction:";
			array[23] = StringUtil.CollectionToString((IEnumerable<NumericCorrection>)(((CCharacterStyleDetail)(this)).Correction));
			array[24] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
