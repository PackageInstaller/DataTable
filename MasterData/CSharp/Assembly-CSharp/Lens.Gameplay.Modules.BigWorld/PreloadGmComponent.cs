using System;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadGmComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadGmComponent";

	public void Preload(int entityID, EntityManager.CreateGmData data, Action onStoreOver)
	{
		try
		{
			EntityID = entityID;
			configID = data.configID;
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.configID);
			PreloadFsm(data2.fsmconfig[0]);
			PreloadCharacterControlConfig(data2.characterControl[0]);
			PreloadModel(data2.model[0]);
			PreloadAnimatorController(data2.animatorConfig[1]);
			Build(() =>
			{
				onStoreOver();
			});
		}
		catch (Exception exception)
		{
			Build(() =>
			{
				onStoreOver();
			});
			LogManager.LogError($"Enemy:[{data.configID}] 预加载失败，错误原因见下条");
			Debug.LogException(exception);
			throw;
		}
	}
}
