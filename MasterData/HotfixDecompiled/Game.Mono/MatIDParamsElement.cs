[Serializable]
public class MatIDParamsElement
{
	public int index;

	public UniformParamsType type;

	public bool isHDRColor;

	public string uniformPrefix;

	public MatIDParamsElement(int index, UniformParamsType type, string prefix, bool isHDRColor = false)
	{
		this.index = index;
		this.type = type;
		uniformPrefix = prefix;
		this.isHDRColor = isHDRColor;
	}
}
