using UnityEngine.UI;

namespace CSnap.Client;

public class UIText : Text
{
	public void SetText(string str)
	{
		text = str;
	}

	public void SetText(ulong strId)
	{
		LocalizationManager.Instance.TryGetLanguage(strId, out var value);
		text = value;
	}
}
