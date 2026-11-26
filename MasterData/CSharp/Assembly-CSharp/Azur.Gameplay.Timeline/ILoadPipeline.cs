using Cysharp.Threading.Tasks;

namespace Azur.Gameplay.Timeline;

public interface ILoadPipeline
{
	UniTask<LoadPipelineResult> LoadAndInstantiateAsync(AssetLoadDataOption option);

	void Dispose();
}
