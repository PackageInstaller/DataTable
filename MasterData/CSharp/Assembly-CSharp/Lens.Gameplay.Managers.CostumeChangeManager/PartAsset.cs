using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class PartAsset : ScriptableObject
{
	[Flags]
	public enum PartType
	{
		none = 0,
		cloth = 2,
		hair = 4,
		ear = 8,
		eye = 0x10,
		eyebrow = 0x20,
		eyelash = 0x40,
		headdress = 0x80,
		mouth = 0x100,
		tail = 0x200,
		waistdress = 0x400,
		head = 0x800,
		body = 0x1000,
		animear = 0x2000,
		shadowproxy = 0x4000,
		face = eyebrow | eyelash | mouth | head,
		biologyFace = ear | eyelash | mouth | head,
		all = face | cloth | hair | ear | eye | headdress | tail | waistdress | body
	}

	public enum EyeType
	{
		eyel = 2,
		eyer = 4
	}

	public enum LodLv
	{
		None = -2,
		extra = -1,
		lod0 = 0,
		lod1 = 1,
		lod2 = 2,
		lod3 = 3,
		lod4 = 4,
		lod5 = 5,
		extramobile = 10
	}

	public const string MESH_EYE_LEFT = "mesh_eyel";

	public const string MESH_EYE_RIGHT = "mesh_eyer";

	public const string MESH_EYE = "mesh_eye";

	public const string MESH_HAIR = "mesh_hair";

	public PartType partType;

	public string partName = "";

	public MeshData[] meshDatas = new MeshData[0];

	public LodLv lodLv;

	public SkinQuality skinQuality;
}
