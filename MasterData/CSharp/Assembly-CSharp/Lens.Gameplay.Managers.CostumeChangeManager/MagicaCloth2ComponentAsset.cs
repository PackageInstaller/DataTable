using System;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2ComponentAsset : ScriptableObject
{
	[Header("基础配置")]
	public string nodeName;

	public int nodeHash;

	public MagicaCloth.EMagicClothType magicClothType;

	public ClothProcess.ClothType clothType;

	[Header("骨骼配置(BoneCloth/BoneSpring用)")]
	public int[] useTranHashList;

	public Vector3[] useTranPosList;

	public Quaternion[] useTranQuaList;

	public Vector3[] useTranScaleList;

	public int[] rootTranHashList;

	public RenderSetupData.BoneConnectionMode connectionMode;

	[Header("渲染配置(MeshCloth用)")]
	public int[] rendererHashList;

	public ClothMeshWriteMode meshWriteMode;

	[Header("约束配置")]
	public int[] colliderHashList;

	public ClothSerializeData clothSerializeData;

	public SelectionData selectionData;

	[Header("世界影响")]
	public int worldInfluenceHash;
}
