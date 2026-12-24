namespace VGame.YIUI
{
	public static class Sub_DailySelectSceneItemSystem
	{
		public class Sub_DailySelectSceneItemAwakeSystem : AwakeSystem<Sub_DailySelectSceneItem>
		{
			protected override void Awake(Sub_DailySelectSceneItem self)
			{
			}
		}

		public static void Init(this Sub_DailySelectSceneItem self)
		{
			self.W_SelectTeamTglToggle = ((UnityEngine.Component)(((Sub_DailySelectSceneItemViewComponent)(((Sub_DailySelectSceneItem)(self)).View)).W_SelectTeamTglImage)).GetComponent<Toggle>();
			((UnityEvent<bool>)(self.W_SelectTeamTglToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(self.OnSelectClick)));
		}

		public static void Refresh(this Sub_DailySelectSceneItem self, GameScene data, int idx)
		{
			self.data = data;
			((TMP_Text)(((Sub_DailySelectSceneItemViewComponent)(((Sub_DailySelectSceneItem)(self)).View)).W_SelectSceneNameTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}-{1}-{2}"), (((CBasesScene)(data)).Id), (((GameScene)(data)).Terrain), (string)(((GameScene)(data)).Desc)));
		}

		public static void OnSelectClick(this Sub_DailySelectSceneItem self, bool isOn)
		{
			int num = 1;
			Image image3 = default;
			Image image = default;
			Color color = default;
			while (true)
			{
				Image image2;
				Color color2;
				switch (num)
				{
				case 2:
					image2 = image3;
					color2 = Color.white;
					goto IL_006c;
				case 0:
					image2 = image3;
					color2 = Color.red;
					goto IL_006c;
				case 3:
					{
						((Graphic)(image)).color = (color);
						return;
					}
					IL_006c:
					color = color2;
					image = image2;
					num = 3;
					continue;
				}
				Image image4 = ((Sub_DailySelectSceneItemViewComponent)(((Sub_DailySelectSceneItem)(self)).View)).W_SelectTeamTglImage;
				if (!isOn)
				{
					image3 = image4;
					num = 2;
				}
				else
				{
					image3 = image4;
					num = 0;
				}
			}
		}
	}
}
