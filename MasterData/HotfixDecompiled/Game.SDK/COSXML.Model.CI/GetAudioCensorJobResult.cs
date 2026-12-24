namespace COSXML.Model.CI
{
	public sealed class GetAudioCensorJobResult : CosDataResult<AudioCensorResult>
	{
		public AudioCensorResult resultStruct => _data;
	}
}
