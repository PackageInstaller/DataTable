namespace cfg.Energy
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEnergyOption : BeanBase
	{
		[fsSerializeAs("IndexID")]
		[LubanName("IndexID")]
		private int __IndexID;

		[fsSerializeAs("ObjID")]
		[LubanName("ObjID")]
		private int __ObjID;

		public const int __ID__ = 1371946042;

		public int IndexID
		{
			get
			{
				return __IndexID;
			}
			set
			{
				__IndexID = value;
			}
		}

		public int ObjID
		{
			get
			{
				return __ObjID;
			}
			set
			{
				__ObjID = value;
			}
		}

		public cfg.item.CItemConf ObjID_Ref { get; private set; }

		public CEnergyOption(ByteBuf _buf)
		{
			((CEnergyOption)(this)).IndexID = (((ByteBuf)(_buf)).ReadInt());
			((CEnergyOption)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEnergyOption)(this)).IndexID = (((ByteBuf)(_buf)).ReadInt());
			((CEnergyOption)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CEnergyOption DeserializeCEnergyOption(ByteBuf _buf)
		{
			return new CEnergyOption(_buf);
		}

		public override int GetTypeId()
		{
			return 1371946042;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CEnergyOption)(this)).ObjID_Ref = (cfg.item.CItemConf)(((cfg.item.TbItemConf)(_tables["item.TbItemConf"] as cfg.item.TbItemConf)).GetOrDefault((((CEnergyOption)(this)).ObjID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ IndexID:";
			array[1] = ((CEnergyOption)(this)).IndexID.ToString();
			array[2] = ",ObjID:";
			array[3] = ((CEnergyOption)(this)).ObjID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
