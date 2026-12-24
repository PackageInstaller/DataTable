namespace VGame.Mono
{
	public class PlantVariantProxy : MonoBehaviour
	{
		private Material defaultMat;

		public Material goldenMat;

		public SkinnedMeshRenderer goldenTarget;

		public int subMeshIndex;

		private int state = -1;

		public void Start()
		{
			defaultMat = ((Renderer)(goldenTarget)).sharedMaterials[subMeshIndex];
		}

		public void SetVariant(int variantId)
		{
			int num = ((variantId == 0) ? 1 : 3);
						goto __obf_state_89_0;
			__obf_state_89_4:
				if (variantId != 2)
				{
					goto __obf_state_89_2;
				}
				return;
			__obf_state_89_2:
				if (variantId == -1)
				{
					goto __obf_state_89_0;
				}
				return;
			__obf_state_89_3:
				if (variantId != (1))
				{
					goto __obf_state_89_4;
				}
				return;
			__obf_state_89_default:
				{
					Material[] array2 = ((Renderer)(goldenTarget)).sharedMaterials;
					array2[subMeshIndex] = goldenMat;
					((Renderer)(goldenTarget)).sharedMaterials = (array2);
					return;
				}
			__obf_state_89_0:
				{
					Material[] array = ((Renderer)(goldenTarget)).sharedMaterials;
					array[subMeshIndex] = defaultMat;
					((Renderer)(goldenTarget)).sharedMaterials = (array);
					return;
				}


		}
	}
}
