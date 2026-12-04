using System;
using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

[Serializable]
public struct ParticleSystemSerializationContext
{
	public Transform customSimulationSpace;

	public Mesh[] meshes;

	public Material material;

	public Texture2D shapeTexture;

	public Mesh shapeMesh;

	public Sprite shapeSprite;

	public Transform[] collisionPlanes;

	public Sprite[] textureSheetAnimationSprites;
}
