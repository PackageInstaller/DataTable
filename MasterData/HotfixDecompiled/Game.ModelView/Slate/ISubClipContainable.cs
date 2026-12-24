namespace Slate
{
	public interface ISubClipContainable : IDirectable
	{
		float subClipOffset { get; set; }

		float subClipSpeed { get; }

		float subClipLength { get; }
	}
}
