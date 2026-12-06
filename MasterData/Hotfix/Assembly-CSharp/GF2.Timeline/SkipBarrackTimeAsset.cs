using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace GF2.Timeline;

public class SkipBarrackTimeAsset : PlayableAsset
{
	private ICDGGBDMDNJ _tempSkipBarrackTimeBehaviour;

	[SerializeField]
	public List<int> weaponIdList = new List<int>();

	public ICDGGBDMDNJ EEPNONGJHII()
	{
		if (_tempSkipBarrackTimeBehaviour != null)
		{
			return _tempSkipBarrackTimeBehaviour;
		}
		return null;
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ICDGGBDMDNJ template = new ICDGGBDMDNJ
		{
			CPNOHDHPICH = weaponIdList
		};
		ScriptPlayable<ICDGGBDMDNJ> scriptPlayable = ScriptPlayable<ICDGGBDMDNJ>.Create(AGPJGJBJACB, template);
		_tempSkipBarrackTimeBehaviour = scriptPlayable.GetBehaviour();
		return scriptPlayable;
	}
}
