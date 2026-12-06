namespace BehaviorDesigner.Runtime;

public interface IAssetLoader
{
	BehaviorSource LoadBehaviorSource(string path, BehaviorSource parentSource);

	void BattleCoreThreadStop(bool block);
}
