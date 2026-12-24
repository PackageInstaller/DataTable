namespace VGame.YIUI.PVPMainEntrance
{
	public static class PVPMainEntranceRedPointHelper
	{
		public const string InviteNodePath = "UI_Main/Panel_Center/Panel_Entrance_Option_2/Node_Guide";

		public const string PeakNodePath = "UI_Main/Panel_Center/Panel_Entrance_Option_1/Node_Guide";

		public const string BalanceNodePath = "UI_Main/Panel_Center/Panel_Entrance_Option_3/Node_Guide";

		public static void BindAndRefresh(RectTransform root)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					PVPMainEntranceRedPointHelper.BindNode((RectTransform)(root), (string)("UI_Main/Panel_Center/Panel_Entrance_Option_2/Node_Guide"), (ERedDot)(ExprUtility.Xor((-1719841873), (-1719841917))));
					PVPMainEntranceRedPointHelper.BindNode((RectTransform)(root), (string)("UI_Main/Panel_Center/Panel_Entrance_Option_1/Node_Guide"), (ERedDot)(45));
					PVPMainEntranceRedPointHelper.BindNode((RectTransform)(root), (string)("UI_Main/Panel_Center/Panel_Entrance_Option_3/Node_Guide"), (ERedDot)(ExprUtility.Xor((-1358065151), (-1358065105))));
					return;
				}
				num = 0;
			}
		}

		public static void Consume(ERedDot key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (OneShotRedDotHelper.Dismiss((ERedDot)((int)key)))
					{
						return;
					}
					break;
				case 0:
					RedDotHelper.SetCount((ERedDot)((int)key), (0));
					return;
				}
				num = 0;
			}
		}

		private static void BindNode(RectTransform root, string path, ERedDot key)
		{
			VGameRedDotBind vGameRedDotBind = default;
			Transform transform = default;
						goto __obf_state_340_default;
			__obf_state_340_2:
				vGameRedDotBind = ((UnityEngine.Component)(transform)).GetComponent<VGameRedDotBind>();
				if (!(UnityEngine.Object)(vGameRedDotBind) == (UnityEngine.Object)(null))
				{
					goto __obf_state_340_1;
				}
				return;
			__obf_state_340_default:
				transform = ((Transform)(root)).Find((string)(path));
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_340_2;
			__obf_state_340_1:
				((VGameRedDotBind)(vGameRedDotBind)).SetKey((ERedDot)((int)key));
				return;


		}
	}
}
