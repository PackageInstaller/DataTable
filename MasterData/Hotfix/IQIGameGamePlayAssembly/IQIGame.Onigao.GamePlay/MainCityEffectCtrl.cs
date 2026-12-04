using CfgTable;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityEffectCtrl : TEffectPlayController
{
	public Transform effectRoot { get; private set; }

	public override EntityPoolGroupType groupType => EntityPoolGroupType.MainCityEntityEffect;

	protected override void OnSceneLoaded()
	{
		base.OnSceneLoaded();
		effectRoot = new GameObject("EffectRoot").transform;
		effectRoot.position = Vector3.zero;
	}

	public void ShowEffectAutoHide(Transform parent, int resCid, Vector3 offset = default(Vector3))
	{
		CfgResource cfgResource = TableCenter.resource.Get(resCid);
		ShowEffectAutoHide(parent, cfgResource.Url, offset).Forget();
	}

	public void ShowEffectOnPointAutoHide(MainCityRealityEntity entity, EntityBindPointCommonType bindPointId, int resCid, Vector3 offset = default(Vector3))
	{
		Transform bindPoint = GetBindPoint(entity, bindPointId);
		if (bindPoint != null)
		{
			CfgResource cfgResource = TableCenter.resource.Get(resCid);
			ShowEffectAutoHide(bindPoint, cfgResource.Url, offset).Forget();
		}
	}

	public void HideEffect(Entity e)
	{
		HideEntity(e);
	}
}
