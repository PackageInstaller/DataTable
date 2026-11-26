using UnityEngine;

namespace Azur.Gameplay.Units;

public interface IHiZVisibility
{
	bool HiZEnable { get; }

	bool m_HiZVisible { get; set; }

	void OnHiZVisibilityChanged(bool _visible);

	Bounds GetBoundsWS();

	void UpdateHiZVisibility(bool _visible, bool _force = false)
	{
		if (_force || m_HiZVisible != _visible)
		{
			m_HiZVisible = _visible;
			OnHiZVisibilityChanged(_visible);
		}
	}
}
