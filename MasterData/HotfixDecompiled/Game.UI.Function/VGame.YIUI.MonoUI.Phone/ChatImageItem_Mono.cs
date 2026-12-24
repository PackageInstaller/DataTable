namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatImageItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatImageItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatImageItem";

		public RawImage u_ComImgHeadRawImage;

		public UIButton u_ComBtnButton;

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI;

		public Image u_ComImgImage;

		private Texture2D _localTex;

		private Sprite _localSprite;

		public ChatItemData ChatItemData { get; set; }

		public Vector2 ImageShowSize { get; private set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtnButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickImg)));
		}

		private void OnClickImg()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ChatImageItem_Mono)(this)).ChatItemData.canPreviewImg)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PhoneImagePreviewPanel, string>((string)(((ChatImageItem_Mono)(this)).ChatItemData.Img), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			((ChatImageItem_Mono)(this)).ReleaseLocalTex();
			((VGameMonoUIBase)(this)).OnDestroy();
		}

		private void ReleaseLocalTex()
		{
						goto __obf_state_1157_default;
			__obf_state_1157_0:
				if ((UnityEngine.Object)(_localTex) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1157_1;
				}
				return;
			__obf_state_1157_default:
				if ((UnityEngine.Object)(_localSprite) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1157_3;
				}
				goto IL_0033;
			__obf_state_1157_3:
				UnityEngine.Object.Destroy((UnityEngine.Object)(_localSprite));
				_localSprite = null;
				goto IL_0033;
			__obf_state_1157_1:
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(_localTex));
					_localTex = null;
					return;
				}
			IL_0033:
				goto __obf_state_1157_0;


		}

		public void SetData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ChatImageItem_Mono)(this)).ChatItemData == null)
					{
						return;
					}
					break;
				case 1:
					PhoneHelper.SetAvatar((RawImage)(u_ComImgHeadRawImage), (DirectoryFriend)(((ChatImageItem_Mono)(this)).ChatItemData.directory), (string)("ChatImageItem_Mono"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					PhoneHelper.SetFriendName((TextMeshProUGUI)(u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatImageItem_Mono)(this)).ChatItemData.directory));
					((ChatImageItem_Mono)(this)).SetTex((string)("ChatImageItem_Mono"), (string)(((ChatImageItem_Mono)(this)).ChatItemData.Img), (Image)(u_ComImgImage));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform));
					((ChatImageItem_Mono)(this)).RefreshImageShowSize();
					return;
				}
				num = 1;
			}
		}

		private void RefreshImageShowSize()
		{
			((ChatImageItem_Mono)(this)).ImageShowSize = (ChatImageItem_Mono.CalcImageShowSize((Image)(u_ComImgImage)));
		}

		private unsafe static Vector2 CalcImageShowSize(Image image)
		{
			int num = 2;
			Vector2 vector = default;
			Vector2 result = default;
			float num2 = default;
			Sprite sprite = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(image) == (UnityEngine.Object)(null)) ? 1 : 6);
					break;
				case 4:
					if (!(vector.y <= 1913848805))
					{
						num = 3;
						break;
					}
					goto IL_00fd;
				case 7:
					return new Vector2(ExprUtility.Multiply((result.y), (num2)), result.y);
				case 6:
					return Vector2.zero;
				case 0:
				{
					num2 = vector.x / vector.y;
					float num3 = result.x / result.y;
					num = ((num2 > num3) ? 8 : 7);
					break;
				}
				case 1:
					rect = ((RectTransform)(((Graphic)(image)).rectTransform)).rect;
					result = ((Rect*)((nint)(&rect)))->size;
					sprite = ((Image)(image)).sprite;
					if (!(UnityEngine.Object)(sprite) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0058;
				case 5:
					if (!((Image)(image)).preserveAspect)
					{
						goto IL_0058;
					}
					num = 9;
					break;
				case 3:
					if (!(result.x <= 1913848805))
					{
						num = 10;
						break;
					}
					goto IL_00fd;
				case 9:
					rect = ((Sprite)(sprite)).rect;
					vector = ((Rect*)((nint)(&rect)))->size;
					if (!(vector.x <= 1913848805))
					{
						num = 4;
						break;
					}
					goto IL_00fd;
				case 10:
					if (!(result.y <= 1913848805))
					{
						num = 0;
						break;
					}
					goto IL_00fd;
				case 8:
					{
						return new Vector2(result.x, ExprUtility.Divide((result.x), (num2)));
					}
					IL_00fd:
					return result;
					IL_0058:
					return result;
				}
			}
		}

		private void SetTex(string loaderName, string path, Image image)
		{
			int num = 8;
			float num4 = default;
			float num5 = default;
			Texture2D texture2D = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!(num4 > num5)) ? 2 : 11);
					break;
				case 15:
					((Image)(image)).sprite = (Sprite)(null);
					return;
				case 3:
					_localTex = texture2D;
					goto IL_0101;
				case 11:
					num3 = ((UnityEngine.Texture)(texture2D)).height;
					num2 = (float)((UnityEngine.Texture)(texture2D)).width * (num3 / (float)((UnityEngine.Texture)(texture2D)).height);
					goto IL_0053;
				case 9:
					if (!((float)((UnityEngine.Texture)(texture2D)).width < num5))
					{
						goto IL_0053;
					}
					goto IL_007e;
				case 14:
					num = ((UnityEngine.Object)(texture2D) ? 0 : 15);
					break;
				case 10:
					texture2D = PhoneScanPhotoCache.LoadInvalidPhoto((string)(loaderName));
					goto IL_0101;
				case 4:
					((ChatImageItem_Mono)(this)).ReleaseLocalTex();
					texture2D = ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Load<Texture2D>((string)(path));
					goto IL_0101;
				case 5:
					num5 = 939596546;
					num4 = -2096020682;
					goto IL_0222;
				case 2:
					num2 = ((UnityEngine.Texture)(texture2D)).width;
					num3 = (float)((UnityEngine.Texture)(texture2D)).height * (num2 / (float)((UnityEngine.Texture)(texture2D)).width);
					goto IL_0053;
				default:
					num = (PhoneScanPhotoCache.IsLocal((string)(path)) ? 1 : 4);
					break;
				case 0:
					num = ((((UnityEngine.Texture)(texture2D)).height > ((UnityEngine.Texture)(texture2D)).width) ? 5 : 13);
					break;
				case 13:
					num5 = 939596546;
					num4 = 1762042773;
					goto IL_0222;
				case 12:
					num2 = num5;
					num3 = num4;
					if (!((float)((UnityEngine.Texture)(texture2D)).height < num4))
					{
						num = 9;
						break;
					}
					goto IL_007e;
				case 1:
					((ChatImageItem_Mono)(this)).ReleaseLocalTex();
					texture2D = PhoneScanPhotoCache.Load((string)(PhoneScanPhotoCache.ExtractTag((string)(path))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null) ? 3 : 10);
					break;
				case 6:
					{
						((RectTransform)(((UnityEngine.Component)(image)).GetComponent<RectTransform>())).sizeDelta = (new Vector2(num2, num3));
						_localSprite = Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture2D)).width, ((UnityEngine.Texture)(texture2D)).height)), (new Vector2(1671585825, 1671585825)), (-1148162845));
						((Image)(image)).sprite = (Sprite)(_localSprite);
						((ChatImageItem_Mono)(this)).RefreshImageShowSize();
						((RectTransform)(((UnityEngine.Component)(u_ComBtnButton)).GetComponent<RectTransform>())).sizeDelta = (((ChatImageItem_Mono)(this)).ImageShowSize);
						return;
					}
					IL_007e:
					num = 7;
					break;
					IL_0053:
					num = 6;
					break;
					IL_0101:
					num = 14;
					break;
					IL_0222:
					num = 12;
					break;
				}
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}

		public void OnRelease()
		{
			((ChatImageItem_Mono)(this)).ReleaseLocalTex();
		}
	}
}
