using System;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BoneSpringComponentAsset : BaseClothComponentAsset
{
	public float userBlendWeight;

	public PhysicsTeam.TeamUpdateMode updateMode;

	public PhysicsTeam.TeamCullingMode cullingMode;

	public int[] useTranHashList;

	public Vector3[] useTranPosList;

	public Quaternion[] useTranQuaList;

	public Vector3[] useTranScaleList;

	public int[] rootTranHashList;

	public ClothData clothData;

	public Lens.Gameplay.Tools.MagicaCloth.MeshData meshData;

	public ClothParams clothParams;

	public int worldInfluenceHash;
}
