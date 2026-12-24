namespace cfg.MyIdol
{
	[Serializable]
	[Name("主播标签数量标签池", 0)]
	public sealed class StreamerTagNumProb : BeanBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		[fsSerializeAs("TagProb")]
		[LubanName("TagProb")]
		private List<TagProb> __TagProb;

		public const int __ID__ = 1828373816;

		public int Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public List<TagProb> TagProb
		{
			get
			{
				return __TagProb;
			}
			set
			{
				__TagProb = value;
			}
		}

		public StreamerTagNumProb(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					((cfg.MyIdol.StreamerTagNumProb)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb = (List<cfg.MyIdol.TagProb>)(new List<TagProb>(num3));
					num2 = 0;
					break;
				case 2:
				{
					TagProb item = cfg.MyIdol.TagProb.DeserializeTagProb((ByteBuf)(_buf));
					((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1608_default;
			__obf_state_1608_default:
				((cfg.MyIdol.StreamerTagNumProb)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb = (List<cfg.MyIdol.TagProb>)(new List<TagProb>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1608_2:
				{
					TagProb item = cfg.MyIdol.TagProb.DeserializeTagProb((ByteBuf)(_buf));
					((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1608_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1608_2;
				}
			IL_001a:
				goto __obf_state_1608_1;


		}

		public static StreamerTagNumProb DeserializeStreamerTagNumProb(ByteBuf _buf)
		{
			return new StreamerTagNumProb(_buf);
		}

		public override int GetTypeId()
		{
			return 1828373816;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<TagProb>.Enumerator enumerator = ((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb.GetEnumerator();
				try
				{
					TagProb tagProb = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
							{
								TagProb current = enumerator.Current;
								if (current == null)
								{
									tagProb = current;
									num = 1;
								}
								else
								{
									tagProb = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.MyIdol.TagProb)(tagProb)).Resolve((Dictionary<string, object>)(_tables));
								break;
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
				List<TagProb>.Enumerator enumerator = ((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb.GetEnumerator();
				try
				{
					TagProb tagProb = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								TagProb current = enumerator.Current;
								if (current == null)
								{
									tagProb = current;
									num = 1;
								}
								else
								{
									tagProb = current;
									num = 0;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								((cfg.MyIdol.TagProb)(tagProb)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Num:";
			array[1] = ((cfg.MyIdol.StreamerTagNumProb)(this)).Num.ToString();
			array[2] = ",TagProb:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.MyIdol.TagProb>)(((cfg.MyIdol.StreamerTagNumProb)(this)).TagProb));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
