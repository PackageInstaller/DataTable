using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(StaticLayoutGroup))]
public class UILayoutGroup : UIComponentBase
{
	[SerializeField]
	public bool playOnOpen;

	private StaticLayoutGroup _staticLayoutGroup;

	public StaticLayoutGroup staticLayoutGroup
	{
		get
		{
			if (_staticLayoutGroup == null)
			{
				_staticLayoutGroup = GetComponent<StaticLayoutGroup>();
			}
			return _staticLayoutGroup;
		}
	}

	public override void OnOpen()
	{
		if (playOnOpen)
		{
			staticLayoutGroup.RefreshLayout();
		}
	}

	public void RefreshLayout()
	{
		staticLayoutGroup.RefreshLayout();
	}
}
