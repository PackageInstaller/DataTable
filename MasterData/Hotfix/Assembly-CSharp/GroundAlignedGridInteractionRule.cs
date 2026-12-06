using System;

[Serializable]
public sealed class GroundAlignedGridInteractionRule
{
	public int existingMaterialId;

	public int incomingMaterialId;

	public bool matchBothOrders = true;

	public AMEMNPCAILJ operation;

	public int resultMaterialId;
}
