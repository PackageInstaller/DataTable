namespace Azur.Gameplay.WorldElapse;

public interface IElapseSlot
{
	void Create(ETimePauseTypeFlag flag);

	void Destroy();

	void Pause();

	void Resume();

	void InScale(float scale);

	void OutScale(float scale);

	void RestoreDefault();
}
