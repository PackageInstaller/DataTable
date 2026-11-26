using System;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
public class CardData
{
	public EKiboLinkCardType cardType;

	public Vector2Int position;

	public EKiboLinkCardState state;

	public int cardId;

	public CardData()
	{
		cardType = EKiboLinkCardType.None;
		position = Vector2Int.zero;
		state = EKiboLinkCardState.Normal;
		cardId = 0;
	}

	public CardData(EKiboLinkCardType type, Vector2Int pos, int id)
	{
		cardType = type;
		position = pos;
		state = EKiboLinkCardState.Normal;
		cardId = id;
	}

	public bool IsSameType(CardData other)
	{
		if (other == null)
		{
			return false;
		}
		if (cardType == other.cardType)
		{
			return cardType != EKiboLinkCardType.None;
		}
		return false;
	}

	public bool CanBeSelected()
	{
		if (state != EKiboLinkCardState.Normal)
		{
			return state == EKiboLinkCardState.Hover;
		}
		return true;
	}

	public bool IsRemoved()
	{
		return state == EKiboLinkCardState.Removed;
	}
}
