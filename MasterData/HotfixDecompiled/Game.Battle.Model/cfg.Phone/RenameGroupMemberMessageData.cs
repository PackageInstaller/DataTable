namespace cfg.Phone
{
	[Serializable]
	[Name("修改群聊成员名称", 0)]
	public sealed class RenameGroupMemberMessageData : MessageDataBase
	{
		[fsSerializeAs("SystemMessageID")]
		[LubanName("SystemMessageID")]
		private int __SystemMessageID;

		[fsSerializeAs("RenameID")]
		[LubanName("RenameID")]
		private int __RenameID;

		public const int __ID__ = 822516278;

		public int SystemMessageID
		{
			get
			{
				return __SystemMessageID;
			}
			set
			{
				__SystemMessageID = value;
			}
		}

		public int RenameID
		{
			get
			{
				return __RenameID;
			}
			set
			{
				__RenameID = value;
			}
		}

		public RenameGroupMemberMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((RenameGroupMemberMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
			((RenameGroupMemberMessageData)(this)).RenameID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((RenameGroupMemberMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
			((RenameGroupMemberMessageData)(this)).RenameID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static RenameGroupMemberMessageData DeserializeRenameGroupMemberMessageData(ByteBuf _buf)
		{
			return new RenameGroupMemberMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 822516278;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((MessageDataBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((MessageDataBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ SystemMessageID:";
			array[1] = ((RenameGroupMemberMessageData)(this)).SystemMessageID.ToString();
			array[2] = ",RenameID:";
			array[3] = ((RenameGroupMemberMessageData)(this)).RenameID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
