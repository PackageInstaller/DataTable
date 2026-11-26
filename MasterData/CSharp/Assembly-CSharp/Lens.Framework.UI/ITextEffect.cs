using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public interface ITextEffect
{
	MonoBehaviour ThisMono { get; }

	Text TextComponent { get; }

	bool Paused { get; }

	void SetPause(bool ifPause);

	void Play();

	void Stop();
}
