using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleEnterSceneComponent : IDungeonComponent, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleEnterScene;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
		_ = data is MultipleEnterSceneExecuteData;
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
	}
}
