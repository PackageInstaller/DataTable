namespace Slate.ActionClips
{
	[Serializable]
	public class CAnimBodyTransParams
	{
		public enum BodyRootMotionMatchMode
		{
			ByAnimationName,
			ManualAddressableId
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBodyAssetsTable, bool> <>9__8_0;

			public static Func<CEditorBodyAssetsTable, ValueDropdownItem> <>9__8_1;

			public static Func<CEditorBreathAssetsTable, ValueDropdownItem> <>9__26_0;

			internal bool <AnimationConfig>b__8_0(CEditorBodyAssetsTable x)
			{
				return ((CEditorBodyAssetsTable)(x)).IsReady;
			}

			internal ValueDropdownItem <AnimationConfig>b__8_1(CEditorBodyAssetsTable x)
			{
				return new ValueDropdownItem(((CEditorBodyAssetsTable)(x)).PreviewName, ((CEditorBodyAssetsTable)(x)).ID);
			}

			internal ValueDropdownItem <BreathAnimationConfig>b__26_0(CEditorBreathAssetsTable x)
			{
				return new ValueDropdownItem($"{((CEditorBreathAssetsTable)(x)).ID}-{((CEditorBreathAssetsTable)(x)).Detail} [{((CEditorBreathAssetsTable)(x)).FileName}]", ((CEditorBreathAssetsTable)(x)).ID);
			}
		}

		[UnityEngine.Header("索引逻辑（使用表ID/Addressable ID）")]
		[SerializeField]
		public bool useAddressableID;

		[SerializeField]
		public string addressableID = "";

		[SerializeField]
		public int animClipKey;

		private AnimationClip _animationClip;

		[UnityEngine.Header("资产逻辑 (若为眉眼口身全量资产，则会禁用表情、看向、程序化眨眼等)")]
		[SerializeField]
		public bool isFullCharacterAnim;

		[UnityEngine.Header("基础播放逻辑")]
		[SerializeField]
		public PlayingMode playingMode;

		[SerializeField]
		public float animStartTime;

		[SerializeField]
		public float startThenLoopMidTime;

		[SerializeField]
		public float animEndTime = 22459896;

		[UnityEngine.Header("混入过渡逻辑")]
		[SerializeField]
		public BlendType blendInType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve blendInCustomCurve;

		[SerializeField]
		public float blendInDuration = 1908845755;

		[SerializeField]
		public BlendType staticBlendInType = (BlendType)(4);

		[SerializeField]
		public AnimationCurve staticBlendInCustomCurve;

		[SerializeField]
		public float staticBlendInDuration = 1908845755;

		[UnityEngine.Header("尾帧呼吸叠加效果")]
		[SerializeField]
		public BreathAdditiveMode breathAdditiveMode;

		[SerializeField]
		public int breathAnimClipKey;

		private AnimationClip _breathAnimationClip;

		[SerializeField]
		public AvatarMask breathAvatarMask;

		[SerializeField]
		public float breathStrength = 1908845755;

		[UnityEngine.Header("镜像")]
		[SerializeField]
		public bool mirrorAnim;

		[UnityEngine.Header("关联手持物自动挂载")]
		[SerializeField]
		public bool useBodyRelevantHandheldObject;

		[UnityEngine.Header("程序化")]
		[SerializeField]
		public bool useBodySwitchBlink;

		[UnityEngine.Header("根运动")]
		[SerializeField]
		[Tooltip("开启后用 RootMotion 曲线驱动角色自身位移（相对站位模板空间）。需配套 _RootMotion 资产。")]
		public bool useRootMotion;

		[SerializeField]
		public BodyRootMotionMatchMode rootMotionMatchMode;

		[SerializeField]
		public string rootMotionAddressableID = "";

		[SerializeField]
		[Tooltip("勾选后起始点取资产上的 startPosition/startRotation；不勾选则接着当前位姿继续（角色有他人登记的基准时叠加在其上）。")]
		public bool useRootMotionStartTransform;

		[SerializeField]
		[Tooltip("TransformAnim：相对角色最后登记的基准位姿（没有基准时以世界空间原点为默认基准）；其余为固定坐标系。")]
		public BodyRootMotionStartSpace rootMotionStartSpace;

		private const string RootMotionSuffix = "_RootMotion.asset";

		private StoryFlowRootMotionAsset _rootMotionAsset;

		private bool _rootMotionAssetResolved;

		private int tempId
		{
			get
			{
				return animClipKey;
			}
			set
			{
				animClipKey = value;
			}
		}

		private void Copy()
		{
			int num = 0;
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					GUIUtility.systemCopyBuffer = (string)(((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).FinalFileName);
					return;
				}
				cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((animClipKey));
				if (cEditorBodyAssetsTable != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Preview()
		{
		}

		private IEnumerable AnimationConfig()
		{
			int num = 0;
			Func<CEditorBodyAssetsTable, bool> func4 = default;
			List<CEditorBodyAssetsTable> list2 = default;
			Func<CEditorBodyAssetsTable, ValueDropdownItem> func = default;
			IEnumerable<CEditorBodyAssetsTable> enumerable = default;
			while (true)
			{
				List<CEditorBodyAssetsTable> list;
				Func<CEditorBodyAssetsTable, bool> func3;
				IEnumerable<CEditorBodyAssetsTable> enumerable2;
				Func<CEditorBodyAssetsTable, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).DataList;
					func3 = <>c.<>9__8_0;
					if (func3 == null)
					{
						func4 = func3;
						list2 = list;
						num = 3;
						break;
					}
					goto IL_00ac;
				case 1:
					enumerable2 = ((IEnumerable<CEditorBodyAssetsTable>)(list2)).Where((Func<CEditorBodyAssetsTable, bool>)(func4));
					func2 = <>c.<>9__8_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 2;
						break;
					}
					goto IL_00c7;
				case 3:
					list = list2;
					func3 = (<>c.<>9__8_0 = (CEditorBodyAssetsTable x) => ((CEditorBodyAssetsTable)(x)).IsReady);
					goto IL_00ac;
				case 2:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__8_1 = (CEditorBodyAssetsTable x) => new ValueDropdownItem(((CEditorBodyAssetsTable)(x)).PreviewName, ((CEditorBodyAssetsTable)(x)).ID));
					goto IL_00c7;
				case 4:
					{
						return ((IEnumerable<CEditorBodyAssetsTable>)(enumerable)).Select((Func<CEditorBodyAssetsTable, ValueDropdownItem>)(func));
					}
					IL_00ac:
					func4 = func3;
					list2 = list;
					num = 1;
					break;
					IL_00c7:
					func = func2;
					enumerable = enumerable2;
					num = 4;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedClip()
		{
			int num = 11;
			string text = default;
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).FinalFileName;
					if (!string.IsNullOrEmpty(text))
					{
						num = 5;
						continue;
					}
					return null;
				case 5:
					_animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(text));
					if ((UnityEngine.Object)(_animationClip) == (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					goto IL_004e;
				case 14:
					return _animationClip;
				default:
					if (useAddressableID)
					{
						num = 13;
						continue;
					}
					goto IL_0072;
				case 4:
					_animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(addressableID));
					if ((UnityEngine.Object)(_animationClip) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_01aa;
				case 9:
					num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 3 : 8);
					continue;
				case 15:
					return _animationClip;
				case 2:
					Log.Error((string)("[CAnimBodyTransClip]GetPreloadedClip err, file is null:" + addressableID));
					goto IL_01aa;
				case 3:
					return _animationClip;
				case 6:
					if (string.IsNullOrEmpty(addressableID))
					{
						return null;
					}
					num = 4;
					continue;
				case 13:
					if (!string.IsNullOrEmpty(addressableID))
					{
						num = 10;
						continue;
					}
					goto IL_0072;
				case 7:
					return _animationClip;
				case 0:
					if (((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).IsReady)
					{
						num = 1;
						continue;
					}
					break;
				case 12:
					Log.Error((string)("[CAnimBodyTransClip]GetPreloadedClip err, file is null:" + text));
					goto IL_004e;
				case 8:
					cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((animClipKey));
					if (cEditorBodyAssetsTable != null)
					{
						num = 0;
						continue;
					}
					break;
				case 10:
					{
						num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 7 : 6);
						continue;
					}
					IL_01aa:
					num = 15;
					continue;
					IL_004e:
					num = 14;
					continue;
					IL_0072:
					num = 9;
					continue;
				}
				break;
			}
			return null;
		}

		public void OnAnimationChange()
		{
			_animationClip = null;
		}

		private IEnumerable BreathAdditiveModeOptions()
		{
			ValueDropdownItem[] array = new ValueDropdownItem[2];
			array[0] = new ValueDropdownItem("尾帧混入（过渡到尾帧呼吸Loop）", (BreathAdditiveMode)ExprUtility.Multiply((-1691519837), (0)));
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new ValueDropdownItem("呼吸层权重渐显（逐步提高呼吸强度）", (BreathAdditiveMode)(1));
			return array;
		}

		private IEnumerable BreathAnimationConfig()
		{
			int num = 1;
			Func<CEditorBreathAssetsTable, ValueDropdownItem> func = default;
			List<CEditorBreathAssetsTable> list = default;
			while (true)
			{
				List<CEditorBreathAssetsTable> list2;
				Func<CEditorBreathAssetsTable, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).DataList;
					func2 = <>c.<>9__26_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_006f;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__26_0 = (CEditorBreathAssetsTable x) => new ValueDropdownItem($"{((CEditorBreathAssetsTable)(x)).ID}-{((CEditorBreathAssetsTable)(x)).Detail} [{((CEditorBreathAssetsTable)(x)).FileName}]", ((CEditorBreathAssetsTable)(x)).ID));
					goto IL_006f;
				case 0:
					{
						return ((IEnumerable<CEditorBreathAssetsTable>)(list)).Select((Func<CEditorBreathAssetsTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedBreathClip()
		{
			int num = 2;
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(_breathAnimationClip) != (UnityEngine.Object)(null) ? 1 : 4);
					continue;
				case 0:
					_breathAnimationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName));
					return _breathAnimationClip;
				case 5:
					if (!string.IsNullOrEmpty(((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					return _breathAnimationClip;
				case 3:
					if (((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).IsReady)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					cEditorBreathAssetsTable = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).GetOrDefault((breathAnimClipKey));
					if (cEditorBreathAssetsTable != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
			return null;
		}

		public void OnBreathAnimationChange()
		{
			_breathAnimationClip = null;
		}

		public string ResolveRootMotionAddress()
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text = ((CAnimBodyTransParams)(this)).ResolveAnimationName();
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					num = 2;
					break;
				case 0:
					if (!string.IsNullOrEmpty(rootMotionAddressableID))
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					return rootMotionAddressableID;
				default:
					num = ((rootMotionMatchMode == (BodyRootMotionMatchMode)(1)) ? 0 : 3);
					break;
				case 2:
					return text + "_RootMotion.asset";
				}
			}
		}

		public string ResolveAnimationName()
		{
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
						goto __obf_state_594_default;
			__obf_state_594_2:
				if (!((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).IsReady)
				{
					goto IL_00bd;
				}
				goto __obf_state_594_0;
			__obf_state_594_default:
				if (useAddressableID)
				{
					goto __obf_state_594_3;
				}
				goto IL_0052;
			__obf_state_594_5:
				return System.IO.Path.GetFileNameWithoutExtension(addressableID);
			__obf_state_594_3:
				if (!string.IsNullOrEmpty(addressableID))
				{
					goto __obf_state_594_5;
				}
				goto IL_0052;
			__obf_state_594_1:
				cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((animClipKey));
				if (cEditorBodyAssetsTable != null)
				{
					goto __obf_state_594_2;
				}
				goto IL_00bd;
			__obf_state_594_0:
				{
					return ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).FinalFileName;
				}
			IL_0052:
				goto __obf_state_594_1;
			IL_00bd:
				return null;


		}

		public StoryFlowRootMotionAsset GetRootMotionAsset()
		{
			int num = 3;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_rootMotionAssetResolved ? 0 : 4);
					break;
				case 4:
					_rootMotionAssetResolved = (byte)(1) != 0;
					text = ((CAnimBodyTransParams)(this)).ResolveRootMotionAddress();
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					num = 2;
					break;
				default:
					if (!useRootMotion)
					{
						return null;
					}
					num = 1;
					break;
				case 0:
					return _rootMotionAsset;
				case 2:
					_rootMotionAsset = DialogueUtil.GetPreloadedAsset<StoryFlowRootMotionAsset>((string)(text));
					return _rootMotionAsset;
				}
			}
		}

		public StoryBodyRootMotionData BuildRootMotionData()
		{
			int num = 1;
			StoryFlowRootMotionAsset storyFlowRootMotionAsset = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowRootMotionAsset = ((CAnimBodyTransParams)(this)).GetRootMotionAsset();
					if ((UnityEngine.Object)(storyFlowRootMotionAsset) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return new StoryBodyRootMotionData
					{
						source = StoryBodyRootMotionAssetAdapter.Get((StoryFlowRootMotionAsset)(storyFlowRootMotionAsset)),
						useStartTransform = useRootMotionStartTransform,
						startSpace = rootMotionStartSpace
					};
				}
				num = 0;
			}
		}

		public void OnRootMotionSettingChange()
		{
			_rootMotionAsset = null;
			_rootMotionAssetResolved = (byte)(0) != 0;
		}
	}
}
