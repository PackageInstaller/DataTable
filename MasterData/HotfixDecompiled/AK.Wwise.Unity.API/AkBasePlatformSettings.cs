public class AkBasePlatformSettings : ScriptableObject
{
	public virtual AkInitializationSettings AkInitializationSettings => new AkInitializationSettings();

	public virtual AkSpatialAudioInitSettings AkSpatialAudioInitSettings => new AkSpatialAudioInitSettings();

	public virtual AkCallbackManager.InitializationSettings CallbackManagerInitializationSettings => new AkCallbackManager.InitializationSettings();

	public virtual string SoundBankPersistentDataPath => null;

	public virtual string InitialLanguage => "English(US)";

	public virtual bool LoadBanksAsynchronously => false;

	public virtual bool SuspendAudioDuringFocusLoss => true;

	public virtual bool RenderDuringFocusLoss => false;

	public virtual string SoundbankPath => AkBasePathGetter.DefaultBasePath;

	public virtual AkCommunicationSettings AkCommunicationSettings => new AkCommunicationSettings();

	public virtual uint MemoryAllocationSizeLimit => 0u;

	public virtual uint MemoryDebugLevel => 0u;

	public virtual float DefaultScalingFactor => 1f;
}
