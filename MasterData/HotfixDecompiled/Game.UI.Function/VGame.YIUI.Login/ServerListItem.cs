namespace VGame.YIUI.Login
{
	public sealed class ServerListItem : ServerListItemBase
	{
		protected override void OnEventSelectServerAction()
		{
		}

		public void UpdateItem(ServerItemInfo info, bool selected)
		{
			string text = default;
						goto __obf_state_554_default;
			__obf_state_554_default:
				text = ZString.Format((string)("{0}-{1}"), (string)(info.ServerName), (string)(info.ZoneName));
				if (Define.ShowEnvSelect)
				{
					goto __obf_state_554_2;
				}
				goto IL_003f;
			__obf_state_554_2:
				text = ZString.Format((string)("{0}\nurl: {1} zone: {2}"), (string)(text), (string)(info.ServerUrl), (info.ZoneID));
				goto IL_003f;
			__obf_state_554_1:
				{
					((TMP_Text)(((ServerListItemBase)(this)).u_ComText_ServerNameTextMeshProUGUI)).text = (string)(text);
					((ServerListItem)(this)).UpdateSelectState(((selected ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_003f:
				goto __obf_state_554_1;


		}

		public void UpdateSelectState(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((ServerListItemBase)(this)).u_ComImage_OnImage)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((ServerListItemBase)(this)).u_ComImage_OffImage)).gameObject)).Active(((((selected ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
