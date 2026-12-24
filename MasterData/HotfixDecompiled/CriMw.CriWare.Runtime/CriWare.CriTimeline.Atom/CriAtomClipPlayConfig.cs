namespace CriWare.CriTimeline.Atom
{
	public struct CriAtomClipPlayConfig(CriAtomClipBase clip, long startTimeMs, double speedRate, bool loop)
	{
		public readonly CriAtomClipBase clip = clip;

		public readonly long startTimeMs = startTimeMs;

		public readonly double speedRate = speedRate;

		public readonly bool loop = loop;
	}
}
