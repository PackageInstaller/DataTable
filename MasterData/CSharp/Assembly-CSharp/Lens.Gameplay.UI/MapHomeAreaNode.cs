using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapHomeAreaNode : MapNode
{
	public GameObject goLock;

	public MapHomeAreaNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellHomeAreaNode.prefab";
	}

	public MapHomeAreaNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellHomeAreaNode.prefab";
	}

	public override void SetIsUnlock(bool _isUnlock)
	{
		if (isUnlock != _isUnlock)
		{
			isUnlock = _isUnlock;
			goLock?.ActiveTrans(!isUnlock);
			if (imgNode != null)
			{
				imgNode.color = (isUnlock ? new Color(1f, 1f, 1f, 1f) : new Color(1f, 1f, 1f, 0.7f));
			}
		}
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/nodeIcon").GetComponent<LImage>();
		goLock = trans.Find("aniRoot/lock").gameObject;
		btnNode = go.GetComponent<LButton>();
		animation = go.GetComponent<Animation>();
		location = trans.Find("aniRoot/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		trans.Reset(parent);
	}

	public override void RefreshLockState()
	{
		bool isBlockUnlock = HomeUtil.GetIsBlockUnlock(TDHomeBlockTable.GetIdByWorldMapId((int)entityId));
		SetIsUnlock(isBlockUnlock);
	}

	public void ShowUnlockEffect()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
		goLock = null;
	}
}
