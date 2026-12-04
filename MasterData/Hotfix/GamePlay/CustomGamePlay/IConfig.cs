using CSnap.Core;

namespace CustomGamePlay;

public interface IConfig
{
	void Init(World world);

	void Reset();

	void Clear();
}
