namespace YIUIFramework
{
	internal static class UIEffectMaterials
	{
		private class MaterialKeyComparer : IEqualityComparer<UIEffectMaterialKey>
		{
			public bool Equals(UIEffectMaterialKey x, UIEffectMaterialKey y)
			{
				if (WrappersManagerImpl.IsPatched(2662))
				{
					return WrappersManagerImpl.GetPatch(2662).__Gen_Wrap_538(this, x, y);
				}
				return x.Equals(y);
			}

			public int GetHashCode(UIEffectMaterialKey obj)
			{
				if (WrappersManagerImpl.IsPatched(2663))
				{
					return WrappersManagerImpl.GetPatch(2663).__Gen_Wrap_539(this, obj);
				}
				return obj.GetHashCode();
			}
		}

		private class MaterialRef
		{
			private Material material;

			private int refcount;

			public Material Material
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(1216))
					{
						return WrappersManagerImpl.GetPatch(1216).__Gen_Wrap_180(this);
					}
					return material;
				}
			}

			public int RefCount
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(1214))
					{
						return WrappersManagerImpl.GetPatch(1214).__Gen_Wrap_88(this);
					}
					return refcount;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(1215))
					{
						WrappersManagerImpl.GetPatch(1215).__Gen_Wrap_18(this, value);
					}
					else
					{
						refcount = value;
					}
				}
			}

			public MaterialRef(Material material)
			{
				this.material = material;
				refcount = 1;
			}
		}

		private static Dictionary<UIEffectMaterialKey, MaterialRef> materials = new Dictionary<UIEffectMaterialKey, MaterialRef>();

		private static Dictionary<Material, UIEffectMaterialKey> lookup = new Dictionary<Material, UIEffectMaterialKey>();

		internal static Material Get(UIEffectMaterialKey key)
		{
			if (WrappersManagerImpl.IsPatched(2661))
			{
				return WrappersManagerImpl.GetPatch(2661).__Gen_Wrap_537(key);
			}
			if (materials.TryGetValue(key, out var value))
			{
				MaterialRef materialRef = value;
				int refCount = materialRef.RefCount + 1;
				materialRef.RefCount = refCount;
				return value.Material;
			}
			Material material = key.CreateMaterial();
			if (material == null)
			{
				return null;
			}
			materials.Add(key, new MaterialRef(material));
			lookup.Add(material, key);
			return material;
		}

		internal static void Free(Material material)
		{
			UIEffectMaterialKey value;
			MaterialRef value2;
			if (WrappersManagerImpl.IsPatched(1213))
			{
				WrappersManagerImpl.GetPatch(1213).__Gen_Wrap_11(material);
			}
			else if (!lookup.TryGetValue(material, out value))
			{
				UnityEngine.Debug.LogError("Can not find the material key.");
			}
			else if (!materials.TryGetValue(value, out value2))
			{
				UnityEngine.Debug.LogError("Can not find the material reference.");
			}
			else if (--value2.RefCount <= 0)
			{
				value2.Material.SafeDestroySelf();
				materials.Remove(value);
				lookup.Remove(material);
			}
		}
	}
}
