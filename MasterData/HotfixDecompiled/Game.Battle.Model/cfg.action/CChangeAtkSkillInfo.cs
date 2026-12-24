namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChangeAtkSkillInfo : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("changeID")]
		[LubanName("changeID")]
		private int __changeID;

		[fsSerializeAs("oldSkillID")]
		[LubanName("oldSkillID")]
		private int __oldSkillID;

		[fsSerializeAs("newSkillID")]
		[LubanName("newSkillID")]
		private int __newSkillID;

		public const int __ID__ = 1537843362;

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

		public int ChangeID
		{
			get
			{
				return __changeID;
			}
			set
			{
				__changeID = value;
			}
		}

		public int OldSkillID
		{
			get
			{
				return __oldSkillID;
			}
			set
			{
				__oldSkillID = value;
			}
		}

		public int NewSkillID
		{
			get
			{
				return __newSkillID;
			}
			set
			{
				__newSkillID = value;
			}
		}

		public CChangeAtkSkillInfo(ByteBuf _buf)
		{
			((CChangeAtkSkillInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CChangeAtkSkillInfo)(this)).ChangeID = (((ByteBuf)(_buf)).ReadInt());
			((CChangeAtkSkillInfo)(this)).OldSkillID = (((ByteBuf)(_buf)).ReadInt());
			((CChangeAtkSkillInfo)(this)).NewSkillID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CChangeAtkSkillInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CChangeAtkSkillInfo)(this)).ChangeID = (((ByteBuf)(_buf)).ReadInt());
			((CChangeAtkSkillInfo)(this)).OldSkillID = (((ByteBuf)(_buf)).ReadInt());
			((CChangeAtkSkillInfo)(this)).NewSkillID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CChangeAtkSkillInfo DeserializeCChangeAtkSkillInfo(ByteBuf _buf)
		{
			return new CChangeAtkSkillInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 1537843362;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CChangeAtkSkillInfo)(this)).Id.ToString();
			array[2] = ",ChangeID:";
			array[3] = ((CChangeAtkSkillInfo)(this)).ChangeID.ToString();
			array[4] = ",OldSkillID:";
			array[5] = ((CChangeAtkSkillInfo)(this)).OldSkillID.ToString();
			array[6] = ",NewSkillID:";
			array[7] = ((CChangeAtkSkillInfo)(this)).NewSkillID.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
