namespace Slate.ActionClips
{
	public class CharacterChangeMaterialAction : ActionClip
	{
		public CharMaterialController.MaterialType MaterialType;

		public Material Material;

		protected override void OnEnter()
		{
			int num = 2;
			object obj3 = default;
			int num3 = default;
			Material material2 = default;
			CharMaterialController charMaterialController = default;
			object obj = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj5;
				int num4;
				object obj4;
				switch (num)
				{
				case 3:
					obj5 = obj3;
					num4 = num3;
					obj4 = material2.ToString();
					goto IL_00f2;
				case 4:
					obj5 = obj3;
					num4 = num3;
					obj4 = null;
					goto IL_00f2;
				case 0:
					charMaterialController = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentInChildren<CharMaterialController>();
					if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 5:
				{
					((CharMaterialController)(charMaterialController)).ChangeMaterial((CharMaterialController.MaterialType)((int)MaterialType), (Material)(Material));
					CharMaterialController.MaterialType materialType = MaterialType;
					Material material = Material;
					if ((object)material == null)
					{
						material2 = material;
						num3 = (int)materialType;
						obj3 = "CharacterChangeMaterialAction materialType={0} material={1}";
						num = 4;
					}
					else
					{
						material2 = material;
						num3 = (int)materialType;
						obj3 = "CharacterChangeMaterialAction materialType={0} material={1}";
						num = 3;
					}
					break;
				}
				case 1:
					{
						Log.LogInfo((string)(obj), (CharMaterialController.MaterialType)(num2), (string)(obj2));
						return;
					}
					IL_00f2:
					obj2 = obj4;
					num2 = num4;
					obj = obj5;
					num = 1;
					break;
				}
			}
		}
	}
}
