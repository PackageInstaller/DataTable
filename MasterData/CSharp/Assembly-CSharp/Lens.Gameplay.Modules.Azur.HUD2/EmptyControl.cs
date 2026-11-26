using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public class EmptyControl : IClass, IHUDAttachmentControl
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public HUDAttachmentElement m_Element { get; set; }

	public void OnReset()
	{
	}
}
