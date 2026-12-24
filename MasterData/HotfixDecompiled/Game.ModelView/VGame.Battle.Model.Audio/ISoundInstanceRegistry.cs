namespace VGame.Battle.Model.Audio
{
	public interface ISoundInstanceRegistry
	{
		bool AudioLog { get; }

		void AddBindParent(int bindid, VGameSndInstance snd);

		void RemoveBindParent(int bindid, VGameSndInstance snd);

		void AddCached(int cachedId, VGameSndInstance snd);

		void Remove(VGameSndInstance snd);
	}
}
