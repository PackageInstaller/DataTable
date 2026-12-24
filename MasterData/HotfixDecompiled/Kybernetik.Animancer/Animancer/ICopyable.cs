namespace Animancer
{
	public interface ICopyable<in T>
	{
		void CopyFrom(T copyFrom, CloneContext context);
	}
}
