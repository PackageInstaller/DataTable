using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
public class BaseChangeStateNode : BasePlayableFlowNode
{
	[SerializeField]
	protected int m_SubObjectIndex;

	public PlayableObject SubObject
	{
		get
		{
			PlayableUnit playable = Playable;
			if (playable == null)
			{
				return null;
			}
			if (m_SubObjectIndex >= 0)
			{
				PlayableObject playableObject = playable.FindPlayableObject(m_SubObjectIndex);
				if (playableObject != null)
				{
					return playableObject;
				}
			}
			return null;
		}
	}

	public PlayableObjectBase PlayableObject
	{
		get
		{
			if (m_SubObjectIndex != 0)
			{
				PlayableUnit playable = Playable;
				if (playable != null && playable.TryGetPlayableObject(m_SubObjectIndex, out var target))
				{
					return target;
				}
			}
			return null;
		}
	}
}
