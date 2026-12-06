using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class LanguageImageSwitch : MonoBehaviour
{
	public string path = "";

	private void OnEnable()
	{
		Image component = GetComponent<Image>();
		string arg = LanguageDataManager.Instance.DOBKABMOGAG(GameRoot.Instance.LanguageType);
		Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB(string.Format(path, arg));
		if (sprite == null)
		{
			sprite = APCFNMEIDEM.FMDKIMCMDMB(string.Format(path, "US"));
		}
		if (sprite != null)
		{
			component.sprite = sprite;
		}
	}
}
