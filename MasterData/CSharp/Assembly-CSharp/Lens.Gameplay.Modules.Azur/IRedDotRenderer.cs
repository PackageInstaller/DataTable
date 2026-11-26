using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public interface IRedDotRenderer : IClass
{
	string id { get; set; }

	void Bind(RedDotRenderConfig config);

	void RefreshState(bool state);

	void Release();

	GameObject GetRenderGO();
}
