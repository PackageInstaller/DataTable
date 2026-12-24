namespace cfg.Phone
{
	[Serializable]
	[Name("消息组", 0)]
	public sealed class MessageGroup : BeanBase
	{
		[fsSerializeAs("GroupID")]
		[LubanName("GroupID")]
		private int __GroupID;

		[fsSerializeAs("MessageList")]
		[LubanName("MessageList")]
		private List<MessageData> __MessageList;

		public const int __ID__ = 1358672760;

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

		public List<MessageData> MessageList
		{
			get
			{
				return __MessageList;
			}
			set
			{
				__MessageList = value;
			}
		}

		public MessageGroup(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((MessageGroup)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((MessageGroup)(this)).MessageList = (List<MessageData>)(new List<MessageData>(num3));
					num2 = 0;
					break;
				case 1:
				{
					MessageData item = MessageData.DeserializeMessageData((ByteBuf)(_buf));
					((MessageGroup)(this)).MessageList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 2;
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
					MessageData item = MessageData.DeserializeMessageData((ByteBuf)(_buf));
					((MessageGroup)(this)).MessageList.Add(item);
					num2 += 1;
					break;
				}
				default:
					((MessageGroup)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((MessageGroup)(this)).MessageList = (List<MessageData>)(new List<MessageData>(num3));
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

		public static MessageGroup DeserializeMessageGroup(ByteBuf _buf)
		{
			return new MessageGroup(_buf);
		}

		public override int GetTypeId()
		{
			return 1358672760;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<MessageData>.Enumerator enumerator = ((MessageGroup)(this)).MessageList.GetEnumerator();
				try
				{
					MessageData messageData = default;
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							default:
							{
								MessageData current = enumerator.Current;
								if (current == null)
								{
									messageData = current;
									num = 1;
								}
								else
								{
									messageData = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((MessageData)(messageData)).Resolve((Dictionary<string, object>)(_tables));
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
				List<MessageData>.Enumerator enumerator = ((MessageGroup)(this)).MessageList.GetEnumerator();
				try
				{
					MessageData messageData = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								((MessageData)(messageData)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								MessageData current = enumerator.Current;
								if (current == null)
								{
									messageData = current;
									num = 1;
								}
								else
								{
									messageData = current;
									num = 3;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ GroupID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((MessageGroup)(this)).GroupID.ToString();
			array[2] = ",MessageList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<MessageData>)(((MessageGroup)(this)).MessageList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
