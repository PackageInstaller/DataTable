namespace VGame.YIUI.AnnouncementLogin
{
	public class TMPHyperlinkHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		private TMP_Text _tmpText;

		private Camera _uiCamera;

		private Canvas _canvas;

		private void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)("[TMPHyperlinkHandler] 未找到 TMP_Text 组件，无法处理超链接"));
					((Behaviour)(this)).enabled = (((byte)(0))) != 0;
					return;
				}
				_tmpText = ((UnityEngine.Component)(this)).GetComponent<TMP_Text>();
				if ((UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void Start()
		{
			((TMPHyperlinkHandler)(this)).InitializeCanvas();
		}

		private void InitializeCanvas()
		{
						goto __obf_state_1087_default;
			__obf_state_1087_default:
				_canvas = ((UnityEngine.Component)(this)).GetComponentInParent<Canvas>();
				if ((UnityEngine.Object)(_canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1087_0;
				}
				return;
			__obf_state_1087_2:
				_uiCamera = ((Canvas)(_canvas)).worldCamera;
				if ((UnityEngine.Object)(_uiCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1087_1;
				}
				return;
			__obf_state_1087_1:
				_uiCamera = Camera.main;
				return;
			__obf_state_1087_0:
				if (((Canvas)(_canvas)).renderMode != RenderMode.ScreenSpaceOverlay)
				{
					goto __obf_state_1087_2;
				}
				return;


		}

		public unsafe void OnPointerClick(PointerEventData eventData)
		{
			int num = 3;
			string text = default;
			int num3 = default;
			object obj3 = default;
			int num2 = default;
			object obj2 = default;
			string text2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					Log.Info((string)("[TMPHyperlinkHandler] 打开链接: " + text));
					Application.OpenURL((string)(text));
					return;
				case 10:
					obj = null;
					goto IL_02c5;
				case 8:
				{
					TMP_LinkInfo tMP_LinkInfo2 = ((TMP_Text)(_tmpText)).textInfo.linkInfo[num3];
					text2 = ((TMP_LinkInfo*)((nint)(&tMP_LinkInfo2)))->GetLinkID();
					num = (string.IsNullOrEmpty(text2) ? 1 : 11);
					break;
				}
				case 1:
					Log.Warning((string)("[TMPHyperlinkHandler] URL 为空，请检查 <link> 标签格式"));
					return;
				case 6:
					text = (string)obj3;
					if (!string.IsNullOrEmpty(text))
					{
						num = 5;
						break;
					}
					return;
				default:
					if (!(UnityEngine.Object)(_tmpText) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 13:
				{
					TMP_LinkInfo tMP_LinkInfo = ((TMP_Text)(_tmpText)).textInfo.linkInfo[num2];
					string text3 = ((TMP_LinkInfo*)((nint)(&tMP_LinkInfo)))->GetLinkID();
					if (text3 == null)
					{
						obj2 = text3;
						num = 10;
					}
					else
					{
						obj2 = text3;
						num = 4;
					}
					break;
				}
				case 12:
					if (((TMP_Text)(_tmpText)).textInfo.linkCount > 0)
					{
						num = 9;
						break;
					}
					return;
				case 2:
					((TMP_Text)(_tmpText)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num3 = TMP_TextUtilities.FindIntersectingLink((TMP_Text)(_tmpText), ((Vector3)(((PointerEventData)(eventData)).position)), (Camera)(_uiCamera));
					num = ((num3 != -1) ? 8 : 12);
					break;
				case 4:
					obj = ((string)obj2).Trim();
					goto IL_02c5;
				case 11:
					text2 = text2.Trim();
					Log.Info((string)("[TMPHyperlinkHandler] 打开链接: " + text2));
					Application.OpenURL((string)(text2));
					return;
				case 9:
					num2 = ((TMPHyperlinkHandler)(this)).FindLinkManually((PointerEventData)(eventData));
					if (num2 != -1)
					{
						num = 13;
						break;
					}
					return;
				case 0:
					((TMPHyperlinkHandler)(this)).InitializeCanvas();
					goto IL_029d;
				case 7:
					{
						if ((UnityEngine.Object)(_canvas) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_029d;
					}
					IL_029d:
					num = 2;
					break;
					IL_02c5:
					obj3 = obj;
					num = 6;
					break;
				}
			}
		}

		private unsafe int FindLinkManually(PointerEventData eventData)
		{
			int num = 3;
			int num3 = default;
			TMP_LinkInfo tMP_LinkInfo = default;
			int num2 = default;
			TMP_CharacterInfo tMP_CharacterInfo = default;
			Vector2 vector = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 14:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02b7;
				case 8:
					tMP_LinkInfo = ((TMP_Text)(_tmpText)).textInfo.linkInfo[num2];
					num3 = tMP_LinkInfo.linkTextfirstCharacterIndex;
					goto IL_02b7;
				case 11:
					tMP_CharacterInfo = ((TMP_Text)(_tmpText)).textInfo.characterInfo[num3];
					if (tMP_CharacterInfo.isVisible)
					{
						num = 2;
						break;
					}
					goto IL_01c4;
				case 2:
					if (vector.x >= tMP_CharacterInfo.bottomLeft.x)
					{
						num = 6;
						break;
					}
					goto IL_01c4;
				case 0:
					if (num3 < ((TMP_Text)(_tmpText)).textInfo.characterCount)
					{
						num = 11;
						break;
					}
					goto IL_01c4;
				case 5:
				{
					Camera camera = (Camera)obj;
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((TMP_Text)(_tmpText)).rectTransform), (((PointerEventData)(eventData)).position), (Camera)(camera), out vector))
					{
						num = 7;
						break;
					}
					return -1;
				}
				case 13:
					num = ((num3 < tMP_LinkInfo.linkTextfirstCharacterIndex + tMP_LinkInfo.linkTextLength) ? 0 : 9);
					break;
				default:
					if ((UnityEngine.Object)(_canvas) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00dd;
				case 4:
					if (vector.y >= tMP_CharacterInfo.bottomLeft.y)
					{
						num = 12;
						break;
					}
					goto IL_01c4;
				case 12:
					if (vector.y <= tMP_CharacterInfo.topRight.y)
					{
						return num2;
					}
					goto IL_01c4;
				case 10:
					if (((Canvas)(_canvas)).renderMode != RenderMode.ScreenSpaceOverlay)
					{
						obj2 = _uiCamera;
						goto IL_02cf;
					}
					goto IL_00dd;
				case 9:
					num2 += 1;
					goto IL_0096;
				case 1:
					if (num2 < ((TMP_Text)(_tmpText)).textInfo.linkCount)
					{
						num = 8;
						break;
					}
					return -1;
				case 6:
					if (vector.x <= tMP_CharacterInfo.topRight.x)
					{
						num = 4;
						break;
					}
					goto IL_01c4;
				case 7:
					{
						num2 = 0;
						goto IL_0096;
					}
					IL_02b7:
					num = 13;
					break;
					IL_0096:
					num = 1;
					break;
					IL_01c4:
					num = 14;
					break;
					IL_00dd:
					obj2 = null;
					goto IL_02cf;
					IL_02cf:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}
	}
}
