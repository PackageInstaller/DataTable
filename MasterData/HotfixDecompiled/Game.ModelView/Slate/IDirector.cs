namespace Slate
{
	public interface IDirector
	{
		Camera camera { get; }

		IEnumerable<IDirectable> children { get; }

		GameObject context { get; }

		float length { get; }

		float currentTime { get; set; }

		float previousTime { get; }

		float playbackSpeed { get; set; }

		bool isActive { get; }

		bool isPaused { get; }

		bool isReSampleFrame { get; }

		IEnumerable<GameObject> GetAffectedActors();

		void Play();

		void Pause();

		void Resume();

		void Resume(bool considerPauseCount);

		void Stop();

		void Sample(float time);

		void ReSample();

		void Validate();

		void SendGlobalMessage(string message, object value);
	}
}
