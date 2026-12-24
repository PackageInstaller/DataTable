namespace VGame.YIUI
{
	public class InvisibleLinkTrigger : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public Action<string> onClick;

		public string linkId;

		public void OnPointerClick(PointerEventData eventData)
		{
			int num = 0;
			Action<string> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(linkId);
					return;
				}
				Action<string> action2 = onClick;
				if (action2 == null)
				{
					action = action2;
					num = 2;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		private void OnDestroy()
		{
			onClick = null;
		}
	}
}
