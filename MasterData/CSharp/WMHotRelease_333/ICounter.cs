public interface ICounter
{
	void ChangeCount(int num);

	void RevertCount(int num);

	int CurrentCount();
}
