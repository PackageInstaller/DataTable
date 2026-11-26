using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundRuntimeBlob
{
	public int baseTileSize;

	public string[] levelNames;

	public SoundBlockRuntime[] blocks;

	public SoundRuntime[] sounds;

	public SoundAreaRuntime[] areas;

	public SoundObstructionRuntime[] obstructions;

	public MultiSoundGroupRuntime[] multiSoundGroups;

	public int[] blockSoundIndices;

	public int[] blockAreaIndices;

	public int[] blockObstructionIndices;

	public int[] multiGroupSoundIndices;

	public int[] areaSoundIndices;

	public Vector3[] areaPoints;

	public int[] curveSoundIndices;

	public CurveRuntimeInfo[] curves;

	public int[] blockCurveIndices;

	public BlockCurveRange[] blockCurveRanges;
}
