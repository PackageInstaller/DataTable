namespace Azur.Gameplay.WorldAbility;

public interface ITagAbilityOperationCallback
{
	bool IsTarget(ITagAbility tagAbility);

	bool IsSource(ITagAbility tagAbility);

	void OnSourceRelease(int abilityRid);

	void OnTargetActivated(int abilityRid);

	void OnTargetCancelled(int abilityRid);

	void OnTargetBlocked(int abilityRid);

	void OnTargetRestored(int abilityRid);

	void OnTargetAddResult(int abilityRid, bool isResult);

	void OnTargetDetached(int abilityRid);
}
