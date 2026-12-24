namespace Slate.ActionClips
{
	[Category("Sprites")]
	[Description("Change sorting layer and order for sprite renderer.")]
	public class SetSortingLayer : ActorActionClip<SpriteRenderer>
	{
		public int sortingOrder;

		[SortingLayer]
		public int sortingLayerID;

		private string _lastLayer;

		private int _lastOrder;

		public unsafe override string info
		{
			get
			{
				int num = 2;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 3:
						obj = obj2;
						text = ((SortingLayer*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref SortingLayer.layers[0])))->name;
						goto IL_008e;
					case 1:
						obj = obj2;
						text = SortingLayer.IDToName((sortingLayerID));
						goto IL_008e;
					case 0:
						{
							return string.Format((string)format, arg, sortingOrder);
						}
						IL_008e:
						arg = text;
						format = obj;
						num = 0;
						continue;
					}
					if (!SortingLayer.IsValid((sortingLayerID)))
					{
						obj2 = "Set Sorting Layer\n{0} ({1})";
						num = 3;
					}
					else
					{
						obj2 = "Set Sorting Layer\n{0} ({1})";
						num = 1;
					}
				}
			}
		}

		protected override void OnEnter()
		{
			_lastLayer = ((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingLayerName;
			_lastOrder = ((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingOrder;
			((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingLayerID = (sortingLayerID);
			((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingOrder = (sortingOrder);
		}

		protected override void OnReverse()
		{
			((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingLayerName = (string)(_lastLayer);
			((Renderer)(((ActorActionClip<SpriteRenderer>)(this)).actor)).sortingOrder = (_lastOrder);
		}
	}
}
