public class UITelescreen : Telescreen
{
	private void Update()
	{
		if (!(_tex == null) || !(_ref != null))
		{
			return;
		}
		_tex = _ref.video.texture;
		if (_tex != null)
		{
			UITexture component = GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = _tex;
			}
		}
	}
}
