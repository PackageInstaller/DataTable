public interface IUndo
{
	void Undo(PerformData performData);

	void Record();
}
