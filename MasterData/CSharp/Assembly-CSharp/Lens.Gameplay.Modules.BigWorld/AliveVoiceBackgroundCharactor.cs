using System.Collections.Generic;
using Azur.Gameplay.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceBackgroundCharactor : AliveVoiceBase
{
	public override void CheckExecute(AliveVoiceManager.VoiceType voiceType, VarList args)
	{
		List<EntityHandle> aliveHeroesOffField = EntityManager.GetAliveHeroesOffField();
		if (aliveHeroesOffField != null && aliveHeroesOffField.Count != 0)
		{
			int index = Random.Range(0, aliveHeroesOffField.Count);
			EntityHandle entity = aliveHeroesOffField.get_Item(index);
			AliveVoiceManager.PlayVoice(voiceType, entity);
		}
	}
}
