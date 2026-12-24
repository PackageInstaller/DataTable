namespace Slate.ActionClips
{
	[Description("CrossFades to an Animator state within a period of time.")]
	public class CrossFadeState : MecanimBaseClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Required]
		public string stateName;

		public override string info => $"CrossFade State\n'{stateName}'";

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

		public override float blendIn => ((Slate.ActionClip)(this)).length;

		protected override void OnEnter()
		{
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).CrossFade((string)(stateName), (((Slate.ActionClip)(this)).length), (-1), (338362722));
		}
	}
}
