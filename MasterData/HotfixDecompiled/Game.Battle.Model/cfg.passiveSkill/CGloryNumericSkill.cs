namespace cfg.passiveSkill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CGloryNumericSkill : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private cfg.ip_character.IPCharacterEnum __IPID;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("num")]
		[LubanName("num")]
		private List<NumGroup> __num;

		[fsSerializeAs("level")]
		[LubanName("level")]
		private cfg.passive.EPSkillLevel __level;

		public const int __ID__ = 1409737942;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IPID
		{
			get
			{
				return __IPID;
			}
			set
			{
				__IPID = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public List<NumGroup> Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public cfg.passive.EPSkillLevel Level
		{
			get
			{
				return __level;
			}
			set
			{
				__level = value;
			}
		}

		public CGloryNumericSkill(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num3 < num2) ? 3 : 0);
					break;
				case 3:
				{
					NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Num.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0125;
				}
				default:
					base..ctor();
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0125;
				case 0:
					{
						((cfg.passiveSkill.CGloryNumericSkill)(this)).Level = (cfg.passive.EPSkillLevel)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0125:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num3 < num2) ? 3 : 2);
					break;
				case 3:
				{
					NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Num.Add(item);
					num3 += 1;
					goto IL_0054;
				}
				default:
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CGloryNumericSkill)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0054;
				case 2:
					{
						((cfg.passiveSkill.CGloryNumericSkill)(this)).Level = (cfg.passive.EPSkillLevel)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0054:
					num = 0;
					break;
				}
			}
		}

		public static CGloryNumericSkill DeserializeCGloryNumericSkill(ByteBuf _buf)
		{
			return new CGloryNumericSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 1409737942;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<NumGroup>.Enumerator enumerator = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Num.GetEnumerator();
				try
				{
					NumGroup numGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 2;
								}
								else
								{
									numGroup = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((cfg.passiveSkill.NumGroup)(numGroup)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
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
				List<NumGroup>.Enumerator enumerator = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Num.GetEnumerator();
				try
				{
					NumGroup numGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((cfg.passiveSkill.NumGroup)(numGroup)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 1;
								}
								else
								{
									numGroup = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Id.ToString();
			array[2] = ",IPID:";
			array[3] = ((cfg.passiveSkill.CGloryNumericSkill)(this)).IPID.ToString();
			array[4] = ",Name:";
			array[5] = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Name;
			array[6] = ",Desc:";
			array[7] = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Desc;
			array[8] = ",Icon:";
			array[9] = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Icon;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Num:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.NumGroup>)(((cfg.passiveSkill.CGloryNumericSkill)(this)).Num));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Level:";
			array[13] = ((cfg.passiveSkill.CGloryNumericSkill)(this)).Level.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.CGloryNumericSkill)(this)).Name.ToString();
		}
	}
}
