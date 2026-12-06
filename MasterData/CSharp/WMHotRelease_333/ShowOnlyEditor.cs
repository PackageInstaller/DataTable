public class ShowOnlyEditor : HotBehaviour
{
	private void Start()
	{
		if (!WMUtilPlatform.IsEditor)
		{
			gameObject.SetActive(value: false);
		}
	}
}
