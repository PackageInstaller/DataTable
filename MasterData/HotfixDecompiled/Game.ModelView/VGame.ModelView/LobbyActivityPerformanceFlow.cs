namespace VGame.ModelView
{
	public sealed class LobbyActivityPerformanceFlow : LobbySlotFlow
	{
		private readonly bool _isAvatar;

		public int ActivityPerformID { get; }

		public int StoryLogicID { get; }

		public string GuideIcon { get; }

		public override bool IsAvatar => _isAvatar;

		public override bool HasClickStory
		{
			get
			{
								goto __obf_state_961_default;
				__obf_state_961_2:
					if (((LobbySlotFlow)(this)).TransitionLogicID <= 0)
					{
						goto __obf_state_961_1;
					}
					goto IL_0073;
				__obf_state_961_1:
					return ((LobbyActivityPerformanceFlow)(this)).StoryLogicID > 0;
				__obf_state_961_default:
					if (!_isAvatar)
					{
						goto __obf_state_961_2;
					}
					goto IL_0073;
				__obf_state_961_0:
					{
						return (byte)(1) != 0;
					}
				IL_0073:
					goto __obf_state_961_0;


			}
		}

		public LobbyActivityPerformanceFlow(int activityPerformID, bool isAvatar, int transitionLogicID, int storyLogicID, string guideIcon)
			: base(transitionLogicID)
		{
			ActivityPerformID = activityPerformID;
			_isAvatar = isAvatar;
			StoryLogicID = storyLogicID;
			GuideIcon = guideIcon;
		}
	}
}
