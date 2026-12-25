using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[CreateAssetMenu(menuName = "BattleAsset/CharacterBatchProcessSetting")]
public class CharacterBatchProcessSetting : ScriptableObject
{
	public ECharacterBatchProcessType batchType;

	public int paramInt1;

	public List<AvatarMask> maskList = new List<AvatarMask>();
}
