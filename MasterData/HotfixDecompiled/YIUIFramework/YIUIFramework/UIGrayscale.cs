namespace YIUIFramework
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(UIMaterialEffect))]
	[ExecuteInEditMode]
	public sealed class UIGrayscale : MonoBehaviour
	{
		[SerializeField]
		[Range(0f, 255f)]
		private int grayscale;

		private UIMaterialEffect materialEffect;

		public int GrayScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2664))
				{
					return WrappersManagerImpl.GetPatch(2664).__Gen_Wrap_88(this);
				}
				return grayscale;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1208))
				{
					WrappersManagerImpl.GetPatch(1208).__Gen_Wrap_18(this, value);
				}
				else if (grayscale != value)
				{
					grayscale = value;
					Refresh();
				}
			}
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2665))
			{
				WrappersManagerImpl.GetPatch(2665).__Gen_Wrap_11(this);
			}
			else
			{
				Refresh();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2666))
			{
				WrappersManagerImpl.GetPatch(2666).__Gen_Wrap_11(this);
			}
			else if (materialEffect != null)
			{
				UIEffectMaterialKey materialKey = materialEffect.MaterialKey;
				materialKey.GrayScale = 0;
				materialEffect.MaterialKey = materialKey;
				materialEffect.MarkDirty();
			}
		}

		private void Refresh()
		{
			if (WrappersManagerImpl.IsPatched(1209))
			{
				WrappersManagerImpl.GetPatch(1209).__Gen_Wrap_11(this);
				return;
			}
			if (materialEffect == null)
			{
				materialEffect = this.GetOrAddComponent<UIMaterialEffect>();
			}
			UIEffectMaterialKey materialKey = materialEffect.MaterialKey;
			materialKey.GrayScale = (byte)grayscale;
			materialEffect.MaterialKey = materialKey;
			materialEffect.MarkDirty();
		}
	}
}
