namespace CSnap.Client;

public interface ISubpackageDownloadUnit
{
	string UnitName { get; }

	void Start();

	void Pause();

	void Dispose();

	float GetDownloadedSize();

	float GetTotalSize();

	void Update();

	SubpackageDownloadUnitState GetSubpackageDownloadUnitState();
}
