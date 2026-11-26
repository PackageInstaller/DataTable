namespace Lens.Gameplay.Managers;

internal interface IAceProjectProvider
{
	AceRuntimeOptions Options { get; }

	IAceMobileSdkBridge CreateMobileSdkBridge();

	IAcePcSdkBridge CreatePcSdkBridge();
}
