namespace Game.Base.UniScript.TL
{
	public interface IDirector
	{
		IEnumerable<IDirectable> children { get; }

		Graph graph { get; set; }

		IActor context { get; }

		FP length { get; }

		FP currentTime { get; set; }

		FP viewLogicTime { get; }

		int currentFrame { get; }

		FP previousTime { get; }

		FP playbackSpeed { get; set; }

		bool isActive { get; }

		bool isViewActive { get; }

		bool isPaused { get; }

		bool isReSampleFrame { get; }

		bool lockFrame { get; }

		IEnumerable<IActor> GetAffectedActors();

		void Play();

		void Pause(bool inEditor = false);

		void Stop();

		void Sample(FP time);

		void ReSample();

		void Validate();
	}
}
