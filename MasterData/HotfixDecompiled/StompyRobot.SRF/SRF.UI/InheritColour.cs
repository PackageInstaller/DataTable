namespace SRF.UI
{
	[AddComponentMenu("SRF/UI/Inherit Colour")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Graphic))]
	public class InheritColour : SRMonoBehaviour
	{
		private Graphic _graphic;

		public Graphic From;

		private Graphic Graphic
		{
			get
			{
				if (_graphic == null)
				{
					_graphic = GetComponent<Graphic>();
				}
				return _graphic;
			}
		}

		private void Refresh()
		{
			if (!(From == null))
			{
				Graphic.color = From.canvasRenderer.GetColor();
			}
		}

		private void Update()
		{
			Refresh();
		}

		private void Start()
		{
			Refresh();
		}
	}
}
