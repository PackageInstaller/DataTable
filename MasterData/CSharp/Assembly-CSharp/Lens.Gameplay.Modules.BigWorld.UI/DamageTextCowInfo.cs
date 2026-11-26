using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextCowInfo : IClass
{
	public enum ECowType
	{
		NormalText,
		CritEnglish,
		RestrainEffect
	}

	public List<DamageTextCharacter> textCharacters = new List<DamageTextCharacter>(12);

	public ECowType cowType;

	public int Count => textCharacters.Count;

	public float uvWidth { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(Func<int, int, int> OnGetSpacingCompensation)
	{
		for (int i = 0; i < Count; i++)
		{
			DamageTextCharacter damageTextCharacter = textCharacters.get_Item(i);
			if (i > 0)
			{
				DamageTextCharacter damageTextCharacter2 = textCharacters.get_Item(i - 1);
				int? num = OnGetSpacingCompensation?.Invoke(damageTextCharacter2.uvIndex, damageTextCharacter.uvIndex);
				if (num.HasValue)
				{
					damageTextCharacter2.spaceX += num.Value;
				}
			}
			if (damageTextCharacter.uvIndex != 112)
			{
				uvWidth += damageTextCharacter.uv.x * 1024f + damageTextCharacter.spaceX;
			}
		}
		uvWidth /= 2f;
	}

	public void OnReset()
	{
		for (int i = 0; i < textCharacters.Count; i++)
		{
			ClassManager.Free(textCharacters.get_Item(i));
		}
		textCharacters.Clear();
		uvWidth = 0f;
	}
}
