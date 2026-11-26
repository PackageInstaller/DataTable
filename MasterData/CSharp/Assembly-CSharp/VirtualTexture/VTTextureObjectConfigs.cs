using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class VTTextureObjectConfigs
{
	public int2 RTSize;

	public int2 TexSize;

	public int2 TileNum;

	public int MaxMip;

	public float MipBias;

	public uint[] Offsets;

	public int MaxValidOffsetIndex;

	public Vector4 GetUVInIT(int ITSize)
	{
		MortonCode.Decode(Offsets[0], out var x, out var y);
		float num = 1f / (float)ITSize;
		return new Vector4((float)TileNum.x * num, (float)TileNum.y * num, (float)x * num, (float)y * num);
	}
}
