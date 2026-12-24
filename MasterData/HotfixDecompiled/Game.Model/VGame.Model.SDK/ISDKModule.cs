namespace VGame.Model.SDK
{
	public interface ISDKModule
	{
		string ModuleName { get; }

		bool IsInitialized { get; }

		void Initialize(Scene scene);

		void Dispose();
	}
}
