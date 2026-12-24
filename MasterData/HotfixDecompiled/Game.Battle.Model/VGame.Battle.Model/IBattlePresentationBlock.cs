namespace VGame.Battle.Model
{
	public interface IBattlePresentationBlock
	{
		bool WaitForReplay(Scene scene);

		void BeforeReplay();

		void Release();
	}
}
