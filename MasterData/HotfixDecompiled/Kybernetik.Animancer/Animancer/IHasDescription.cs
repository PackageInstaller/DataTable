namespace Animancer
{
	public interface IHasDescription
	{
		void AppendDescription(StringBuilder text, string separator = "\n");
	}
}
