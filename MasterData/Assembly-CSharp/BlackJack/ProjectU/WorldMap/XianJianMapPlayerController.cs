using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class XianJianMapPlayerController : WorldMapPlayerController
{
	public static XianJianMapPlayerController CreateXianJianMapPlayerController(int p1, Transform p2, WorldMapTaskBase p3)
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/WorldMap_Player_02.prefab");
		if (resource == null)
		{
			Debug.LogError("in CreateMapPlayerController , asset error !");
			return null;
		}
		XianJianMapPlayerController xianJianMapPlayerController = GameObjectUtility.AddControllerToGameObject<XianJianMapPlayerController>(GameObjectUtility.CreateObject(resource, p2).gameObject);
		xianJianMapPlayerController.Init(p3);
		return xianJianMapPlayerController;
	}

	public override void UpdatePlayerIcon()
	{
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(100200000);
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "PlayerIcon");
		if (gameObject != null)
		{
			SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
			}
		}
	}
}
