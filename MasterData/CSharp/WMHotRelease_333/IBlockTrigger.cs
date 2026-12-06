public interface IBlockTrigger
{
	void Trigger(PerformData performData);

	int GetFocusIndex();

	GridVector GetGridPos();
}
