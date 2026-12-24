namespace VGame.YIUI.Common
{
	public sealed class Item_Achievement_1 : Item_Achievement_1Base, IRecycleUI
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAchieveIconAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string iconName;

			public int version;

			public Item_Achievement_1 <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Achievement_1 item_Achievement_ = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 6);
					ETTask<Sprite> eTTask = default;
					string text = default;
					string text2 = default;
					Icon icon = default;
					Sprite sprite = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask<Sprite>)(SpriteLoader.LoadSpriteByAtlasAsync((string)(text), (string)(text2), (string)(null)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0137;
						case 2:
							if (!string.IsNullOrEmpty(text2))
							{
								num2 = 7;
								continue;
							}
							goto IL_00d9;
						case 8:
							if ((UnityEngine.Object)(((Item_Achievement_1Base)(item_Achievement_)).u_ComImg_AchieveIconImage) != (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							break;
						case 5:
							Log.Warning((string)(ZString.Format((string)("[Item_Achievement_1] 图标路径解析失败: {0}"), (string)(((Icon)(icon)).Path))));
							break;
						case 4:
							(text, text2) = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(((Icon)(icon)).Path));
							if (!string.IsNullOrEmpty(text))
							{
								num2 = 2;
								continue;
							}
							goto IL_00d9;
						case 0:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 10:
							((Image)(((Item_Achievement_1Base)(item_Achievement_)).u_ComImg_AchieveIconImage)).sprite = (Sprite)(sprite);
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							Log.Warning((string)(ZString.Format((string)("[Item_Achievement_1] 图标配置缺失: {0}"), (string)(iconName))));
							break;
						default:
							icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(iconName));
							num2 = ((icon != null) ? 4 : 9);
							continue;
						case 1:
							{
								sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
								if (version == item_Achievement_._iconLoadVersion)
								{
									num2 = 8;
									continue;
								}
								break;
							}
							IL_00d9:
							num2 = 5;
							continue;
							IL_0137:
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

		private int _iconLoadVersion;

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

		public void UpdateData(CultivationScriptAchievementPreviewData data)
		{
			int num = 3;
			Item_Achievement_1 item_Achievement_6 = default;
			int num6 = default;
			bool flag = default;
			Item_Achievement_1 item_Achievement_2 = default;
			Item_Achievement_1 item_Achievement_4 = default;
			int num5 = default;
			CAchievement cAchievement = default;
			Item_Achievement_1 item_Achievement_5 = default;
			int num4 = default;
			while (true)
			{
				Item_Achievement_1 item_Achievement_3;
				int num3;
				Item_Achievement_1 item_Achievement_;
				int num2;
				switch (num)
				{
				case 2:
					((Item_Achievement_1Base)(item_Achievement_6)).ApplyStateAchieveLevel((Item_Achievement_1Base.EAchieveLevel)(num6));
					if (!flag)
					{
						item_Achievement_2 = this;
						num = 4;
					}
					else
					{
						item_Achievement_2 = this;
						num = 10;
					}
					break;
				case 8:
					flag = (uint)((CultivationScriptAchievementPreviewData)(data)).CompeteTimestamp > (uint)ExprUtility.Multiply((-1691519837), (0));
					if (!flag)
					{
						item_Achievement_4 = this;
						num = 1;
					}
					else
					{
						item_Achievement_4 = this;
						num = 0;
					}
					break;
				default:
					num5 = (_iconLoadVersion += 1);
					if ((UnityEngine.Object)(((Item_Achievement_1Base)(this)).u_ComImg_AchieveIconImage) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00aa;
				case 7:
					((Image)(((Item_Achievement_1Base)(this)).u_ComImg_AchieveIconImage)).sprite = (Sprite)(null);
					goto IL_00aa;
				case 0:
					item_Achievement_3 = item_Achievement_4;
					num3 = (int)Item_Achievement_1.GetAchieveLevel((ERarity)((int)((CAchievement)(cAchievement)).StatusLevel));
					goto IL_0265;
				case 10:
					item_Achievement_ = item_Achievement_2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0291;
				case 5:
					cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((((CultivationScriptAchievementPreviewData)(data)).AchievementID));
					if (cAchievement == null)
					{
						return;
					}
					num = 8;
					break;
				case 9:
					((Item_Achievement_1Base)(item_Achievement_5)).ApplyStateItemStates((Item_Achievement_1Base.EItemStates)(num4));
					((ETTask)(((Item_Achievement_1)(this)).LoadAchieveIconAsync((string)(((CAchievement)(cAchievement)).Icon), (num5)))).Coroutine();
					((TMP_Text)(((Item_Achievement_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(((CAchievement)(cAchievement)).Name);
					((TMP_Text)(((Item_Achievement_1Base)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(((CAchievement)(cAchievement)).Desc);
					num = (flag ? 11 : 6);
					break;
				case 1:
					item_Achievement_3 = item_Achievement_4;
					num3 = 3;
					goto IL_0265;
				case 11:
					((TMP_Text)(((Item_Achievement_1Base)(this)).u_ComTxt_LockTextMeshProUGUI)).text = (string)(((Item_Achievement_1)(this)).FormatDateFromServerTimestamp((((CultivationScriptAchievementPreviewData)(data)).CompeteTimestamp)));
					return;
				case 4:
					item_Achievement_ = item_Achievement_2;
					num2 = 1;
					goto IL_0291;
				case 6:
					{
						((TMP_Text)(((Item_Achievement_1Base)(this)).u_ComTxt_LockTextMeshProUGUI)).text = (string)("未解锁");
						return;
					}
					IL_00aa:
					num = 5;
					break;
					IL_0291:
					num4 = num2;
					item_Achievement_5 = item_Achievement_;
					num = 9;
					break;
					IL_0265:
					num6 = num3;
					item_Achievement_6 = item_Achievement_3;
					num = 2;
					break;
				}
			}
		}

		private static EAchieveLevel GetAchieveLevel(ERarity rarity)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (EAchieveLevel)(1);
				case 2:
					return (EAchieveLevel)(0);
				}
				switch (rarity - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
				case ERarity.Silver:
					return (EAchieveLevel)2;
				case ERarity.Gold:
					num = 0;
					break;
				case ERarity.None:
					num = 2;
					break;
				default:
					return (EAchieveLevel)3;
				}
			}
		}

		public void Recycle()
		{
			_iconLoadVersion = ExprUtility.Add((_iconLoadVersion), (1));
		}

		[AsyncStateMachine(typeof(<LoadAchieveIconAsync>d__9))]
		private unsafe ETTask LoadAchieveIconAsync(string iconName, int version)
		{
			<LoadAchieveIconAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.iconName = iconName;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private string FormatDateFromServerTimestamp(int timestamp)
		{
			DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime.AddHours(249066162);
			return ZString.Format((string)("{0}.{1}.{2}"), (dateTime.Year), (dateTime.Month), (dateTime.Day));
		}
	}
}
