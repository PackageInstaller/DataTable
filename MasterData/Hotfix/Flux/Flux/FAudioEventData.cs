using System;
using CustomGamePlay;
using FluxEnum;
using UnityEngine;

namespace Flux;

[Serializable]
public struct FAudioEventData
{
	[Header("FollowEntity为True时， PlayType无效")]
	public bool FollowEntity;

	public string AudioName;

	public EAudioPlayType PlayType;

	public EMonsterAudioType AudioType;
}
