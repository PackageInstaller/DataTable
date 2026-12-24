namespace Slate.ActionClips
{
	[Category("Transform")]
	public class ScaleTo : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 targetScale;

		public EaseType interpolation = (EaseType)3;

		private Vector3 originalPos;

		public override string info => $"Scale To\n{targetScale}";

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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					originalPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale;
					return;
				}
				num = 0;
			}
		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (targetScale);
					return;
				case 3:
					num = ((((Slate.ActionClip)(this)).length != 1913848805) ? 1 : 2);
					continue;
				case 1:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalPos), (targetScale), (deltaTime / ((Slate.ActionClip)(this)).length)));
					return;
				}
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (originalPos);
					return;
				}
				num = 0;
			}
		}
	}
}
