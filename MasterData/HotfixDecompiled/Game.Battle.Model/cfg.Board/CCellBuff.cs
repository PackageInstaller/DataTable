namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCellBuff : BeanBase
	{
		[fsSerializeAs("CellBuffType")]
		[LubanName("CellBuffType")]
		private ECellBuff __CellBuffType;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("cellSkillText")]
		[LubanName("cellSkillText")]
		private string __cellSkillText;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("bAddFeature")]
		[LubanName("bAddFeature")]
		private bool __bAddFeature;

		[fsSerializeAs("buffCellAction")]
		[LubanName("buffCellAction")]
		private List<cfg.script.CActionTask> __buffCellAction;

		public const int __ID__ = -1878044400;

		public ECellBuff CellBuffType
		{
			get
			{
				return __CellBuffType;
			}
			set
			{
				__CellBuffType = value;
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

		public string CellSkillText
		{
			get
			{
				return __cellSkillText;
			}
			set
			{
				__cellSkillText = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public bool BAddFeature
		{
			get
			{
				return __bAddFeature;
			}
			set
			{
				__bAddFeature = value;
			}
		}

		public List<cfg.script.CActionTask> BuffCellAction
		{
			get
			{
				return __buffCellAction;
			}
			set
			{
				__buffCellAction = value;
			}
		}

		public CCellBuff(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1951_default;
			__obf_state_1951_1:
				{
					cfg.script.CActionTask item = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((cfg.Board.CCellBuff)(this)).BuffCellAction.Add(item);
					num3 += 1;
					goto IL_004f;
				}
			__obf_state_1951_0:
				if (num3 < num2)
				{
					goto __obf_state_1951_1;
				}
				return;
			__obf_state_1951_default:
				{
					base..ctor();
					((cfg.Board.CCellBuff)(this)).CellBuffType = (cfg.Board.ECellBuff)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CCellBuff)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CCellBuff)(this)).CellSkillText = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CCellBuff)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CCellBuff)(this)).BAddFeature = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CCellBuff)(this)).BuffCellAction = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num2));
					num3 = 0;
					goto IL_004f;
				}
			IL_004f:
				goto __obf_state_1951_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.Board.CCellBuff)(this)).CellBuffType = (cfg.Board.ECellBuff)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CCellBuff)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CCellBuff)(this)).CellSkillText = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CCellBuff)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CCellBuff)(this)).BAddFeature = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CCellBuff)(this)).BuffCellAction = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num3));
					num2 = 0;
					break;
				case 2:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					cfg.script.CActionTask item = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((cfg.Board.CCellBuff)(this)).BuffCellAction.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 2;
			}
		}

		public static CCellBuff DeserializeCCellBuff(ByteBuf _buf)
		{
			return new CCellBuff(_buf);
		}

		public override int GetTypeId()
		{
			return -1878044400;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CActionTask>.Enumerator enumerator = ((cfg.Board.CCellBuff)(this)).BuffCellAction.GetEnumerator();
				try
				{
					cfg.script.CActionTask cActionTask = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.script.CActionTask)(cActionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 2:
								break;
							default:
							{
								cfg.script.CActionTask current = enumerator.Current;
								if (current == null)
								{
									cActionTask = current;
									num = 2;
								}
								else
								{
									cActionTask = current;
									num = 1;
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
				List<cfg.script.CActionTask>.Enumerator enumerator = ((cfg.Board.CCellBuff)(this)).BuffCellAction.GetEnumerator();
				try
				{
					cfg.script.CActionTask cActionTask = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
								break;
							case 2:
								((cfg.script.CActionTask)(cActionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								cfg.script.CActionTask current = enumerator.Current;
								if (current == null)
								{
									cActionTask = current;
									num = 1;
								}
								else
								{
									cActionTask = current;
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
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CellBuffType:";
			array[1] = ((cfg.Board.CCellBuff)(this)).CellBuffType.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Board.CCellBuff)(this)).Name;
			array[4] = ",CellSkillText:";
			array[5] = ((cfg.Board.CCellBuff)(this)).CellSkillText;
			array[6] = ",Icon:";
			array[7] = ((cfg.Board.CCellBuff)(this)).Icon;
			array[8] = ",BAddFeature:";
			array[9] = ((cfg.Board.CCellBuff)(this)).BAddFeature.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",BuffCellAction:";
			array[11] = StringUtil.CollectionToString((IEnumerable<cfg.script.CActionTask>)(((cfg.Board.CCellBuff)(this)).BuffCellAction));
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CCellBuff)(this)).Name.ToString();
		}
	}
}
