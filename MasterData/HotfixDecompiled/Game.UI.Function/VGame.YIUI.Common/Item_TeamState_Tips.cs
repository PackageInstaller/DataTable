namespace VGame.YIUI.Common
{
	public sealed class Item_TeamState_Tips : Item_TeamState_TipsBase
	{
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

		public void PrepareShowAnim()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((UIAnimationAdapter)(((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIAnimationAdapter)).StopAll();
					((UIAnimationAdapter)(((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					return;
				}
				num = 1;
			}
		}

		public void PlayShowAnim()
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = ((Item_TeamState_TipsBase)(this)).u_ComItem_TeamState_TipsUIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}
	}
}
