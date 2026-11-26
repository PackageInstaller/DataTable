using Lens.Framework;
using YooAsset;

namespace Azur.Gameplay.WorldGraph.AzurGraph;

public abstract class AzurGraphCreateDataBase : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public string GetGraphPath { get; private set; }

	public int GetConfigId { get; private set; }

	public LoadPriority GraphLoadPriority { get; private set; }

	public bool asyncLoad { get; private set; } = true;

	public void OnReset()
	{
		GetGraphPath = string.Empty;
		GetConfigId = 0;
		GraphLoadPriority = LoadPriority.High;
		asyncLoad = true;
	}

	public abstract EAzurGraphOwnerType GetGraphType();

	public void SetGraphPath(string path)
	{
		GetGraphPath = path;
	}

	public void SetConfigId(int id)
	{
		GetConfigId = id;
	}

	public void SetGraphLoadPriority(LoadPriority priority)
	{
		GraphLoadPriority = priority;
	}

	public void SetAsyncLoad(bool load)
	{
		asyncLoad = load;
	}
}
