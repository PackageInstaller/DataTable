namespace Slate.ActionClips
{
	[Category("Sprites")]
	public class SetSprite : ActorActionClip<SpriteRenderer>
	{
		[UnityEngine.Header("Basic")]
		public Sprite sprite;

		public Color color = Color.white;

		public bool flipX;

		public bool flipY;

		[UnityEngine.Header("Sorting")]
		public bool changeSorting;

		[SortingLayer]
		public int sortingLayerID;

		public int sortingOrder;

		private Sprite lastSprite;

		private Color lastColor;

		private bool lastFlipX;

		private bool lastFlipY;

		private int lastSortingLayerID;

		private int lastSortingOrder;

		public override string info
		{
			get
			{
				switch (0)
				{
				default:
					if (!(UnityEngine.Object)(sprite) == (UnityEngine.Object)(null))
					{
						return string.Empty;
					}
					return "No Sprite Set";
				}
			}
		}

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					lastSprite = ((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite;
					lastColor = ((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).color;
					lastFlipX = ((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).flipX;
					lastFlipY = ((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).flipY;
					lastSortingLayerID = ((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingLayerID;
					lastSortingOrder = ((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingOrder;
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite = (Sprite)(sprite);
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).color = (color);
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).flipX = ((flipX ? ((byte)1) : ((byte)0))) != 0;
					((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).flipY = ((flipY ? ((byte)1) : ((byte)0))) != 0;
					if (changeSorting)
					{
						break;
					}
					return;
				case 0:
					((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingLayerID = (sortingLayerID);
					((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingOrder = (sortingOrder);
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sprite = (Sprite)(lastSprite);
			((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).color = (lastColor);
			((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).flipX = ((lastFlipX ? ((byte)1) : ((byte)0))) != 0;
			((SpriteRenderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).flipY = ((lastFlipY ? ((byte)1) : ((byte)0))) != 0;
			((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingLayerID = (lastSortingLayerID);
			((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingOrder = (lastSortingOrder);
		}
	}
}
