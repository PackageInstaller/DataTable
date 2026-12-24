namespace cfg.ip_character
{
	[Serializable]
	[Name("详情演出角色动画", 0)]
	public sealed class CCharacterStageAnim : BeanBase
	{
		[fsSerializeAs("CharacterID")]
		[LubanName("CharacterID")]
		private int __CharacterID;

		[fsSerializeAs("Controller")]
		[LubanName("Controller")]
		private string __Controller;

		[fsSerializeAs("Attachments")]
		[LubanName("Attachments")]
		private List<CStageAttachment> __Attachments;

		[fsSerializeAs("ShowNodes")]
		[LubanName("ShowNodes")]
		private List<string> __ShowNodes;

		[fsSerializeAs("HideNodes")]
		[LubanName("HideNodes")]
		private List<string> __HideNodes;

		public const int __ID__ = 1394937676;

		public int CharacterID
		{
			get
			{
				return __CharacterID;
			}
			set
			{
				__CharacterID = value;
			}
		}

		public cfg.unit.CUnit CharacterID_Ref { get; private set; }

		public string Controller
		{
			get
			{
				return __Controller;
			}
			set
			{
				__Controller = value;
			}
		}

		public List<CStageAttachment> Attachments
		{
			get
			{
				return __Attachments;
			}
			set
			{
				__Attachments = value;
			}
		}

		public List<string> ShowNodes
		{
			get
			{
				return __ShowNodes;
			}
			set
			{
				__ShowNodes = value;
			}
		}

		public List<string> HideNodes
		{
			get
			{
				return __HideNodes;
			}
			set
			{
				__HideNodes = value;
			}
		}

		public CCharacterStageAnim(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num7 = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterStageAnim)(this)).ShowNodes = (List<string>)(new List<string>(num3));
					num2 = 0;
					break;
				case 0:
				{
					CStageAttachment item3 = CStageAttachment.DeserializeCStageAttachment((ByteBuf)(_buf));
					((CCharacterStageAnim)(this)).Attachments.Add(item3);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0227;
				}
				case 8:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CCharacterStageAnim)(this)).ShowNodes.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				case 5:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterStageAnim)(this)).HideNodes = (List<string>)(new List<string>(num7));
					num6 = 0;
					goto IL_021b;
				case 4:
					if (num6 < num7)
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					num = ((num5 >= num4) ? 2 : 0);
					continue;
				case 1:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CCharacterStageAnim)(this)).HideNodes.Add(item2);
					num6 += 1;
					goto IL_021b;
				}
				default:
					base..ctor();
					((CCharacterStageAnim)(this)).CharacterID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStageAnim)(this)).Controller = (string)(((ByteBuf)(_buf)).ReadString());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterStageAnim)(this)).Attachments = (List<CStageAttachment>)(new List<CStageAttachment>(num4));
					num5 = 0;
					goto IL_0227;
				case 6:
					{
						num = ((num2 >= num3) ? 5 : 8);
						continue;
					}
					IL_021b:
					num = 4;
					continue;
					IL_0227:
					num = 7;
					continue;
				}
				num = 6;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					num = ((num5 >= num4) ? 8 : 2);
					break;
				case 0:
				{
					string item3 = ((ByteBuf)(_buf)).ReadString();
					((CCharacterStageAnim)(this)).HideNodes.Add(item3);
					num3 += 1;
					goto IL_00a7;
				}
				case 6:
				{
					CStageAttachment item2 = CStageAttachment.DeserializeCStageAttachment((ByteBuf)(_buf));
					((CCharacterStageAnim)(this)).Attachments.Add(item2);
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0193;
				}
				case 2:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CCharacterStageAnim)(this)).ShowNodes.Add(item);
					num5 += 1;
					goto IL_004c;
				}
				default:
					((CCharacterStageAnim)(this)).CharacterID = (((ByteBuf)(_buf)).ReadInt());
					((CCharacterStageAnim)(this)).Controller = (string)(((ByteBuf)(_buf)).ReadString());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterStageAnim)(this)).Attachments = (List<CStageAttachment>)(new List<CStageAttachment>(num7));
					num6 = 0;
					goto IL_0193;
				case 7:
					num = ((num6 < num7) ? 6 : 1);
					break;
				case 1:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterStageAnim)(this)).ShowNodes = (List<string>)(new List<string>(num4));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004c;
				case 8:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CCharacterStageAnim)(this)).HideNodes = (List<string>)(new List<string>(num2));
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00a7;
					}
					IL_004c:
					num = 4;
					break;
					IL_0193:
					num = 7;
					break;
					IL_00a7:
					num = 5;
					break;
				}
			}
		}

		public static CCharacterStageAnim DeserializeCCharacterStageAnim(ByteBuf _buf)
		{
			return new CCharacterStageAnim(_buf);
		}

		public override int GetTypeId()
		{
			return 1956368335 ^ 0x27BEC083;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((CCharacterStageAnim)(this)).CharacterID_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CCharacterStageAnim)(this)).CharacterID)));
				List<CStageAttachment>.Enumerator enumerator = ((CCharacterStageAnim)(this)).Attachments.GetEnumerator();
				try
				{
					CStageAttachment cStageAttachment = default;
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
							default:
							{
								CStageAttachment current = enumerator.Current;
								if (current == null)
								{
									cStageAttachment = current;
									num = 2;
								}
								else
								{
									cStageAttachment = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((CStageAttachment)(cStageAttachment)).Resolve((Dictionary<string, object>)(_tables));
								break;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CStageAttachment>.Enumerator enumerator = ((CCharacterStageAnim)(this)).Attachments.GetEnumerator();
				try
				{
					CStageAttachment cStageAttachment = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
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
								CStageAttachment current = enumerator.Current;
								if (current == null)
								{
									cStageAttachment = current;
									num = 2;
								}
								else
								{
									cStageAttachment = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((CStageAttachment)(cStageAttachment)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharacterID:";
			array[1] = ((CCharacterStageAnim)(this)).CharacterID.ToString();
			array[2] = ",Controller:";
			array[3] = ((CCharacterStageAnim)(this)).Controller;
			array[4] = ",Attachments:";
			array[5] = StringUtil.CollectionToString((IEnumerable<CStageAttachment>)(((CCharacterStageAnim)(this)).Attachments));
			array[6] = ",ShowNodes:";
			array[7] = StringUtil.CollectionToString((IEnumerable<string>)(((CCharacterStageAnim)(this)).ShowNodes));
			array[8] = ",HideNodes:";
			array[9] = StringUtil.CollectionToString((IEnumerable<string>)(((CCharacterStageAnim)(this)).HideNodes));
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
