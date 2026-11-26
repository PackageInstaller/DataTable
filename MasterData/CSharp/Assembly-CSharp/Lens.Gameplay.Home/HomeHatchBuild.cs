using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeHatchBuild : BaseHomeBuild
{
	private int curEggWorldItemId;

	private GameObject curEggGo;

	private ItemEffectControl[] curEggEffectControls;

	public HomeHatchBuild(uint blockGroupType, uint blockId)
		: base(blockGroupType, blockId)
	{
	}

	public override void RefreshBuildFromData()
	{
		base.RefreshBuildFromData();
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
		if (buildData == null)
		{
			return;
		}
		int num = 0;
		if (buildData.products.Count > 0)
		{
			uint specialGuid = buildData.products.get_Item(0).specialGuid;
			PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(specialGuid);
			if (eggData != null)
			{
				num = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)eggData.configId).worldItemId;
			}
		}
		if (curEggWorldItemId != num)
		{
			curEggWorldItemId = num;
			_RefreshEgg();
		}
	}

	private void _RefreshEgg()
	{
		_ClearEgg();
		if (curEggWorldItemId == 0)
		{
			return;
		}
		TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(curEggWorldItemId);
		if (data == null)
		{
			MJLog.LogError("World_Item id = {0} is not found", curEggWorldItemId, ELogModule.Home);
			return;
		}
		if (data.resPath == null || data.resPath.Length == 0)
		{
			MJLog.LogError("World_Item id = {0}，resPath can not be empty", curEggWorldItemId, ELogModule.Home);
			return;
		}
		curEggGo = PrefabManager.Instance.Instantiate(data.resPath[0], EAssetOperationModule.Home);
		if (curEggGo == null)
		{
			MJLog.LogError("World_Item id = {0}，resPath = {1} no exit !", curEggWorldItemId, data.resPath[0], ELogModule.Home);
			return;
		}
		curEggGo.transform.SetParent(buildNode);
		curEggGo.transform.Reset();
		curEggGo.transform.localPosition = new Vector3(0f, 0.45f, 0f);
		bool flag = !OnIsHadHideReason();
		curEggGo.SetActive(flag);
		curEggEffectControls = curEggGo.GetComponentsInChildren<ItemEffectControl>(includeInactive: true);
		for (int i = 0; i < curEggEffectControls.Length; i++)
		{
			ItemEffectControl obj = curEggEffectControls[i];
			obj.Init(curEggWorldItemId);
			obj.SetShouldBeCulled(!flag, isImmediatelyRelease: true);
		}
	}

	private void _ClearEgg()
	{
		if (curEggEffectControls != null)
		{
			for (int i = 0; i < curEggEffectControls.Length; i++)
			{
				if (curEggEffectControls[i] != null)
				{
					curEggEffectControls[i].DisposeRuntimeEffect();
				}
			}
			curEggEffectControls = null;
		}
		if (curEggGo != null)
		{
			PrefabManager.Instance.Destroy(curEggGo);
			curEggGo = null;
		}
	}

	public override void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource, bool immediately)
	{
		base.OnSetHomeEntityVisible(visible, hideSource, immediately);
		bool flag = !OnIsHadHideReason();
		curEggGo?.SetActive(flag);
		if (curEggEffectControls == null)
		{
			return;
		}
		for (int i = 0; i < curEggEffectControls.Length; i++)
		{
			if (curEggEffectControls[i] != null)
			{
				curEggEffectControls[i].SetShouldBeCulled(!flag, isImmediatelyRelease: true);
			}
		}
	}

	public override void Dispose()
	{
		_ClearEgg();
		base.Dispose();
	}
}
