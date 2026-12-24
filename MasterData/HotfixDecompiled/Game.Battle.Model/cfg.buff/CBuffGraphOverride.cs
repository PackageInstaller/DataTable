namespace cfg.buff
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBuffGraphOverride : BeanBase
	{
		[fsSerializeAs("character_id")]
		[LubanName("character_id")]
		private int __character_id;

		[fsSerializeAs("graph_overrides")]
		[LubanName("graph_overrides")]
		private List<COneBuffGraphOverride> __graph_overrides;

		public const int __ID__ = -2062647009;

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

		public cfg.unit.CUnit CharacterId_Ref { get; private set; }

		public List<COneBuffGraphOverride> GraphOverrides
		{
			get
			{
				return __graph_overrides;
			}
			set
			{
				__graph_overrides = value;
			}
		}

		public CBuffGraphOverride(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1698_default;
			__obf_state_1698_2:
				{
					COneBuffGraphOverride item = COneBuffGraphOverride.DeserializeCOneBuffGraphOverride((ByteBuf)(_buf));
					((CBuffGraphOverride)(this)).GraphOverrides.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0050;
				}
			__obf_state_1698_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1698_2;
			__obf_state_1698_default:
				{
					base..ctor();
					((CBuffGraphOverride)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBuffGraphOverride)(this)).GraphOverrides = (List<COneBuffGraphOverride>)(new List<COneBuffGraphOverride>(num2));
					num3 = 0;
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_1698_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1699_default;
			__obf_state_1699_2:
				{
					COneBuffGraphOverride item = COneBuffGraphOverride.DeserializeCOneBuffGraphOverride((ByteBuf)(_buf));
					((CBuffGraphOverride)(this)).GraphOverrides.Add(item);
					num3 += 1;
					goto IL_004f;
				}
			__obf_state_1699_0:
				if (num3 < num2)
				{
					goto __obf_state_1699_2;
				}
				return;
			__obf_state_1699_default:
				{
					((CBuffGraphOverride)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBuffGraphOverride)(this)).GraphOverrides = (List<COneBuffGraphOverride>)(new List<COneBuffGraphOverride>(num2));
					num3 = 0;
					goto IL_004f;
				}
			IL_004f:
				goto __obf_state_1699_0;


		}

		public static CBuffGraphOverride DeserializeCBuffGraphOverride(ByteBuf _buf)
		{
			return new CBuffGraphOverride(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-2140154055), (-555711721));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((CBuffGraphOverride)(this)).CharacterId_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CBuffGraphOverride)(this)).CharacterId)));
				List<COneBuffGraphOverride>.Enumerator enumerator = ((CBuffGraphOverride)(this)).GraphOverrides.GetEnumerator();
				try
				{
					COneBuffGraphOverride cOneBuffGraphOverride = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								((COneBuffGraphOverride)(cOneBuffGraphOverride)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								COneBuffGraphOverride current = enumerator.Current;
								if (current == null)
								{
									cOneBuffGraphOverride = current;
									num = 0;
								}
								else
								{
									cOneBuffGraphOverride = current;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<COneBuffGraphOverride>.Enumerator enumerator = ((CBuffGraphOverride)(this)).GraphOverrides.GetEnumerator();
				try
				{
					COneBuffGraphOverride cOneBuffGraphOverride = default;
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
								num = 1;
								continue;
							case 2:
								break;
							default:
							{
								COneBuffGraphOverride current = enumerator.Current;
								if (current == null)
								{
									cOneBuffGraphOverride = current;
									num = 2;
								}
								else
								{
									cOneBuffGraphOverride = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((COneBuffGraphOverride)(cOneBuffGraphOverride)).TranslateText((Func<string, string, string>)(translator));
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
			array[0] = "{ CharacterId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBuffGraphOverride)(this)).CharacterId.ToString();
			array[2] = ",GraphOverrides:";
			array[3] = StringUtil.CollectionToString((IEnumerable<COneBuffGraphOverride>)(((CBuffGraphOverride)(this)).GraphOverrides));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
