using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapCollectionItemNode : MapNode
{
	public CanvasGroup canvasGroup;

	public int worldCollectionId;

	public GameObject nodeIconBg;

	public MapCollectionItemNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapCollectionItemNode.prefab";
	}

	public MapCollectionItemNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapCollectionItemNode.prefab";
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		Transform transform = go.transform.Find("aniRoot/nodeIconBg");
		GameObject gameObject = trans.Find("aniRoot/nodeIconBg/nodeIcon").gameObject;
		btnNode = go.GetComponent<LButton>();
		imgNodeP = go.GetComponent<LImage>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		imgNode = gameObject.GetComponent<LImage>();
		imgNodeBg = transform.GetComponent<LImage>();
		canvasGroup = go.GetComponent<CanvasGroup>();
		location = trans.Find("aniRoot/nodeIconBg/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		nodeIconBg = go.transform.Find("aniRoot/nodeIconBg")?.gameObject;
		if (iconPath.Length > 0)
		{
			imgNode.LoadSprite(iconPath);
		}
		trans.Reset(parent);
		ResetBigMip();
	}

	public override void ResetBigMip()
	{
		if (!IsMiniMap)
		{
			if ((bool)nodeIconBg)
			{
				nodeIconBg.transform.localScale = Vector3.one;
			}
			if (btnNode != null)
			{
				btnNode.enabled = true;
			}
			if (imgNodeP != null)
			{
				imgNodeP.raycastTarget = true;
			}
		}
	}

	public override void SetSize(Vector2 size)
	{
		if ((bool)nodeIconBg)
		{
			nodeIconBg.transform.localScale = new Vector3(0.5f, 0.5f);
		}
	}

	public override void RefreshLockState()
	{
		isUnlock = true;
	}

	public override void OnReset()
	{
		base.OnReset();
		canvasGroup = null;
	}
}
