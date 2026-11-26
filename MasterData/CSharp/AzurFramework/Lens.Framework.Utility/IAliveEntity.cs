namespace Lens.Framework.Utility;

public interface IAliveEntity
{
	IAliveData data { get; }

	bool IsValid();

	void InvokeOnCommonDamageRecordHandler(IDamageRecord damageRecord);

	void InvokeOnWeakPointChangeHandler(IEntityHandle entityHandle);

	void InvokeOnUncommonDamageRecordHandler(IDamageRecord damageRecord);
}
