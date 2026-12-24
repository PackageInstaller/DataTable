namespace cfg.Phone
{
	[Serializable]
	[Name("消息数据", 0)]
	public abstract class MessageDataBase : BeanBase
	{
		public MessageDataBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static MessageDataBase DeserializeMessageDataBase(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((num2 <= 437707812) ? 6 : 15);
					continue;
				case 17:
					return new EmojiMessageData(_buf);
				case 0:
					return new TextMessageData(_buf);
				case 12:
					return new LeaveGroupMessageData(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= 1012246327) ? 18 : 11);
					continue;
				case 15:
					num = ((num2 == 822516278) ? 16 : 10);
					continue;
				case 8:
					num = ((num2 == 1065783900) ? 2 : 7);
					continue;
				case 13:
					return new LinkMessageData(_buf);
				case 9:
					if (num2 != 1536659638)
					{
						break;
					}
					num = 5;
					continue;
				case 2:
					return new JoinGroupMessageData(_buf);
				case 6:
					num = ((num2 != 432064747) ? 3 : 17);
					continue;
				case 14:
					return new SystemMessageData(_buf);
				case 7:
					if (num2 == 1110401129)
					{
						num = 12;
						continue;
					}
					break;
				case 11:
					num = ((num2 > 1110401129) ? 4 : 8);
					continue;
				case 3:
					if (num2 == 437707812)
					{
						num = 0;
						continue;
					}
					break;
				case 16:
					return new RenameGroupMemberMessageData(_buf);
				case 5:
					return new ImageMessageData(_buf);
				case 4:
					num = ((num2 != (1424036322)) ? 9 : 14);
					continue;
				case 10:
					if (num2 == 1012246327)
					{
						num = 13;
						continue;
					}
					break;
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ }";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
