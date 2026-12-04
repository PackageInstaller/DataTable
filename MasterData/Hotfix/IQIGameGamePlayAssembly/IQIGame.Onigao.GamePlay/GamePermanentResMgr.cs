using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class GamePermanentResMgr : Singleton<GamePermanentResMgr>
{
	public ResLoader _resLoader;

	public TimelineAsset commonVFXAsset;

	private GamePermanentResMgr()
	{
	}

	public void Init(ResLoader loader)
	{
		_resLoader = loader;
	}

	public async UniTask Load()
	{
		commonVFXAsset = await _resLoader.LoadABAssetAwait<TimelineAsset>("Res/03_Prefabs/Common/Timeline/common_entity_vfx.playable");
		EntityDriver.commonTimeline = commonVFXAsset;
	}
}
