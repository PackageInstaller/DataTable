namespace VGame.YIUI.Phone
{
	public sealed class ChatImageItem : ChatImageItemBase, IUIBasePoolable, IChatItem
	{
		private Texture2D _localTex;

		public ChatItemData ChatItemData { get; set; }

		public Vector2 ImageShowSize { get; private set; }

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((ChatImageItemBase)(this)).u_ComBtnButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickImg)));
		}

		private void OnClickImg()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ChatImageItem)(this)).ChatItemData.canPreviewImg)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PhoneImagePreviewPanel, string>((string)(((ChatImageItem)(this)).ChatItemData.Img), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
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
			((ChatImageItem)(this)).ReleaseLocalTex();
		}

		private void ReleaseLocalTex()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_localTex) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_localTex));
					_localTex = null;
					return;
				}
				num = 1;
			}
		}

		public void SetData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ChatImageItem)(this)).ChatItemData == null)
					{
						return;
					}
					break;
				case 0:
					PhoneHelper.SetAvatar((RawImage)(((ChatImageItemBase)(this)).u_ComImgHeadRawImage), (DirectoryFriend)(((ChatImageItem)(this)).ChatItemData.directory), (string)("ChatImageItem"), (((byte)(0))) != 0);
					PhoneHelper.SetFriendName((TextMeshProUGUI)(((ChatImageItemBase)(this)).u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatImageItem)(this)).ChatItemData.directory));
					((ChatImageItem)(this)).SetTex((string)("ChatImageItem"), (string)(((ChatImageItem)(this)).ChatItemData.Img), (Image)(((ChatImageItemBase)(this)).u_ComImgImage));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					((ChatImageItem)(this)).RefreshImageShowSize();
					return;
				}
				num = 0;
			}
		}

		private void RefreshImageShowSize()
		{
			((ChatImageItem)(this)).ImageShowSize = (ChatImageItem.CalcImageShowSize((Image)(((ChatImageItemBase)(this)).u_ComImgImage)));
		}

		private unsafe static Vector2 CalcImageShowSize(Image image)
		{
			int num = 3;
			Vector2 result = default;
			Sprite sprite = default;
			float num2 = default;
			Vector2 vector = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(image) == (UnityEngine.Object)(null) ? 1 : 10);
					break;
				case 5:
					if (!(result.x <= 1913848805))
					{
						num = 8;
						break;
					}
					goto IL_0102;
				case 1:
					return Vector2.zero;
				case 10:
					rect = ((RectTransform)(((Graphic)(image)).rectTransform)).rect;
					result = ((Rect*)((nint)(&rect)))->size;
					sprite = ((Image)(image)).sprite;
					if (!(UnityEngine.Object)(sprite) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_009d;
				case 4:
				{
					num2 = vector.x / vector.y;
					float num3 = result.x / result.y;
					num = ((num2 > num3) ? 6 : 7);
					break;
				}
				case 9:
					if (!(vector.y <= 1913848805))
					{
						num = 5;
						break;
					}
					goto IL_0102;
				case 0:
					rect = ((Sprite)(sprite)).rect;
					vector = ((Rect*)((nint)(&rect)))->size;
					if (!(vector.x <= 1913848805))
					{
						num = 9;
						break;
					}
					goto IL_0102;
				case 7:
					return new Vector2(result.y * num2, result.y);
				case 2:
					if (((Image)(image)).preserveAspect)
					{
						num = 0;
						break;
					}
					goto IL_009d;
				case 8:
					if (!(result.y <= 1913848805))
					{
						num = 4;
						break;
					}
					goto IL_0102;
				case 6:
					{
						return new Vector2(result.x, result.x / num2);
					}
					IL_0102:
					return result;
					IL_009d:
					return result;
				}
			}
		}

		private void SetTex(string loaderName, string path, Image image)
		{
			int num = 11;
			float num3 = default;
			Texture2D texture2D = default;
			float num2 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num3 = ((UnityEngine.Texture)(texture2D)).height;
					num2 = (float)((UnityEngine.Texture)(texture2D)).width * (num3 / (float)((UnityEngine.Texture)(texture2D)).height);
					goto IL_015e;
				case 7:
					num4 = 939596546;
					num5 = 1762042773;
					goto IL_00ac;
				case 3:
					if (!((float)((UnityEngine.Texture)(texture2D)).width < num4))
					{
						goto IL_015e;
					}
					goto IL_023e;
				default:
					num = (PhoneScanPhotoCache.IsLocal((string)(path)) ? 12 : 2);
					break;
				case 6:
					_localTex = texture2D;
					goto IL_0088;
				case 9:
					num = ((!(num5 > num4)) ? 8 : 14);
					break;
				case 2:
					texture2D = ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Load<Texture2D>((string)(path));
					goto IL_0088;
				case 5:
					num4 = 939596546;
					num5 = -2096020682;
					goto IL_00ac;
				case 12:
					((ChatImageItem)(this)).ReleaseLocalTex();
					texture2D = PhoneScanPhotoCache.Load((string)(PhoneScanPhotoCache.ExtractTag((string)(path))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!(UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null)) ? 10 : 6);
					break;
				case 10:
					texture2D = PhoneScanPhotoCache.LoadInvalidPhoto((string)(loaderName));
					goto IL_0088;
				case 13:
					num2 = num4;
					num3 = num5;
					if (!((float)((UnityEngine.Texture)(texture2D)).height < num5))
					{
						num = 3;
						break;
					}
					goto IL_023e;
				case 0:
					if ((UnityEngine.Object)(texture2D))
					{
						num = 1;
						break;
					}
					return;
				case 8:
					num2 = ((UnityEngine.Texture)(texture2D)).width;
					num3 = ExprUtility.Multiply((((UnityEngine.Texture)(texture2D)).height), (ExprUtility.Divide((num2), (((UnityEngine.Texture)(texture2D)).width))));
					goto IL_015e;
				case 1:
					num = ((((UnityEngine.Texture)(texture2D)).height > ((UnityEngine.Texture)(texture2D)).width) ? 5 : 7);
					break;
				case 4:
					{
						((RectTransform)(((UnityEngine.Component)(image)).GetComponent<RectTransform>())).sizeDelta = (new Vector2(num2, num3));
						((Image)(image)).sprite = (Sprite)(Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture2D)).width, ((UnityEngine.Texture)(texture2D)).height)), (new Vector2(1671585825, 1671585825)), (-1148162845)));
						((ChatImageItem)(this)).RefreshImageShowSize();
						((RectTransform)(((UnityEngine.Component)(((ChatImageItemBase)(this)).u_ComBtnButton)).GetComponent<RectTransform>())).sizeDelta = (((ChatImageItem)(this)).ImageShowSize);
						return;
					}
					IL_0088:
					num = 0;
					break;
					IL_015e:
					num = 4;
					break;
					IL_023e:
					num = 9;
					break;
					IL_00ac:
					num = 13;
					break;
				}
			}
		}

		public float GetSize()
		{
			return ((RectTransform)(OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}

		public void OnRelease()
		{
			((ChatImageItem)(this)).ReleaseLocalTex();
		}
	}
}
