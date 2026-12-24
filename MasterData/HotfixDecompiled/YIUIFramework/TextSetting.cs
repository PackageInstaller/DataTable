[Serializable]
public class TextSetting
{
	public string listLine;

	[Range(0f, 5f)]
	public float playbackSpeed;

	[Range(0f, 5f)]
	public float scalingSize;
}
