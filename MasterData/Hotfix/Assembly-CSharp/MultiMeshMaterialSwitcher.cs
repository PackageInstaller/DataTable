using System;
using System.Collections.Generic;
using UnityEngine;

public class MultiMeshMaterialSwitcher : MonoBehaviour
{
	public enum AMIAAFKDOOL
	{
		Normal,
		Combat
	}

	[Serializable]
	public class MeshMaterialSet
	{
		[Tooltip("绑定的MeshRenderer组件")]
		public SkinnedMeshRenderer MeshRenderer;

		[Header("战斗材质列表")]
		public Material[] CombatMaterials;

		[Header("非战斗材质列表")]
		public Material[] NormalMaterials;

		public MeshMaterialSet()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Header("当前状态")]
	public AMIAAFKDOOL currentState;

	[Header("材质集合配置")]
	public List<MeshMaterialSet> materialSets = new List<MeshMaterialSet>();

	public event Action<bool> MFHPNNBOOGJ;

	public void GOLHGIFGEOH(bool FGKHIFFAJGE = false)
	{
		foreach (MeshMaterialSet materialSet in materialSets)
		{
			if (!(materialSet.MeshRenderer != null))
			{
				continue;
			}
			Material[] array = ((currentState == AMIAAFKDOOL.Combat) ? materialSet.CombatMaterials : materialSet.NormalMaterials);
			if (FGKHIFFAJGE)
			{
				Material[] sharedMaterials = materialSet.MeshRenderer.sharedMaterials;
				int num = array?.Length ?? 0;
				bool flag = true;
				for (int i = 0; i < sharedMaterials.Length; i++)
				{
					Material material = DFBFPIPEODI.JGDDILGAMFH(materialSet.MeshRenderer, i, sharedMaterials[i]);
					if ((i < num && material == array[i]) || DFBFPIPEODI.BOELDCCLDAD(materialSet.MeshRenderer, i, sharedMaterials[i]))
					{
						if (i < num)
						{
							sharedMaterials[i] = array[i];
							DFBFPIPEODI.IGENFLEPGAM(materialSet.MeshRenderer, i, array[i]);
						}
					}
					else
					{
						flag = false;
					}
				}
				materialSet.MeshRenderer.sharedMaterials = (flag ? array : sharedMaterials);
				if (flag)
				{
					for (int j = 0; j < num; j++)
					{
						DFBFPIPEODI.IGENFLEPGAM(materialSet.MeshRenderer, j, array[j]);
					}
				}
			}
			else
			{
				materialSet.MeshRenderer.materials = array;
			}
		}
		MFHPNNBOOGJ?.Invoke(!FGKHIFFAJGE);
	}

	public void LPPAJJGAGKC(AMIAAFKDOOL BLDCAGLHICC)
	{
		currentState = BLDCAGLHICC;
		GOLHGIFGEOH();
	}

	public void IGEIHJCLLCH()
	{
		currentState = ((currentState != AMIAAFKDOOL.Combat) ? AMIAAFKDOOL.Combat : AMIAAFKDOOL.Normal);
		GOLHGIFGEOH();
	}

	public void NALMLFBHNBK(bool FGKHIFFAJGE = false)
	{
		currentState = AMIAAFKDOOL.Normal;
		GOLHGIFGEOH(FGKHIFFAJGE);
	}
}
