using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public interface IShaderEffectHolder
{
	Action<IShaderEffectHolder> RemoveHolderShaderEffectDelegate { get; set; }

	void PendingShaderEffect(FMaterialLerpSetData setData);

	List<FMaterialLerpSetData> GetPendingData();

	void ClearPendingData();

	List<FShaderEffectHandle> GetRemovalData();

	Dictionary<FShaderEffectHandle, LerpEffectCtrl> GetCurrentShaderEffectDic();

	bool ShaderEffectEnabled();

	FShaderEffectHandle OuterSetShaderEffect(FOuterSetShaderEffectData outerSetData, Material[] materials = null);

	void AddRemovalShaderEffect(FShaderEffectHandle handle);

	uint GetOwner();
}
