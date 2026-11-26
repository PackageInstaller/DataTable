using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapAreaBoundaryNode : MapNode
{
	public new string name;

	public int areaId;

	public MapAreaBoundaryNode()
	{
	}

	public MapAreaBoundaryNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public void SetAreaId(int areaId)
	{
		this.areaId = areaId;
	}

	public override void SetName(string name)
	{
		this.name = name;
	}

	public override string GetName()
	{
		return name;
	}

	public override int GetType()
	{
		return type;
	}

	public override void SetShow(bool canShow)
	{
		isShow = canShow;
	}

	public override void SetIsUnlock(bool isUnlock)
	{
		base.isUnlock = isUnlock;
	}

	public override void Generate(Transform parent, bool isMiniMap)
	{
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		return true;
	}

	public override void RefreshLockState()
	{
	}

	public override void RefreshState(MapBuilderData mapData)
	{
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
	}

	public override void SetSize(Vector2 size)
	{
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
	}

	public override void OnReset()
	{
	}

	public override void OnDestroy()
	{
	}
}
