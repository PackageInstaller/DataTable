namespace VGame.Model
{
	[Serializable]
	public class DormitoryCharBehaviorState
	{
		public BehaviorType behaviorType = (BehaviorType)3;

		public LivePosition livePosition;

		public InteractionRole interactionRole;

		public cfg.ip_character.IPCharacterEnum interactionPartnerIP;

		public List<int> visitorIds = new List<int>();

		public bool isFromLobby;

		public LobbyDisplayPriority lobbyPriority = (LobbyDisplayPriority)5;

		public DormUIState DormUIState
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (livePosition != (LivePosition)(1))
						{
							return (DormUIState)2;
						}
						num = 1;
						break;
					case 1:
						return (DormUIState)(1);
					case 3:
						return (DormUIState)ExprUtility.Add((2018297415), (-2018297411));
					case 5:
						if (interactionRole != (InteractionRole)(1))
						{
							num = 3;
							break;
						}
						return (DormUIState)3;
					default:
					{
						BehaviorType behaviorType = this.behaviorType;
						num = (behaviorType - (1)) switch
						{
							BehaviorType.Live => 5, 
							(BehaviorType)0 => 0, 
							_ => 4, 
						};
						break;
					}
					case 4:
						return (DormUIState)ExprUtility.Multiply((-1691519837), (0));
					}
				}
			}
		}

		public bool IsLive => behaviorType == (BehaviorType)(1);

		public bool IsInInteraction => behaviorType == (BehaviorType)2;

		public bool IsStandby => behaviorType == (BehaviorType)3;

		public void SetLive(LivePosition position)
		{
			((DormitoryCharBehaviorState)(this)).ResetBehavior();
			behaviorType = (BehaviorType)ExprUtility.Xor((-2097817526), (-2097817525));
			livePosition = position;
		}

		public void SetStandbyInLobby(LobbyDisplayPriority priority)
		{
			((DormitoryCharBehaviorState)(this)).ResetBehavior();
			behaviorType = (BehaviorType)3;
			lobbyPriority = priority;
		}

		public void SetStandbyInDorm(bool fromLobby = false)
		{
			((DormitoryCharBehaviorState)(this)).ResetBehavior();
			behaviorType = (BehaviorType)3;
			isFromLobby = fromLobby;
		}

		public void ClearInteraction()
		{
			interactionRole = (InteractionRole)(0);
			interactionPartnerIP = (cfg.ip_character.IPCharacterEnum)(0);
			visitorIds.Clear();
		}

		private void ResetBehavior()
		{
			behaviorType = (BehaviorType)3;
			livePosition = (LivePosition)(0);
			interactionRole = (InteractionRole)(0);
			interactionPartnerIP = (cfg.ip_character.IPCharacterEnum)(0);
			visitorIds.Clear();
			isFromLobby = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			lobbyPriority = (LobbyDisplayPriority)5;
		}

		public void ResetForRecompute()
		{
			((DormitoryCharBehaviorState)(this)).ResetBehavior();
		}
	}
}
