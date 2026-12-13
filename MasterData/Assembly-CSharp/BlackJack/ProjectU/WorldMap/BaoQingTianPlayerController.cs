using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class BaoQingTianPlayerController : WorldMapPlayerController
{
	public new static BaoQingTianPlayerController CreateMapPlayerController(int _1, Transform _1, WorldMapTaskBase _1)
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/WorldMap/BaoQingTianMap/BaoQingTianMap_Player.prefab");
		if (resource == null)
		{
			Debug.LogError("in CreateMapPlayerController , asset error !");
			return null;
		}
		BaoQingTianPlayerController baoQingTianPlayerController = GameObjectUtility.AddControllerToGameObject<BaoQingTianPlayerController>(GameObjectUtility.CreateObject(resource, _1).gameObject);
		baoQingTianPlayerController.Init(_1);
		return baoQingTianPlayerController;
	}

	public override void UpdatePlayerIcon()
	{
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(100100700);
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
