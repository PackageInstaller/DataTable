using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class PamiLetterGroup
{
	public int groupId { get; }

	public List<PamiLetter> letters { get; } = new List<PamiLetter>();

	public bool redDot { get; private set; }

	public PamiLetterGroup(int groupId)
	{
		this.groupId = groupId;
	}

	public PamiLetterGroup AddLetter(PamiLetter letter)
	{
		int num = letters.FindIndex((PamiLetter v) => v.timestamp <= letter.timestamp);
		if (num >= 0)
		{
			letters.Insert(num, letter);
		}
		else
		{
			letters.Add(letter);
		}
		StoreManager.GetStore<PamiStore>().AddNewLetter(letter);
		redDot = redDot || letter.redDot;
		return this;
	}

	public void RefreshRedDot()
	{
		redDot = false;
		foreach (PamiLetter letter in letters)
		{
			letter.RefreshRedDot();
			if (letter.redDot)
			{
				redDot = true;
			}
		}
	}
}
