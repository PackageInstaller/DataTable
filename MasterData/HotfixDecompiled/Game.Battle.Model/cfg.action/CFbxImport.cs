namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFbxImport : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("bones")]
		[LubanName("bones")]
		private List<string> __bones;

		public const int __ID__ = 775621558;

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

		public List<string> Bones
		{
			get
			{
				return __bones;
			}
			set
			{
				__bones = value;
			}
		}

		public CFbxImport(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1883_default;
			__obf_state_1883_1:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CFbxImport)(this)).Bones.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c9;
				}
			__obf_state_1883_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1883_1;
			__obf_state_1883_default:
				{
					base..ctor();
					((CFbxImport)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CFbxImport)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFbxImport)(this)).Bones = (List<string>)(new List<string>(num2));
					num3 = 0;
					goto IL_00c9;
				}
			IL_00c9:
				goto __obf_state_1883_0;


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
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					((CFbxImport)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CFbxImport)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFbxImport)(this)).Bones = (List<string>)(new List<string>(num3));
					num2 = 0;
					break;
				case 1:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CFbxImport)(this)).Bones.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 2;
			}
		}

		public static CFbxImport DeserializeCFbxImport(ByteBuf _buf)
		{
			return new CFbxImport(_buf);
		}

		public override int GetTypeId()
		{
			return 775621558;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CFbxImport)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CFbxImport)(this)).Name;
			array[4] = ",Bones:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CFbxImport)(this)).Bones));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CFbxImport)(this)).Name.ToString();
		}
	}
}
