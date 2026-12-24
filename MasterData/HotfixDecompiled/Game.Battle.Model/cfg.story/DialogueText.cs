namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class DialogueText : BeanBase
	{
		[fsSerializeAs("GroupID")]
		[LubanName("GroupID")]
		private int __GroupID;

		[fsSerializeAs("Speaker")]
		[LubanName("Speaker")]
		private cfg.ip_character.IPCharacterEnum __Speaker;

		[fsSerializeAs("UI")]
		[LubanName("UI")]
		private cfg.dialogue.UIType __UI;

		[fsSerializeAs("UIViewParameter")]
		[LubanName("UIViewParameter")]
		private List<string> __UIViewParameter;

		[fsSerializeAs("SpeakerPosition")]
		[LubanName("SpeakerPosition")]
		private cfg.dialogue.SpeakerPosition __SpeakerPosition;

		[fsSerializeAs("SpeakerName")]
		[LubanName("SpeakerName")]
		private string __SpeakerName;

		[fsSerializeAs("UIParameter")]
		[LubanName("UIParameter")]
		private string __UIParameter;

		[fsSerializeAs("Dialogue")]
		[LubanName("Dialogue")]
		private string __Dialogue;

		[fsSerializeAs("WwiseID")]
		[LubanName("WwiseID")]
		private string __WwiseID;

		[fsSerializeAs("Choices")]
		[LubanName("Choices")]
		private List<CDialogueChoice> __Choices;

		[fsSerializeAs("ChoicesConditions")]
		[LubanName("ChoicesConditions")]
		private List<CDialogueChoiceCondition> __ChoicesConditions;

		[fsSerializeAs("Time")]
		[LubanName("Time")]
		private int __Time;

		[fsSerializeAs("Memo")]
		[LubanName("Memo")]
		private string __Memo;

		public const int __ID__ = -1540922466;

		public int GroupID
		{
			get
			{
				return __GroupID;
			}
			set
			{
				__GroupID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum Speaker
		{
			get
			{
				return __Speaker;
			}
			set
			{
				__Speaker = value;
			}
		}

		public cfg.dialogue.UIType UI
		{
			get
			{
				return __UI;
			}
			set
			{
				__UI = value;
			}
		}

		public List<string> UIViewParameter
		{
			get
			{
				return __UIViewParameter;
			}
			set
			{
				__UIViewParameter = value;
			}
		}

		public cfg.dialogue.SpeakerPosition SpeakerPosition
		{
			get
			{
				return __SpeakerPosition;
			}
			set
			{
				__SpeakerPosition = value;
			}
		}

		public string SpeakerName
		{
			get
			{
				return __SpeakerName;
			}
			set
			{
				__SpeakerName = value;
			}
		}

		public string UIParameter
		{
			get
			{
				return __UIParameter;
			}
			set
			{
				__UIParameter = value;
			}
		}

		public string Dialogue
		{
			get
			{
				return __Dialogue;
			}
			set
			{
				__Dialogue = value;
			}
		}

		public string WwiseID
		{
			get
			{
				return __WwiseID;
			}
			set
			{
				__WwiseID = value;
			}
		}

		public List<CDialogueChoice> Choices
		{
			get
			{
				return __Choices;
			}
			set
			{
				__Choices = value;
			}
		}

		public List<CDialogueChoiceCondition> ChoicesConditions
		{
			get
			{
				return __ChoicesConditions;
			}
			set
			{
				__ChoicesConditions = value;
			}
		}

		public int Time
		{
			get
			{
				return __Time;
			}
			set
			{
				__Time = value;
			}
		}

		public string Memo
		{
			get
			{
				return __Memo;
			}
			set
			{
				__Memo = value;
			}
		}

		public DialogueText(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			int num7 = default;
			int num5 = default;
			int num2 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((DialogueText)(this)).SpeakerPosition = (cfg.dialogue.SpeakerPosition)(((ByteBuf)(_buf)).ReadInt());
					((DialogueText)(this)).SpeakerName = (string)(((ByteBuf)(_buf)).ReadString());
					((DialogueText)(this)).UIParameter = (string)(((ByteBuf)(_buf)).ReadString());
					((DialogueText)(this)).Dialogue = (string)(((ByteBuf)(_buf)).ReadString());
					((DialogueText)(this)).WwiseID = (string)(((ByteBuf)(_buf)).ReadString());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueText)(this)).Choices = (List<CDialogueChoice>)(new List<CDialogueChoice>(num4));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a6;
				case 8:
				{
					string item3 = ((ByteBuf)(_buf)).ReadString();
					((DialogueText)(this)).UIViewParameter.Add(item3);
					num7 = ExprUtility.Add((num7), (1));
					goto IL_00fa;
				}
				case 9:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueText)(this)).ChoicesConditions = (List<CDialogueChoiceCondition>)(new List<CDialogueChoiceCondition>(num5));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016c;
				case 7:
					num = ((num2 >= num5) ? 4 : 0);
					break;
				case 5:
					num = ((num7 < num6) ? 8 : 6);
					break;
				case 2:
				{
					CDialogueChoice item2 = CDialogueChoice.DeserializeCDialogueChoice((ByteBuf)(_buf));
					((DialogueText)(this)).Choices.Add(item2);
					num3 += 1;
					goto IL_02a6;
				}
				default:
					base..ctor();
					((DialogueText)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
					((DialogueText)(this)).Speaker = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((DialogueText)(this)).UI = (cfg.dialogue.UIType)(((ByteBuf)(_buf)).ReadInt());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueText)(this)).UIViewParameter = (List<string>)(new List<string>(num6));
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fa;
				case 3:
					num = ((num3 >= num4) ? 9 : 2);
					break;
				case 0:
				{
					CDialogueChoiceCondition item = CDialogueChoiceCondition.DeserializeCDialogueChoiceCondition((ByteBuf)(_buf));
					((DialogueText)(this)).ChoicesConditions.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_016c;
				}
				case 4:
					{
						((DialogueText)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
						((DialogueText)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_016c:
					num = 7;
					break;
					IL_00fa:
					num = 5;
					break;
					IL_02a6:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((DialogueText)(this)).SpeakerPosition = (cfg.dialogue.SpeakerPosition)(((ByteBuf)(_buf)).ReadInt());
					((DialogueText)(this)).SpeakerName = (string)(((ByteBuf)(_buf)).ReadString());
					((DialogueText)(this)).UIParameter = (string)(((ByteBuf)(_buf)).ReadString());
					((DialogueText)(this)).Dialogue = (string)(((ByteBuf)(_buf)).ReadString());
					((DialogueText)(this)).WwiseID = (string)(((ByteBuf)(_buf)).ReadString());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueText)(this)).Choices = (List<CDialogueChoice>)(new List<CDialogueChoice>(num4));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02a9;
				case 9:
				{
					CDialogueChoice item3 = CDialogueChoice.DeserializeCDialogueChoice((ByteBuf)(_buf));
					((DialogueText)(this)).Choices.Add(item3);
					num3 += 1;
					goto IL_02a9;
				}
				case 7:
					num = ((num2 >= num5) ? 6 : 0);
					break;
				case 3:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueText)(this)).ChoicesConditions = (List<CDialogueChoiceCondition>)(new List<CDialogueChoiceCondition>(num5));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003b;
				default:
					((DialogueText)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
					((DialogueText)(this)).Speaker = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((DialogueText)(this)).UI = (cfg.dialogue.UIType)(((ByteBuf)(_buf)).ReadInt());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueText)(this)).UIViewParameter = (List<string>)(new List<string>(num7));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029d;
				case 5:
					num = ((num6 < num7) ? 8 : 2);
					break;
				case 8:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((DialogueText)(this)).UIViewParameter.Add(item2);
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_029d;
				}
				case 4:
					num = ((num3 >= num4) ? 3 : 9);
					break;
				case 0:
				{
					CDialogueChoiceCondition item = CDialogueChoiceCondition.DeserializeCDialogueChoiceCondition((ByteBuf)(_buf));
					((DialogueText)(this)).ChoicesConditions.Add(item);
					num2 += 1;
					goto IL_003b;
				}
				case 6:
					{
						((DialogueText)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
						((DialogueText)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_02a9:
					num = 4;
					break;
					IL_029d:
					num = 5;
					break;
					IL_003b:
					num = 7;
					break;
				}
			}
		}

		public static DialogueText DeserializeDialogueText(ByteBuf _buf)
		{
			return new DialogueText(_buf);
		}

		public override int GetTypeId()
		{
			return -1540922466;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDialogueChoice>.Enumerator enumerator = ((DialogueText)(this)).Choices.GetEnumerator();
				try
				{
					CDialogueChoice cDialogueChoice = default;
					while (true)
					{
						IL_004b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							case 0:
								((CDialogueChoice)(cDialogueChoice)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CDialogueChoice current = enumerator.Current;
								if (current == null)
								{
									cDialogueChoice = current;
									num = 1;
								}
								else
								{
									cDialogueChoice = current;
									num = 0;
								}
								continue;
							}
							}
							goto IL_004b;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				switch (0)
				{
				default:
				{
					List<CDialogueChoiceCondition>.Enumerator enumerator2 = ((DialogueText)(this)).ChoicesConditions.GetEnumerator();
					try
					{
						CDialogueChoiceCondition cDialogueChoiceCondition = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									((CDialogueChoiceCondition)(cDialogueChoiceCondition)).Resolve((Dictionary<string, object>)(_tables));
									break;
								default:
								{
									CDialogueChoiceCondition current2 = enumerator2.Current;
									if (current2 == null)
									{
										cDialogueChoiceCondition = current2;
										num = 2;
									}
									else
									{
										cDialogueChoiceCondition = current2;
										num = 1;
									}
									continue;
								}
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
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
				List<CDialogueChoice>.Enumerator enumerator = ((DialogueText)(this)).Choices.GetEnumerator();
				try
				{
					CDialogueChoice cDialogueChoice = default;
					while (true)
					{
						IL_0067:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CDialogueChoice current = enumerator.Current;
								if (current == null)
								{
									cDialogueChoice = current;
									num = 1;
								}
								else
								{
									cDialogueChoice = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((CDialogueChoice)(cDialogueChoice)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							}
							goto IL_0067;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				switch (0)
				{
				default:
				{
					List<CDialogueChoiceCondition>.Enumerator enumerator2 = ((DialogueText)(this)).ChoicesConditions.GetEnumerator();
					try
					{
						CDialogueChoiceCondition cDialogueChoiceCondition = default;
						while (true)
						{
							int num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									break;
								case 2:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								default:
								{
									CDialogueChoiceCondition current2 = enumerator2.Current;
									if (current2 == null)
									{
										cDialogueChoiceCondition = current2;
										num = 1;
									}
									else
									{
										cDialogueChoiceCondition = current2;
										num = 0;
									}
									continue;
								}
								case 0:
									((CDialogueChoiceCondition)(cDialogueChoiceCondition)).TranslateText((Func<string, string, string>)(translator));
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[0] = "{ GroupID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((DialogueText)(this)).GroupID.ToString();
			array[2] = ",Speaker:";
			array[3] = ((DialogueText)(this)).Speaker.ToString();
			array[4] = ",UI:";
			array[5] = ((DialogueText)(this)).UI.ToString();
			array[6] = ",UIViewParameter:";
			array[7] = StringUtil.CollectionToString((IEnumerable<string>)(((DialogueText)(this)).UIViewParameter));
			array[8] = ",SpeakerPosition:";
			array[9] = ((DialogueText)(this)).SpeakerPosition.ToString();
			array[10] = ",SpeakerName:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((DialogueText)(this)).SpeakerName;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",UIParameter:";
			array[13] = ((DialogueText)(this)).UIParameter;
			array[14] = ",Dialogue:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((DialogueText)(this)).Dialogue;
			array[16] = ",WwiseID:";
			array[17] = ((DialogueText)(this)).WwiseID;
			array[18] = ",Choices:";
			array[19] = StringUtil.CollectionToString((IEnumerable<CDialogueChoice>)(((DialogueText)(this)).Choices));
			array[20] = ",ChoicesConditions:";
			array[21] = StringUtil.CollectionToString((IEnumerable<CDialogueChoiceCondition>)(((DialogueText)(this)).ChoicesConditions));
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",Time:";
			array[23] = ((DialogueText)(this)).Time.ToString();
			array[24] = ",Memo:";
			array[25] = ((DialogueText)(this)).Memo;
			array[26] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((DialogueText)(this)).SpeakerName.ToString();
		}
	}
}
