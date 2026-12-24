namespace Slate.ActionClips
{
	[Serializable]
	public class CAnimMouthTalkTransClipParams
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorMouthAssets, bool> <>9__2_0;

			public static Func<CEditorMouthAssets, ValueDropdownItem> <>9__2_1;

			internal bool <AnimationConfig>b__2_0(CEditorMouthAssets x)
			{
								goto __obf_state_622_default;
				__obf_state_622_3:
					if (((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) < 100)
					{
						goto __obf_state_622_0;
					}
					goto IL_0091;
				__obf_state_622_0:
					return ((CEditorMouthAssets)(x)).ID - 200 > ExprUtility.Multiply((-1691519837), (0));
				__obf_state_622_default:
					if (((CEditorMouthAssets)(x)).IsReady)
					{
						goto __obf_state_622_3;
					}
					goto IL_0091;
				__obf_state_622_2:
					{
						return (byte)(0) != 0;
					}
				IL_0091:
					goto __obf_state_622_2;


			}

			internal ValueDropdownItem <AnimationConfig>b__2_1(CEditorMouthAssets x)
			{
				return new ValueDropdownItem($"{((CEditorMouthAssets)(x)).ID}-{((CEditorMouthAssets)(x)).Detail} [{((CEditorMouthAssets)(x)).FileName}]", ((CEditorMouthAssets)(x)).ID);
			}
		}

		[SerializeField]
		public int animClipKey;

		private AnimationClip _animationClip;

		[SerializeField]
		public float mouthWeight = 1908845755;

		[SerializeField]
		public PlayingMode mouthPlayingMode;

		[SerializeField]
		public float mouthStartTime;

		[SerializeField]
		public float mouthEndTime = 22459896;

		[SerializeField]
		public BlendType mouthBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve mouthBlendCurve;

		[SerializeField]
		public float mouthBlendInDuration = -1530698754;

		[SerializeField]
		public BlendType mouthStaticBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve mouthStaticBlendCurve;

		[SerializeField]
		public float mouthStaticBlendInDuration = -1530698754;

		private void Copy()
		{
			int num = 2;
			CEditorMouthAssets cEditorMouthAssets = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
					text = ((CEditorMouthAssets)(cEditorMouthAssets)).FileName;
					if (text == null)
					{
						obj = text;
						num = 0;
						break;
					}
					goto IL_008a;
				case 0:
					text = "";
					goto IL_008a;
				default:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					{
						GUIUtility.systemCopyBuffer = (string)(obj);
						return;
					}
					IL_008a:
					obj = text;
					num = 1;
					break;
				}
			}
		}

		private IEnumerable AnimationConfig()
		{
			int num = 3;
			List<CEditorMouthAssets> list2 = default;
			Func<CEditorMouthAssets, bool> func4 = default;
			Func<CEditorMouthAssets, ValueDropdownItem> func = default;
			IEnumerable<CEditorMouthAssets> enumerable = default;
			while (true)
			{
				List<CEditorMouthAssets> list;
				Func<CEditorMouthAssets, bool> func3;
				IEnumerable<CEditorMouthAssets> enumerable2;
				Func<CEditorMouthAssets, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list = list2;
					func3 = (<>c.<>9__2_0 = (CEditorMouthAssets x) =>
					{
												goto __obf_state_623_default;
						__obf_state_623_3:
							if (((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) < 100)
							{
								goto __obf_state_623_0;
							}
							goto IL_0091;
						__obf_state_623_0:
							return ((CEditorMouthAssets)(x)).ID - 200 > ExprUtility.Multiply((-1691519837), (0));
						__obf_state_623_default:
							if (((CEditorMouthAssets)(x)).IsReady)
							{
								goto __obf_state_623_3;
							}
							goto IL_0091;
						__obf_state_623_2:
							{
								return (byte)(0) != 0;
							}
						IL_0091:
							goto __obf_state_623_2;


					});
					goto IL_00ac;
				case 2:
					enumerable2 = ((IEnumerable<CEditorMouthAssets>)(list2)).Where((Func<CEditorMouthAssets, bool>)(func4));
					func2 = <>c.<>9__2_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 4;
						break;
					}
					goto IL_00c7;
				default:
					list = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
					func3 = <>c.<>9__2_0;
					if (func3 == null)
					{
						func4 = func3;
						list2 = list;
						num = 0;
						break;
					}
					goto IL_00ac;
				case 4:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__2_1 = (CEditorMouthAssets x) => new ValueDropdownItem($"{((CEditorMouthAssets)(x)).ID}-{((CEditorMouthAssets)(x)).Detail} [{((CEditorMouthAssets)(x)).FileName}]", ((CEditorMouthAssets)(x)).ID));
					goto IL_00c7;
				case 1:
					{
						return ((IEnumerable<CEditorMouthAssets>)(enumerable)).Select((Func<CEditorMouthAssets, ValueDropdownItem>)(func));
					}
					IL_00ac:
					func4 = func3;
					list2 = list;
					num = 2;
					break;
					IL_00c7:
					func = func2;
					enumerable = enumerable2;
					num = 1;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedClip()
		{
			int num = 3;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).FileName))
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					_animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorMouthAssets)(cEditorMouthAssets)).FileName));
					return _animationClip;
				case 4:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					return _animationClip;
				default:
					num = ((!(UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null)) ? 4 : 0);
					continue;
				}
				break;
			}
			return null;
		}

		public unsafe AnimationClip GetPreloadedClip(GameObject actor)
		{
			int num = 3;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(actor), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (!string.IsNullOrEmpty(mouthAssetRef.FileName))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					return DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(mouthAssetRef.FileName));
				case 0:
					if (mouthAssetRef.IsReady)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return null;
		}

		public void OnAnimationChange()
		{
			_animationClip = null;
		}
	}
}
