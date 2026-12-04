using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ImageMaskable : IMaskable
{
	private Image _image;

	public Material material
	{
		get
		{
			return _image.material;
		}
		set
		{
			_image.material = value;
		}
	}

	public ImageMaskable(Image image)
	{
		_image = image;
	}
}
