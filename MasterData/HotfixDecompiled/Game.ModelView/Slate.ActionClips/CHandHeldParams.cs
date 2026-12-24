namespace Slate.ActionClips
{
	[Serializable]
	public class CHandHeldParams
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorHandheldTable, ValueDropdownItem> <>9__2_0;

			internal ValueDropdownItem <HandheldConfig>b__2_0(CEditorHandheldTable x)
			{
				return new ValueDropdownItem($"{((CEditorHandheldTable)(x)).ID}-{((CEditorHandheldTable)(x)).Detail}", ((CEditorHandheldTable)(x)).ID);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadHandHeldConfigAssets>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public CHandHeldParams <>4__this;

			public bool refreshConfig;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CHandHeldParams cHandHeldParams = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 42);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							cHandHeldParams.useHoldObjectAnim = (UnityEngine.Object)(cHandHeldParams.holdObjectAnimation) != (UnityEngine.Object)(null);
							goto end_IL_0037;
						case 38:
							if (((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteAnimName.ToLower() == "null")
							{
								goto IL_00ff;
							}
							num2 = 46;
							break;
						case 43:
							cHandHeldParams.overwriteAnim = null;
							goto IL_0839;
						case 12:
							num2 = ((!cHandHeldParams.useHoldObjectAnim) ? 22 : 26);
							break;
						case 37:
							cHandHeldParams.holdObjectID = ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName;
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectAnimName))
							{
								num2 = 1;
								break;
							}
							goto IL_02e4;
						case 21:
							if (((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteAnimName.ToLower() == "null")
							{
								goto IL_085d;
							}
							num2 = 44;
							break;
						case 23:
							cHandHeldParams.overwriteAnim = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteAnimName));
							goto IL_05be;
						case 41:
							cHandHeldParams.holdObjectAnimation = null;
							cHandHeldParams.useHoldObjectAnim = (byte)(0) != 0;
							goto end_IL_0037;
						case 0:
							cHandHeldParams.holdObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName));
							goto IL_076e;
						case 14:
							cHandHeldParams.holdObjectAnimation = null;
							goto IL_073e;
						default:
							awaiter = System.Threading.Tasks.Task.CompletedTask.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 27;
								break;
							}
							goto IL_053b;
						case 24:
							if (((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName.ToLower() == "null")
							{
								goto IL_07c8;
							}
							num2 = 0;
							break;
						case 35:
							if (!(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName.ToLower() == "null"))
							{
								num2 = 25;
								break;
							}
							goto IL_05a6;
						case 26:
							cHandHeldParams.holdObjectAnimation = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectAnimName));
							goto IL_073e;
						case 25:
							num2 = (cHandHeldParams.isHoldingObject ? 30 : 18);
							break;
						case 28:
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteAnimName))
							{
								num2 = 21;
								break;
							}
							goto IL_085d;
						case 6:
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteAnimName))
							{
								num2 = 38;
								break;
							}
							goto IL_00ff;
						case 32:
							cHandHeldParams.holdObject = null;
							goto IL_076e;
						case 15:
							cHandHeldParams.overwriteHandAnim = (byte)(1) != 0;
							goto IL_0426;
						case 27:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 11:
							if (((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectAnimName.ToLower() == "null")
							{
								goto IL_0127;
							}
							num2 = 5;
							break;
						case 10:
							cHandHeldParams.overwriteAnim = null;
							goto IL_05be;
						case 29:
							cHandHeldParams.useHoldObjectAnim = (byte)(1) != 0;
							goto end_IL_0037;
						case 36:
							cHandHeldParams.overwriteHandAnim = (byte)(0) != 0;
							goto IL_0426;
						case 5:
							cHandHeldParams.holdObjectAnimation = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectAnimName));
							goto IL_0756;
						case 1:
							if (!(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectAnimName.ToLower() == "null"))
							{
								num2 = 12;
								break;
							}
							goto IL_02e4;
						case 18:
							cHandHeldParams.holdObject = null;
							goto IL_0133;
						case 16:
							num2 = ((UnityEngine.Object)(cHandHeldParams.holdObjectAnimation) == (UnityEngine.Object)(null) ? 19 : 29);
							break;
						case 40:
							cHandHeldParams.overwriteAnim = null;
							goto IL_05be;
						case 20:
							num2 = (refreshConfig ? 28 : 6);
							break;
						case 2:
							cHandHeldParams.isHoldingObject = (UnityEngine.Object)(cHandHeldParams.holdObject) != (UnityEngine.Object)(null);
							num2 = (cHandHeldParams.isHoldingObject ? 37 : 41);
							break;
						case 19:
							cHandHeldParams.useHoldObjectAnim = (byte)(0) != 0;
							goto end_IL_0037;
						case 46:
							num2 = (cHandHeldParams.overwriteHandAnim ? 23 : 40);
							break;
						case 13:
							num2 = ((UnityEngine.Object)(cHandHeldParams.overwriteAnim) != (UnityEngine.Object)(null) ? 15 : 36);
							break;
						case 7:
							cHandHeldParams.isHoldingObject = (byte)(0) != 0;
							cHandHeldParams.refBoneName = "";
							cHandHeldParams.positionOffset = Vector3.zero;
							cHandHeldParams.rotateOffset = Vector3.zero;
							cHandHeldParams.localScale = Vector3.zero;
							cHandHeldParams.useHoldObjectAnim = (byte)(0) != 0;
							cHandHeldParams.holdObjectAnimation = null;
							goto end_IL_0037;
						case 42:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_053b;
						case 30:
							cHandHeldParams.holdObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName));
							goto IL_0133;
						case 31:
							num2 = ((!(UnityEngine.Object)(cHandHeldParams.holdObject) != (UnityEngine.Object)(null)) ? 7 : 34);
							break;
						case 17:
							cHandHeldParams.overwriteRightHand = ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteRightHand;
							cHandHeldParams.overwriteLeftHand = ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteLeftHand;
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName))
							{
								num2 = 24;
								break;
							}
							goto IL_07c8;
						case 3:
							cHandHeldParams.holdObject = null;
							goto IL_0133;
						case 9:
							cHandHeldParams.overwriteHandAnim = (UnityEngine.Object)(cHandHeldParams.overwriteAnim) != (UnityEngine.Object)(null);
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName))
							{
								num2 = 35;
								break;
							}
							goto IL_05a6;
						case 22:
							cHandHeldParams.holdObjectAnimation = null;
							goto IL_073e;
						case 33:
							awaiter.GetResult();
							cHandHeldParams.handheldConfig = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).GetOrDefault((cHandHeldParams.handheldKey));
							num2 = ((cHandHeldParams.handheldConfig != null) ? 20 : 39);
							break;
						case 45:
							cHandHeldParams.holdObjectAnimation = null;
							goto IL_0756;
						case 39:
							StoryDebug.LogWarning((string)("LoadHandHeldConfigAssets: handheld config not found. key = " + cHandHeldParams.handheldKey), (((byte)(0))) != 0);
							cHandHeldParams.overwriteAnim = null;
							cHandHeldParams.overwriteHandAnim = (byte)(0) != 0;
							cHandHeldParams.holdObjectID = string.Empty;
							cHandHeldParams.holdObject = null;
							cHandHeldParams.isHoldingObject = (byte)(0) != 0;
							cHandHeldParams.holdObjectAnimation = null;
							cHandHeldParams.useHoldObjectAnim = (byte)(0) != 0;
							goto end_IL_0037;
						case 34:
							cHandHeldParams.isHoldingObject = (byte)(1) != 0;
							cHandHeldParams.holdObjectID = ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectName;
							cHandHeldParams.refBoneName = ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).HangingBoneName;
							cHandHeldParams.positionOffset = new Vector3(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).PositionOffsetX, ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).PositionOffsetY, ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).PositionOffsetZ);
							cHandHeldParams.rotateOffset = new Vector3(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).RotateOffsetX, ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).RotateOffsetY, ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).RotateOffsetZ);
							cHandHeldParams.localScale = new Vector3(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).ScaleX, ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).ScaleY, ((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).ScaleZ);
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).GameObjectAnimName))
							{
								num2 = 11;
								break;
							}
							goto IL_0127;
						case 44:
							{
								cHandHeldParams.overwriteAnim = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorHandheldTable)(cHandHeldParams.handheldConfig)).OverwriteAnimName));
								goto IL_0839;
							}
							IL_05a6:
							num2 = 3;
							break;
							IL_00ff:
							num2 = 10;
							break;
							IL_07c8:
							num2 = 32;
							break;
							IL_053b:
							num2 = 33;
							break;
							IL_073e:
							num2 = 8;
							break;
							IL_076e:
							num2 = 31;
							break;
							IL_05be:
							num2 = 9;
							break;
							IL_0133:
							num2 = 2;
							break;
							IL_085d:
							num2 = 43;
							break;
							IL_0756:
							num2 = 16;
							break;
							IL_0127:
							num2 = 45;
							break;
							IL_0839:
							num2 = 13;
							break;
							IL_0426:
							num2 = 17;
							break;
							IL_02e4:
							num2 = 14;
							break;
						}
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnHandheldConfigChangeAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public CHandHeldParams <>4__this;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CHandHeldParams cHandHeldParams = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					TaskAwaiter awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 3:
							awaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00aa;
						default:
							awaiter = ((CHandHeldParams)(cHandHeldParams)).LoadHandHeldConfigAssets((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00aa;
						case 1:
							{
								awaiter.GetResult();
								break;
							}
							IL_00aa:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[UnityEngine.Header("手持物槽位自定义ID")]
		[SerializeField]
		public int handheldSlotID;

		[SerializeField]
		public int handheldKey;

		private CEditorHandheldTable handheldConfig;

		[UnityEngine.Header("手部动画覆写")]
		[SerializeField]
		public bool overwriteHandAnim = (byte)(1) != 0;

		[StoryFlowReadOnly]
		[SerializeField]
		public AnimationClip overwriteAnim;

		[SerializeField]
		public bool overwriteRightHand;

		[SerializeField]
		public bool overwriteLeftHand;

		[UnityEngine.Header("手持物")]
		[SerializeField]
		public bool isHoldingObject = (byte)(1) != 0;

		[StoryFlowReadOnly]
		[SerializeField]
		public string holdObjectID = "";

		[StoryFlowReadOnly]
		[SerializeField]
		public GameObject holdObject;

		[UnityEngine.Header("手持物 挂点相关")]
		[SerializeField]
		public string refBoneName = "";

		[SerializeField]
		public Vector3 positionOffset = Vector3.zero;

		[SerializeField]
		public Vector3 rotateOffset = Vector3.zero;

		[SerializeField]
		public Vector3 localScale = Vector3.one;

		[UnityEngine.Header("手持物动画")]
		[SerializeField]
		public bool useHoldObjectAnim;

		[StoryFlowReadOnly]
		[SerializeField]
		public AnimationClip holdObjectAnimation;

		[UnityEngine.Header("手持物动画  播放逻辑")]
		[SerializeField]
		public PlayingMode playingMode;

		[SerializeField]
		public float startTime;

		[SerializeField]
		public float loopStartTime;

		[SerializeField]
		public float endTime = 1840432228;

		[UnityEngine.Header("手持物动画  过渡")]
		[SerializeField]
		public bool holdObjectAnimBlendToNext;

		[SerializeField]
		public BlendType holdObjectAnimBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve holdObjectAnimBlendCurve;

		[SerializeField]
		public float holdObjectAnimBlendTime = 1671585825;

		[SerializeField]
		[Tooltip("尾帧混入曲线，用于肢体表现同步：与肢体 Clip 的混入类型一致，才与肢体同步收尾。")]
		public BlendType holdObjectAnimStaticBlendType = (BlendType)(4);

		[SerializeField]
		public AnimationCurve holdObjectAnimStaticBlendCurve;

		[SerializeField]
		[Tooltip("结束前多长开始混入尾帧，用于肢体表现同步；0 为播到尾帧停下。")]
		public float holdObjectAnimStaticBlendTime;

		private IEnumerable HandheldConfig()
		{
			int num = 0;
			List<CEditorHandheldTable> list = default;
			Func<CEditorHandheldTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorHandheldTable> list2;
				Func<CEditorHandheldTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__2_0 = (CEditorHandheldTable x) => new ValueDropdownItem($"{((CEditorHandheldTable)(x)).ID}-{((CEditorHandheldTable)(x)).Detail}", ((CEditorHandheldTable)(x)).ID));
					goto IL_006f;
				default:
					list2 = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).DataList;
					func2 = <>c.<>9__2_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006f;
				case 2:
					{
						return ((IEnumerable<CEditorHandheldTable>)(list)).Select((Func<CEditorHandheldTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnHandheldConfigChangeAsync>d__4))]
		public System.Threading.Tasks.Task OnHandheldConfigChangeAsync()
		{
			<OnHandheldConfigChangeAsync>d__4 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<LoadHandHeldConfigAssets>d__5))]
		public System.Threading.Tasks.Task LoadHandHeldConfigAssets(bool refreshConfig = false)
		{
			<LoadHandHeldConfigAssets>d__5 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.refreshConfig = refreshConfig;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (useHoldObjectAnim)
					{
						num = 0;
						continue;
					}
					goto IL_00db;
				case 0:
					((CHandHeldParams)(this)).AddDependency((string)(((CEditorHandheldTable)(handheldConfig)).GameObjectAnimName), (List<string>)(lstRes));
					goto IL_00db;
				case 5:
					((CHandHeldParams)(this)).AddDependency((string)(((CEditorHandheldTable)(handheldConfig)).OverwriteAnimName), (List<string>)(lstRes));
					goto IL_00a8;
				case 3:
					if (overwriteHandAnim)
					{
						num = 5;
						continue;
					}
					goto IL_00a8;
				case 1:
					{
						((CHandHeldParams)(this)).AddDependency((string)(((CEditorHandheldTable)(handheldConfig)).GameObjectName), (List<string>)(lstRes));
						return;
					}
					IL_00a8:
					num = 2;
					continue;
					IL_00db:
					num = 1;
					continue;
				}
				handheldConfig = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).GetOrDefault((handheldKey));
				if (handheldConfig == null)
				{
					return;
				}
				num = 3;
			}
		}

		private void AddDependency(string res, List<string> lstRes)
		{
						goto __obf_state_641_default;
			__obf_state_641_default:
				if (!string.IsNullOrEmpty(res))
				{
					goto __obf_state_641_0;
				}
				return;
			__obf_state_641_0:
				if (res.ToLower() != "null")
				{
					goto __obf_state_641_2;
				}
				return;
			__obf_state_641_2:
				if (!lstRes.Contains(res))
				{
					goto __obf_state_641_1;
				}
				return;
			__obf_state_641_1:
				lstRes.Add(res);
				return;


		}
	}
}
