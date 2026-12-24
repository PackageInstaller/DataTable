namespace Slate.ActionClips
{
	[Name("角色通讯状态")]
	[Category("Character")]
	public class CommunicationStatus : ActorActionClip<Character>
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		private CommuStatus TEAM_1_Status;

		private CommuStatus TEAM_2_Status;

		private CommuStatus TEAM_3_Status;

		private CommuStatus ENEMY_1_Status;

		private CommuStatus ENEMY_2_Status;

		private CommuStatus ENEMY_3_Status;

		private CommuStatus WAITING_1_Status;

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			Dictionary<SpeakerPosition, CommuStatus> status = new Dictionary<SpeakerPosition, CommuStatus>
			{
				{
					(SpeakerPosition)5,
					TEAM_1_Status
				},
				{
					(SpeakerPosition)6,
					TEAM_2_Status
				},
				{
					(SpeakerPosition)7,
					TEAM_3_Status
				},
				{
					(SpeakerPosition)8,
					ENEMY_1_Status
				},
				{
					(SpeakerPosition)9,
					ENEMY_2_Status
				},
				{
					(SpeakerPosition)(10),
					ENEMY_3_Status
				},
				{
					(SpeakerPosition)(11),
					WAITING_1_Status
				}
			};
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ChangeCommunicationStatus
			{
				status = status
			}));
		}
	}
}
