namespace cfg.buff
{
	[Serializable]
	public sealed class COneBuffGraphOverride : BeanBase
	{
		[fsSerializeAs("buff_id")]
		[LubanName("buff_id")]
		private int __buff_id;

		[fsSerializeAs("graph_id")]
		[LubanName("graph_id")]
		private int __graph_id;

		public const int __ID__ = -467224215;

		public int BuffId
		{
			get
			{
				return __buff_id;
			}
			set
			{
				__buff_id = value;
			}
		}

		public Buff BuffId_Ref { get; private set; }

		public int GraphId
		{
			get
			{
				return __graph_id;
			}
			set
			{
				__graph_id = value;
			}
		}

		public COneBuffGraphOverride(ByteBuf _buf)
		{
			((COneBuffGraphOverride)(this)).BuffId = (((ByteBuf)(_buf)).ReadInt());
			((COneBuffGraphOverride)(this)).GraphId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((COneBuffGraphOverride)(this)).BuffId = (((ByteBuf)(_buf)).ReadInt());
			((COneBuffGraphOverride)(this)).GraphId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static COneBuffGraphOverride DeserializeCOneBuffGraphOverride(ByteBuf _buf)
		{
			return new COneBuffGraphOverride(_buf);
		}

		public override int GetTypeId()
		{
			return -467224215;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((COneBuffGraphOverride)(this)).BuffId_Ref = (Buff)(((TbBuff)(_tables["buff.TbBuff"] as TbBuff)).GetOrDefault((((COneBuffGraphOverride)(this)).BuffId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ BuffId:";
			array[1] = ((COneBuffGraphOverride)(this)).BuffId.ToString();
			array[2] = ",GraphId:";
			array[3] = ((COneBuffGraphOverride)(this)).GraphId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
