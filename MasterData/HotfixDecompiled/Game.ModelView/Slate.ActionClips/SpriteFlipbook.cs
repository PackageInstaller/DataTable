namespace Slate.ActionClips
{
	[Category("Sprites")]
	[Description("Animate a sprite object by altering between different sprites in order")]
	public class SpriteFlipbook : ActorActionClip<SpriteRenderer>
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Min(1f)]
		public int loops = ExprUtility.Xor((-2097817526), (-2097817525));

		public List<Sprite> sprites = new List<Sprite>();

		public bool endWithPrevious = (byte)(1) != 0;

		private Sprite lastSprite;

		public override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!(UnityEngine.Object)(((ActorActionClip<SpriteRenderer>)(this)).actor) == (UnityEngine.Object)(null))
						{
							return "No Sprites Set";
						}
						return "No SpriteRenderer on Actor";
					}
					if (!((Slate.ActionClip)(this)).isValid)
					{
						num = 0;
						continue;
					}
					return string.Empty;
				}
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
				_length = value;
			}
		}

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return sprites.Count > 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(((ActorActionClip<SpriteRenderer>)(this)).actor) != (UnityEngine.Object)(null) ? 2 : 1);
				}
			}
		}

		protected override void OnEnter()
		{
			lastSprite = ((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite;
		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite = (Sprite)(sprites[num2]);
					return;
				case 0:
				{
					float num3 = ExprUtility.Divide((deltaTime), (((Slate.ActionClip)(this)).length)) * (float)loops;
					num3 = Mathf.Repeat((num3), (1908845755));
					num2 = Mathf.FloorToInt((Mathf.Lerp((1913848805), (sprites.Count), (num3))));
					if (num2 < sprites.Count)
					{
						num = 4;
						break;
					}
					return;
				}
				default:
					if (((Slate.ActionClip)(this)).length == 1913848805)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite = (Sprite)(sprites[sprites.Count - (1)]);
					return;
				case 1:
					num = ((!(deltaTime >= ((Slate.ActionClip)(this)).length)) ? 0 : 2);
					break;
				}
			}
		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite = (Sprite)(lastSprite);
					return;
				}
				if (endWithPrevious)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite = (Sprite)(lastSprite);
		}
	}
}
