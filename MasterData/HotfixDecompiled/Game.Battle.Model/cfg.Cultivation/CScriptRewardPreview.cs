namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CScriptRewardPreview : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ScriptType")]
		[LubanName("ScriptType")]
		private EScriptType __ScriptType;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("Order")]
		[LubanName("Order")]
		private int __Order;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		[fsSerializeAs("DescTextID")]
		[LubanName("DescTextID")]
		private int __DescTextID;

		public const int __ID__ = 576215083;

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

		public EScriptType ScriptType
		{
			get
			{
				return __ScriptType;
			}
			set
			{
				__ScriptType = value;
			}
		}

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public int Order
		{
			get
			{
				return __Order;
			}
			set
			{
				__Order = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public Text NameTextID_Ref { get; private set; }

		public int DescTextID
		{
			get
			{
				return __DescTextID;
			}
			set
			{
				__DescTextID = value;
			}
		}

		public Text DescTextID_Ref { get; private set; }

		public CScriptRewardPreview(ByteBuf _buf)
		{
			((CScriptRewardPreview)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).ScriptType = (cfg.Cultivation.EScriptType)(((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CScriptRewardPreview)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CScriptRewardPreview)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).ScriptType = (cfg.Cultivation.EScriptType)(((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CScriptRewardPreview)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((CScriptRewardPreview)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CScriptRewardPreview DeserializeCScriptRewardPreview(ByteBuf _buf)
		{
			return new CScriptRewardPreview(_buf);
		}

		public override int GetTypeId()
		{
			return 576215083;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CScriptRewardPreview)(this)).NameTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((CScriptRewardPreview)(this)).NameTextID)));
			((CScriptRewardPreview)(this)).DescTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((CScriptRewardPreview)(this)).DescTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((CScriptRewardPreview)(this)).ID.ToString();
			array[2] = ",ScriptType:";
			array[3] = ((CScriptRewardPreview)(this)).ScriptType.ToString();
			array[4] = ",ScriptID:";
			array[5] = ((CScriptRewardPreview)(this)).ScriptID.ToString();
			array[6] = ",Order:";
			array[7] = ((CScriptRewardPreview)(this)).Order.ToString();
			array[8] = ",Icon:";
			array[9] = ((CScriptRewardPreview)(this)).Icon;
			array[10] = ",NameTextID:";
			array[11] = ((CScriptRewardPreview)(this)).NameTextID.ToString();
			array[12] = ",DescTextID:";
			array[13] = ((CScriptRewardPreview)(this)).DescTextID.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CScriptRewardPreview)(this)).NameTextID.ToString();
		}
	}
}
