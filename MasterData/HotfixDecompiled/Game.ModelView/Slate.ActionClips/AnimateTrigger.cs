namespace Slate.ActionClips
{
	public class AnimateTrigger : MecanimBaseClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public string triggerName;

		[AnimatableParameter]
		public bool value;

		public override bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((MecanimBaseClip)(this)).HasParameter((string)(triggerName));
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!((MecanimBaseClip)(this)).isValid) ? 0 : 1);
				}
			}
		}

		public override string info => $"'{triggerName}' Trigger";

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

		protected override void OnUpdate(float time)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetTrigger((string)(triggerName));
					return;
				default:
					num = (value ? 2 : 1);
					break;
				case 1:
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).ResetTrigger((string)(triggerName));
					return;
				}
			}
		}
	}
}
