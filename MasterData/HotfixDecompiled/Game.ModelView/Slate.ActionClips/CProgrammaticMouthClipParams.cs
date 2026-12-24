namespace Slate.ActionClips
{
	[Serializable]
	public class CProgrammaticMouthClipParams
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CEditorMouthAssets)(x)).ID - 200 > ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) >= 100) ? 0 : 1);
				}
			}

			internal ValueDropdownItem <AnimationConfig>b__2_1(CEditorMouthAssets x)
			{
				return new ValueDropdownItem($"{((CEditorMouthAssets)(x)).ID}-{((CEditorMouthAssets)(x)).Detail} [{((CEditorMouthAssets)(x)).FileName}]", ((CEditorMouthAssets)(x)).ID);
			}
		}

		[SerializeField]
		public int animClipKey;

		private AnimationClip _animationClip;

		private void Copy()
		{
			int num = 3;
			object obj = default;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					text = "";
					goto IL_008a;
				case 1:
					GUIUtility.systemCopyBuffer = (string)(obj);
					return;
				case 0:
					text = ((CEditorMouthAssets)(cEditorMouthAssets)).FileName;
					if (text == null)
					{
						obj = text;
						num = 2;
						break;
					}
					goto IL_008a;
				default:
					{
						cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
						if (cEditorMouthAssets != null)
						{
							num = 0;
							break;
						}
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
			int num = 0;
			Func<CEditorMouthAssets, bool> func4 = default;
			List<CEditorMouthAssets> list2 = default;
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
				default:
					list = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
					func3 = <>c.<>9__2_0;
					if (func3 == null)
					{
						func4 = func3;
						list2 = list;
						num = 4;
						break;
					}
					goto IL_00ac;
				case 1:
					enumerable2 = ((IEnumerable<CEditorMouthAssets>)(list2)).Where((Func<CEditorMouthAssets, bool>)(func4));
					func2 = <>c.<>9__2_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 3;
						break;
					}
					goto IL_00c7;
				case 4:
					list = list2;
					func3 = (<>c.<>9__2_0 = (CEditorMouthAssets x) =>
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((((CEditorMouthAssets)(x)).ID - ExprUtility.Multiply((-1222258517), (-646131112)) >= 100) ? 0 : 1);
								break;
							case 1:
								return ((CEditorMouthAssets)(x)).ID - 200 > ExprUtility.Multiply((-1691519837), (0));
							case 0:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_00ac;
				case 3:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__2_1 = (CEditorMouthAssets x) => new ValueDropdownItem($"{((CEditorMouthAssets)(x)).ID}-{((CEditorMouthAssets)(x)).Detail} [{((CEditorMouthAssets)(x)).FileName}]", ((CEditorMouthAssets)(x)).ID));
					goto IL_00c7;
				case 2:
					{
						return ((IEnumerable<CEditorMouthAssets>)(enumerable)).Select((Func<CEditorMouthAssets, ValueDropdownItem>)(func));
					}
					IL_00ac:
					func4 = func3;
					list2 = list;
					num = 1;
					break;
					IL_00c7:
					func = func2;
					enumerable = enumerable2;
					num = 2;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedClip()
		{
			int num = 5;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorMouthAssets)(cEditorMouthAssets)).FileName));
					return _animationClip;
				case 2:
					if (!string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).FileName))
					{
						num = 0;
						continue;
					}
					break;
				default:
					num = ((UnityEngine.Object)(_animationClip) != (UnityEngine.Object)(null) ? 4 : 1);
					continue;
				case 1:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					if (cEditorMouthAssets != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					return _animationClip;
				case 3:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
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

		public unsafe AnimationClip GetPreloadedClip(GameObject actor)
		{
			int num = 0;
			CharacterFaceAssetRoute.MouthAssetRef mouthAssetRef = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(mouthAssetRef.FileName))
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (CharacterFaceAssetRoute.TryGetMouthAsset((GameObject)(actor), (animClipKey), out *(CharacterFaceAssetRoute.MouthAssetRef*)((UIntPtr)(&mouthAssetRef))))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (mouthAssetRef.IsReady)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					return DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(mouthAssetRef.FileName));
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
