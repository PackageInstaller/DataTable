namespace CriWare
{
	[AddComponentMenu("CRIWARE/CriManaMovieControllerForUI")]
	public class CriManaMovieControllerForUI : CriManaMovieMaterial
	{
		public Graphic target;

		public bool useOriginalMaterial;

		private const string OverlayRenderingKeyword = "CRI_OVERLAY_RENDERING";

		private Material originalMaterial;

		[SerializeField]
		private bool _overlayRendering;

		public bool overlayRendering
		{
			get
			{
				return _overlayRendering;
			}
			set
			{
				_overlayRendering = value;
				ApplyOverlayRenderingKeyword();
			}
		}

		protected override void Awake()
		{
			uiRenderMode = true;
			base.Awake();
		}

		public override void CriInternalUpdate()
		{
			base.CriInternalUpdate();
			if (renderMode == RenderMode.OnVisibility && !HaveRendererOwner && target != null && target.IsActive())
			{
				player.OnWillRenderObject(this);
			}
		}

		public override bool RenderTargetManualSetup()
		{
			if (target == null)
			{
				target = gameObject.GetComponent<Graphic>();
			}
			if (target == null)
			{
				UnityEngine.Debug.LogError("[CRIWARE] Missing render target for the Mana Controller component: Please add a renderer to the GameObject or specify the target manually.");
				return false;
			}
			originalMaterial = target.materialForRendering;
			if (!useOriginalMaterial)
			{
				target.enabled = false;
			}
			return true;
		}

		public override void RenderTargetManualFinalize()
		{
			if (target != null)
			{
				target.material = originalMaterial;
				if (!useOriginalMaterial)
				{
					target.enabled = false;
				}
			}
			originalMaterial = null;
		}

		protected override void OnMaterialAvailableChanged()
		{
			ApplyOverlayRenderingKeyword();
			if (target == null)
			{
				return;
			}
			if (isMaterialAvailable)
			{
				target.material = material;
				target.enabled = true;
				return;
			}
			target.material = originalMaterial;
			if (!useOriginalMaterial)
			{
				target.enabled = false;
			}
		}

		protected override void OnMaterialUpdated()
		{
			ApplyOverlayRenderingKeyword();
		}

		public void ApplyOverlayRenderingKeyword()
		{
			if (!(material == null))
			{
				if (_overlayRendering)
				{
					material.EnableKeyword("CRI_OVERLAY_RENDERING");
				}
				else
				{
					material.DisableKeyword("CRI_OVERLAY_RENDERING");
				}
			}
		}
	}
}
