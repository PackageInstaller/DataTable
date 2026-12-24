namespace YIUIFramework
{
	public class UIBlock : Graphic, ICanvasRaycastFilter
	{
		public override bool raycastTarget
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2740))
				{
					return WrappersManagerImpl.GetPatch(2740).__Gen_Wrap_21(this);
				}
				return true;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2741))
				{
					WrappersManagerImpl.GetPatch(2741).__Gen_Wrap_22(this, value);
				}
			}
		}

		public override Texture mainTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2742))
				{
					return WrappersManagerImpl.GetPatch(2742).__Gen_Wrap_179(this);
				}
				return null;
			}
		}

		public override Material materialForRendering
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2743))
				{
					return WrappersManagerImpl.GetPatch(2743).__Gen_Wrap_180(this);
				}
				return null;
			}
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			if (WrappersManagerImpl.IsPatched(2744))
			{
				return WrappersManagerImpl.GetPatch(2744).__Gen_Wrap_183(this, screenPoint, eventCamera);
			}
			return true;
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			if (WrappersManagerImpl.IsPatched(2745))
			{
				WrappersManagerImpl.GetPatch(2745).__Gen_Wrap_12(this, vh);
			}
			else
			{
				vh.Clear();
			}
		}

		public override void SetAllDirty()
		{
			if (WrappersManagerImpl.IsPatched(2746))
			{
				WrappersManagerImpl.GetPatch(2746).__Gen_Wrap_11(this);
			}
		}

		public override void SetLayoutDirty()
		{
			if (WrappersManagerImpl.IsPatched(2747))
			{
				WrappersManagerImpl.GetPatch(2747).__Gen_Wrap_11(this);
			}
		}

		public override void SetVerticesDirty()
		{
			if (WrappersManagerImpl.IsPatched(2748))
			{
				WrappersManagerImpl.GetPatch(2748).__Gen_Wrap_11(this);
			}
		}

		public override void SetMaterialDirty()
		{
			if (WrappersManagerImpl.IsPatched(2749))
			{
				WrappersManagerImpl.GetPatch(2749).__Gen_Wrap_11(this);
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
