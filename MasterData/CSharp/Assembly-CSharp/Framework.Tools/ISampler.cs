using UnityEngine;

namespace Framework.Tools;

public interface ISampler
{
	void Initialize();

	void Sample(Vector3 position, Vector3 rotation);

	void Stop();
}
