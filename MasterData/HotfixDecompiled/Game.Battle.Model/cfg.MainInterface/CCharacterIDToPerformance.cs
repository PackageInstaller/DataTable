namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterIDToPerformance : BeanBase
	{
		[fsSerializeAs("character_id")]
		[LubanName("character_id")]
		private int __character_id;

		[fsSerializeAs("ip")]
		[LubanName("ip")]
		private cfg.ip_character.IPCharacterEnum __ip;

		[fsSerializeAs("periods")]
		[LubanName("periods")]
		private List<CPeriodPerformance> __periods;

		public const int __ID__ = 761442662;

		public int CharacterId
		{
			get
			{
				return __character_id;
			}
			set
			{
				__character_id = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum Ip
		{
			get
			{
				return __ip;
			}
			set
			{
				__ip = value;
			}
		}

		public List<CPeriodPerformance> Periods
		{
			get
			{
				return __periods;
			}
			set
			{
				__periods = value;
			}
		}

		public CCharacterIDToPerformance(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					CPeriodPerformance item = CPeriodPerformance.DeserializeCPeriodPerformance((ByteBuf)(_buf));
					((CCharacterIDToPerformance)(this)).Periods.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					((CCharacterIDToPerformance)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterIDToPerformance)(this)).Ip = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterIDToPerformance)(this)).Periods = (List<CPeriodPerformance>)(new List<CPeriodPerformance>(num2));
					num3 = 0;
					break;
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CPeriodPerformance item = CPeriodPerformance.DeserializeCPeriodPerformance((ByteBuf)(_buf));
					((CCharacterIDToPerformance)(this)).Periods.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					((CCharacterIDToPerformance)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterIDToPerformance)(this)).Ip = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterIDToPerformance)(this)).Periods = (List<CPeriodPerformance>)(new List<CPeriodPerformance>(num3));
					num2 = 0;
					break;
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public static CCharacterIDToPerformance DeserializeCCharacterIDToPerformance(ByteBuf _buf)
		{
			return new CCharacterIDToPerformance(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1912254489), (1553465727));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPeriodPerformance>.Enumerator enumerator = ((CCharacterIDToPerformance)(this)).Periods.GetEnumerator();
				try
				{
					CPeriodPerformance cPeriodPerformance = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CPeriodPerformance current = enumerator.Current;
								if (current == null)
								{
									cPeriodPerformance = current;
									num = 1;
								}
								else
								{
									cPeriodPerformance = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((CPeriodPerformance)(cPeriodPerformance)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 1:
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
				List<CPeriodPerformance>.Enumerator enumerator = ((CCharacterIDToPerformance)(this)).Periods.GetEnumerator();
				try
				{
					CPeriodPerformance cPeriodPerformance = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								((CPeriodPerformance)(cPeriodPerformance)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								CPeriodPerformance current = enumerator.Current;
								if (current == null)
								{
									cPeriodPerformance = current;
									num = 2;
								}
								else
								{
									cPeriodPerformance = current;
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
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

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharacterId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CCharacterIDToPerformance)(this)).CharacterId.ToString();
			array[2] = ",Ip:";
			array[3] = ((CCharacterIDToPerformance)(this)).Ip.ToString();
			array[4] = ",Periods:";
			array[5] = StringUtil.CollectionToString((IEnumerable<CPeriodPerformance>)(((CCharacterIDToPerformance)(this)).Periods));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
