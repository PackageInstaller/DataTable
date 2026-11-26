using UnityEngine;

namespace Lens.Framework.Managers;

public interface ITextureLoadProvider
{
	Sprite LoadSprite(string path);

	void ReleaseSprite(Sprite sprite);
}
