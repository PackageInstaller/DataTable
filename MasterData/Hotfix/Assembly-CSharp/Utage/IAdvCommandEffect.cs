namespace Utage;

public interface IAdvCommandEffect
{
	void OnEffectFinalize();

	void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager);
}
