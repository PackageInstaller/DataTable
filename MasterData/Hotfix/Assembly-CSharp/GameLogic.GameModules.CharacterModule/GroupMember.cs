using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CharacterModule;

public class GroupMember
{
	public CharacterAttribute ExtraAttributes;

	public int RandomEffectId;

	public int CharacterID { get; set; }

	public uint Token { get; set; }

	public float DelayTime { get; set; }

	public Vector3 MarkerPos { get; set; }

	public Quaternion MarkerRot { get; set; }

	public Character MemberChar { get; set; }

	public string DdgnExrtaInfoStr { get; set; }

	public float InitHpRatio { get; set; } = 1f;

	public float InitAttackRatio { get; set; } = 1f;

	public void Spawn(Camp camp, CharacterTag extraTrait, string groupCode)
	{
		extraTrait.Add((TagEnum)camp);
		MemberChar = Singleton<CharacterManager>.Get().CreateCharacter(CharacterID, Token, extraTrait, ExtraAttributes, MarkerPos, MarkerRot, groupCode, DdgnExrtaInfoStr);
		if (!(MemberChar != null))
		{
			return;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(MemberChar);
		if (validCombater == null || !(validCombater.Core != null))
		{
			return;
		}
		if (InitHpRatio != 1f)
		{
			if (InitHpRatio > 1f)
			{
				validCombater.MaxHp = (long)((float)validCombater.MaxHp * InitHpRatio);
				validCombater.Core.SetHp(validCombater.MaxHp, null, null, null);
			}
			else
			{
				validCombater.Core.SetHp((long)((float)validCombater.MaxHp * InitHpRatio), null, null, null);
			}
		}
		if (InitAttackRatio != 1f && validCombater.BaseAttributes != null)
		{
			int value = (int)((float)validCombater.BaseAttributes.Get(CharacterAttribKey.Attack) * InitAttackRatio);
			validCombater.BaseAttributes.Set(CharacterAttribKey.Attack, value);
		}
		if (RandomEffectId > 0)
		{
			GameData_RandomNpcEffect randomNpcEffectId = GLMisc.GetRandomNpcEffectId(RandomEffectId);
			if (randomNpcEffectId != null)
			{
				validCombater.CreateBuffGroup(randomNpcEffectId.buffGroupId);
			}
		}
	}
}
