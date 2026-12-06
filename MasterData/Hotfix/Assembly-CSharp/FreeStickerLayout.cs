using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FreeStickerLayout
{
	public int version = 1;

	public uint furnitureId;

	public uint backgroundId;

	public Vector2 size;

	public List<FreeStickerPlacement> placements = new List<FreeStickerPlacement>();
}
