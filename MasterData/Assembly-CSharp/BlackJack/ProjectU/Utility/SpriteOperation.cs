using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Utility;

public class SpriteOperation : MonoBehaviour
{
	public List<Image> SpriteToSet = new List<Image>();

	public List<Sprite> Sprites = new List<Sprite>();

	public void SetSprite(int p1)
	{
		if (p1 >= 0 && p1 < Sprites.Count)
		{
			for (int i = 0; i < SpriteToSet.Count; i++)
			{
				SpriteToSet.get_Item(i).sprite = Sprites.get_Item(p1);
			}
		}
	}
}
