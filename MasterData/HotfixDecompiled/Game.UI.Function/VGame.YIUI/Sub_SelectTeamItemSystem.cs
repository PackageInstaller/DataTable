namespace VGame.YIUI
{
	public static class Sub_SelectTeamItemSystem
	{
		public class Sub_SelectTeamItemAwakeSystem : AwakeSystem<Sub_SelectTeamItem>
		{
			protected override void Awake(Sub_SelectTeamItem self)
			{
			}
		}

		public static void Init(this Sub_SelectTeamItem self)
		{
			self.W_SelectTeamTglToggle = ((UnityEngine.Component)(((Sub_SelectTeamItemViewComponent)(((Sub_SelectTeamItem)(self)).View)).W_SelectTeamTglImage)).GetComponent<Toggle>();
			((UnityEvent<bool>)(self.W_SelectTeamTglToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(self.OnSelectClick)));
		}

		public static void Refresh(this Sub_SelectTeamItem self, GameScene data, int idx)
		{
			self.data = data;
			self.idx = idx;
			((TMP_Text)(((Sub_SelectTeamItemViewComponent)(((Sub_SelectTeamItem)(self)).View)).W_SelectSceneNameTextMeshProUGUI)).text = (string)(((GameScene)(data)).Desc);
		}

		public static void OnSelectClick(this Sub_SelectTeamItem self, bool isOn)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			Color color = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				Color color2;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					color2 = new Color(1908845755, -469301038, 996686932);
					goto IL_00a6;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					color2 = Color.white;
					goto IL_00a6;
				case 3:
					{
						((Graphic)(textMeshProUGUI)).color = (color);
						return;
					}
					IL_00a6:
					color = color2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((Sub_SelectTeamItemViewComponent)(((Sub_SelectTeamItem)(self)).View)).W_SelectImage)).gameObject)).SetActive(((isOn ? ((byte)1) : ((byte)0))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((Sub_SelectTeamItemViewComponent)(((Sub_SelectTeamItem)(self)).View)).W_SelectSceneNameTextMeshProUGUI;
				if (!isOn)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
			}
		}
	}
}
