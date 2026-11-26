using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapNpcNode : MapNode
{
	public Vector3 tmpPos;

	public MapNpcNode()
	{
	}

	public MapNpcNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		base.Generate(parent, bIsMiniMap);
		tmpPos = configPos;
	}

	private Vector3 GetNpcRealPosition()
	{
		AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(sceneId, id, out var pos);
		if (pos == Vector3.negativeInfinity)
		{
			pos = WorldHelper.GetWorldNpcBornPos(id, sceneId);
		}
		return new Vector3(pos.x, pos.y, pos.z);
	}

	private bool CheckPosIsValid(Vector3 pos)
	{
		if (pos.x == 0f && pos.y == 0f && pos.z == 0f)
		{
			return false;
		}
		if (pos == Vector3.negativeInfinity)
		{
			return false;
		}
		return true;
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!base.CheckShow(mapData) || !CheckPosIsValid(npcRealPosition))
		{
			return false;
		}
		return AzurWorld.worldNpcMgr.ShouldShowNpcOnMapIcon(sceneId, id);
	}

	public override Vector3 GetNodePos()
	{
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!CheckPosIsValid(npcRealPosition))
		{
			return configPos;
		}
		return npcRealPosition;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (trans == null || !trans.gameObject.activeSelf)
		{
			return;
		}
		Vector3 npcRealPosition = GetNpcRealPosition();
		if (!CheckPosIsValid(npcRealPosition))
		{
			SetShow(false);
			configPos = tmpPos;
			return;
		}
		configPos = npcRealPosition;
		if (!isShow)
		{
			SetShow(true);
		}
		if (trans != null && !trans.Equals(null))
		{
			Vector3 vector = mapData.WorldToLocal(npcRealPosition);
			trans.SetAnchoredPosition(vector.x, vector.y);
			float num = 1f / mapData.imgScale;
			trans.SetScale(num, num, num);
		}
	}
}
