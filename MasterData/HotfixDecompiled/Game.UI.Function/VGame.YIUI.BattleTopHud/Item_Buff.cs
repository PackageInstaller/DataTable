namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_Buff : Item_BuffBase, IUIElement<Item_BuffData>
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

		public void SetData(Item_BuffData data, int idx)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(data.num.ToString()), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				default:
					((UIStateBinder)(((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComTeamColor)).ApplyState(((int)data.teamColor));
					((ETTask)(((Image)(((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					num = ((data.num <= (1)) ? 0 : 2);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
