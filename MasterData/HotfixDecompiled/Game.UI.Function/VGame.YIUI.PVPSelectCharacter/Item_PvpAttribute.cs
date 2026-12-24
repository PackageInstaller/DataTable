namespace VGame.YIUI.PVPSelectCharacter
{
	public sealed class Item_PvpAttribute : Item_PvpAttributeBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlaySelectAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool selected;

			public Item_PvpAttribute <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_PvpAttribute item_PvpAttribute = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						case 10:
							if (((GameObject)(item_PvpAttribute.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((UIBase)(item_PvpAttribute)).PlayByCustomAnimEvent((string)("UI_Item_PvpAttribute_Selected")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0092;
						case 9:
							((ETTask)(eTTask)).GetResult();
							break;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((Item_PvpAttributeBase)(item_PvpAttribute)).ApplyStateSelect((Item_PvpAttributeBase.ESelect)(0));
							eTTask = ((ETTask)(((UIBase)(item_PvpAttribute)).PlayByCustomAnimEvent((string)("UI_Item_PvpAttribute_Pressed")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00d5;
						case 3:
							num2 = ((!selected) ? 4 : 2);
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (version == item_PvpAttribute._selectAnimVersion)
							{
								num2 = 12;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						default:
							num2 = ((num != (1)) ? 3 : 7);
							continue;
						case 12:
							if (!(UnityEngine.Object)(item_PvpAttribute.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							break;
						case 0:
							{
								((Item_PvpAttributeBase)(item_PvpAttribute)).ApplyStateSelect((Item_PvpAttributeBase.ESelect)(1));
								break;
							}
							IL_0092:
							num2 = 5;
							continue;
							IL_00d5:
							num2 = 9;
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

		private const string AnimPressed = "UI_Item_PvpAttribute_Pressed";

		private const string AnimSelected = "UI_Item_PvpAttribute_Selected";

		private int _selectAnimVersion;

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

		public void HoldShowStart()
		{
			int num = 0;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 2;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
			}
		}

		public unsafe void SetData(cfg.Cultivation.EAttributeType type, int value, bool selected)
		{
			int num = 1;
			Item_PvpAttribute item_PvpAttribute2 = default;
			Item_PvpAttribute item_PvpAttribute3 = default;
			int num3 = default;
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			while (true)
			{
				Item_PvpAttribute item_PvpAttribute;
				int num2;
				switch (num)
				{
				case 2:
					((TMP_Text)(((Item_PvpAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					((Item_PvpAttributeBase)(this)).ApplyStateRatingColor((Item_PvpAttributeBase.ERatingColor)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 3:
					item_PvpAttribute = item_PvpAttribute2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0167;
				case 4:
					((Item_PvpAttributeBase)(item_PvpAttribute3)).ApplyStateSelect((Item_PvpAttributeBase.ESelect)(num3));
					((Item_PvpAttributeBase)(this)).ApplyStateAdd((Item_PvpAttributeBase.EAdd)(ExprUtility.Xor((-2097817526), (-2097817525))));
					num = ((!CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)type), (value), out attributeGrade) || attributeGrade == null) ? 2 : 0);
					continue;
				case 5:
					item_PvpAttribute = item_PvpAttribute2;
					num2 = 1;
					goto IL_0167;
				case 0:
					{
						((TMP_Text)(((Item_PvpAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).text = (string)(((cfg.Cultivation.AttributeGrade)(attributeGrade)).Name);
						((Graphic)(((Item_PvpAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).color = (CultivationViewUtil.GetAttributeGradeTextColor((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType)));
						return;
					}
					IL_0167:
					num3 = num2;
					item_PvpAttribute3 = item_PvpAttribute;
					num = 4;
					continue;
				}
				string text = CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)type));
				((TMP_Text)(((Item_PvpAttributeBase)(this)).u_ComText_NormalNameTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
				((TMP_Text)(((Item_PvpAttributeBase)(this)).u_ComText_SelectNameTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
				if (!selected)
				{
					item_PvpAttribute2 = this;
					num = 5;
				}
				else
				{
					item_PvpAttribute2 = this;
					num = 3;
				}
			}
		}

		public void SetSelected(bool selected, bool playAnim)
		{
			int num = ((!playAnim) ? 2 : 3);
			Item_PvpAttribute item_PvpAttribute2 = default;
			Item_PvpAttribute item_PvpAttribute3 = default;
			int num3 = default;
			while (true)
			{
				Item_PvpAttribute item_PvpAttribute;
				int num2;
				switch (num)
				{
				case 0:
					item_PvpAttribute = item_PvpAttribute2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ab;
				case 4:
					item_PvpAttribute = item_PvpAttribute2;
					num2 = 0;
					goto IL_00ab;
				case 1:
					((Item_PvpAttributeBase)(item_PvpAttribute3)).ApplyStateSelect((Item_PvpAttributeBase.ESelect)(num3));
					return;
				case 3:
					{
						((ETTask)(((Item_PvpAttribute)(this)).PlaySelectAsync(((selected ? ((byte)1) : ((byte)0))) != 0, (_selectAnimVersion = ExprUtility.Add((_selectAnimVersion), (1)))))).Coroutine();
						return;
					}
					IL_00ab:
					num3 = num2;
					item_PvpAttribute3 = item_PvpAttribute;
					num = 1;
					continue;
				}
				_selectAnimVersion += ExprUtility.Xor((-2097817526), (-2097817525));
				if (!selected)
				{
					item_PvpAttribute2 = this;
					num = 0;
				}
				else
				{
					item_PvpAttribute2 = this;
					num = 4;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlaySelectAsync>d__11))]
		private unsafe ETTask PlaySelectAsync(bool selected, int version)
		{
			<PlaySelectAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selected = selected;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
