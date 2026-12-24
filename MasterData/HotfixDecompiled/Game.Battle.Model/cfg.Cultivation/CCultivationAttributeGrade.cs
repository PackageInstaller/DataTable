namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationAttributeGrade : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private EAttributeType __ID;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("GradeList")]
		[LubanName("GradeList")]
		private List<AttributeGrade> __GradeList;

		[fsSerializeAs("Color")]
		[LubanName("Color")]
		private string __Color;

		public const int __ID__ = 2001112390;

		public EAttributeType ID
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

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public List<AttributeGrade> GradeList
		{
			get
			{
				return __GradeList;
			}
			set
			{
				__GradeList = value;
			}
		}

		public string Color
		{
			get
			{
				return __Color;
			}
			set
			{
				__Color = value;
			}
		}

		public CCultivationAttributeGrade(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					AttributeGrade item = cfg.Cultivation.AttributeGrade.DeserializeAttributeGrade((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0026;
				}
				case 0:
					num = ((num3 < num2) ? 3 : 2);
					break;
				default:
					base..ctor();
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).ID = (cfg.Cultivation.EAttributeType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList = (List<cfg.Cultivation.AttributeGrade>)(new List<AttributeGrade>(num2));
					num3 = 0;
					goto IL_0026;
				case 2:
					{
						((cfg.Cultivation.CCultivationAttributeGrade)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= num3) ? 0 : 3);
					break;
				default:
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).ID = (cfg.Cultivation.EAttributeType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList = (List<cfg.Cultivation.AttributeGrade>)(new List<AttributeGrade>(num3));
					num2 = 0;
					goto IL_0024;
				case 3:
				{
					AttributeGrade item = cfg.Cultivation.AttributeGrade.DeserializeAttributeGrade((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0024;
				}
				case 0:
					{
						((cfg.Cultivation.CCultivationAttributeGrade)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0024:
					num = 2;
					break;
				}
			}
		}

		public static CCultivationAttributeGrade DeserializeCCultivationAttributeGrade(ByteBuf _buf)
		{
			return new CCultivationAttributeGrade(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1283836409), (-523749130));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AttributeGrade>.Enumerator enumerator = ((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList.GetEnumerator();
				try
				{
					AttributeGrade attributeGrade = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								AttributeGrade current = enumerator.Current;
								if (current == null)
								{
									attributeGrade = current;
									num = 1;
								}
								else
								{
									attributeGrade = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((cfg.Cultivation.AttributeGrade)(attributeGrade)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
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
				List<AttributeGrade>.Enumerator enumerator = ((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList.GetEnumerator();
				try
				{
					AttributeGrade attributeGrade = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.Cultivation.AttributeGrade)(attributeGrade)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
							{
								AttributeGrade current = enumerator.Current;
								if (current == null)
								{
									attributeGrade = current;
									num = 2;
								}
								else
								{
									attributeGrade = current;
									num = 1;
								}
								continue;
							}
							case 2:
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
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationAttributeGrade)(this)).ID.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Cultivation.CCultivationAttributeGrade)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",GradeList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.AttributeGrade>)(((cfg.Cultivation.CCultivationAttributeGrade)(this)).GradeList));
			array[6] = ",Color:";
			array[7] = ((cfg.Cultivation.CCultivationAttributeGrade)(this)).Color;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CCultivationAttributeGrade)(this)).Name.ToString();
		}
	}
}
