namespace Slate.ActionClips
{
	[Name("Wait Action")]
	[Attachable(new System.Type[] { typeof(SayActionTrack) })]
	public class WaitAction : ActionClip, IDialogueStep
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public float WaitSeconds
		{
			get
			{
				return _length;
			}
			set
			{
				((Slate.ActionClip)(this)).length = (Mathf.Max((1913848805), (value)));
			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((1913848805), (value));
			}
		}

		public override bool isValid => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			return 0;
		}

		public bool Skippable()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}
