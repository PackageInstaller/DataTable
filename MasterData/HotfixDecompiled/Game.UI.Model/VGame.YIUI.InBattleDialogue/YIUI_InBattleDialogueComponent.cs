namespace VGame.YIUI.InBattleDialogue
{
	public class YIUI_InBattleDialogueComponent : Entity, IAwake, IDestroy
	{
		public BindableProperty<bool> IsActive = new BindableProperty<bool>((byte)(0) != 0);

		public bool CallingPhonePickedUp;

		public UIType CurrentType = (UIType)3;

		public bool AvatarInitialized;

		public List<string> _speakers;

		public List<string> _playerTeam;

		public List<string> _enemyTeam;

		public string LastDialogue = string.Empty;

		public string LastSpeakerName = string.Empty;

		public int LastSpeakerSlot = -1;

		public Dictionary<SpeakerPosition, CommuStatus> CommuStatus = new Dictionary<SpeakerPosition, CommuStatus>();

		public bool IsExplainClosed;

		public List<string> Speakers
		{
			get
			{
				int num = 2;
				List<string> result = default;
				while (true)
				{
					List<string> list;
					switch (num)
					{
					case 1:
						list = (_speakers = new List<string>());
						goto IL_0048;
					default:
						list = _speakers;
						if (list == null)
						{
							result = list;
							num = 1;
							break;
						}
						goto IL_0048;
					case 0:
						{
							return result;
						}
						IL_0048:
						result = list;
						num = 0;
						break;
					}
				}
			}
		}

		public List<string> PlayerTeam
		{
			get
			{
				int num = 0;
				List<string> result = default;
				while (true)
				{
					List<string> list;
					switch (num)
					{
					default:
						list = _playerTeam;
						if (list == null)
						{
							result = list;
							num = 2;
							break;
						}
						goto IL_0048;
					case 2:
						list = (_playerTeam = new List<string>());
						goto IL_0048;
					case 1:
						{
							return result;
						}
						IL_0048:
						result = list;
						num = 1;
						break;
					}
				}
			}
		}

		public List<string> EnemyTeam
		{
			get
			{
				int num = 2;
				List<string> result = default;
				while (true)
				{
					List<string> list;
					switch (num)
					{
					default:
						list = _enemyTeam;
						if (list == null)
						{
							result = list;
							num = 0;
							break;
						}
						goto IL_0048;
					case 0:
						list = (_enemyTeam = new List<string>());
						goto IL_0048;
					case 1:
						{
							return result;
						}
						IL_0048:
						result = list;
						num = 1;
						break;
					}
				}
			}
		}
	}
}
