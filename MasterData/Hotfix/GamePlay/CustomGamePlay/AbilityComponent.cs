using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AbilityComponent : BaseComponent
{
	public AbilityCompData AbilityCompData;

	public bool GM_SERVER_PREDICTION_KEY_FAIL;

	public void Initialize()
	{
		AbilityCompData = CommonObjectPool.Instance().GetOneObject<AbilityCompData>();
	}

	public override void OnReset()
	{
		if (AbilityCompData != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref AbilityCompData);
		}
		GM_SERVER_PREDICTION_KEY_FAIL = false;
	}

	public void AddAbility(IAbilityCore ability)
	{
		if (ability != null)
		{
			AbilityCompData.AbilityDic.Add(ability.AbilityID, ability);
			AbilityCompData.AbilityBases.Add(ability);
		}
	}

	public void RemoveAbility(IAbilityCore ability)
	{
		if (ability != null)
		{
			AbilityCompData.AbilityDic.Remove(ability.AbilityID);
			AbilityCompData.AbilityBases.Remove(ability);
			CommonObjectPool.Instance().RecycleToPool(ref ability);
		}
	}
}
