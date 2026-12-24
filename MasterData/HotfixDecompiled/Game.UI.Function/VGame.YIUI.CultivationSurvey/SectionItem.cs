namespace VGame.YIUI.CultivationSurvey
{
	public sealed class SectionItem : SectionItemBase
	{
		public void UpdateData(SectionItemData data, bool yet)
		{
			int num = 1;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 0:
					gameObject2 = gameObject3;
					num3 = (((yet ? 1 : 0) == 0) ? 1 : 0);
					goto IL_007f;
				case 2:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007f;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((GameObject)(((UnityEngine.Component)(((SectionItemBase)(this)).u_ComEndRectTransform)).gameObject)).SetActive((((byte)ExprUtility.And((data.Finished ? 1 : 0), (yet ? 1 : 0)))) != 0);
						return;
					}
					IL_007f:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					continue;
				}
				GameObject gameObject4 = ((UnityEngine.Component)(((SectionItemBase)(this)).u_ComCompletedRectTransform)).gameObject;
				if (data.Finished)
				{
					gameObject3 = gameObject4;
					num = 0;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 2;
				}
			}
		}

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
