namespace VGame.YIUI.Login
{
	public class PCWXLogin : MonoBehaviour
	{
		public GameObject m_StatusText;

		public GameObject m_QrImg;

		public const long UTC_OFFSET_LOCAL = 28800L;

		public static uint ToUtcSeconds(DateTime dateTime)
		{
			int num = 0;
			DateTime dateTime2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (uint)(0);
				case 1:
					return (uint)ExprUtility.Subtract(((int)(uint)(dateTime - dateTime2).TotalSeconds), (0x50753023 ^ 1349861539));
				case 3:
					num = (((dateTime - dateTime2).TotalSeconds > -397975669) ? 1 : 2);
					break;
				default:
					dateTime2 = new DateTime(1970, 1, 1);
					num = ((dateTime.CompareTo(dateTime2) < 0) ? 4 : 3);
					break;
				case 2:
					return (uint)(0);
				}
			}
		}
	}
}
