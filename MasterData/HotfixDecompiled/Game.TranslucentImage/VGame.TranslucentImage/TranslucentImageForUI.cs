namespace VGame.TranslucentImage
{
	public class TranslucentImageForUI : TranslucentImage
	{
		[SerializeField]
		public bool isUpdateOnce;

		private new void Awake()
		{
			if (GetComponent<GraphicRaycaster>() == null)
			{
				gameObject.AddComponent<GraphicRaycaster>();
			}
			SetNotBlurUILayer();
		}

		protected override void OnEnable()
		{
			SetNotBlurUILayer();
			if (source != null)
			{
				source.onRenderOneFrameDone += RevertUILayer;
			}
			base.OnEnable();
		}

		protected override void OnDisable()
		{
			if (source != null)
			{
				source.onRenderOneFrameDone -= RevertUILayer;
			}
			SetNotBlurUILayer();
			base.OnDisable();
		}

		private void Update()
		{
			if (source != null)
			{
				source.OnlyUpdateOnce = isUpdateOnce;
			}
		}

		private void SetNotBlurUILayer()
		{
			gameObject.layer = LayerMask.NameToLayer("UINotBlur");
		}

		private void RevertUILayer()
		{
			if (Application.isPlaying)
			{
				gameObject.layer = LayerMask.NameToLayer("UI");
			}
		}
	}
}
