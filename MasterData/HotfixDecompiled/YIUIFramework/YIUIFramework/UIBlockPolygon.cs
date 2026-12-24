namespace YIUIFramework
{
	[RequireComponent(typeof(PolygonCollider2D))]
	public sealed class UIBlockPolygon : Graphic, ICanvasRaycastFilter
	{
		private PolygonCollider2D polygon;

		public override bool raycastTarget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2750))
				{
					return WrappersManagerImpl.GetPatch(2750).__Gen_Wrap_21(this);
				}
				return true;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2751))
				{
					WrappersManagerImpl.GetPatch(2751).__Gen_Wrap_22(this, value);
				}
			}
		}

		public override Texture mainTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2752))
				{
					return WrappersManagerImpl.GetPatch(2752).__Gen_Wrap_179(this);
				}
				return null;
			}
		}

		public override Material materialForRendering
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2753))
				{
					return WrappersManagerImpl.GetPatch(2753).__Gen_Wrap_180(this);
				}
				return null;
			}
		}

		private PolygonCollider2D Polygon
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2754))
				{
					return WrappersManagerImpl.GetPatch(2754).__Gen_Wrap_545(this);
				}
				if (polygon == null)
				{
					polygon = GetComponent<PolygonCollider2D>();
					Physics2D.Simulate(0f);
				}
				return polygon;
			}
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			if (WrappersManagerImpl.IsPatched(2755))
			{
				return WrappersManagerImpl.GetPatch(2755).__Gen_Wrap_183(this, screenPoint, eventCamera);
			}
			if (eventCamera != null)
			{
				if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, screenPoint, eventCamera, out var worldPoint))
				{
					return Polygon.OverlapPoint(worldPoint);
				}
				return false;
			}
			return Polygon.OverlapPoint(screenPoint);
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			if (WrappersManagerImpl.IsPatched(2756))
			{
				WrappersManagerImpl.GetPatch(2756).__Gen_Wrap_12(this, vh);
			}
			else
			{
				vh.Clear();
			}
		}

		public override void SetAllDirty()
		{
			if (WrappersManagerImpl.IsPatched(2757))
			{
				WrappersManagerImpl.GetPatch(2757).__Gen_Wrap_11(this);
			}
		}

		public override void SetLayoutDirty()
		{
			if (WrappersManagerImpl.IsPatched(2758))
			{
				WrappersManagerImpl.GetPatch(2758).__Gen_Wrap_11(this);
			}
		}

		public override void SetVerticesDirty()
		{
			if (WrappersManagerImpl.IsPatched(2759))
			{
				WrappersManagerImpl.GetPatch(2759).__Gen_Wrap_11(this);
			}
		}

		public override void SetMaterialDirty()
		{
			if (WrappersManagerImpl.IsPatched(2760))
			{
				WrappersManagerImpl.GetPatch(2760).__Gen_Wrap_11(this);
			}
		}

		public bool <>iFixBaseProxy_get_raycastTarget()
		{
			return base.raycastTarget;
		}

		public void <>iFixBaseProxy_set_raycastTarget(bool P0)
		{
			base.raycastTarget = P0;
		}

		public Texture <>iFixBaseProxy_get_mainTexture()
		{
			return base.mainTexture;
		}

		public Material <>iFixBaseProxy_get_materialForRendering()
		{
			return base.materialForRendering;
		}

		public void <>iFixBaseProxy_OnPopulateMesh(VertexHelper P0)
		{
			base.OnPopulateMesh(P0);
		}

		public void <>iFixBaseProxy_SetAllDirty()
		{
			base.SetAllDirty();
		}

		public void <>iFixBaseProxy_SetLayoutDirty()
		{
			base.SetLayoutDirty();
		}

		public void <>iFixBaseProxy_SetVerticesDirty()
		{
			base.SetVerticesDirty();
		}

		public void <>iFixBaseProxy_SetMaterialDirty()
		{
			base.SetMaterialDirty();
		}
	}
}
