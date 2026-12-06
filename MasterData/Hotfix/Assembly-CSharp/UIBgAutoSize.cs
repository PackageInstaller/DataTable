using UnityEngine;

public class UIBgAutoSize : MonoBehaviour
{
	public UILabel uiLabel_text;

	public UI2DSprite uiSprite_bg;

	public int centerBgIncre = 30;

	private int _bgIncre;

	public void refresh()
	{
		if (!(uiLabel_text == null) && !(uiSprite_bg == null))
		{
			UILocalize component = uiLabel_text.gameObject.GetComponent<UILocalize>();
			if (component != null)
			{
				uiLabel_text.text = Localization.Get(component.key);
			}
			Vector3 localPosition = uiSprite_bg.gameObject.transform.localPosition;
			Vector3 localPosition2 = uiLabel_text.gameObject.transform.localPosition;
			if (localPosition.x == localPosition2.x)
			{
				uiSprite_bg.width = uiLabel_text.width + centerBgIncre;
				return;
			}
			_bgIncre = (int)Mathf.Abs(localPosition.x - localPosition2.x) * 2;
			uiSprite_bg.width = uiLabel_text.width + _bgIncre;
		}
	}
}
