namespace cfg.survey
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSurvey : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("surveyId")]
		[LubanName("surveyId")]
		private string __surveyId;

		public const int __ID__ = 324784873;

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

		public string SurveyId
		{
			get
			{
				return __surveyId;
			}
			set
			{
				__surveyId = value;
			}
		}

		public CSurvey(ByteBuf _buf)
		{
			((CSurvey)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CSurvey)(this)).SurveyId = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSurvey)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CSurvey)(this)).SurveyId = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CSurvey DeserializeCSurvey(ByteBuf _buf)
		{
			return new CSurvey(_buf);
		}

		public override int GetTypeId()
		{
			return 324784873;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CSurvey)(this)).Id.ToString();
			array[2] = ",SurveyId:";
			array[3] = ((CSurvey)(this)).SurveyId;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
