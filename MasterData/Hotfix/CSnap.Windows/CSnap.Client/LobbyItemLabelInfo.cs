using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class LobbyItemLabelInfo
{
	public int tagId;

	public GameObject gObj;

	public EItemLabelType type;

	private Transform parent;

	private SkinLabelItemView itemView;

	public LobbyItemLabelInfo(int tagId, EItemLabelType type, Transform parent)
	{
		this.tagId = tagId;
		this.type = type;
		this.parent = parent;
	}

	public void RecycleTagGO()
	{
		if (gObj != null)
		{
			AssetFacade4Lobby.DestroyGameObject(gObj);
		}
	}

	public void RefreshTagGO()
	{
		RecycleTagGO();
		SkinQualityLabel skinQualityLabel = PbConfigManager.GetTables().TbSkinQualityLabel.Get(tagId);
		if (skinQualityLabel != null)
		{
			gObj = AssetFacadeAdapter.InstantiateGameObject(skinQualityLabel.PrefabPath, parent);
			itemView = gObj?.GetComponent<SkinLabelItemView>();
			if (itemView != null)
			{
				itemView.SetShowType(type, skinQualityLabel);
			}
		}
	}
}
