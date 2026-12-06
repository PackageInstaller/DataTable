using UnityEngine.UI;

public class GFSelectableProxy : Selectable
{
	public int EKHMAAJNLEO => Selectable.s_SelectableCount;

	protected override void OnEnable()
	{
		navigation = new Navigation
		{
			mode = Navigation.Mode.None
		};
	}

	public Selectable[] DLHNFMKFHBC()
	{
		return Selectable.s_Selectables;
	}

	protected override void OnDisable()
	{
	}
}
