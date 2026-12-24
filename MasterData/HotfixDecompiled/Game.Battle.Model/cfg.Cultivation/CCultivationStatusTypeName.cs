namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationStatusTypeName : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("CultivateStatusType")]
		[LubanName("CultivateStatusType")]
		private CultivateStatusTypeBase __CultivateStatusType;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		[fsSerializeAs("TypeNameTextID")]
		[LubanName("TypeNameTextID")]
		private int __TypeNameTextID;

		public const int __ID__ = -179725918;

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

		public CultivateStatusTypeBase CultivateStatusType
		{
			get
			{
				return __CultivateStatusType;
			}
			set
			{
				__CultivateStatusType = value;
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

		public int TypeNameTextID
		{
			get
			{
				return __TypeNameTextID;
			}
			set
			{
				__TypeNameTextID = value;
			}
		}

		public CCultivationStatusTypeName(ByteBuf _buf)
		{
			((CCultivationStatusTypeName)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStatusTypeName)(this)).CultivateStatusType = (cfg.Cultivation.CultivateStatusTypeBase)(cfg.Cultivation.CultivateStatusTypeBase.DeserializeCultivateStatusTypeBase((ByteBuf)(_buf)));
			((CCultivationStatusTypeName)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStatusTypeName)(this)).TypeNameTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCultivationStatusTypeName)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStatusTypeName)(this)).CultivateStatusType = (cfg.Cultivation.CultivateStatusTypeBase)(cfg.Cultivation.CultivateStatusTypeBase.DeserializeCultivateStatusTypeBase((ByteBuf)(_buf)));
			((CCultivationStatusTypeName)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStatusTypeName)(this)).TypeNameTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationStatusTypeName DeserializeCCultivationStatusTypeName(ByteBuf _buf)
		{
			return new CCultivationStatusTypeName(_buf);
		}

		public override int GetTypeId()
		{
			return -179725918;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			CultivateStatusTypeBase cultivateStatusTypeBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((cfg.Cultivation.CultivateStatusTypeBase)(cultivateStatusTypeBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				CultivateStatusTypeBase cultivateStatusTypeBase2 = ((CCultivationStatusTypeName)(this)).CultivateStatusType;
				if (cultivateStatusTypeBase2 == null)
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num = 1;
				}
				else
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num = 0;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			CultivateStatusTypeBase cultivateStatusTypeBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((cfg.Cultivation.CultivateStatusTypeBase)(cultivateStatusTypeBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				CultivateStatusTypeBase cultivateStatusTypeBase2 = ((CCultivationStatusTypeName)(this)).CultivateStatusType;
				if (cultivateStatusTypeBase2 == null)
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num = 2;
				}
				else
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num = 1;
				}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CultivateStatusTypeBase cultivateStatusTypeBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00d2;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cultivateStatusTypeBase.ToString();
					goto IL_00d2;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",NameTextID:";
						array[5] = ((CCultivationStatusTypeName)(this)).NameTextID.ToString();
						array[6] = ",TypeNameTextID:";
						array[7] = ((CCultivationStatusTypeName)(this)).TypeNameTextID.ToString();
						array[8] = ",}";
						return string.Concat(array);
					}
					IL_00d2:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[9];
				array8[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CCultivationStatusTypeName)(this)).ID.ToString();
				array8[2] = ",CultivateStatusType:";
				int num5 = 3;
				CultivateStatusTypeBase cultivateStatusTypeBase2 = ((CCultivationStatusTypeName)(this)).CultivateStatusType;
				if (cultivateStatusTypeBase2 == null)
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ((CCultivationStatusTypeName)(this)).NameTextID.ToString();
		}
	}
}
