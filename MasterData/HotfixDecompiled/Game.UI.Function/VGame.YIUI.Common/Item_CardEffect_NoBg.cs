namespace VGame.YIUI.Common
{
	public sealed class Item_CardEffect_NoBg : Item_CardEffect_NoBgBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadEffectIcon>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CardEffect_NoBg <>4__this;

			public string iconName;

			public int requestId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CardEffect_NoBg item_CardEffect_NoBg = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if ((UnityEngine.Object)(((Image)(((Item_CardEffect_NoBgBase)(item_CardEffect_NoBg)).u_ComImg_IconImage)).sprite) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							((Item_CardEffect_NoBg)(item_CardEffect_NoBg)).SetIconAlpha((1908845755));
							break;
						default:
							eTTask = ((ETTask)(((Image)(((Item_CardEffect_NoBgBase)(item_CardEffect_NoBg)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(iconName), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0130;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						case 3:
							if ((UnityEngine.Object)(((Item_CardEffect_NoBgBase)(item_CardEffect_NoBg)).u_ComImg_IconImage))
							{
								num2 = 6;
								continue;
							}
							break;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (requestId == item_CardEffect_NoBg._iconRequestId)
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_0130:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private VerticalLayoutGroup _contentLayout;

		private LayoutElement _itemLayout;

		private int _iconRequestId;

		protected override void Initialize()
		{
			_contentLayout = ((UnityEngine.Component)(((Transform)(((TMP_Text)(((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).transform)).parent)).GetComponent<VerticalLayoutGroup>();
			_itemLayout = ((UnityEngine.Component)(OwnerRectTransform)).GetComponent<LayoutElement>();
			((GameObject)(((UnityEngine.Component)(((Item_CardEffect_NoBgBase)(this)).u_ComTxt_UpTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((TMP_Text)(((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).AddListenClickLink((Action<string>)(new Action<string>(OnClickLink)));
		}

		protected override void OnDestroy()
		{
			((TMP_Text)(((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).RemoveListenClickLink();
		}

		public void SetData(Item_CardEffectData data, bool showLine = false)
		{
			int num = 2;
			Item_CardEffect_NoBg item_CardEffect_NoBg3 = default;
			CAssistEffectConf cAssistEffectConf = default;
			Item_CardEffect_NoBg item_CardEffect_NoBg = default;
			object obj = default;
			while (true)
			{
				Item_CardEffect_NoBg item_CardEffect_NoBg2;
				object obj2;
				switch (num)
				{
				case 3:
					item_CardEffect_NoBg2 = item_CardEffect_NoBg3;
					obj2 = null;
					goto IL_007b;
				case 1:
					item_CardEffect_NoBg2 = item_CardEffect_NoBg3;
					obj2 = ((CAssistEffectConf)(cAssistEffectConf)).AssistEffectIcon;
					goto IL_007b;
				case 0:
					{
						((Item_CardEffect_NoBg)(item_CardEffect_NoBg)).SetEffectIcon((string)(obj));
						((TMP_Text)(((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(Item_CardEffect_NoBg.GetEffectText((Item_CardEffectData)(data)));
						((GameObject)(((UnityEngine.Component)(((Item_CardEffect_NoBgBase)(this)).u_ComLineRectTransform)).gameObject)).SetActive(((showLine ? ((byte)1) : ((byte)0))) != 0);
						((Item_CardEffect_NoBg)(this)).UpdateItemHeight(((showLine ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_007b:
					obj = obj2;
					item_CardEffect_NoBg = item_CardEffect_NoBg2;
					num = 0;
					continue;
				}
				cAssistEffectConf = ((TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((data.EffectID), (data.Level));
				if (cAssistEffectConf == null)
				{
					item_CardEffect_NoBg3 = this;
					num = 3;
				}
				else
				{
					item_CardEffect_NoBg3 = this;
					num = 1;
				}
			}
		}

		private unsafe void UpdateItemHeight(bool showLine)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				default:
				{
					rect = ((RectTransform)((RectTransform)((UnityEngine.Component)(_contentLayout)).transform)).rect;
					float num5 = ((Rect*)((nint)(&rect)))->width - (float)((RectOffset)(((LayoutGroup)(_contentLayout)).padding)).horizontal;
					TextMeshProUGUI textMeshProUGUI = ((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					float num6 = Mathf.Max((((LayoutElement)(_itemLayout)).minHeight), (Mathf.Ceil((((TMP_Text)(textMeshProUGUI)).GetPreferredValues((num5), (1913848805)).y))));
					((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).sizeDelta = (new Vector2(num5, num6));
					num2 = ExprUtility.Add((num6), (((RectOffset)(((LayoutGroup)(_contentLayout)).padding)).vertical));
					if (showLine)
					{
						num = 1;
						break;
					}
					goto IL_0143;
				}
				case 1:
				{
					float num3 = num2;
					float num4 = ((HorizontalOrVerticalLayoutGroup)(_contentLayout)).spacing;
					rect = ((RectTransform)(((Item_CardEffect_NoBgBase)(this)).u_ComLineRectTransform)).rect;
					num2 = ExprUtility.Add((num3), (num4 + ((Rect*)((nint)(&rect)))->height));
					goto IL_0143;
				}
				case 2:
					{
						((LayoutElement)(_itemLayout)).preferredHeight = (num2);
						return;
					}
					IL_0143:
					num = 2;
					break;
				}
			}
		}

		private unsafe static string GetEffectText(Item_CardEffectData data)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					int num = 10;
					ref Utf16ValueStringBuilder reference2 = default;
					object obj = default;
					while (true)
					{
						ref Utf16ValueStringBuilder reference;
						string text;
						switch (num)
						{
						case 4:
							((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)))->Append((string)(obj));
							if (!string.IsNullOrEmpty(data.UpValue))
							{
								num = 9;
								break;
							}
							goto IL_008e;
						default:
							reference = ref utf16ValueStringBuilder;
							text = data.Desc;
							if (text == null)
							{
								obj = text;
								reference2 = ref reference;
								num = 2;
								break;
							}
							goto IL_01b8;
						case 1:
							if (data.Level >= ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).AssistCardEquipLevel)
							{
								num = 7;
								break;
							}
							goto IL_00b1;
						case 2:
							reference = ref reference2;
							text = string.Empty;
							goto IL_01b8;
						case 0:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<sprite name=icon_tap_new_w>"));
							goto IL_007e;
						case 8:
							if (!data.IsLock)
							{
								num = 1;
								break;
							}
							goto IL_00b1;
						case 5:
							if (data.isMain)
							{
								num = 8;
								break;
							}
							goto IL_00b1;
						case 7:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<sprite name=icon_tap_mastered>"));
							goto IL_00b1;
						case 3:
							if (data.isNew)
							{
								num = 0;
								break;
							}
							goto IL_007e;
						case 9:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" <font=\"YingHeiPRC W8\"><color=#04D156><cspace=0.78>"));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(data.UpValue));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("</cspace></color></font>"));
							goto IL_008e;
						case 6:
							{
								return utf16ValueStringBuilder.ToString();
							}
							IL_008e:
							num = 3;
							break;
							IL_01b8:
							obj = text;
							reference2 = ref reference;
							num = 4;
							break;
							IL_007e:
							num = 5;
							break;
							IL_00b1:
							num = 6;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void SetEffectIcon(string iconName)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((Item_CardEffect_NoBg)(this)).LoadEffectIcon((string)(iconName), (num2)))).Coroutine();
					return;
				}
				num2 = (_iconRequestId += ExprUtility.Xor((-2097817526), (-2097817525)));
				((Image)(((Item_CardEffect_NoBgBase)(this)).u_ComImg_IconImage)).sprite = (Sprite)(null);
				((Item_CardEffect_NoBg)(this)).SetIconAlpha((1913848805));
				if (!string.IsNullOrWhiteSpace(iconName))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<LoadEffectIcon>d__9))]
		private unsafe ETTask LoadEffectIcon(string iconName, int requestId)
		{
			<LoadEffectIcon>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.iconName = iconName;
			obj.requestId = requestId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetIconAlpha(float alpha)
		{
			Color color = ((Graphic)(((Item_CardEffect_NoBgBase)(this)).u_ComImg_IconImage)).color;
			color.a = alpha;
			((Graphic)(((Item_CardEffect_NoBgBase)(this)).u_ComImg_IconImage)).color = (color);
		}

		private void OnClickLink(string linkValue)
		{
			UITipsPanelHelper.ShowLinkTips((string)(linkValue), (RectTransform)(((TMP_Text)(((Item_CardEffect_NoBgBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).rectTransform));
		}
	}
}
