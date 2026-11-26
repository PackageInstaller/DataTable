using System;
using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

[Serializable]
public class DetailDescriptionModule
{
	public bool hidden;

	public List<DescParagraph> paragraphs;
}
