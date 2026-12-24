namespace VGame.Mono
{
	public static class MonoUtil
	{
		public static IEnumerable AnimationClipList;

		public static IEnumerable CamAnimeCruveList;

		public static IEnumerable CamShakeProfileList;

		public static IEnumerable EffectList;

		public static IEnumerable PointLightInitDataList;

		public static Action InitEffectListAction;

		public static IEnumerable CutsceneList;

		public static Action InitCutsceneListAction;

		public static IEnumerable CultivationActionList;

		public static Action InitCultivationActionListAction;

		public static IEnumerable DisplayCutsceneList;

		public static Action InitDisplayCutsceneListAction;

		public static IEnumerable DialogueList;

		public static Action InitDialogueListAction;

		public static IEnumerable GuidedInteractionList;

		public static Action GuidedInteractionListAction;

		public static HashSet<string> AnimationClipHashSet;

		public static IEnumerable GetEffectList()
		{
			if (EffectList == null)
			{
				int num = 1;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action();
						break;
					default:
					{
						Action initEffectListAction = InitEffectListAction;
						if (initEffectListAction == null)
						{
							action = initEffectListAction;
							num = 2;
						}
						else
						{
							action = initEffectListAction;
							num = 0;
						}
						continue;
					}
					case 2:
						break;
					}
					break;
				}
			}
			return EffectList;
		}

		public static IEnumerable GetCutsceneList()
		{
			if (CutsceneList == null)
			{
				int num = 2;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action();
						break;
					default:
					{
						Action initCutsceneListAction = InitCutsceneListAction;
						if (initCutsceneListAction == null)
						{
							action = initCutsceneListAction;
							num = 1;
						}
						else
						{
							action = initCutsceneListAction;
							num = 0;
						}
						continue;
					}
					case 1:
						break;
					}
					break;
				}
			}
			return CutsceneList;
		}

		public static IEnumerable GetCultivationActionList()
		{
			if (CultivationActionList == null)
			{
				int num = 0;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						action();
						break;
					default:
					{
						Action initCultivationActionListAction = InitCultivationActionListAction;
						if (initCultivationActionListAction == null)
						{
							action = initCultivationActionListAction;
							num = 1;
						}
						else
						{
							action = initCultivationActionListAction;
							num = 2;
						}
						continue;
					}
					case 1:
						break;
					}
					break;
				}
			}
			return CultivationActionList;
		}

		public static IEnumerable GetDisplayCutsceneList()
		{
			if (DisplayCutsceneList == null)
			{
				int num = 2;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action();
						break;
					default:
					{
						Action initDisplayCutsceneListAction = InitDisplayCutsceneListAction;
						if (initDisplayCutsceneListAction == null)
						{
							action = initDisplayCutsceneListAction;
							num = 1;
						}
						else
						{
							action = initDisplayCutsceneListAction;
							num = 0;
						}
						continue;
					}
					case 1:
						break;
					}
					break;
				}
			}
			return DisplayCutsceneList;
		}

		public static IEnumerable GetDialogueList()
		{
			if (DialogueList == null)
			{
				int num = 0;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						action();
						break;
					default:
					{
						Action initDialogueListAction = InitDialogueListAction;
						if (initDialogueListAction == null)
						{
							action = initDialogueListAction;
							num = 1;
						}
						else
						{
							action = initDialogueListAction;
							num = 2;
						}
						continue;
					}
					case 1:
						break;
					}
					break;
				}
			}
			return DialogueList;
		}

		public static IEnumerable GetGuidedInteractionList()
		{
			if (GuidedInteractionList == null)
			{
				int num = 2;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						action();
						break;
					default:
					{
						Action guidedInteractionListAction = GuidedInteractionListAction;
						if (guidedInteractionListAction == null)
						{
							action = guidedInteractionListAction;
							num = 1;
						}
						else
						{
							action = guidedInteractionListAction;
							num = 0;
						}
						continue;
					}
					case 1:
						break;
					}
					break;
				}
			}
			return GuidedInteractionList;
		}

		public static bool HasAnimClip(string key)
		{
			int num = 2;
			HashSet<string> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((HashSet<string>)(hashSet)).Contains((string)(key));
				}
				HashSet<string> animationClipHashSet = AnimationClipHashSet;
				if (animationClipHashSet == null)
				{
					hashSet = animationClipHashSet;
					num = 1;
				}
				else
				{
					hashSet = animationClipHashSet;
					num = 0;
				}
			}
		}

		public unsafe static GameObject LoadCutSene(string path)
		{
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					default:
						num = (string.IsNullOrEmpty(path) ? 2 : 1);
						break;
					case 1:
					{
						AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.LoadAssetAsync<GameObject>((path));
						return ((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					}
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => (GameObject)null, 
				};
			}
		}

		public unsafe static AnimationClip LoadAnimationClip(string key)
		{
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!string.IsNullOrEmpty(key)) ? 1 : 2);
						break;
					case 2:
						return null;
					case 1:
					{
						AsyncOperationHandle<AnimationClip> asyncOperationHandle = Addressables.LoadAssetAsync<AnimationClip>((key));
						return ((AsyncOperationHandle<AnimationClip>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					}
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => (AnimationClip)null, 
				};
			}
		}

		public unsafe static CameraAnimationCruve LoadCamAnimeCruve(string key)
		{
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = (string.IsNullOrEmpty(key) ? 1 : 2);
						break;
					case 1:
						return null;
					case 2:
					{
						AsyncOperationHandle<CameraAnimationCruve> asyncOperationHandle = Addressables.LoadAssetAsync<CameraAnimationCruve>((key));
						return ((AsyncOperationHandle<CameraAnimationCruve>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					}
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => (CameraAnimationCruve)null, 
				};
			}
		}

		public unsafe static NoiseSettings LoadCamShakeProfile(string key)
		{
			try
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = (string.IsNullOrEmpty(key) ? 1 : 0);
						break;
					case 1:
						return null;
					case 0:
					{
						AsyncOperationHandle<NoiseSettings> asyncOperationHandle = Addressables.LoadAssetAsync<NoiseSettings>((key));
						return ((AsyncOperationHandle<NoiseSettings>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					}
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => (NoiseSettings)null, 
				};
			}
		}

		public static void SetGcFixDisappearingLinkRace(bool enable)
		{
			try
			{
				int num = 1;
				int num5 = default;
				int num2 = default;
				int num3 = default;
				while (true)
				{
					int num4;
					int num6;
					switch (num)
					{
					case 0:
						num4 = num5;
						num6 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006d;
					case 2:
						num4 = num5;
						num6 = 1;
						goto IL_006d;
					case 3:
						{
							RuntimeApi.SetRuntimeOption((RuntimeOptionId)(num2), (num3));
							return;
						}
						IL_006d:
						num3 = num6;
						num2 = num4;
						num = 3;
						continue;
					}
					int num7 = 200;
					if (!enable)
					{
						num5 = num7;
						num = 0;
					}
					else
					{
						num5 = num7;
						num = 2;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogWarning(($"SetGcFixDisappearingLinkRace({enable}) failed: {ex2.Message}"));
			}
		}

		public static int GetGcFixDisappearingLinkRace()
		{
			try
			{
				return 0 switch
				{
					_ => RuntimeApi.GetRuntimeOption((RuntimeOptionId)(ExprUtility.Multiply((-1222258517), (-646131112)))), 
				};
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => 0, 
				};
			}
		}
	}
}
