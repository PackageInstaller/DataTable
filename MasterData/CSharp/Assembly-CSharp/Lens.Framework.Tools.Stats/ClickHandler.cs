using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.Tools.Stats;

public class ClickHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public string key;

	public StatsType statsType;

	public StatsViewer viewer;

	public void OnPointerClick(PointerEventData eventData)
	{
		viewer.OnClick(key, statsType);
	}
}
