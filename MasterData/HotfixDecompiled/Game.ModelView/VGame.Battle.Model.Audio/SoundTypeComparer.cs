namespace VGame.Battle.Model.Audio
{
	public class SoundTypeComparer : IEqualityComparer<SoundType>
	{
		public bool Equals(SoundType x, SoundType y)
		{
			return x == y;
		}

		public int GetHashCode(SoundType obj)
		{
			return (int)obj;
		}
	}
}
