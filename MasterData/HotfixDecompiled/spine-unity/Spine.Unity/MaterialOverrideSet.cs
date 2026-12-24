namespace Spine.Unity
{
	[Serializable]
	public class MaterialOverrideSet
	{
		public string name;

		[SerializeField]
		protected List<Material> dictionaryKeys = new List<Material>();

		[SerializeField]
		protected List<Material> dictionaryValues = new List<Material>();

		public MaterialOverrideSet(string name)
		{
			this.name = name;
		}

		public MaterialOverrideSet(MaterialOverrideSet src)
		{
			name = src.name;
			dictionaryKeys = new List<Material>(src.dictionaryKeys);
			dictionaryValues = new List<Material>(src.dictionaryValues);
		}

		public void AddOverride(Material originalMaterial, Material overrideMaterial)
		{
			dictionaryKeys.Add(originalMaterial);
			dictionaryValues.Add(overrideMaterial);
		}

		public void RemoveOverride(Material originalMaterial)
		{
			int num = dictionaryKeys.IndexOf(originalMaterial);
			if (num >= 0)
			{
				dictionaryKeys.RemoveAt(num);
				dictionaryValues.RemoveAt(num);
			}
		}

		public void SetOverride(Material originalMaterial, Material overrideMaterial)
		{
			int num = dictionaryKeys.IndexOf(originalMaterial);
			if (num < 0)
			{
				dictionaryKeys.Add(originalMaterial);
				dictionaryValues.Add(overrideMaterial);
			}
			else
			{
				dictionaryValues[num] = overrideMaterial;
			}
		}

		public void ApplyOverrideTo(Material[] materials)
		{
			if (dictionaryKeys.Count == 0)
			{
				return;
			}
			int i = 0;
			for (int num = materials.Length; i < num; i++)
			{
				int num2 = dictionaryKeys.IndexOf(materials[i]);
				if (num2 >= 0)
				{
					materials[i] = dictionaryValues[num2];
				}
			}
		}
	}
}
