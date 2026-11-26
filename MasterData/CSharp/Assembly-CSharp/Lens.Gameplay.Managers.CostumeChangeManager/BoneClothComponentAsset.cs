using System;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class BoneClothComponentAsset : BaseClothComponentAsset
{
	public float userBlendWeight;

	public PhysicsTeam.TeamUpdateMode updateMode;

	public PhysicsTeam.TeamCullingMode cullingMode;

	public PhysicsTeam.TeamSkinningMode skinningMode;

	public BoneClothTarget.ConnectionMode connectionMode;

	public float sameSurfaceAngle;

	public int[] useTranHashList;

	public Vector3[] useTranPosList;

	public Quaternion[] useTranQuaList;

	public Vector3[] useTranScaleList;

	public int[] rootTranHashList;

	public int[] colliderHashList;

	public ClothData clothData;

	public Lens.Gameplay.Tools.MagicaCloth.MeshData meshData;

	public SelectionData selectionData;

	public ClothParams clothParams;

	public int worldInfluenceHash;
}
