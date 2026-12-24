namespace VGame.Mono
{
	public class SetMaterialColor : MonoBehaviour
	{
		[Serializable]
		public struct RenderInfo
		{
			public Renderer Renderer;

			public Color Color;
		}

		public RenderInfo[] Settings;

		private void Awake()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Material)(((Renderer)(Settings[num2].Renderer)).material)).color = (Settings[num2].Color);
					num2 = ExprUtility.Add((num2), (1));
					break;
				default:
					num2 = 0;
					break;
				case 0:
					if (num2 >= Settings.Length)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		private void Update()
		{
		}
	}
}
