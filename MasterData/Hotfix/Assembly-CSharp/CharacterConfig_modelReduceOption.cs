using System;

[Serializable]
public class CharacterConfig_modelReduceOption
{
	public bool enable;

	public float simplificationStrength;

	public bool simplifyMeshLossless;

	public bool enableSmartlinking;

	public bool recalculateNormals;

	public bool preserveUVSeamEdges;

	public bool preserveUVFoldoverEdges;

	public bool preserveBorderEdges;

	public bool regardCurvature;

	public int maxIterations;

	public float aggressiveness;

	public bool useEdgeSort;
}
