namespace Slate.ActionClips
{
	[Serializable]
	public class CAnimEyeAndBrowTransClipParams
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorEyeAndBrowAssets, bool> <>9__2_0;

			public static Func<CEditorEyeAndBrowAssets, ValueDropdownItem> <>9__2_1;

			internal bool <AnimationConfig>b__2_0(CEditorEyeAndBrowAssets x)
			{
				return ((CEditorEyeAndBrowAssets)(x)).IsReady;
			}

			internal ValueDropdownItem <AnimationConfig>b__2_1(CEditorEyeAndBrowAssets x)
			{
				return new ValueDropdownItem($"{((CEditorEyeAndBrowAssets)(x)).ID}-{((CEditorEyeAndBrowAssets)(x)).Detail} [{((CEditorEyeAndBrowAssets)(x)).FileName}]", ((CEditorEyeAndBrowAssets)(x)).ID);
			}
		}

		[SerializeField]
		public int animClipKey;

		private AnimationClip _animationClip;

		[UnityEngine.Header("播放强度")]
		[SerializeField]
		public float eyeAndBrowWeight = 1908845755;

		[UnityEngine.Header("眼部  基础播放逻辑")]
		[SerializeField]
		public PlayingMode eyesPlayingMode = (PlayingMode)ExprUtility.Xor((-2097817526), (-2097817525));

		[SerializeField]
		public float eyesStartTime;

		[SerializeField]
		public float eyesEndTime = 22459896;

		[UnityEngine.Header("眼部  过渡逻辑")]
		[SerializeField]
		public BlendType eyesBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve eyesBlendCurve;

		[SerializeField]
		public float eyesBlendInDuration = -1530698754;

		[SerializeField]
		public BlendType eyesStaticBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve eyesStaticBlendCurve;

		[SerializeField]
		public float eyesStaticBlendInDuration = -1530698754;

		[UnityEngine.Header("眉毛  基础播放逻辑")]
		[SerializeField]
		public PlayingMode eyebrowPlayingMode = (PlayingMode)ExprUtility.Xor((-2097817526), (-2097817525));

		[SerializeField]
		public float eyebrowStartTime;

		[SerializeField]
		public float eyebrowEndTime = -875652431;

		[UnityEngine.Header("眉毛  过渡逻辑")]
		[SerializeField]
		public BlendType eyebrowBlendType = (BlendType)ExprUtility.Xor((-2097817526), (-2097817525));

		[SerializeField]
		public AnimationCurve eyebrowBlendCurve;

		[SerializeField]
		public float eyebrowBlendInDuration = -1530698754;

		[SerializeField]
		public BlendType eyebrowStaticBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve eyebrowStaticBlendCurve;

		[SerializeField]
		public float eyebrowStaticBlendInDuration = -1530698754;

		[UnityEngine.Header("程序化")]
		[SerializeField]
		public bool useEyesOverwriteAnim = (byte)(1) != 0;

		private void Copy()
		{
			int num = 3;
			CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					cEditorEyeAndBrowAssets = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).GetOrDefault((animClipKey));
					if (cEditorEyeAndBrowAssets != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					text = "";
					break;
				case 0:
					text = ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).FileName;
					if (text == null)
					{
						obj = text;
						num = 2;
						continue;
					}
					break;
				case 1:
					GUIUtility.systemCopyBuffer = (string)(obj);
					return;
				}
				obj = text;
				num = 1;
			}
		}

		private IEnumerable AnimationConfig()
		{
			int num = 0;
			Func<CEditorEyeAndBrowAssets, bool> func3 = default;
			List<CEditorEyeAndBrowAssets> list2 = default;
			IEnumerable<CEditorEyeAndBrowAssets> enumerable = default;
			Func<CEditorEyeAndBrowAssets, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorEyeAndBrowAssets> list;
				Func<CEditorEyeAndBrowAssets, bool> func2;
				IEnumerable<CEditorEyeAndBrowAssets> enumerable2;
				Func<CEditorEyeAndBrowAssets, ValueDropdownItem> func4;
				switch (num)
				{
				default:
					list = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).DataList;
					func2 = <>c.<>9__2_0;
					if (func2 == null)
					{
						func3 = func2;
						list2 = list;
						num = 2;
						break;
					}
					goto IL_00af;
				case 4:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__2_1 = (CEditorEyeAndBrowAssets x) => new ValueDropdownItem($"{((CEditorEyeAndBrowAssets)(x)).ID}-{((CEditorEyeAndBrowAssets)(x)).Detail} [{((CEditorEyeAndBrowAssets)(x)).FileName}]", ((CEditorEyeAndBrowAssets)(x)).ID));
					goto IL_00ca;
				case 1:
					enumerable2 = ((IEnumerable<CEditorEyeAndBrowAssets>)(list2)).Where((Func<CEditorEyeAndBrowAssets, bool>)(func3));
					func4 = <>c.<>9__2_1;
					if (func4 == null)
					{
						func = func4;
						enumerable = enumerable2;
						num = 4;
						break;
					}
					goto IL_00ca;
				case 2:
					list = list2;
					func2 = (<>c.<>9__2_0 = (CEditorEyeAndBrowAssets x) => ((CEditorEyeAndBrowAssets)(x)).IsReady);
					goto IL_00af;
				case 3:
					{
						return ((IEnumerable<CEditorEyeAndBrowAssets>)(enumerable)).Select((Func<CEditorEyeAndBrowAssets, ValueDropdownItem>)(func));
					}
					IL_00af:
					func3 = func2;
					list2 = list;
					num = 1;
					break;
					IL_00ca:
					func = func4;
					enumerable = enumerable2;
					num = 3;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedClip()
		{
			int num = 0;
			CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!string.IsNullOrEmpty(((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).FileName))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					_animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).FileName));
					return _animationClip;
				case 2:
					return _animationClip;
				case 3:
					if (((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).IsReady)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					cEditorEyeAndBrowAssets = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).GetOrDefault((animClipKey));
					if (cEditorEyeAndBrowAssets != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num = ((!(UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null)) ? 1 : 2);
					continue;
				}
				break;
			}
			return null;
		}

		public unsafe AnimationClip GetPreloadedClip(GameObject actor)
		{
			int num = 2;
			CharacterFaceAssetRoute.EyeAndBrowAssetRef eyeAndBrowAssetRef = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!string.IsNullOrEmpty(eyeAndBrowAssetRef.FileName))
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (CharacterFaceAssetRoute.TryGetEyeAndBrowAsset((GameObject)(actor), (animClipKey), out *(CharacterFaceAssetRoute.EyeAndBrowAssetRef*)((UIntPtr)(&eyeAndBrowAssetRef))))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					return DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(eyeAndBrowAssetRef.FileName));
				case 1:
					if (eyeAndBrowAssetRef.IsReady)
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

		public void OnAnimationChange()
		{
			_animationClip = null;
		}
	}
}
