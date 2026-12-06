using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterConfig_meshAndMaterial
{
	[Serializable]
	public class CharacterConfig_meshAndMaterial__meshInfo
	{
		public SkinnedMeshRenderer MeshRenderer;

		public List<Material> ListMaterial = new List<Material>();
	}

	public GameObject FbxObject;

	public List<CharacterConfig_meshAndMaterial__meshInfo> ListMeshInfo = new List<CharacterConfig_meshAndMaterial__meshInfo>();
}
