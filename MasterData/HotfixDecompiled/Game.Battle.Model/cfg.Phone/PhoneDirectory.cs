namespace cfg.Phone
{
	[Serializable]
	[Name("手机联系人", 0)]
	public sealed class PhoneDirectory : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private DirectoryType __type;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("profile")]
		[LubanName("profile")]
		private string __profile;

		[fsSerializeAs("parameter")]
		[LubanName("parameter")]
		private List<int> __parameter;

		[fsSerializeAs("DynamicParameter")]
		[LubanName("DynamicParameter")]
		private List<cfg.dialogue.SpeakerPosition> __DynamicParameter;

		public const int __ID__ = 1642319199;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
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

		public DirectoryType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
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

		public string Profile
		{
			get
			{
				return __profile;
			}
			set
			{
				__profile = value;
			}
		}

		public List<int> Parameter
		{
			get
			{
				return __parameter;
			}
			set
			{
				__parameter = value;
			}
		}

		public List<cfg.dialogue.SpeakerPosition> DynamicParameter
		{
			get
			{
				return __DynamicParameter;
			}
			set
			{
				__DynamicParameter = value;
			}
		}

		public PhoneDirectory(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					cfg.dialogue.SpeakerPosition item2 = (cfg.dialogue.SpeakerPosition)((ByteBuf)(_buf)).ReadInt();
					((PhoneDirectory)(this)).DynamicParameter.Add(item2);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006e;
				}
				case 4:
					num = ((num2 >= num5) ? 2 : 5);
					break;
				case 2:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((PhoneDirectory)(this)).DynamicParameter = (List<cfg.dialogue.SpeakerPosition>)(new List<cfg.dialogue.SpeakerPosition>(num4));
					num3 = 0;
					goto IL_006e;
				default:
					base..ctor();
					((PhoneDirectory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((PhoneDirectory)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((PhoneDirectory)(this)).Type = (DirectoryType)(((ByteBuf)(_buf)).ReadInt());
					((PhoneDirectory)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((PhoneDirectory)(this)).Profile = (string)(((ByteBuf)(_buf)).ReadString());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((PhoneDirectory)(this)).Parameter = (List<int>)(new List<int>(num5));
					num2 = 0;
					goto IL_00c2;
				case 0:
					if (num3 < num4)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					{
						int item = ((ByteBuf)(_buf)).ReadInt();
						((PhoneDirectory)(this)).Parameter.Add(item);
						num2 += 1;
						goto IL_00c2;
					}
					IL_006e:
					num = 0;
					break;
					IL_00c2:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					cfg.dialogue.SpeakerPosition item2 = (cfg.dialogue.SpeakerPosition)((ByteBuf)(_buf)).ReadInt();
					((PhoneDirectory)(this)).DynamicParameter.Add(item2);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012c;
				}
				default:
					((PhoneDirectory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((PhoneDirectory)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((PhoneDirectory)(this)).Type = (DirectoryType)(((ByteBuf)(_buf)).ReadInt());
					((PhoneDirectory)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((PhoneDirectory)(this)).Profile = (string)(((ByteBuf)(_buf)).ReadString());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((PhoneDirectory)(this)).Parameter = (List<int>)(new List<int>(num5));
					num2 = 0;
					goto IL_0031;
				case 3:
					num = ((num2 >= num5) ? 5 : 4);
					break;
				case 2:
					if (num4 < num3)
					{
						num = 0;
						break;
					}
					return;
				case 5:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((PhoneDirectory)(this)).DynamicParameter = (List<cfg.dialogue.SpeakerPosition>)(new List<cfg.dialogue.SpeakerPosition>(num3));
					num4 = 0;
					goto IL_012c;
				case 4:
					{
						int item = ((ByteBuf)(_buf)).ReadInt();
						((PhoneDirectory)(this)).Parameter.Add(item);
						num2 += 1;
						goto IL_0031;
					}
					IL_0031:
					num = 3;
					break;
					IL_012c:
					num = 2;
					break;
				}
			}
		}

		public static PhoneDirectory DeserializePhoneDirectory(ByteBuf _buf)
		{
			return new PhoneDirectory(_buf);
		}

		public override int GetTypeId()
		{
			return 1642319199;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((PhoneDirectory)(this)).ID.ToString();
			array[2] = ",Name:";
			array[3] = ((PhoneDirectory)(this)).Name;
			array[4] = ",Type:";
			array[5] = ((PhoneDirectory)(this)).Type.ToString();
			array[6] = ",Icon:";
			array[7] = ((PhoneDirectory)(this)).Icon;
			array[8] = ",Profile:";
			array[9] = ((PhoneDirectory)(this)).Profile;
			array[10] = ",Parameter:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = StringUtil.CollectionToString((IEnumerable<int>)(((PhoneDirectory)(this)).Parameter));
			array[12] = ",DynamicParameter:";
			array[13] = StringUtil.CollectionToString((IEnumerable<cfg.dialogue.SpeakerPosition>)(((PhoneDirectory)(this)).DynamicParameter));
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((PhoneDirectory)(this)).Name.ToString();
		}
	}
}
