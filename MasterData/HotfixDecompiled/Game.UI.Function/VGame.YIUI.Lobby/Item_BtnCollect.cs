namespace VGame.YIUI.Lobby
{
	public sealed class Item_BtnCollect : Item_BtnCollectBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickCollectItemAction>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_BtnCollect <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_BtnCollect item_BtnCollect = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					Action<ESystemType> action = default;
					YIUI_Item_BtnCollectElementData yIUI_Item_BtnCollectElementData = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0215;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							break;
						case 0:
							action(item_BtnCollect._data.SystemType);
							break;
						case 6:
						{
							YIUI_Item_BtnCollectElementData data = item_BtnCollect._data;
							if (data == null)
							{
								yIUI_Item_BtnCollectElementData = data;
								num2 = 8;
							}
							else
							{
								yIUI_Item_BtnCollectElementData = data;
								num2 = 7;
							}
							continue;
						}
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = (((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)((int)item_BtnCollect._data.SystemType)) ? 6 : 5);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0215;
						case 5:
						{
							string text = Lang.GetText((((CSystemUnlockConf)(((TbSystemUnlockConf)(((Tables)(CfgManager.tables)).TbSystemUnlockConf)).GetOrDefault((ESystemType)((int)item_BtnCollect._data.SystemType)))).LockTextID), (((byte)(0))) != 0);
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((420217873));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 8:
							break;
						case 7:
							{
								Action<ESystemType> clickAction = yIUI_Item_BtnCollectElementData.ClickAction;
								if (clickAction == null)
								{
									action = clickAction;
									num2 = 9;
								}
								else
								{
									action = clickAction;
									num2 = 0;
								}
								continue;
							}
							IL_0215:
							num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private YIUI_Item_BtnCollectElementData _data;

		private VGameRedDotBind _redDotBind;

		protected override void Initialize()
		{
			_redDotBind = ((GameObject)(OwnerGameObject)).GetComponentInChildren<VGameRedDotBind>((((byte)(1))) != 0);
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

		[AsyncStateMachine(typeof(<OnEventClickCollectItemAction>d__7))]
		protected unsafe override ETTask OnEventClickCollectItemAction()
		{
			<OnEventClickCollectItemAction>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateData(YIUI_Item_BtnCollectElementData data, bool select)
		{
			int num = 0;
			VGameRedDotBind vGameRedDotBind = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((VGameRedDotBind)(vGameRedDotBind)).SetKey((ERedDot)((int)RedDotHelper.SysTypeToRedDotKeyType((ESystemType)((int)data.SystemType))));
					return;
				}
				_data = data;
				((ETTask)(((Image)(((Item_BtnCollectBase)(this)).u_ComCollectIcon)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				((ETTask)(((Image)(((Item_BtnCollectBase)(this)).u_ComCollectDeco)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
				((TMP_Text)(((Item_BtnCollectBase)(this)).u_ComCollectNum)).text = (string)($"A {data.Seq:D2}");
				((TMP_Text)(((Item_BtnCollectBase)(this)).u_ComCollectName)).text = (string)(data.Name);
				bool flag = ((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)((int)_data.SystemType));
				((GameObject)(((UnityEngine.Component)(((Item_BtnCollectBase)(this)).u_ComLockRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				VGameRedDotBind redDotBind = _redDotBind;
				if ((object)redDotBind == null)
				{
					vGameRedDotBind = redDotBind;
					num = 2;
				}
				else
				{
					vGameRedDotBind = redDotBind;
					num = 1;
				}
			}
		}
	}
}
