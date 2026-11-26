using System;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
public class CardLayoutData
{
	public Vector2Int position;

	public EKiboLinkCardType cardType;

	public int cardId;

	public CardLayoutData()
	{
		position = Vector2Int.zero;
		cardType = EKiboLinkCardType.None;
		cardId = 0;
	}

	public CardLayoutData(Vector2Int pos, EKiboLinkCardType type, int id)
	{
		position = pos;
		cardType = type;
		cardId = id;
	}
}
