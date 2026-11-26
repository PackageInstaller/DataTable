namespace Lens.Framework;

public interface IClass
{
	uint objIndex { get; set; }

	int version { get; set; }

	void OnReset();
}
