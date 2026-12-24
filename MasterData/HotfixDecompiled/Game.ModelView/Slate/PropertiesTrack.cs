namespace Slate
{
	[UniqueElement]
	[Name("Properties Track")]
	[Category("Legacy")]
	[Description("With the Properties Track, you can select to animate any supported type property or field on any component on the actor, or within it's whole transform hierarchy.\n\nNote, that you can do exactly the same, by using the 'Animate Properties' ActionClip added in an 'Action Track'.")]
	public abstract class PropertiesTrack : CutsceneTrack, IKeyable, IDirectable
	{
		[SerializeField]
		[HideInInspector]
		private AnimationDataCollection _animationData = new AnimationDataCollection();

		public AnimationDataCollection animationData => _animationData;

		public object animatedParametersTarget => ((CutsceneTrack)(this)).actor;

		protected override void OnAfterValidate()
		{
			((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).Validate((Slate.IKeyable)(this));
		}

		protected override void OnEnter()
		{
			((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).SetVirtualTransformParent((Transform)(((Slate.IDirectable)(this)).GetSpaceTransform((Slate.TransformSpace)(0), (GameObject)(null))));
			((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).SetSnapshot();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Mathf.Approximately((time), (((Slate.IDirector)(((CutsceneTrack)(this)).root)).length)))
					{
						return;
					}
					break;
				case 0:
					((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).Evaluate((time), (previousTime), (((Slate.IDirectable)(this)).GetWeight((time))));
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).RestoreSnapshot();
		}
	}
}
