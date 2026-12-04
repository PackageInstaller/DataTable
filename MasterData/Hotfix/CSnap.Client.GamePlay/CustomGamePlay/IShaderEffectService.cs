using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public interface IShaderEffectService : IUpdateableService, IService
{
	void RegisterShaderEffectHandler(IShaderEffectHolder holder);

	void UnRegisterShaderEffectHandler(IShaderEffectHolder holder);

	void DisableShaderEffectHandlerUpdate(IShaderEffectHolder holder);

	void OnProcessShaderEffectImmediately(IShaderEffectHolder shaderEffectHolder, FMaterialLerpSetData setData);
}
