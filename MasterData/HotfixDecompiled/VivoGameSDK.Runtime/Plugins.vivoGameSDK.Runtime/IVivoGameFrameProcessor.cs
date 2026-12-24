namespace Plugins.vivoGameSDK.Runtime
{
	public interface IVivoGameFrameProcessor
	{
		void CheckFrameProcessorResolution(int newRenderWidth, int newRenderHeight, int newScreenWidth, int newScreenHeight);

		void ProcessFrame(IFrameProcessorDataProvider dataProvider);
	}
}
