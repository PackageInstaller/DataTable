namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_Dragging_Teamers_Cell : Item_Dragging_Teamers_CellBase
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

		public void SetData(int vtype)
		{
			((Item_Dragging_Teamers_CellBase)(this)).ApplyStateCardStates((Item_Dragging_Teamers_CellBase.ECardStates)(0));
			((ETTask)(((Image)(((Item_Dragging_Teamers_CellBase)(this)).u_ComImageImage)).SetCharacterIconByID((vtype), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
		}

		public void Empty()
		{
			((Item_Dragging_Teamers_CellBase)(this)).ApplyStateCardStates((Item_Dragging_Teamers_CellBase.ECardStates)(1));
		}
	}
}
