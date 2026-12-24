namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_3 : Item_ExpCard_3Base
	{
		private ReflectionBriefCardData reflectionCardData;

		private int id;

		private int Level;

		private int Rarity;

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

		public void SetData(ReflectionBriefCardData data)
		{
			int num = 0;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				default:
					id = data.ChessID;
					Level = data.Level;
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((id));
					num = ((cChess != null) ? 1 : 2);
					break;
				case 1:
					Rarity = (int)((cfg.Board.CChess)(cChess)).Rarity;
					((TMP_Text)(((Item_ExpCard_3Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((cfg.Board.CChess)(cChess)).Name);
					return;
				case 2:
					Log.Error((string)("conf == null"));
					return;
				}
			}
		}
	}
}
