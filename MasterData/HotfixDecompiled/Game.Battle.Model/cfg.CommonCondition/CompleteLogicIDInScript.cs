namespace cfg.CommonCondition
{
	[Serializable]
	[Name("本次剧本完成剧情LogicID", 0)]
	public sealed class CompleteLogicIDInScript : CultivationStatusConditionBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("MustComplete")]
		[LubanName("MustComplete")]
		private bool __MustComplete;

		public const int __ID__ = -811007182;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public bool MustComplete
		{
			get
			{
				return __MustComplete;
			}
			set
			{
				__MustComplete = value;
			}
		}

		public CompleteLogicIDInScript(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteLogicIDInScript)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteLogicIDInScript)(this)).MustComplete = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteLogicIDInScript)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteLogicIDInScript)(this)).MustComplete = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CompleteLogicIDInScript DeserializeCompleteLogicIDInScript(ByteBuf _buf)
		{
			return new CompleteLogicIDInScript(_buf);
		}

		public override int GetTypeId()
		{
			return -811007182;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Id:";
			array[1] = ((cfg.CommonCondition.CompleteLogicIDInScript)(this)).Id.ToString();
			array[2] = ",MustComplete:";
			array[3] = ((cfg.CommonCondition.CompleteLogicIDInScript)(this)).MustComplete.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
