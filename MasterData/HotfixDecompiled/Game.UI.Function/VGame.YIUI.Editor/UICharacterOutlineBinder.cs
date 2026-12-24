namespace VGame.YIUI.Editor
{
	public class UICharacterOutlineBinder : MonoBehaviour
	{
		[SerializeField]
		public UICharacterOutlineConfig outlineConfig;

		public bool ApplyConfigTo(CharAuraOutlineController controller)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((UnityEngine.Object)(outlineConfig) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((UnityEngine.Object)(controller) == (UnityEngine.Object)(null) ? 0 : 4);
					break;
				case 4:
					controller.auraColor = outlineConfig.auraColor;
					controller.outlineWidth = outlineConfig.outlineWidth;
					((CharAuraOutlineController)(controller)).ForceUpdateProperty();
					return (byte)(1) != 0;
				}
			}
		}
	}
}
