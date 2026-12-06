using System.Runtime.CompilerServices;

public class WMResolution
{
	private int _width;

	private int _height;

	public int Width
	{
		[CompilerGenerated]
		get
		{
			return _width;
		}
	}

	public int Height
	{
		[CompilerGenerated]
		get
		{
			return _height;
		}
	}

	public WMResolution(int width, int height)
	{
		_width = width;
		_height = height;
	}
}
