namespace VGame.YIUI.SideHud
{
	public class ProgressItem : MonoBehaviour
	{
		[SerializeField]
		private Color onColor;

		[SerializeField]
		private Color offColor;

		[SerializeField]
		private Image image;

		public void SetIsOn(bool isOn)
		{
			switch ((!isOn) ? 1 : 0)
			{
			default:
				((Graphic)(image)).color = (onColor);
				break;
			case 1:
				((Graphic)(image)).color = (offColor);
				break;
			}
		}
	}
}
