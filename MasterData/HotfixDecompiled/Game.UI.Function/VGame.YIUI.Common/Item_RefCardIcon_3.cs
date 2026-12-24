namespace VGame.YIUI.Common
{
	public sealed class Item_RefCardIcon_3 : Item_RefCardIcon_3Base
	{
		protected override void Initialize()
		{
			((Item_RefCardIcon_3)(this)).EnableLabel((((byte)(0))) != 0);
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

		public void SetData(EAgainstTag type)
		{
			CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)type));
			((ETTask)(((Image)(((Item_RefCardIcon_3Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
		}

		public void EnableLabel(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_RefCardIcon_3Base)(this)).u_ComLableRectTransform)).gameObject)).SetActive(((enable ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
