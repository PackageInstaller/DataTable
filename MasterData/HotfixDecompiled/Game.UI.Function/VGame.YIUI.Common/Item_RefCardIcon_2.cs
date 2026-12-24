namespace VGame.YIUI.Common
{
	public sealed class Item_RefCardIcon_2 : Item_RefCardIcon_2Base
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

		public unsafe void SetTag(cfg.Board.EChessTag tag)
		{
			cfg.Board.CChessTagConf cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)tag));
			((Image)(((Item_RefCardIcon_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			Color color = default;
			UnityEngine.ColorUtility.TryParseHtmlString((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).Color), out color);
			((TMP_Text)(((Item_RefCardIcon_2Base)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).Name), (((byte)(1))) != 0);
			((Graphic)(((Item_RefCardIcon_2Base)(this)).u_ComTxt_NameTextMeshProUGUI)).color = (color);
		}
	}
}
