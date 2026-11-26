public interface IServiceUpdate : IService
{
	float updateFrequency { get; }

	void OnUpdate(float deltaTime);

	void ClearPauseData();
}
