namespace cfg.buff
{
	[Serializable]
	public sealed class BuffGraph : BeanBase
	{
		[HideInInspector]
		[fsSerializeAs("graph_id")]
		[LubanName("graph_id")]
		private int __graph_id;

		[ExcelCellLength(3)]
		[fsSerializeAs("args")]
		[LubanName("args")]
		private List<cfg.common.BParam> __args;

		public const int __ID__ = 995652800;

		public int GraphId
		{
			get
			{
				return __graph_id;
			}
			set
			{
				__graph_id = value;
			}
		}

		public List<cfg.common.BParam> Args
		{
			get
			{
				return __args;
			}
			set
			{
				__args = value;
			}
		}

		public BuffGraph(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1696_default;
			__obf_state_1696_1:
				{
					cfg.common.BParam item = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					((cfg.buff.BuffGraph)(this)).Args.Add(item);
					num2 += 1;
					goto IL_00af;
				}
			__obf_state_1696_default:
				base..ctor();
				((cfg.buff.BuffGraph)(this)).GraphId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.buff.BuffGraph)(this)).Args = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(num3));
				num2 = 0;
				goto IL_00af;
			__obf_state_1696_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1696_1;
				}
			IL_00af:
				goto __obf_state_1696_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1697_default;
			__obf_state_1697_1:
				{
					cfg.common.BParam item = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					((cfg.buff.BuffGraph)(this)).Args.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a7;
				}
			__obf_state_1697_default:
				((cfg.buff.BuffGraph)(this)).GraphId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.buff.BuffGraph)(this)).Args = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(num3));
				num2 = 0;
				goto IL_00a7;
			__obf_state_1697_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1697_1;
				}
			IL_00a7:
				goto __obf_state_1697_0;


		}

		public static BuffGraph DeserializeBuffGraph(ByteBuf _buf)
		{
			return new BuffGraph(_buf);
		}

		public override int GetTypeId()
		{
			return 995652800;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.common.BParam>.Enumerator enumerator = ((cfg.buff.BuffGraph)(this)).Args.GetEnumerator();
				try
				{
					cfg.common.BParam bParam = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((cfg.common.BParam)(bParam)).Resolve((Dictionary<string, object>)(_tables));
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
							default:
							{
								cfg.common.BParam current = enumerator.Current;
								if (current == null)
								{
									bParam = current;
									num = 1;
								}
								else
								{
									bParam = current;
									num = 3;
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
				List<cfg.common.BParam>.Enumerator enumerator = ((cfg.buff.BuffGraph)(this)).Args.GetEnumerator();
				try
				{
					cfg.common.BParam bParam = default;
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
								num = 0;
								continue;
							case 3:
								((cfg.common.BParam)(bParam)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								cfg.common.BParam current = enumerator.Current;
								if (current == null)
								{
									bParam = current;
									num = 1;
								}
								else
								{
									bParam = current;
									num = 3;
								}
								continue;
							}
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ GraphId:";
			array[1] = ((cfg.buff.BuffGraph)(this)).GraphId.ToString();
			array[2] = ",Args:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.common.BParam>)(((cfg.buff.BuffGraph)(this)).Args));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
