namespace cfg.character_detail_audio
{
	[Serializable]
	[Name("详情演出音频动作", 0)]
	public sealed class CStageAudioAction : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private string __Type;

		[fsSerializeAs("EventName")]
		[LubanName("EventName")]
		private string __EventName;

		[fsSerializeAs("StateGroup")]
		[LubanName("StateGroup")]
		private string __StateGroup;

		[fsSerializeAs("StateName")]
		[LubanName("StateName")]
		private string __StateName;

		[fsSerializeAs("StopOnLeave")]
		[LubanName("StopOnLeave")]
		private bool __StopOnLeave;

		public const int __ID__ = -353532927;

		public string Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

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

		public string StateGroup
		{
			get
			{
				return __StateGroup;
			}
			set
			{
				__StateGroup = value;
			}
		}

		public string StateName
		{
			get
			{
				return __StateName;
			}
			set
			{
				__StateName = value;
			}
		}

		public bool StopOnLeave
		{
			get
			{
				return __StopOnLeave;
			}
			set
			{
				__StopOnLeave = value;
			}
		}

		public CStageAudioAction(ByteBuf _buf)
		{
			((CStageAudioAction)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).StateGroup = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).StateName = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).StopOnLeave = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CStageAudioAction)(this)).Type = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).StateGroup = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).StateName = (string)(((ByteBuf)(_buf)).ReadString());
			((CStageAudioAction)(this)).StopOnLeave = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CStageAudioAction DeserializeCStageAudioAction(ByteBuf _buf)
		{
			return new CStageAudioAction(_buf);
		}

		public override int GetTypeId()
		{
			return -353532927;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Type:";
			array[1] = ((CStageAudioAction)(this)).Type;
			array[2] = ",EventName:";
			array[3] = ((CStageAudioAction)(this)).EventName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StateGroup:";
			array[5] = ((CStageAudioAction)(this)).StateGroup;
			array[6] = ",StateName:";
			array[7] = ((CStageAudioAction)(this)).StateName;
			array[8] = ",StopOnLeave:";
			array[9] = ((CStageAudioAction)(this)).StopOnLeave.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CStageAudioAction)(this)).EventName.ToString();
		}
	}
}
