using UnityEngine;

[DisallowMultipleComponent]
public sealed class TaiWuMapTileLayerOffset : MonoBehaviour
{
	[SerializeField]
	private int siblingOffset;

	public int SiblingOffset
	{
		get
		{
			return siblingOffset;
		}
		set
		{
			siblingOffset = value;
		}
	}
}
