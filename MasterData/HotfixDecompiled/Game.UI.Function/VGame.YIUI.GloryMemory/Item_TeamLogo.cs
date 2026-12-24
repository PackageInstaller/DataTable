namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamLogo : Item_TeamLogoBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyTagEditAsync>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamLogo <>4__this;

			public string text;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamLogo item_TeamLogo = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 12, 
						2 => 6, 
						0 => 2, 
						_ => 21, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					int editingTagIndex = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ce;
						case 19:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((Item_TeamLogo)(item_TeamLogo)).RefreshTagListAsync((List<string>)(item_TeamLogo._currentTagList)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_024b;
						case 3:
							if (item_TeamLogo._currentTagList.Count < ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 5;
								continue;
							}
							goto IL_0510;
						case 14:
							item_TeamLogo._currentTagList.Clear();
							item_TeamLogo._currentTagList.AddRange(item_TeamLogo._tagBackupList);
							eTTask = ((ETTask)(((Item_TeamLogo)(item_TeamLogo)).RefreshTagListAsync((List<string>)(item_TeamLogo._currentTagList)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0296;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (editingTagIndex >= 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_0510;
						case 5:
							item_TeamLogo._currentTagList.Add(text);
							goto IL_0510;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0296;
						case 9:
							item_TeamLogo._currentTagList[editingTagIndex] = text;
							goto IL_0510;
						default:
							if (item_TeamLogo._currentTagList != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 16:
						{
							bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
							item_TeamLogo._tagRequestInFlight = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (!flag)
							{
								num2 = 14;
								continue;
							}
							goto IL_00af;
						}
						case 20:
							item_TeamLogo._currentTagList.RemoveAt(editingTagIndex);
							goto IL_0510;
						case 18:
							((ETTask)(eTTask)).GetResult();
							item_TeamLogo._tagRequestInFlight = (byte)(1) != 0;
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).NetworkComp())).RequestGloryMemorySlotEditTags((item_TeamLogo._teamId), (item_TeamLogo._slotId), (IList<string>)(item_TeamLogo._currentTagList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_03ce;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024b;
						case 4:
							((ETTask)(eTTask)).GetResult();
							TraceRt.ViewEnter((135397266));
							UIHelper.SmallPopupTips((string)("网络异常，标签保存失败"), (Action<bool>)(null), (System.Action)(null));
							TraceRt.ViewExit();
							Log.LogWarning((string)("[GloryMemory][Tag] 编辑标签请求失败，已回滚: teamId={0} slotId={1}"), (item_TeamLogo._teamId), (item_TeamLogo._slotId));
							goto IL_00af;
						case 10:
							if (editingTagIndex < item_TeamLogo._currentTagList.Count)
							{
								num2 = 9;
								continue;
							}
							goto IL_04f8;
						case 13:
							if (editingTagIndex >= 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_04f8;
						case 0:
							item_TeamLogo._tagBackupList.Clear();
							item_TeamLogo._tagBackupList.AddRange(item_TeamLogo._currentTagList);
							editingTagIndex = item_TeamLogo._editingTagIndex;
							num2 = ((!string.IsNullOrEmpty(text)) ? 13 : 8);
							continue;
						case 11:
							if (editingTagIndex < item_TeamLogo._currentTagList.Count)
							{
								num2 = 20;
								continue;
							}
							goto IL_0510;
						case 17:
							{
								((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).SyncSlotTagList((item_TeamLogo._teamId), (item_TeamLogo._slotId), (IReadOnlyList<string>)(item_TeamLogo._currentTagList));
								break;
							}
							IL_0296:
							num2 = 4;
							continue;
							IL_04f8:
							num2 = 3;
							continue;
							IL_0510:
							num2 = 1;
							continue;
							IL_00af:
							num2 = 17;
							continue;
							IL_03ce:
							num2 = 16;
							continue;
							IL_024b:
							num2 = 18;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshSwitchListAsync>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<GloryMemoryTeamBriefData> teamBriefList;

			public Item_TeamLogo <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamLogo item_TeamLogo = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0082;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<GloryMemoryTeamBriefData>)(teamBriefList), (PooledUIElementCollection<Item_SwitchListCell>)(item_TeamLogo._switchListCellList), (Action<GloryMemoryTeamBriefData, Item_SwitchListCell, int>)(new Action<GloryMemoryTeamBriefData, Item_SwitchListCell, int>(item_TeamLogo.SetSwitchListCellData)), (RectTransform)(((Item_TeamLogoBase)(item_TeamLogo)).u_ComTeamSwitchListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0082;
						default:
							if (teamBriefList != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0082:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshTagListAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamLogo <>4__this;

			public List<string> tagList;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamLogo item_TeamLogo = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 11);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num5 = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						int num6;
						switch (num2)
						{
						default:
							item_TeamLogo._currentTagList = tagList;
							item_TeamLogo._tagSlotDataList.Clear();
							num2 = ((tagList != null) ? 7 : 5);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num2 = ((num5 < num3) ? 10 : 9);
							continue;
						case 1:
							item_TeamLogo._tagSlotDataList.Add(null);
							goto IL_019d;
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010e;
						case 5:
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0277;
						case 10:
							item_TeamLogo._tagSlotDataList.Add(tagList[num5]);
							num5 += 1;
							goto IL_00f6;
						case 6:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<string>)(item_TeamLogo._tagSlotDataList), (PooledUIElementCollection<Item_TeamTag>)(item_TeamLogo._teamTagList), (Action<string, Item_TeamTag, int>)(new Action<string, Item_TeamTag, int>(item_TeamLogo.SetTeamTagData)), (RectTransform)(((Item_TeamLogoBase)(item_TeamLogo)).u_ComTagListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_010e;
						case 9:
							if (num3 < (1))
							{
								num2 = 1;
								continue;
							}
							goto IL_019d;
						case 7:
							num6 = tagList.Count;
							goto IL_0277;
						case 8:
							num3 = Mathf.Min((num4), (1));
							num5 = 0;
							goto IL_00f6;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00f6:
							num2 = 4;
							continue;
							IL_0277:
							num4 = num6;
							num2 = 8;
							continue;
							IL_010e:
							num2 = 2;
							continue;
							IL_019d:
							num2 = 6;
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

		private PooledUIElementCollection<Item_SwitchListCell> _switchListCellList;

		private PooledUIElementCollection<Item_TeamTag> _teamTagList;

		private bool _allowTeamSwitch = (byte)(1) != 0;

		private bool _isBrief = (byte)(1) != 0;

		private readonly List<string> _tagSlotDataList = new List<string>(ExprUtility.Xor((-2097817526), (-2097817525)));

		private List<string> _currentTagList;

		private int _editingTagIndex;

		private int _teamId;

		private int _slotId;

		private bool _isTempSlot;

		private bool _tagRequestInFlight;

		private readonly List<string> _tagBackupList = new List<string>(ExprUtility.Xor((-2097817526), (-2097817525)));

		protected override void Initialize()
		{
						goto __obf_state_596_default;
			__obf_state_596_3:
				{
					Button button = ((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComImg_LogoImage)).gameObject)).AddComponent<Button>();
					((Selectable)(button)).transition = (Selectable.Transition)(0);
					((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventToggleSwitchListAction)));
					((CanvasRenderer)(((Graphic)(((Item_TeamLogoBase)(this)).u_ComImg_LogoImage)).canvasRenderer)).SetColor((Color.white));
					return;
				}
			__obf_state_596_2:
				if ((UnityEngine.Object)(((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComImg_LogoImage)).gameObject)).GetComponent<Button>()) == (UnityEngine.Object)(null))
				{
					goto __obf_state_596_3;
				}
				return;
			__obf_state_596_1:
				((UIClickOutsideMask)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListUIClickOutsideMask)).StartClickOutside((System.Action)(new System.Action(OnClickOutsideCloseSwitchList)));
				goto IL_00e1;
			__obf_state_596_default:
				{
					_switchListCellList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SwitchListCell>((UIBase)(this));
					_teamTagList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_TeamTag>((UIBase)(this));
					if ((UnityEngine.Object)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListUIClickOutsideMask) != (UnityEngine.Object)(null))
					{
						goto __obf_state_596_1;
					}
					goto IL_00e1;
				}
			IL_00e1:
				goto __obf_state_596_2;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			RedPointComponent redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
			System.Action action = OnBadgeOrChapterRedPointChanged;
			int[] array = new int[2];
			array[0] = 25;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = 26;
			((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
		}

		protected override void OnDisable()
		{
			((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).UnSubscribeRedPointChange((System.Action)(new System.Action(OnBadgeOrChapterRedPointChanged)));
		}

		protected override void OnDestroy()
		{
			int num = 5;
			PooledUIElementCollection<Item_SwitchListCell> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_TeamTag> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					PooledUIElementCollection<Item_SwitchListCell> switchListCellList = _switchListCellList;
					if (switchListCellList == null)
					{
						pooledUIElementCollection2 = switchListCellList;
						num = 4;
					}
					else
					{
						pooledUIElementCollection2 = switchListCellList;
						num = 6;
					}
					break;
				}
				case 3:
					((PooledUIElementCollection<Item_TeamTag>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 4:
					num = 7;
					break;
				case 6:
					((PooledUIElementCollection<Item_SwitchListCell>)(pooledUIElementCollection2)).Dispose();
					goto case 4;
				case 2:
					num = 1;
					break;
				case 1:
					_teamTagList = null;
					if ((UnityEngine.Object)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListUIClickOutsideMask) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((UIClickOutsideMask)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListUIClickOutsideMask)).StopClickOutside();
					return;
				case 7:
				{
					_switchListCellList = null;
					PooledUIElementCollection<Item_TeamTag> teamTagList = _teamTagList;
					if (teamTagList == null)
					{
						pooledUIElementCollection = teamTagList;
						num = 2;
					}
					else
					{
						pooledUIElementCollection = teamTagList;
						num = 3;
					}
					break;
				}
				}
			}
		}

		protected override void OnEventToggleSwitchListAction()
		{
						goto __obf_state_597_default;
			__obf_state_597_default:
				if (_isBrief)
				{
					goto __obf_state_597_0;
				}
				return;
			__obf_state_597_0:
				if (_allowTeamSwitch)
				{
					goto __obf_state_597_1;
				}
				return;
			__obf_state_597_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListYIUIMatchUIElementSlot)).gameObject)).SetActive(((((((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListYIUIMatchUIElementSlot)).gameObject)).activeSelf ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void OnClickOutsideCloseSwitchList()
		{
			((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListYIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		public void SetData(bool isBrief, int teamId, GloryMemorySlotDetailData slotData = null, bool allowTeamSwitch = true)
		{
			int num = 21;
			Item_TeamLogo item_TeamLogo2 = default;
			Item_TeamLogo item_TeamLogo8 = default;
			Item_TeamLogo item_TeamLogo4 = default;
			Item_TeamLogo item_TeamLogo11 = default;
			int num5 = default;
			CTeamsNameConf cTeamsNameConf = default;
			Image image2 = default;
			Item_TeamLogo item_TeamLogo12 = default;
			int isTempSlot = default;
			Item_TeamLogo item_TeamLogo10 = default;
			Item_TeamLogo item_TeamLogo5 = default;
			int slotId = default;
			Image image3 = default;
			object obj4 = default;
			Item_TeamLogo item_TeamLogo6 = default;
			object obj3 = default;
			while (true)
			{
				Item_TeamLogo item_TeamLogo;
				object obj;
				Item_TeamLogo item_TeamLogo7;
				int num3;
				Image image;
				object obj2;
				Item_TeamLogo item_TeamLogo9;
				int num4;
				Item_TeamLogo item_TeamLogo3;
				int num2;
				switch (num)
				{
				case 15:
					((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTagListYIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = (allowTeamSwitch ? 10 : 8);
					break;
				case 22:
					item_TeamLogo = item_TeamLogo2;
					obj = slotData.TagList;
					goto IL_0418;
				default:
					if (!isBrief)
					{
						item_TeamLogo8 = this;
						num = 6;
					}
					else
					{
						item_TeamLogo8 = this;
						num = 12;
					}
					break;
				case 19:
					_teamId = teamId;
					if (slotData == null)
					{
						item_TeamLogo4 = this;
						num = 18;
					}
					else
					{
						item_TeamLogo4 = this;
						num = 3;
					}
					break;
				case 11:
				{
					((Item_TeamLogoBase)(item_TeamLogo11)).ApplyStateIsBrief((Item_TeamLogoBase.EIsBrief)(num5));
					cTeamsNameConf = ((TBTeamsNameConf)(((Tables)(CfgManager.tables)).TBTeamsNameConf)).GetOrDefault((cfg.TeamName.TeamID)(teamId));
					Image image4 = ((Item_TeamLogoBase)(this)).u_ComImg_LogoImage;
					if (cTeamsNameConf == null)
					{
						image2 = image4;
						num = 14;
					}
					else
					{
						image2 = image4;
						num = 9;
					}
					break;
				}
				case 5:
					item_TeamLogo12._isTempSlot = (byte)isTempSlot != 0;
					((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTagListYIUIMatchUIElementSlot)).gameObject)).SetActive(((((_isTempSlot ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (!_isTempSlot)
					{
						num = 1;
						break;
					}
					goto IL_0191;
				case 1:
					if (slotData == null)
					{
						item_TeamLogo2 = this;
						num = 20;
					}
					else
					{
						item_TeamLogo2 = this;
						num = 22;
					}
					break;
				case 8:
					((Item_TeamLogo)(this)).SetRedpointActive((((byte)(0))) != 0);
					return;
				case 6:
					item_TeamLogo7 = item_TeamLogo8;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0374;
				case 9:
					image = image2;
					obj2 = ((CTeamsNameConf)(cTeamsNameConf)).Icon;
					goto IL_039d;
				case 0:
					item_TeamLogo9 = item_TeamLogo10;
					num4 = (slotData.IsTempSlot ? 1 : 0);
					goto IL_03ef;
				case 13:
					item_TeamLogo5._slotId = slotId;
					if (slotData == null)
					{
						item_TeamLogo10 = this;
						num = 2;
					}
					else
					{
						item_TeamLogo10 = this;
						num = 0;
					}
					break;
				case 17:
					((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListYIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_028b;
				case 7:
					((ETTask)(((Image)(image3)).SetImageSpriteByIconStr((string)(obj4), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
					_allowTeamSwitch = allowTeamSwitch;
					_isBrief = isBrief;
					((Item_TeamLogo)(this)).SetLogoClickable((((isBrief & allowTeamSwitch) ? ((byte)1) : ((byte)0))) != 0);
					if (!allowTeamSwitch)
					{
						num = 17;
						break;
					}
					goto IL_028b;
				case 2:
					item_TeamLogo9 = item_TeamLogo10;
					num4 = 0;
					goto IL_03ef;
				case 10:
				{
					List<GloryMemoryTeamBriefData> teamBriefList = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp().TeamBriefList;
					((ETTask)(((Item_TeamLogo)(this)).RefreshSwitchListAsync((List<GloryMemoryTeamBriefData>)(teamBriefList)))).Coroutine();
					((Item_TeamLogo)(this)).RefreshSwitchEntryRedPoint();
					return;
				}
				case 12:
					item_TeamLogo7 = item_TeamLogo8;
					num3 = 1;
					goto IL_0374;
				case 4:
					((ETTask)(((Item_TeamLogo)(item_TeamLogo6)).RefreshTagListAsync((List<string>)(obj3)))).Coroutine();
					goto IL_0191;
				case 14:
					image = image2;
					obj2 = null;
					goto IL_039d;
				case 18:
					item_TeamLogo3 = item_TeamLogo4;
					num2 = -1;
					goto IL_03c6;
				case 3:
					item_TeamLogo3 = item_TeamLogo4;
					num2 = slotData.ThirdKey;
					goto IL_03c6;
				case 20:
					item_TeamLogo = item_TeamLogo2;
					obj = null;
					goto IL_0418;
				case 16:
					{
						((Item_TeamLogo)(this)).SetRedpointActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_03c6:
					slotId = num2;
					item_TeamLogo5 = item_TeamLogo3;
					num = 13;
					break;
					IL_028b:
					num = (isBrief ? 15 : 19);
					break;
					IL_0191:
					num = 16;
					break;
					IL_0418:
					obj3 = obj;
					item_TeamLogo6 = item_TeamLogo;
					num = 4;
					break;
					IL_03ef:
					isTempSlot = num4;
					item_TeamLogo12 = item_TeamLogo9;
					num = 5;
					break;
					IL_039d:
					obj4 = obj2;
					image3 = image;
					num = 7;
					break;
					IL_0374:
					num5 = num3;
					item_TeamLogo11 = item_TeamLogo7;
					num = 11;
					break;
				}
			}
		}

		private void SetRedpointActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetLogoClickable(bool clickable)
		{
			int num = 0;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Graphic)(((Item_TeamLogoBase)(this)).u_ComImg_LogoImage)).raycastTarget = ((clickable ? ((byte)1) : ((byte)0))) != 0;
					canvasGroup = ((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComImg_LogoImage)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((CanvasGroup)(canvasGroup)).blocksRaycasts = ((clickable ? ((byte)1) : ((byte)0))) != 0;
					((CanvasGroup)(canvasGroup)).interactable = ((clickable ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 1;
			}
		}

		private void RefreshSwitchEntryRedPoint()
		{
			int num = 1;
			GloryMemoryComponent gloryMemoryComponent = default;
			List<GloryMemoryTeamBriefData> teamBriefList = default;
			YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = default;
			int num3 = default;
			GloryMemoryTeamBriefData current = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					gloryMemoryComponent = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
					teamBriefList = gloryMemoryComponent.TeamBriefList;
					num = ((teamBriefList == null) ? 5 : 0);
					break;
				case 3:
					num4 = yIUI_GloryMemoryComponent.CurrentTeamId;
					goto IL_00c8;
				case 5:
					((Item_TeamLogo)(this)).SetRedpointActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					num4 = -1;
					goto IL_00c8;
				case 0:
				{
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent2 = ((Entity)(YIUIComponent.Instance)).GetComponent<YIUI_GloryMemoryComponent>();
					if (yIUI_GloryMemoryComponent2 == null)
					{
						yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
						num = 2;
					}
					else
					{
						yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
						num = 3;
					}
					break;
				}
				case 4:
					{
						int num2 = num3;
						List<GloryMemoryTeamBriefData>.Enumerator enumerator = teamBriefList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0133:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										((Item_TeamLogo)(this)).SetRedpointActive((((byte)(1))) != 0);
										return;
									case 0:
										if (((GloryMemoryComponent)(gloryMemoryComponent)).HasNewBadge((current.TeamId)))
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.TeamId != num2)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e9;
										}
										num = 1;
										continue;
									}
									goto IL_0133;
									continue;
									end_IL_00e9:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						((Item_TeamLogo)(this)).SetRedpointActive((((byte)(0))) != 0);
						return;
					}
					IL_00c8:
					num3 = num4;
					num = 4;
					break;
				}
			}
		}

		private void OnBadgeOrChapterRedPointChanged()
		{
						goto __obf_state_598_default;
			__obf_state_598_0:
				if (_allowTeamSwitch)
				{
					goto __obf_state_598_1;
				}
				return;
			__obf_state_598_1:
				((Item_TeamLogo)(this)).RefreshSwitchEntryRedPoint();
				return;
			__obf_state_598_default:
				if (_isBrief)
				{
					goto __obf_state_598_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<RefreshSwitchListAsync>d__24))]
		private unsafe ETTask RefreshSwitchListAsync(List<GloryMemoryTeamBriefData> teamBriefList)
		{
			<RefreshSwitchListAsync>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.teamBriefList = teamBriefList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnSwitchTeamClicked(int teamId)
		{
			int num = 4;
			YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Log.LogInfo((string)("OnSwitchTeamClicked {0}"), (teamId));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((GameObject)(((UnityEngine.Component)(((Item_TeamLogoBase)(this)).u_ComTeamSwitchListYIUIMatchUIElementSlot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent2 = ((Entity)(YIUIComponent.Instance)).GetComponent<YIUI_GloryMemoryComponent>();
					if (yIUI_GloryMemoryComponent2 == null)
					{
						yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
						num = 0;
					}
					else
					{
						yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
						num = 2;
					}
					break;
				}
				default:
					if (_allowTeamSwitch)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					num = 3;
					break;
				case 2:
					((YIUI_GloryMemoryComponent)(yIUI_GloryMemoryComponent)).SwitchTeam((teamId));
					goto case 0;
				case 3:
					((ETTask)(((Item_TeamLogo)(this)).RefreshSwitchListAsync((List<GloryMemoryTeamBriefData>)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp().TeamBriefList)))).Coroutine();
					return;
				}
			}
		}

		private void SetSwitchListCellData(GloryMemoryTeamBriefData data, Item_SwitchListCell item, int index)
		{
			int num = 1;
			YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 0:
					num4 = -1;
					goto IL_0074;
				case 2:
					num4 = yIUI_GloryMemoryComponent.CurrentTeamId;
					goto IL_0074;
				case 3:
					{
						int num2 = num3;
						((Item_SwitchListCell)(item)).SetData((data.TeamId), (string)(data.TeamName), (((data.TeamId == num2) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0074:
					num3 = num4;
					num = 3;
					continue;
				}
				((Item_SwitchListCell)(item)).SetTeamClickAction((Action<int>)(new Action<int>(OnSwitchTeamClicked)));
				YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent2 = ((Entity)(YIUIComponent.Instance)).GetComponent<YIUI_GloryMemoryComponent>();
				if (yIUI_GloryMemoryComponent2 == null)
				{
					yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
					num = 0;
				}
				else
				{
					yIUI_GloryMemoryComponent = yIUI_GloryMemoryComponent2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshTagListAsync>d__27))]
		private unsafe ETTask RefreshTagListAsync(List<string> tagList)
		{
			<RefreshTagListAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tagList = tagList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetTeamTagData(string tag, Item_TeamTag item, int index)
		{
			((Item_TeamTag)(item)).SetData((string)(tag), (index), (Action<int>)(new Action<int>(OnTeamTagClicked)));
		}

		private void OnTeamTagClicked(int index)
		{
			int num = 7;
			int num9 = default;
			int num5 = default;
			int num6 = default;
			string text2 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				int num7;
				int num4;
				object obj3;
				switch (num)
				{
				case 9:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011c;
				case 5:
					num7 = ((index < _currentTagList.Count) ? 1 : 0);
					goto IL_011c;
				case 10:
				{
					int num10 = num9;
					if (num10 == 0)
					{
						num5 = num10;
						num = 8;
					}
					else
					{
						num5 = num10;
						num = 4;
					}
					break;
				}
				case 6:
					if (_currentTagList == null)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					num4 = num5;
					obj3 = _currentTagList[index];
					goto IL_0140;
				case 2:
				{
					int num8 = num6;
					text2 = (string)obj4;
					obj2 = ((num8 == 0) ? "新建标签" : "修改标签");
					num = 3;
					break;
				}
				default:
					if (_isTempSlot)
					{
						return;
					}
					num = 6;
					break;
				case 8:
					num4 = num5;
					obj3 = null;
					goto IL_0140;
				case 0:
					if (_tagRequestInFlight)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					_editingTagIndex = index;
					num = ((index >= 0) ? 5 : 9);
					break;
				case 3:
					{
						object obj = obj2;
						int num2 = ExprUtility.Add((2018297415), (-2018297411));
						string text = text2;
						Action<string> action = OnTagInputConfirm;
						int num3 = 1;
						TraceRt.ViewEnter((231158798));
						UIHelper.SmallPopupInput((string)(obj), (num2), (string)(text), (Action<string>)(action), (System.Action)(null), (((byte)num3)) != 0);
						TraceRt.ViewExit();
						return;
					}
					IL_0140:
					obj4 = obj3;
					num6 = num4;
					num = 2;
					break;
					IL_011c:
					num9 = num7;
					num = 10;
					break;
				}
			}
		}

		private void OnTagInputConfirm(string text)
		{
			((ETTask)(((Item_TeamLogo)(this)).ApplyTagEditAsync((string)(text)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ApplyTagEditAsync>d__31))]
		private unsafe ETTask ApplyTagEditAsync(string text)
		{
			<ApplyTagEditAsync>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
