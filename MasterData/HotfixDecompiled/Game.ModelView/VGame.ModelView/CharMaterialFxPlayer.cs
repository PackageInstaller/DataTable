namespace VGame.ModelView
{
	public class CharMaterialFxPlayer
	{
		private sealed class ActiveItem
		{
			public MaterialClipData ClipData;

			public MaterialClipBaseData ClipBase;

			public EffectOverrideGroupBase OverrideGroup;

			public bool IsGlobalMode;

			public object GlobalSnapshot;

			public CharMaterialController Controller;

			public string AnimKey;

			public float EnterTime;

			public float Duration;

			public bool KeepOnExit;

			public bool Finished;

			public int MissCount;
		}

		private sealed class SwitchRef
		{
			public int RefCount;

			public bool OriginalEnabled;

			public bool OriginalOnlyAdvance;
		}

		private const int MissThreshold = 3;

		private readonly CharMaterialController controller;

		private readonly bool resourcesPreloaded;

		private readonly List<ActiveItem> activeItems = new List<ActiveItem>();

		private readonly Dictionary<(int controllerId, System.Type clipType), SwitchRef> switchRefs = new Dictionary<(int, System.Type), SwitchRef>();

		public CharMaterialFxPlayer(CharMaterialController controller, bool resourcesPreloaded = false)
		{
			this.controller = controller;
			this.resourcesPreloaded = resourcesPreloaded;
		}

		public unsafe void Tick(string animKey, FP currentTime)
		{
			int num = 3;
			ActiveItem activeItem = default;
			int num2 = default;
			float num3 = default;
			float num6 = default;
			float num4 = default;
			while (true)
			{
				float num5;
				switch (num)
				{
				case 1:
					num = (activeItem.KeepOnExit ? 15 : 10);
					continue;
				case 15:
					CharMaterialFxPlayer.ApplyFrame((CharMaterialFxPlayer.ActiveItem)(activeItem), (1908845755));
					activeItem.Finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0109;
				case 5:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						continue;
					}
					return;
				case 0:
					num3 = num6;
					if (num3 < 1913848805)
					{
						num3 = 1913848805;
					}
					num = 16;
					continue;
				case 7:
					CharMaterialFxPlayer.ApplyFrame((CharMaterialFxPlayer.ActiveItem)(activeItem), (num3));
					goto IL_0109;
				case 16:
					if (num3 > 1908845755)
					{
						num3 = 1908845755;
					}
					num = 7;
					continue;
				case 10:
					((CharMaterialFxPlayer)(this)).ExitAt((num2));
					goto IL_0109;
				case 8:
					num4 = ((FP*)((nint)(&currentTime)))->AsFloat();
					num2 = activeItems.Count - (1);
					goto IL_00a8;
				case 9:
					if (!(activeItem.Duration > 1913848805))
					{
						num5 = 1908845755;
						break;
					}
					num = 2;
					continue;
				default:
					if (activeItems.Count == 0)
					{
						return;
					}
					num = 8;
					continue;
				case 6:
					activeItem.MissCount = 0;
					((MaterialClipBaseData)(activeItem.ClipBase)).SetEffectEnabled((CharMaterialController)(activeItem.Controller), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (!activeItem.Finished)
					{
						num = 14;
						continue;
					}
					goto IL_0109;
				case 13:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a8;
				case 2:
					num5 = ExprUtility.Divide((ExprUtility.Subtract((num4), (activeItem.EnterTime))), (activeItem.Duration));
					break;
				case 14:
					num = ((!(num4 >= ExprUtility.Add((activeItem.EnterTime), (activeItem.Duration)))) ? 9 : 1);
					continue;
				case 12:
					activeItem = activeItems[num2];
					num = ((!(activeItem.AnimKey != animKey)) ? 6 : 11);
					continue;
				case 11:
					activeItem.MissCount += 1;
					if (activeItem.MissCount > 3)
					{
						num = 4;
						continue;
					}
					goto IL_0109;
				case 4:
					{
						((CharMaterialFxPlayer)(this)).ExitAt((num2));
						goto IL_0109;
					}
					IL_00a8:
					num = 5;
					continue;
					IL_0109:
					num = 13;
					continue;
				}
				num6 = num5;
				num = 0;
			}
		}

		public unsafe void TryEnter(string animKey, FP currentTime, int animationFrame, int effectFrameStart, bool firstEnterAnimation, List<MaterialClipData> clips)
		{
			int num = 0;
			MaterialClipData current = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(controller) == (UnityEngine.Object)(null) || clips == null)
					{
						return;
					}
					break;
				case 1:
				{
					float num2 = ((FP*)((nint)(&currentTime)))->AsFloat();
					List<MaterialClipData>.Enumerator enumerator = clips.GetEnumerator();
					try
					{
						while (true)
						{
							num = 8;
							while (true)
							{
								int num4;
								switch (num)
								{
								case 4:
									((CharMaterialFxPlayer)(this)).ExitByClipData((MaterialClipData)(current));
									((CharMaterialFxPlayer)(this)).EnterItem((CharMaterialController)(controller), (MaterialClipData)(current), (string)(animKey), (num2), (animationFrame));
									break;
								case 10:
									num4 = 0;
									goto IL_01fd;
								case 2:
									if (animationFrame > current.EnterFrame)
									{
										num = 5;
										continue;
									}
									goto IL_00e7;
								case 9:
									if (!string.IsNullOrEmpty(current.addressablePath))
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 9;
										continue;
									}
									break;
								case 1:
								{
									int enterFrame = current.EnterFrame;
									float duration = current.Duration;
									FP fixedDeltaTime_Orignal = EngineTime.fixedDeltaTime_Orignal;
									num5 = enterFrame + (int)(duration / ((FP*)((nint)(&fixedDeltaTime_Orignal)))->AsFloat());
									num = ((current.EnterFrame >= effectFrameStart) ? 7 : 10);
									continue;
								}
								case 5:
									if (animationFrame >= num5)
									{
										break;
									}
									goto IL_00e7;
								case 8:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 6:
									if (animationFrame < current.EnterFrame)
									{
										break;
									}
									goto IL_009f;
								case 7:
									num4 = ((((current.EnterFrame > animationFrame) ? 1 : 0) == 0) ? 1 : 0);
									goto IL_01fd;
								case 0:
									{
										if (num3 == 0)
										{
											if (firstEnterAnimation)
											{
												num = 6;
												continue;
											}
											break;
										}
										goto IL_009f;
									}
									IL_01fd:
									num3 = num4;
									num = 0;
									continue;
									IL_009f:
									num = 2;
									continue;
									IL_00e7:
									num = 4;
									continue;
								}
								break;
							}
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
				}
				}
				num = 1;
			}
		}

		public void ClearAll()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((CharMaterialFxPlayer)(this)).ReleaseItem((CharMaterialFxPlayer.ActiveItem)(activeItems[num2]));
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0070;
				default:
					num2 = activeItems.Count - (1);
					goto IL_0070;
				case 2:
					num = ((num2 >= 0) ? 3 : 0);
					break;
				case 0:
					{
						activeItems.Clear();
						switchRefs.Clear();
						return;
					}
					IL_0070:
					num = 2;
					break;
				}
			}
		}

		private static void ApplyFrame(ActiveItem item, float normalizedTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (item.IsGlobalMode ? 2 : 1);
					break;
				case 2:
					((MaterialClipBaseData)(item.ClipBase)).SetGlobal((CharMaterialController)(item.Controller), (normalizedTime));
					return;
				case 1:
					((MaterialClipBaseData)(item.ClipBase)).Evaluate((CharMaterialController)(item.Controller), (EffectOverrideGroupBase)(item.OverrideGroup), (normalizedTime));
					return;
				}
			}
		}

		private unsafe void EnterItem(CharMaterialController controller, MaterialClipData matClip, string animKey, float now, int animationFrame)
		{
			int num = 0;
			ActiveItem activeItem = default;
			MaterialClipBaseData clipBaseData = default;
			MaterialVFXClipAsset materialVFXClipAsset = default;
			float num2 = default;
			float duration = default;
			float num4 = default;
			object obj2 = default;
			bool flag = default;
			int num6 = default;
			while (true)
			{
				int num3;
				object obj;
				switch (num)
				{
				case 11:
					activeItem.OverrideGroup = ((MaterialClipBaseData)(clipBaseData)).CreateOverride((CharMaterialController)(controller), (HashSet<CharMaterialController.MaterialType>)(new HashSet<CharMaterialController.MaterialType>(materialVFXClipAsset.materialTypes)), (num2));
					if (activeItem.OverrideGroup == null)
					{
						return;
					}
					goto IL_00c2;
				case 4:
					num3 = ((materialVFXClipAsset.materialTypes.Count == 0) ? 1 : 0);
					goto IL_0339;
				case 15:
					obj = ResManager.Load<object>((string)(matClip.addressablePath), (UnityEngine.Component)(controller));
					goto IL_032b;
				case 13:
				{
					clipBaseData = materialVFXClipAsset.clipBaseData;
					duration = matClip.Duration;
					float val = 1913848805;
					float num5 = animationFrame - matClip.EnterFrame;
					FP fixedDeltaTime_Orignal = EngineTime.fixedDeltaTime_Orignal;
					num4 = Math.Max(val, ExprUtility.Multiply((num5), (((FP*)((nint)(&fixedDeltaTime_Orignal)))->AsFloat())));
					num2 = 1913848805;
					if (duration > 1913848805)
					{
						num = 8;
						break;
					}
					goto IL_0081;
				}
				case 9:
					Log.LogError((string)(ZString.Format((string)("[CharMaterialFx] 材质特效资源加载失败: {0} (anim={1})"), (string)(matClip.addressablePath), (string)(animKey))));
					return;
				case 2:
					materialVFXClipAsset = obj2 as MaterialVFXClipAsset;
					if (!(UnityEngine.Object)(materialVFXClipAsset) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_018c;
				case 12:
					activeItem.IsGlobalMode = (byte)(1) != 0;
					activeItem.GlobalSnapshot = ((MaterialClipBaseData)(clipBaseData)).GetGlobal((CharMaterialController)(controller));
					((MaterialClipBaseData)(clipBaseData)).SetGlobal((CharMaterialController)(controller), (num2));
					goto IL_00c2;
				case 3:
					if (materialVFXClipAsset.clipBaseData != null)
					{
						num = 13;
						break;
					}
					goto IL_018c;
				case 8:
					num2 = num4 / duration;
					if (num2 < 1913848805)
					{
						num2 = 1913848805;
					}
					num = 14;
					break;
				case 10:
					flag = (byte)num6 != 0;
					num = (flag ? 12 : 11);
					break;
				case 7:
					activeItem = new ActiveItem
					{
						ClipData = matClip,
						ClipBase = clipBaseData,
						Controller = controller,
						AnimKey = animKey,
						EnterTime = ExprUtility.Subtract((now), (num4)),
						Duration = duration,
						KeepOnExit = materialVFXClipAsset.isDelay,
						MissCount = ExprUtility.Multiply((-1691519837), (0)),
						Finished = ((byte)(0) != 0)
					};
					num = ((materialVFXClipAsset.materialTypes == null) ? 6 : 4);
					break;
				case 6:
					num3 = 1;
					goto IL_0339;
				default:
					num = (resourcesPreloaded ? 5 : 15);
					break;
				case 14:
					if (num2 > 1908845755)
					{
						num2 = 1908845755;
					}
					goto IL_0081;
				case 5:
					obj = AssetCache.GetCachedAsset<object>((string)(matClip.addressablePath));
					goto IL_032b;
				case 1:
					{
						((CharMaterialFxPlayer)(this)).AcquireSwitchRef((CharMaterialController)(controller), (MaterialClipBaseData)(clipBaseData), ((flag ? ((byte)1) : ((byte)0))) != 0);
						activeItems.Add(activeItem);
						return;
					}
					IL_018c:
					num = 9;
					break;
					IL_00c2:
					num = 1;
					break;
					IL_0081:
					num = 7;
					break;
					IL_032b:
					obj2 = obj;
					num = 2;
					break;
					IL_0339:
					num6 = num3;
					num = 10;
					break;
				}
			}
		}

		private void ExitAt(int index)
		{
			ActiveItem activeItem = activeItems[index];
			activeItems.RemoveAt(index);
			((CharMaterialFxPlayer)(this)).ReleaseItem((CharMaterialFxPlayer.ActiveItem)(activeItem));
		}

		private void ExitByClipData(MaterialClipData matClip)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CharMaterialFxPlayer)(this)).ExitAt((num2));
					break;
				default:
					num2 = activeItems.Count - (1);
					goto IL_006b;
				case 3:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (activeItems[num2].ClipData == matClip)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					{
						num2 -= 1;
						goto IL_006b;
					}
					IL_006b:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		private void ReleaseItem(ActiveItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MaterialClipBaseData)(item.ClipBase)).RestoreGlobal((CharMaterialController)(item.Controller), (item.GlobalSnapshot));
					goto IL_009b;
				case 0:
					if (item.OverrideGroup != null)
					{
						num = 2;
						break;
					}
					goto IL_009b;
				case 5:
					num = ((!item.IsGlobalMode) ? 0 : 6);
					break;
				default:
					if ((UnityEngine.Object)(item.Controller) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_009b;
				case 6:
					if (item.GlobalSnapshot != null)
					{
						num = 3;
						break;
					}
					goto IL_009b;
				case 2:
					((CharMaterialController)(item.Controller)).RemoveOverride((EffectOverrideGroupBase)(item.OverrideGroup));
					goto IL_009b;
				case 4:
					{
						((CharMaterialFxPlayer)(this)).ReleaseSwitchRef((CharMaterialController)(item.Controller), (MaterialClipBaseData)(item.ClipBase));
						return;
					}
					IL_009b:
					num = 4;
					break;
				}
			}
		}

		private void AcquireSwitchRef(CharMaterialController controller, MaterialClipBaseData clipBase, bool isGlobalMode)
		{
			int num = 3;
			MaterialClipBaseData materialClipBaseData2 = default;
			CharMaterialController charMaterialController2 = default;
			SwitchRef value = default;
			(int, System.Type) key = default;
			MaterialClipBaseData materialClipBaseData = default;
			CharMaterialController charMaterialController = default;
			int num2 = default;
			while (true)
			{
				MaterialClipBaseData materialClipBaseData3;
				CharMaterialController charMaterialController3;
				int num3;
				switch (num)
				{
				case 2:
					materialClipBaseData3 = materialClipBaseData2;
					charMaterialController3 = charMaterialController2;
					num3 = (clipBase.OnlyUseAdvance ? 1 : 0);
					goto IL_0134;
				case 1:
					value.RefCount += 1;
					return;
				case 0:
					materialClipBaseData3 = materialClipBaseData2;
					charMaterialController3 = charMaterialController2;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0134;
				default:
					key = (((UnityEngine.Object)(controller)).GetInstanceID(), clipBase.GetType());
					num = ((!switchRefs.TryGetValue(key, out value)) ? 5 : 1);
					break;
				case 5:
					switchRefs[key] = new SwitchRef
					{
						RefCount = ExprUtility.Xor((-2097817526), (-2097817525)),
						OriginalEnabled = ((MaterialClipBaseData)(clipBase)).GetEffectEnabled((CharMaterialController)(controller)),
						OriginalOnlyAdvance = ((MaterialClipBaseData)(clipBase)).GetOnlyUseAdvance((CharMaterialController)(controller))
					};
					((MaterialClipBaseData)(clipBase)).SetEffectEnabled((CharMaterialController)(controller), (((byte)(1))) != 0);
					if (!isGlobalMode)
					{
						charMaterialController2 = controller;
						materialClipBaseData2 = clipBase;
						num = 2;
					}
					else
					{
						charMaterialController2 = controller;
						materialClipBaseData2 = clipBase;
						num = 0;
					}
					break;
				case 4:
					{
						((MaterialClipBaseData)(materialClipBaseData)).SetOnlyUseAdvance((CharMaterialController)(charMaterialController), (((byte)num2)) != 0);
						return;
					}
					IL_0134:
					num2 = num3;
					charMaterialController = charMaterialController3;
					materialClipBaseData = materialClipBaseData3;
					num = 4;
					break;
				}
			}
		}

		private void ReleaseSwitchRef(CharMaterialController controller, MaterialClipBaseData clipBase)
		{
			SwitchRef value = default;
			(int, System.Type) key = default;
						goto __obf_state_1035_default;
			__obf_state_1035_2:
				value.RefCount -= 1;
				if (value.RefCount > 0)
				{
					return;
				}
				goto __obf_state_1035_3;
			__obf_state_1035_default:
				if ((UnityEngine.Object)(controller) == (UnityEngine.Object)(null) || clipBase == null)
				{
					return;
				}
				goto __obf_state_1035_1;
			__obf_state_1035_1:
				key = (((UnityEngine.Object)(controller)).GetInstanceID(), clipBase.GetType());
				if (!switchRefs.TryGetValue(key, out value))
				{
					return;
				}
				goto __obf_state_1035_2;
			__obf_state_1035_3:
				switchRefs.Remove(key);
				((MaterialClipBaseData)(clipBase)).SetEffectEnabled((CharMaterialController)(controller), ((value.OriginalEnabled ? ((byte)1) : ((byte)0))) != 0);
				((MaterialClipBaseData)(clipBase)).SetOnlyUseAdvance((CharMaterialController)(controller), ((value.OriginalOnlyAdvance ? ((byte)1) : ((byte)0))) != 0);
				return;


		}
	}
}
