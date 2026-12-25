using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupSelectLoopRect : LoopVerticalScrollRect
{
	public float PreLoadLength = 320f;

	protected override bool UpdateItems(Bounds p1, Bounds p2)
	{
		bool result = false;
		if (p1.min.y < p2.min.y + 1f + PreLoadLength)
		{
			float num = NewItemAtEnd();
			if (num > 0f)
			{
				if (threshold < num)
				{
					threshold = num * 1.1f;
				}
				result = true;
			}
		}
		else if (p1.min.y > p2.min.y + threshold + PreLoadLength && DeleteItemAtEnd() > 0f)
		{
			result = true;
		}
		if (p1.max.y > p2.max.y - 1f - PreLoadLength)
		{
			float num2 = NewItemAtStart();
			if (num2 > 0f)
			{
				if (threshold < num2)
				{
					threshold = num2 * 1.1f;
				}
				result = true;
			}
		}
		else if (p1.max.y < p2.max.y - threshold - PreLoadLength && DeleteItemAtStart() > 0f)
		{
			result = true;
		}
		return result;
	}
}
