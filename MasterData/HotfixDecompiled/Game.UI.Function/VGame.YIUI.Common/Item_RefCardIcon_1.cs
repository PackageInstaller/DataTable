namespace VGame.YIUI.Common
{
	public sealed class Item_RefCardIcon_1 : Item_RefCardIcon_1Base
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

		public void SetTag(cfg.Board.EChessTag tag)
		{
			cfg.Board.CChessTagConf cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)tag));
			((Image)(((Item_RefCardIcon_1Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)(1))) != 0);
		}

		public void SetTag(EAgainstTag tag)
		{
			CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)tag));
			((Image)(((Item_RefCardIcon_1Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
		}
	}
}
