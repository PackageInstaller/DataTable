using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(BoxCollider))]
public class AirBoxDropEditTool : MonoBehaviour
{
	[Header("组ID")]
	public int GroupID;

	[Header("归属队伍ID， -1为不指定")]
	public int TeamId = -1;

	[Header("是否显示特效")]
	public bool ShowEffect = true;

	[Header("对同队伍玩家阻挡类型")]
	public AirBoxBlockType PlayerBlockType = AirBoxBlockType.OnlyEnter;

	[Header("对怪物阻挡类型")]
	public AirBoxBlockType MonsterBlockType = AirBoxBlockType.OnlyEnter;

	[Header("对友方队伍阻挡类型")]
	[HideInInspector]
	public AirBoxBlockType FirendTeamBlockType = AirBoxBlockType.BothBlock;

	[Header("对敌方队伍阻挡类型")]
	public AirBoxBlockType EnemyTeamBlockType = AirBoxBlockType.BothBlock;

	public Vector2[] TillingScaleArr = new Vector2[4];

	public Vector2[] TillingOffsetArr = new Vector2[4];

	[ContextMenu("SetScaleOffset")]
	public void SetScaleOffset()
	{
		BoxCollider component = transform.GetComponent<BoxCollider>();
		if (!(null == component))
		{
			Vector3 vector = Vector3.Scale(Vector3.Scale(component.size, transform.lossyScale), new Vector3(0.1f, 0.1f, 0.1f));
			TillingScaleArr[0] = new Vector2(vector.z, vector.y);
			TillingScaleArr[1] = new Vector2(vector.z, vector.y);
			TillingScaleArr[2] = new Vector2(vector.x, vector.y);
			TillingScaleArr[3] = new Vector2(vector.x, vector.y);
			for (int i = 0; i < 4; i++)
			{
				TillingOffsetArr[i] = 0.5f * Vector2.one - 0.5f * TillingScaleArr[i];
			}
		}
	}
}
