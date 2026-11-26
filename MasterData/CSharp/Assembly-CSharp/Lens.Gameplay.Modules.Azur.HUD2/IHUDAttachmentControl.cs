using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public interface IHUDAttachmentControl : IClass
{
	HUDAttachmentElement m_Element { get; set; }

	GameObject Instance => m_Element?.m_Instance;

	void OnAttach()
	{
	}

	void Tick(float _deltaTime)
	{
	}

	void OnDetach()
	{
	}

	bool IsVisible()
	{
		return true;
	}

	bool IgnoreLayout(out HUDAnchorInfo anchorData)
	{
		anchorData = default;
		return false;
	}
}
