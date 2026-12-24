namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBattleAudioSignal : BeanBase
	{
		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private cfg.battle_point_event.EBPTag __Name;

		[fsSerializeAs("State")]
		[LubanName("State")]
		private SignalStateType __State;

		[fsSerializeAs("AudioSignal")]
		[LubanName("AudioSignal")]
		private AudioSignal __AudioSignal;

		public const int __ID__ = 1806903643;

		public cfg.battle_point_event.EBPTag Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public SignalStateType State
		{
			get
			{
				return __State;
			}
			set
			{
				__State = value;
			}
		}

		public AudioSignal AudioSignal
		{
			get
			{
				return __AudioSignal;
			}
			set
			{
				__AudioSignal = value;
			}
		}

		public CBattleAudioSignal(ByteBuf _buf)
		{
			((CBattleAudioSignal)(this)).Name = (cfg.battle_point_event.EBPTag)(((ByteBuf)(_buf)).ReadInt());
			((CBattleAudioSignal)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
			((CBattleAudioSignal)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBattleAudioSignal)(this)).Name = (cfg.battle_point_event.EBPTag)(((ByteBuf)(_buf)).ReadInt());
			((CBattleAudioSignal)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
			((CBattleAudioSignal)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CBattleAudioSignal DeserializeCBattleAudioSignal(ByteBuf _buf)
		{
			return new CBattleAudioSignal(_buf);
		}

		public override int GetTypeId()
		{
			return 1806903643;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Name:";
			array[1] = ((CBattleAudioSignal)(this)).Name.ToString();
			array[2] = ",State:";
			array[3] = ((CBattleAudioSignal)(this)).State.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",AudioSignal:";
			array[5] = ((CBattleAudioSignal)(this)).AudioSignal.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBattleAudioSignal)(this)).Name.ToString();
		}
	}
}
