namespace VGame.YIUI
{
	public static class TMP_LinkClickExtension
	{
		public static void AddListenClickLinkPart(this TMP_Text tMP_Text, Action<int> clickCallback, float scale = 1.5f)
		{
			TMPLinkToLightTrigger tMPLinkToLightTrigger = YIUIFramework.GameObjectExtensions.GetOrAddComponent<TMPLinkToLightTrigger>((GameObject)(((UnityEngine.Component)(tMP_Text)).gameObject));
			((TMPLinkToLightTrigger)(tMPLinkToLightTrigger)).SetlinkAreaScale(((Vector2.one) * (scale)));
			((TMPLinkToLightTrigger)(tMPLinkToLightTrigger)).AddListenClickLink((Action<string>)((Action<string>)((string linkId) =>
			{
				int num = 3;
				Action<int> action = default;
				int result = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
					{
						Action<int> action2 = clickCallback;
						if (action2 == null)
						{
							action = action2;
							num = 2;
						}
						else
						{
							action = action2;
							num = 1;
						}
						break;
					}
					default:
						if (!int.TryParse(linkId, out result))
						{
							return;
						}
						num = 0;
						break;
					case 1:
						action(result);
						return;
					}
				}
			})));
		}

		public static void RefreshLinkTriggersPart(this TMP_Text tMP_Text, float waitTime = 0.5f)
		{
			((TMPLinkToLightTrigger)(YIUIFramework.GameObjectExtensions.GetOrAddComponent<TMPLinkToLightTrigger>((GameObject)(((UnityEngine.Component)(tMP_Text)).gameObject)))).StartRefreshTriggers((waitTime));
		}

		public static void AddListenClickLinkPart(this TMP_Text tMP_Text, Action<string> clickCallback, float scale = 1.5f)
		{
			TMPLinkToLightTrigger tMPLinkToLightTrigger = YIUIFramework.GameObjectExtensions.GetOrAddComponent<TMPLinkToLightTrigger>((GameObject)(((UnityEngine.Component)(tMP_Text)).gameObject));
			((TMPLinkToLightTrigger)(tMPLinkToLightTrigger)).SetlinkAreaScale(((Vector2.one) * (scale)));
			((TMPLinkToLightTrigger)(tMPLinkToLightTrigger)).AddListenClickLink((Action<string>)(clickCallback));
		}

		public static void AddListenClickLink(this TMP_Text tMP_Text, Action<int> clickCallback)
		{
			((TMP_Text)(tMP_Text)).AddListenClickLink((Action<string>)((Action<string>)((string linkId) =>
			{
				int num = 3;
				Action<int> action = default;
				int result = default;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						Action<int> action2 = clickCallback;
						if (action2 == null)
						{
							action = action2;
							num = 0;
						}
						else
						{
							action = action2;
							num = 1;
						}
						break;
					}
					case 0:
						return;
					default:
						if (!int.TryParse(linkId, out result))
						{
							return;
						}
						num = 2;
						break;
					case 1:
						action(result);
						return;
					}
				}
			})));
		}

		public static void AddListenClickLink(this TMP_Text tMP_Text, Action<string> clickCallback)
		{
			((Graphic)(tMP_Text)).raycastTarget = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			((TMPLinkClickHandler)(((UnityEngine.Component)(tMP_Text)).GetOrAddComponent<TMPLinkClickHandler>())).SetCallback((TMP_Text)(tMP_Text), (Action<string>)(clickCallback));
		}

		public static void RemoveListenClickLink(this TMP_Text tMP_Text)
		{
			int num = 0;
			TMPLinkClickHandler tMPLinkClickHandler = default;
			while (true)
			{
				switch (num)
				{
				default:
					tMPLinkClickHandler = ((UnityEngine.Component)(tMP_Text)).GetComponent<TMPLinkClickHandler>();
					if ((UnityEngine.Object)(tMPLinkClickHandler) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((TMPLinkClickHandler)(tMPLinkClickHandler)).ClearCallback();
					return;
				}
				num = 1;
			}
		}
	}
}
