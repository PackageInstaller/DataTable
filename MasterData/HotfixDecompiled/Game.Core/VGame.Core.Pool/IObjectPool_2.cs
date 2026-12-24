namespace VGame.Core.Pool
{
	public interface IObjectPool
	{
		object Fetch();

		void Recycle(object obj);

		void Clear();
	}
}
