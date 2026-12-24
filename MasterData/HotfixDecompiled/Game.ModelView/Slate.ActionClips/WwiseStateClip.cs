namespace Slate.ActionClips
{
	[Name("Wwise State Clip")]
	[Description("设置 Wwise 音频状态")]
	[Attachable(new System.Type[] { typeof(WwiseTrack) })]
	public class WwiseStateClip : ActionClip
	{
		[SerializeField]
		private float _length = 1908845755;

		[NonSerialized]
		private Dictionary<string, List<string>> stateGroupInfoCache = new Dictionary<string, List<string>>();

		public bool needStopWhenClipEnd;

		public bool needStopWhenTimelineEnd;

		[VGameOdinPopupAttr("StateGroupConfig", "(空)", "OnStateGroupChange", null, null)]
		public string StateGroup;

		[VGameOdinPopupAttr("StateConfig", "(空)", null, null, null)]
		public string State;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (string.IsNullOrEmpty(State) ? 1 : 0) == 0;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((!string.IsNullOrEmpty(StateGroup)) ? 0 : 2);
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return $"State: {StateGroup}/{State}";
					case 0:
						return ((Slate.ActionClip)(this)).info;
					}
					num = (((Slate.ActionClip)(this)).isValid ? 1 : 0);
				}
			}
		}

		protected override void OnEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(StateGroup), (string)(State));
					return;
				}
				if (((Slate.ActionClip)(this)).isValid)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(StateGroup), (string)(State));
					return;
				}
				if (((Slate.ActionClip)(this)).isValid)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnRootDisabled()
		{
						goto __obf_state_592_default;
			__obf_state_592_default:
				if (!needStopWhenTimelineEnd)
				{
					goto __obf_state_592_0;
				}
				goto IL_0028;
			__obf_state_592_2:
				if (((Slate.ActionClip)(this)).isValid)
				{
					goto __obf_state_592_1;
				}
				return;
			__obf_state_592_0:
				if (needStopWhenClipEnd)
				{
					goto IL_0028;
				}
				return;
			__obf_state_592_1:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(StateGroup), (string)("None"));
					return;
				}
			IL_0028:
				goto __obf_state_592_2;


		}

		protected override void OnRootDestroyed()
		{
			((Slate.ActionClip)(this)).isValid;
		}

		protected override void OnExit()
		{
						goto __obf_state_593_default;
			__obf_state_593_0:
				if (((Slate.ActionClip)(this)).isValid)
				{
					goto __obf_state_593_2;
				}
				return;
			__obf_state_593_default:
				if (needStopWhenClipEnd)
				{
					goto __obf_state_593_0;
				}
				return;
			__obf_state_593_2:
				((VGameAudioManager)(VGameAudioManager.Instance)).SetState((string)(StateGroup), (string)("None"));
				return;


		}

		protected override void OnReverse()
		{
		}
	}
}
