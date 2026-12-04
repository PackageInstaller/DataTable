using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class RawImageMaskable : IMaskable
{
	private RawImage _rawImage;

	public Material material
	{
		get
		{
			return _rawImage.material;
		}
		set
		{
			_rawImage.material = value;
		}
	}

	public RawImageMaskable(RawImage rawImage)
	{
		_rawImage = rawImage;
	}
}
