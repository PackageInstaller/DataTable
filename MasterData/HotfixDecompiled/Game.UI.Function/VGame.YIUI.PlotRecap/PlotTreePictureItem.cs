namespace VGame.YIUI.PlotRecap
{
	public sealed class PlotTreePictureItem : PlotTreePictureItemBase
	{
		private PlotTreeNodeData _data;

		private const int DefaultPictureTextureId = 1002;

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

		protected override void OnEventOnclickStoryAction()
		{
			int num = 3;
			Action<PlotTreeNodeData> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Action<PlotTreeNodeData> clickAction = _data.ClickAction;
					if (clickAction == null)
					{
						action = clickAction;
						num = 2;
					}
					else
					{
						action = clickAction;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				default:
					if (_data == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					action(_data);
					return;
				}
			}
		}

		public void SampleShowInitHide()
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
			}
		}

		public void SampleShowFinal()
		{
			int num = 1;
			UnityEngine.Animation animation = default;
			string text = default;
			GameObject gameObject4 = default;
			GameObject gameObject = default;
			GameObject gameObject3 = default;
			AnimationClip animationClip = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj5 = default;
			object obj = default;
			object obj3 = default;
			GameObject gameObject2 = default;
			UnityEngine.AnimationState animationState = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 15:
					obj2 = ((UnityEngine.Animation)(animation)).GetClip((string)(text));
					goto IL_0370;
				case 4:
				{
					GameObject ownerGameObject3 = OwnerGameObject;
					if ((object)ownerGameObject3 == null)
					{
						gameObject4 = ownerGameObject3;
						num = 18;
					}
					else
					{
						gameObject4 = ownerGameObject3;
						num = 2;
					}
					break;
				}
				case 10:
				{
					GameObject ownerGameObject4 = OwnerGameObject;
					if ((object)ownerGameObject4 == null)
					{
						gameObject = ownerGameObject4;
						num = 5;
					}
					else
					{
						gameObject = ownerGameObject4;
						num = 21;
					}
					break;
				}
				case 13:
				{
					GameObject ownerGameObject2 = OwnerGameObject;
					if ((object)ownerGameObject2 == null)
					{
						gameObject3 = ownerGameObject2;
						num = 19;
					}
					else
					{
						gameObject3 = ownerGameObject2;
						num = 7;
					}
					break;
				}
				case 11:
					if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
					{
						goto IL_00e8;
					}
					num = 0;
					break;
				case 22:
					if (!(UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						obj4 = null;
						goto IL_0362;
					}
					num = 23;
					break;
				case 23:
					obj4 = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
					goto IL_0362;
				case 7:
					((GameObject)(gameObject3)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 19:
					return;
				case 16:
				{
					if (uIAnimationAdapter.animSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out var value))
					{
						obj5 = value?.ClipName;
						num = 20;
					}
					else
					{
						num = 8;
					}
					break;
				}
				case 18:
					return;
				case 20:
					text = (string)obj5;
					num = ((!string.IsNullOrEmpty(text)) ? 22 : 10);
					break;
				default:
					uIAnimationAdapter = base.uIAnimationAdapter;
					if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0079;
				case 3:
					if ((UnityEngine.Object)(uIAnimationAdapter.animSetting) == (UnityEngine.Object)(null))
					{
						goto IL_0079;
					}
					num = 16;
					break;
				case 2:
					((GameObject)(gameObject4)).SetActive((((byte)(1))) != 0);
					return;
				case 6:
					animationClip = (AnimationClip)obj;
					if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_00e8;
				case 12:
					animation = (UnityEngine.Animation)obj3;
					if ((object)animation != null)
					{
						num = 15;
						break;
					}
					obj2 = null;
					goto IL_0370;
				case 14:
					return;
				case 9:
					((GameObject)(gameObject2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
					animationState = ((UnityEngine.Animation)(animation))[(string)(text)];
					if ((TrackedReference)(animationState) == (TrackedReference)(null))
					{
						return;
					}
					num = 17;
					break;
				case 8:
				{
					GameObject ownerGameObject = OwnerGameObject;
					if ((object)ownerGameObject == null)
					{
						gameObject2 = ownerGameObject;
						num = 14;
					}
					else
					{
						gameObject2 = ownerGameObject;
						num = 9;
					}
					break;
				}
				case 5:
					return;
				case 21:
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 17:
					{
						((UnityEngine.AnimationState)(animationState)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
						((UnityEngine.AnimationState)(animationState)).speed = (1913848805);
						((UnityEngine.AnimationState)(animationState)).normalizedTime = (1908845755);
						((UnityEngine.Animation)(animation)).Sample();
						((UnityEngine.AnimationState)(animationState)).speed = (1908845755);
						return;
					}
					IL_00e8:
					num = 4;
					break;
					IL_0370:
					obj = obj2;
					num = 6;
					break;
					IL_0079:
					num = 13;
					break;
					IL_0362:
					obj3 = obj4;
					num = 12;
					break;
				}
			}
		}

		public void StopShowAnim()
		{
			object obj2 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj = default;
			string text = default;
						goto __obf_state_386_default;
			__obf_state_386_3:
				if ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_386_0;
			__obf_state_386_0:
				{
					if (!uIAnimationAdapter.animSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out var value))
					{
						return;
					}
					obj = value?.ClipName;
					goto __obf_state_386_2;
				}
			__obf_state_386_default:
				uIAnimationAdapter = base.uIAnimationAdapter;
				obj2 = uIAnimationAdapter?.animSetting;
				goto __obf_state_386_3;
			__obf_state_386_2:
				text = (string)obj;
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				goto __obf_state_386_4;
			__obf_state_386_4:
				((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)(text));
				return;


		}

		public void UpdateData(PlotTreeNodeData data)
		{
			int num = 6;
			PlotTreePictureItem plotTreePictureItem2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			PlotTreePictureItem plotTreePictureItem = default;
			int num2 = default;
			while (true)
			{
				PlotTreePictureItem plotTreePictureItem3;
				int num3;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 5:
					plotTreePictureItem3 = plotTreePictureItem2;
					num3 = 0;
					goto IL_0186;
				default:
					_data = data;
					if (data == null)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((data.StoryTitle), (((byte)(0))) != 0);
					goto IL_015e;
				case 0:
					flag = data.State == (EPlotNodeState)(1);
					if ((UnityEngine.Object)(((PlotTreePictureItemBase)(this)).u_ComStoryName) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0085;
				case 4:
					plotTreePictureItem3 = plotTreePictureItem2;
					num3 = 1;
					goto IL_0186;
				case 9:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((PlotTreePictureItemBase)(this)).u_ComStoryName;
					if (data.StoryTitle <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 8;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI4;
						num = 3;
					}
					break;
				}
				case 2:
					((PlotTreePictureItem)(this)).SetPictureImage((string)(data.Icon));
					if (!flag)
					{
						plotTreePictureItem2 = this;
						num = 4;
					}
					else
					{
						plotTreePictureItem2 = this;
						num = 5;
					}
					break;
				case 1:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					goto IL_0085;
				case 8:
					textMeshProUGUI = textMeshProUGUI2;
					text = $"ID:{data.StoryId}";
					goto IL_015e;
				case 7:
					{
						((PlotTreePictureItemBase)(plotTreePictureItem)).ApplyStateStatue((PlotTreePictureItemBase.EStatue)(num2));
						return;
					}
					IL_015e:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 1;
					break;
					IL_0186:
					num2 = num3;
					plotTreePictureItem = plotTreePictureItem3;
					num = 7;
					break;
					IL_0085:
					num = 2;
					break;
				}
			}
		}

		private void SetPictureImage(string icon)
		{
			int num = 8;
			cfg.common.Texture texture = default;
			object value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
				{
					cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(icon));
					if (texture2 == null)
					{
						texture = texture2;
						num = 4;
					}
					else
					{
						texture = texture2;
						num = 7;
					}
					break;
				}
				case 7:
					obj = ((cfg.common.Texture)(texture)).Path;
					goto IL_0154;
				case 0:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((PlotTreePictureItemBase)(this)).u_ComImg_PictureImage), (string)(icon), (string)("PlotTreePictureItem"), (((byte)(0))) != 0);
					goto IL_007f;
				case 2:
					VGame.YIUI.TextureLoader.SetTextureById((Image)(((PlotTreePictureItemBase)(this)).u_ComImg_PictureImage), (1002), (string)("PlotTreePictureItem"), (((byte)(0))) != 0);
					goto IL_007f;
				case 1:
					if (!string.IsNullOrEmpty(icon))
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_0154;
				case 5:
					num = (string.IsNullOrWhiteSpace((string)value) ? 2 : 0);
					break;
				default:
					if (!(UnityEngine.Object)(((PlotTreePictureItemBase)(this)).u_ComImg_PictureImage) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 4:
					obj = null;
					goto IL_0154;
				case 6:
					{
						((PlotTreePictureItem)(this)).FitPictureByShortSide();
						return;
					}
					IL_007f:
					num = 6;
					break;
					IL_0154:
					value = obj;
					num = 5;
					break;
				}
			}
		}

		private unsafe void FitPictureByShortSide()
		{
			int num = 7;
			Vector2 vector = default;
			RectTransform rectTransform2 = default;
			Image image = default;
			RectTransform rectTransform4 = default;
			Vector2 vector2 = default;
			Sprite sprite = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					if (!(vector.y <= 1913848805))
					{
						num = 8;
						break;
					}
					return;
				case 3:
					rectTransform2 = ((Graphic)(image)).rectTransform;
					rectTransform4 = ((Transform)(rectTransform2)).parent as RectTransform;
					if ((UnityEngine.Object)(rectTransform4) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 8:
					if (!(vector2.x <= 1913848805))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					sprite = (Sprite)obj;
					if (!(UnityEngine.Object)(sprite) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 6:
				{
					Rect rect = ((RectTransform)(rectTransform4)).rect;
					vector = ((Rect*)((nint)(&rect)))->size;
					rect = ((Sprite)(sprite)).rect;
					vector2 = ((Rect*)((nint)(&rect)))->size;
					if (vector.x <= 1913848805)
					{
						return;
					}
					num = 5;
					break;
				}
				default:
					image = ((PlotTreePictureItemBase)(this)).u_ComImg_PictureImage;
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0188;
					}
					num = 1;
					break;
				case 1:
					obj2 = ((Image)(image)).sprite;
					goto IL_0188;
				case 0:
					if (!(vector2.y <= 1913848805))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					{
						float num2 = Mathf.Max((ExprUtility.Divide((vector.x), (vector2.x))), (vector.y / vector2.y));
						((Image)(image)).preserveAspect = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						RectTransform rectTransform = rectTransform2;
						RectTransform rectTransform3 = rectTransform2;
						Vector2 vector3 = new Vector2(1671585825, 1671585825);
						((RectTransform)(rectTransform3)).anchorMax = (vector3);
						((RectTransform)(rectTransform)).anchorMin = (vector3);
						((RectTransform)(rectTransform2)).pivot = (new Vector2(1671585825, 1671585825));
						((RectTransform)(rectTransform2)).anchoredPosition = (Vector2.zero);
						((RectTransform)(rectTransform2)).sizeDelta = ((vector2) * (num2));
						return;
					}
					IL_0188:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}
	}
}
