namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTriggerStateGroup : BeanBase
	{
		[fsSerializeAs("EventName")]
		[LubanName("EventName")]
		private string __EventName;

		[fsSerializeAs("GameObjectID")]
		[LubanName("GameObjectID")]
		private int __GameObjectID;

		public const int __ID__ = 1303615323;

		public string EventName
		{
			get
			{
				return __EventName;
			}
			set
			{
				__EventName = value;
			}
		}

		public int GameObjectID
		{
			get
			{
				return __GameObjectID;
			}
			set
			{
				__GameObjectID = value;
			}
		}

		public CTriggerStateGroup(ByteBuf _buf)
		{
			((CTriggerStateGroup)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((CTriggerStateGroup)(this)).GameObjectID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CTriggerStateGroup)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((CTriggerStateGroup)(this)).GameObjectID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CTriggerStateGroup DeserializeCTriggerStateGroup(ByteBuf _buf)
		{
			return new CTriggerStateGroup(_buf);
		}

		public override int GetTypeId()
		{
			return 1303615323;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ EventName:";
			array[1] = ((CTriggerStateGroup)(this)).EventName;
			array[2] = ",GameObjectID:";
			array[3] = ((CTriggerStateGroup)(this)).GameObjectID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CTriggerStateGroup)(this)).EventName.ToString();
		}
	}
}
