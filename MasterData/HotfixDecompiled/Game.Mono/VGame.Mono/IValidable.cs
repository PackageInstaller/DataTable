namespace VGame.Mono
{
	public interface IValidable
	{
		bool Removed { get; }

		bool Valid { get; }

		void MarkRemoved();
	}
}
