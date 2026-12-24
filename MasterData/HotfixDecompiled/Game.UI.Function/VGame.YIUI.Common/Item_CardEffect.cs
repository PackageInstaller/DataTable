namespace VGame.YIUI.Common
{
	public sealed class Item_CardEffect : Item_CardEffectBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadEffectIcon>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CardEffect <>4__this;

			public string iconStr;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CardEffect item_CardEffect2 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					Item_CardEffect item_CardEffect5 = default;
					ETTask eTTask = default;
					Item_CardEffect item_CardEffect3 = default;
					float num3 = default;
					while (true)
					{
						Item_CardEffect item_CardEffect4;
						float num4;
						switch (num2)
						{
						case 6:
							if (!(UnityEngine.Object)(((Image)(((Item_CardEffectBase)(item_CardEffect2)).u_ComImg_IconImage)).sprite) != (UnityEngine.Object)(null))
							{
								item_CardEffect5 = item_CardEffect2;
								num2 = 2;
							}
							else
							{
								item_CardEffect5 = item_CardEffect2;
								num2 = 4;
							}
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						default:
							eTTask = ((ETTask)(((Image)(((Item_CardEffectBase)(item_CardEffect2)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(iconStr), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_008b;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(((Item_CardEffectBase)(item_CardEffect2)).u_ComImg_IconImage))
							{
								break;
							}
							num2 = 6;
							continue;
						case 2:
							item_CardEffect4 = item_CardEffect5;
							num4 = 1913848805;
							goto IL_01d7;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							item_CardEffect4 = item_CardEffect5;
							num4 = 1908845755;
							goto IL_01d7;
						case 1:
							{
								((Item_CardEffect)(item_CardEffect3)).SetIconAlpha((num3));
								break;
							}
							IL_01d7:
							num3 = num4;
							item_CardEffect3 = item_CardEffect4;
							num2 = 1;
							continue;
							IL_008b:
							num2 = 7;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const string NewLabelSprite = "<sprite name=icon_tap_new_w>";

		private const string MaxLevelSprite = "<sprite name=icon_tap_mastered>";

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((Item_CardEffectBase)(this)).u_ComTxt_UpValueTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
			((TMP_Text)(((Item_CardEffectBase)(this)).u_ComTxt_EffectContentTextMeshProUGUI)).AddListenClickLink((Action<string>)(new Action<string>(OnClickLinkCallback)));
		}

		private void OnClickLinkCallback(string linkValue)
		{
			UITipsPanelHelper.ShowLinkTips((string)(linkValue), (RectTransform)(((TMP_Text)(((Item_CardEffectBase)(this)).u_ComTxt_EffectContentTextMeshProUGUI)).rectTransform));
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
			((TMP_Text)(((Item_CardEffectBase)(this)).u_ComTxt_EffectContentTextMeshProUGUI)).RemoveListenClickLink();
		}

		public void SetData(Item_CardEffectData data)
		{
			int num = 4;
			Item_CardEffect item_CardEffect4 = default;
			CAssistEffectConf cAssistEffectConf = default;
			Item_CardEffect item_CardEffect2 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				Item_CardEffect item_CardEffect3;
				object obj2;
				int num3;
				switch (num)
				{
				case 5:
					item_CardEffect3 = item_CardEffect4;
					obj2 = null;
					goto IL_0118;
				case 6:
					num3 = ((((data.Level < ((Item_CardEffect)(this)).GetMasterLevel()) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0127;
				case 0:
					if (!data.IsLock)
					{
						num = 6;
						continue;
					}
					goto IL_00f5;
				case 2:
					item_CardEffect3 = item_CardEffect4;
					obj2 = ((CAssistEffectConf)(cAssistEffectConf)).AssistEffectIcon;
					goto IL_0118;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0127;
				case 1:
					((Item_CardEffect)(item_CardEffect2)).SetEffectIcon((string)(obj));
					if (data.isMain)
					{
						num = 0;
						continue;
					}
					goto IL_00f5;
				case 7:
					{
						bool flag = (byte)num2 != 0;
						((Item_CardEffect)(this)).SetEffectDescription((string)(data.Desc), (string)(data.UpValue), ((data.isNew ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						((UIStateBinder)(((Item_CardEffectBase)(this)).u_ComUpEffectState)).ApplyState(((data.IsLock ? ((byte)1) : ((byte)0))) != 0);
						((TMP_Text)(((Item_CardEffectBase)(this)).u_ComTxt_LabelTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}星解锁"), (data.StarLv))), (((byte)(1))) != 0);
						return;
					}
					IL_0127:
					num2 = num3;
					num = 7;
					continue;
					IL_0118:
					obj = obj2;
					item_CardEffect2 = item_CardEffect3;
					num = 1;
					continue;
					IL_00f5:
					num = 3;
					continue;
				}
				cAssistEffectConf = ((TbAssistEffectConf)(((Tables)(CfgManager.tables)).TbAssistEffectConf)).Get((data.EffectID), (data.Level));
				if (cAssistEffectConf == null)
				{
					item_CardEffect4 = this;
					num = 5;
				}
				else
				{
					item_CardEffect4 = this;
					num = 2;
				}
			}
		}

		private void SetEffectIcon(string iconStr)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Image)(((Item_CardEffectBase)(this)).u_ComImg_IconImage)).sprite = (Sprite)(null);
					((Item_CardEffect)(this)).SetIconAlpha((1913848805));
					if (!string.IsNullOrWhiteSpace(iconStr))
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((Item_CardEffect)(this)).LoadEffectIcon((string)(iconStr)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadEffectIcon>d__8))]
		private unsafe ETTask LoadEffectIcon(string iconStr)
		{
			<LoadEffectIcon>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.iconStr = iconStr;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetIconAlpha(float alpha)
		{
			Color color = ((Graphic)(((Item_CardEffectBase)(this)).u_ComImg_IconImage)).color;
			color.a = alpha;
			((Graphic)(((Item_CardEffectBase)(this)).u_ComImg_IconImage)).color = (color);
		}

		private int GetMasterLevel()
		{
			return ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).AssistCardEquipLevel;
		}

		private void SetEffectDescription(string description, string upValue, bool isNew, bool isMaxLevel)
		{
			((TMP_Text)(((Item_CardEffectBase)(this)).u_ComTxt_EffectContentTextMeshProUGUI)).text = (string)(Item_CardEffect.GetEffectText((string)(description), (string)(upValue), ((isNew ? ((byte)1) : ((byte)0))) != 0, ((isMaxLevel ? ((byte)1) : ((byte)0))) != 0));
		}

		private unsafe static string GetEffectText(string desc, string upValue, bool isNew, bool isMaxLevel)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
										goto __obf_state_1225_default;
					__obf_state_1225_0:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<sprite name=icon_tap_mastered>"));
						goto IL_00ca;
					__obf_state_1225_default:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(desc));
						if (!string.IsNullOrEmpty(upValue))
						{
							goto __obf_state_1225_4;
						}
						goto IL_00c5;
					__obf_state_1225_4:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" <font=\"YingHeiPRC W8\"><color=#04D156><cspace=1.28>"));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(upValue));
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("</cspace></font>"));
						goto IL_00c5;
					__obf_state_1225_3:
						((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<sprite name=icon_tap_new_w>"));
						goto IL_0079;
					__obf_state_1225_1:
						{
							return utf16ValueStringBuilder.ToString();
						}
					IL_00ca:
						goto __obf_state_1225_1;
					IL_00c5:
						if (isNew)
						{
							goto __obf_state_1225_3;
						}
						goto IL_0079;
					IL_0079:
						if (isMaxLevel)
						{
							goto __obf_state_1225_0;
						}
						goto IL_00ca;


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
	}
}
