namespace VGame.Mono
{
	public interface IComponentPoolable
	{
		void OnGet();

		void OnRelease();
	}
}
