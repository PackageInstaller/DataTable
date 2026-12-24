namespace Spine
{
	public interface IHasSequence
	{
		string Path { get; set; }

		Sequence Sequence { get; }

		Color GetColor();

		void SetColor(Color color);

		void SetColor(float r, float g, float b, float a);

		void UpdateSequence();
	}
}
