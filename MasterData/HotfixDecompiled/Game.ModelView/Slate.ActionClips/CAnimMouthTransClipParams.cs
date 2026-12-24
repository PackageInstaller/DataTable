namespace Slate.ActionClips
{
	[Serializable]
	public class CAnimMouthTransClipParams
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
								goto __obf_state_628_default;
				__obf_state_628_3:
					if (((CEditorMouthAssets)(x)).ID - ExprUtility.Add((-2060908889), (2060908989)) < 100)
					{
						goto __obf_state_628_0;
					}
					goto IL_0091;
				__obf_state_628_0:
					return ((CEditorMouthAssets)(x)).ID - (100) > ExprUtility.Multiply((-1691519837), (0));
				__obf_state_628_default:
					if (((CEditorMouthAssets)(x)).IsReady)
					{
						goto __obf_state_628_3;
					}
					goto IL_0091;
				__obf_state_628_2:
					{
						return (byte)(0) != 0;
					}
				IL_0091:
					goto __obf_state_628_2;


			}

			internal ValueDropdownItem <AnimationConfig>b__2_1(CEditorMouthAssets x)
			{
				return new ValueDropdownItem($"{((CEditorMouthAssets)(x)).ID}-{((CEditorMouthAssets)(x)).Detail} [{((CEditorMouthAssets)(x)).FileName}]", ((CEditorMouthAssets)(x)).ID);
			}
		}

		[SerializeField]
		public int animClipKey;

		private AnimationClip _animationClip;

		[UnityEngine.Header("播放强度")]
		[SerializeField]
		public float mouthWeight = 1908845755;

		[UnityEngine.Header("基础播放逻辑")]
		[SerializeField]
		public PlayingMode mouthPlayingMode;

		[SerializeField]
		public float mouthStartTime;

		[SerializeField]
		public float mouthEndTime = 22459896;

		[UnityEngine.Header("混入过渡逻辑")]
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

		[SerializeField]
		public bool isSetLipSyncBlendShape = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private void Copy()
		{
			int num = 0;
			CEditorMouthAssets cEditorMouthAssets = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 1:
					text = ((CEditorMouthAssets)(cEditorMouthAssets)).FileName;
					if (text == null)
					{
						obj = text;
						num = 2;
						break;
					}
					goto IL_008a;
				default:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					GUIUtility.systemCopyBuffer = (string)(obj);
					return;
				case 2:
					{
						text = "";
						goto IL_008a;
					}
					IL_008a:
					obj = text;
					num = 3;
					break;
				}
			}
		}

		private IEnumerable AnimationConfig()
		{
			int num = 1;
			List<CEditorMouthAssets> list = default;
			Func<CEditorMouthAssets, bool> func3 = default;
			Func<CEditorMouthAssets, ValueDropdownItem> func = default;
			IEnumerable<CEditorMouthAssets> enumerable = default;
			while (true)
			{
				List<CEditorMouthAssets> list2;
				Func<CEditorMouthAssets, bool> func4;
				IEnumerable<CEditorMouthAssets> enumerable2;
				Func<CEditorMouthAssets, ValueDropdownItem> func2;
				switch (num)
				{
				case 4:
					list2 = list;
					func4 = (<>c.<>9__2_0 = (CEditorMouthAssets x) =>
					{
												goto __obf_state_629_default;
						__obf_state_629_3:
							if (((CEditorMouthAssets)(x)).ID - ExprUtility.Add((-2060908889), (2060908989)) < 100)
							{
								goto __obf_state_629_0;
							}
							goto IL_0091;
						__obf_state_629_0:
							return ((CEditorMouthAssets)(x)).ID - (100) > ExprUtility.Multiply((-1691519837), (0));
						__obf_state_629_default:
							if (((CEditorMouthAssets)(x)).IsReady)
							{
								goto __obf_state_629_3;
							}
							goto IL_0091;
						__obf_state_629_2:
							{
								return (byte)(0) != 0;
							}
						IL_0091:
							goto __obf_state_629_2;


					});
					goto IL_00ac;
				default:
					list2 = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
					func4 = <>c.<>9__2_0;
					if (func4 == null)
					{
						func3 = func4;
						list = list2;
						num = 4;
						break;
					}
					goto IL_00ac;
				case 3:
					enumerable2 = ((IEnumerable<CEditorMouthAssets>)(list)).Where((Func<CEditorMouthAssets, bool>)(func3));
					func2 = <>c.<>9__2_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_00c7;
				case 0:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__2_1 = (CEditorMouthAssets x) => new ValueDropdownItem($"{((CEditorMouthAssets)(x)).ID}-{((CEditorMouthAssets)(x)).Detail} [{((CEditorMouthAssets)(x)).FileName}]", ((CEditorMouthAssets)(x)).ID));
					goto IL_00c7;
				case 2:
					{
						return ((IEnumerable<CEditorMouthAssets>)(enumerable)).Select((Func<CEditorMouthAssets, ValueDropdownItem>)(func));
					}
					IL_00c7:
					func = func2;
					enumerable = enumerable2;
					num = 2;
					break;
					IL_00ac:
					func3 = func4;
					list = list2;
					num = 3;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedClip()
		{
			int num = 2;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (!string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).FileName))
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					return _animationClip;
				case 3:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 5 : 3);
					continue;
				case 4:
					_animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorMouthAssets)(cEditorMouthAssets)).FileName));
					return _animationClip;
				}
				break;
			}
			return null;
		}

		public unsafe AnimationClip GetPreloadedClip(GameObject actor)
		{
			int num = 1;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(mouthAssetRef.FileName));
				default:
					if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(actor), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (mouthAssetRef.IsReady)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (!string.IsNullOrEmpty(mouthAssetRef.FileName))
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return null;
		}

		public string GetCloseBlendShape()
		{
			int num = 0;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					return ((CEditorMouthAssets)(cEditorMouthAssets)).CloseBS;
				default:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (!string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).CloseBS))
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return null;
		}

		public unsafe string GetCloseBlendShape(GameObject actor)
		{
			int num = 0;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(actor), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (!string.IsNullOrEmpty(mouthAssetRef.CloseBS))
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (mouthAssetRef.IsReady)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					return mouthAssetRef.CloseBS;
				}
				break;
			}
			return null;
		}

		public float GetCloseBlendShapeMaxWeight()
		{
			int num = 1;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CEditorMouthAssets)(cEditorMouthAssets)).MaxCloseWeight;
				case 2:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
					{
						num = 0;
						continue;
					}
					break;
				default:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return 943836882;
		}

		public unsafe float GetCloseBlendShapeMaxWeight(GameObject actor)
		{
			int num = 2;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (mouthAssetRef.IsReady)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					return mouthAssetRef.MaxCloseWeight;
				default:
					if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(actor), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return 943836882;
		}

		public void OnAnimationChange()
		{
			_animationClip = null;
		}
	}
}
