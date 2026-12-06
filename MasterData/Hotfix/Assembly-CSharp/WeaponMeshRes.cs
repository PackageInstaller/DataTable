using UnityEngine;

[DisallowMultipleComponent]
public class WeaponMeshRes : MeshResBase
{
	public void COLDJCAAFOG(GameObject DAKLEAABHML)
	{
		WeaponMeshRes weaponMeshRes = DAKLEAABHML.GGIKAPJFCNL<WeaponMeshRes>();
		weaponMeshRes.MeshResList.Clear();
		foreach (MeshResItem meshRes in MeshResList)
		{
			weaponMeshRes.MeshResList.Add(meshRes);
		}
	}
}
