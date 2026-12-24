namespace VGame.YIUI.Common
{
	public sealed class Item_StarLevel : Item_StarLevelBase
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

		public void SetStarNum(int starNum)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_StarLevelBase)(this)).u_ComTxt_NumTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(((Item_StarLevelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(starNum.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
