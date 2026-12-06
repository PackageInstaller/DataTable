using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF.DarKov.ECS;

[DisplayName("玩家使用武器")]
[MenuCategory("DarKovTimeline")]
public class ESPlayerWeaponAsset : ESPlayableAssetBase
{
	[SerializeField]
	private ESPlayerWeaponBehaviour _playerWeaponBehaviour = new ESPlayerWeaponBehaviour();

	public override string displayName => "玩家使用武器";

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		return ScriptPlayable<ESPlayerWeaponBehaviour>.Create(AGPJGJBJACB, _playerWeaponBehaviour);
	}
}
