namespace Animancer
{
	public interface IPolymorphicReset : IPolymorphic
	{
		void Reset(object oldValue = null);
	}
}
