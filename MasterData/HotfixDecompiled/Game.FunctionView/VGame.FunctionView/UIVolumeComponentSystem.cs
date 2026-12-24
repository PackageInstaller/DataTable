namespace VGame.FunctionView
{
	[FriendOf(typeof(UIVolumeComponent))]
	public static class UIVolumeComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_UIVolumeComponent_DestroySystem : DestroySystem<UIVolumeComponent>
		{
			protected override void Destroy(UIVolumeComponent self)
			{
				((UIVolumeComponent)(self)).Destroy();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public UIVolumeComponent self;

			public int volumeID;

			public UIVolumeInfo volume;

			internal void <AddVolume>b__0(double b1, double b2, double b3)
			{
				UIVolumeComponentSystem.DestroyObject((UIVolumeComponent)(self), (volumeID), (UIVolumeInfo)(volume), (((byte)(0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public UIVolumeComponent self;

			public int volumeID;

			public GameObject volume;

			internal void <AddVolumePrefab>b__0(double b1, double b2, double b3)
			{
				UIVolumeComponentSystem.DestroyObjectPrefab((UIVolumeComponent)(self), (volumeID), (GameObject)(volume), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}
		}

		[EntitySystem]
		public static void Destroy(this UIVolumeComponent self)
		{
			switch (0)
			{
			}
			Dictionary<int, UIVolumeInfo>.Enumerator enumerator = self.volumeDic.GetEnumerator();
			try
			{
				while (true)
				{
					IL_004e:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0032;
							}
							num = 1;
							continue;
						}
						KeyValuePair<int, UIVolumeInfo> current = enumerator.Current;
						UIVolumeComponentSystem.DestroyObject((UIVolumeComponent)(self), (current.Key), (UIVolumeInfo)(current.Value), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_004e;
						continue;
						end_IL_0032:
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
			Dictionary<int, GameObject>.Enumerator enumerator2 = self.volumePrefabDic.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0109:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator2.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_00f8;
						}
						KeyValuePair<int, GameObject> current2 = enumerator2.Current;
						UIVolumeComponentSystem.DestroyObjectPrefab((UIVolumeComponent)(self), (current2.Key), (GameObject)(current2.Value), (((byte)(1))) != 0);
						goto IL_0109;
						continue;
						end_IL_00f8:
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
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			self.volumeDic.Clear();
			self.volumePrefabDic.Clear();
			self.volumeTimerDic.Clear();
		}

		public unsafe static int AddVolume(this UIVolumeComponent self, string path, FP duration, VolumeParams volumeParams = default(VolumeParams))
		{
			int num = 5;
			<>c__DisplayClass1_0 obj = default;
			Camera uICamera = default;
			GameObject gameObject = default;
			ScreenTexture screenTexture = default;
			RenderManager renderManager = default;
			Volume volume = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj.self.volumeKeyDict.TryAdd(volumeParams.Key, new HashSet<UIVolumeInfo>());
					((HashSet<UIVolumeInfo>)(obj.self.volumeKeyDict[volumeParams.Key])).Add((UIVolumeInfo)(obj.volume));
					goto IL_02ed;
				case 10:
				{
					Transform transform = ((UnityEngine.Component)(uICamera)).transform;
					Transform transform2 = ((GameObject)(gameObject)).transform;
					((Transform)(transform2)).position = (((Transform)(transform)).position);
					((Transform)(transform2)).parent = (Transform)(((Transform)(transform)).parent);
					goto IL_009f;
				}
				case 14:
					((VolumeParameter<int>)(screenTexture.FrameRate)).value = ((int)volumeParams.FrameRate);
					((VolumeParameter)(screenTexture.FrameRate)).overrideState = (((byte)(1))) != 0;
					goto IL_01fd;
				case 3:
					((RenderManager)(renderManager)).AddUIPostProcessing();
					goto case 16;
				case 4:
					obj.volume = new UIVolumeInfo();
					obj.volume.volumeID = obj.volumeID;
					obj.volume.go = gameObject;
					if (!string.IsNullOrEmpty(volumeParams.Key))
					{
						num = 0;
						break;
					}
					goto IL_02ed;
				default:
					obj = new <>c__DisplayClass1_0();
					obj.self = self;
					obj.volumeID = (obj.self.volumeID += 1);
					gameObject = new GameObject($"Volume_{obj.volumeID}");
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 1 : 13);
					break;
				case 13:
				{
					RenderManager renderManager2 = RenderManager.Instance;
					if ((object)renderManager2 == null)
					{
						renderManager = renderManager2;
						num = 16;
					}
					else
					{
						renderManager = renderManager2;
						num = 3;
					}
					break;
				}
				case 7:
					if ((duration) > ((FP)(0)))
					{
						num = 15;
						break;
					}
					goto IL_0209;
				case 8:
					if (volumeParams.BFrameRate)
					{
						num = 14;
						break;
					}
					goto IL_01fd;
				case 11:
					volume.sharedProfile = AssetCache.GetCachedAssetAutoLoad<VolumeProfile>((string)(path));
					if ((UnityEngine.Object)(volume.sharedProfile) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01fd;
				case 2:
					if (((VolumeProfile)(volume.sharedProfile)).TryGet(out *(ScreenTexture*)((UIntPtr)(&screenTexture))))
					{
						num = 8;
						break;
					}
					goto IL_01fd;
				case 16:
					num = 6;
					break;
				case 1:
					return obj.volumeID;
				case 15:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref *(int*)((UIntPtr)(&num2)), (((FP*)((nint)(&duration)))->AsDouble()), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<AddVolume>b__0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0209;
				}
				case 6:
					YIUIFramework.GameObjectExtensions.SetLayerRecursively((GameObject)(gameObject), (LayerMask.NameToLayer((string)("UI"))));
					((GameObject)(gameObject)).AddComponent<BoxCollider>();
					volume = ((GameObject)(gameObject)).AddComponent<Volume>();
					((Volume)(volume)).isGlobal = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					volume.priority = 1913848805;
					volume.weight = 1908845755;
					if (!string.IsNullOrEmpty(path))
					{
						num = 11;
						break;
					}
					goto IL_01fd;
				case 12:
					uICamera = YIUIFramework.Singleton<PanelMgr>.Inst.UICamera;
					if ((UnityEngine.Object)(uICamera) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_009f;
				case 9:
					{
						obj.self.volumeDic.Add(obj.volumeID, obj.volume);
						return obj.volumeID;
					}
					IL_02ed:
					num = 7;
					break;
					IL_0209:
					num = 9;
					break;
					IL_01fd:
					num = 12;
					break;
					IL_009f:
					num = 4;
					break;
				}
			}
		}

		public static void DelVolume(this UIVolumeComponent self, int volumeId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.volumeDic.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 0:
					UIVolumeComponentSystem.DestroyObject((UIVolumeComponent)(self), (volumeId), (UIVolumeInfo)(null), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static HashSet<UIVolumeInfo> GetVolumesByKey(this UIVolumeComponent self, string key)
		{
			self.volumeKeyDict.TryAdd(key, new HashSet<UIVolumeInfo>());
			return self.volumeKeyDict[key];
		}

		public unsafe static void DelVolumeByKey(this UIVolumeComponent self, string key)
		{
			int num = 0;
			HashSet<UIVolumeInfo> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.volumeKeyDict.TryGetValue(key, out value))
					{
						return;
					}
					break;
				case 1:
				{
					HashSet<UIVolumeInfo>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008c:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (((HashSet<UIVolumeInfo>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0048;
								}
								UIVolumeInfo uIVolumeInfo = ((HashSet<UIVolumeInfo>.Enumerator*)((nint)(&enumerator)))->Current;
								UIVolumeComponentSystem.DestroyObject((UIVolumeComponent)(self), (uIVolumeInfo.volumeID), (UIVolumeInfo)(uIVolumeInfo), (((byte)(0))) != 0);
								goto IL_008c;
								continue;
								end_IL_0048:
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
					((HashSet<UIVolumeInfo>)(value)).Clear();
					return;
				}
				}
				num = 1;
			}
		}

		private static void DestroyObject(this UIVolumeComponent self, int volumeId, UIVolumeInfo volume = null, bool isClear = false)
		{
			int num;
			if (volume == null)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00b7;
			IL_00b7:
			num = 0;
			goto IL_000b;
			IL_000b:
			int value2 = default;
			RenderManager renderManager = default;
			HashSet<UIVolumeInfo> value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					self.volumeTimerDic.Remove(volumeId);
					return;
				case 7:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((value2));
					if (!isClear)
					{
						num = 1;
						continue;
					}
					return;
				case 8:
				{
					RenderManager renderManager2 = RenderManager.Instance;
					if ((object)renderManager2 == null)
					{
						renderManager = renderManager2;
						num = 11;
					}
					else
					{
						renderManager = renderManager2;
						num = 6;
					}
					continue;
				}
				case 10:
					((HashSet<UIVolumeInfo>)(value)).Remove((UIVolumeInfo)(volume));
					goto IL_00ab;
				case 0:
					((UnityEngine.Object)(volume.go)).SafeDestroySelf();
					volume.go = null;
					if (!isClear)
					{
						num = 2;
						continue;
					}
					goto IL_0179;
				case 11:
					num = 4;
					continue;
				case 4:
					if (!string.IsNullOrEmpty(volume.key))
					{
						num = 5;
						continue;
					}
					goto IL_00ab;
				case 3:
					if (!self.volumeTimerDic.TryGetValue(volumeId, out value2))
					{
						return;
					}
					num = 7;
					continue;
				case 5:
					if (self.volumeKeyDict.TryGetValue(volume.key, out value))
					{
						num = 10;
						continue;
					}
					goto IL_00ab;
				case 2:
					self.volumeDic.Remove(volumeId);
					goto IL_0179;
				case 6:
					{
						((RenderManager)(renderManager)).RemoveUIPostProcessing();
						goto case 11;
					}
					IL_00ab:
					num = 3;
					continue;
					IL_0179:
					num = 8;
					continue;
				}
				break;
			}
			if (!self.volumeDic.TryGetValue(volumeId, out volume))
			{
				return;
			}
			goto IL_00b7;
		}

		public unsafe static int AddVolumePrefab(this UIVolumeComponent self, string path, FP duration, VolumeParams volumeParams = default(VolumeParams))
		{
			int num = 0;
			<>c__DisplayClass6_0 obj = default;
			Camera uICamera = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref *(int*)((UIntPtr)(&num2)), (((FP*)((nint)(&duration)))->AsDouble()), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<AddVolumePrefab>b__0)), (((byte)(0))) != 0);
					goto IL_009d;
				}
				case 6:
					return obj.volumeID;
				case 5:
					if ((duration) > ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 4;
						break;
					}
					goto IL_009d;
				case 3:
					YIUIFramework.GameObjectExtensions.SetLayerRecursively((GameObject)(obj.volume), (LayerMask.NameToLayer((string)("UI"))));
					uICamera = YIUIFramework.Singleton<PanelMgr>.Inst.UICamera;
					if ((UnityEngine.Object)(uICamera) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_002f;
				default:
				{
					obj = new <>c__DisplayClass6_0();
					obj.self = self;
					<>c__DisplayClass6_0 obj2 = obj;
					UIVolumeComponent uIVolumeComponent = obj.self;
					obj2.volumeID = (uIVolumeComponent.volumeID = ExprUtility.Add((uIVolumeComponent.volumeID), (1)));
					GameObject gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(path));
					obj.volume = UnityEngine.Object.Instantiate((GameObject)(gameObject));
					num = ((!(UnityEngine.Object)(obj.volume) == (UnityEngine.Object)(null)) ? 3 : 6);
					break;
				}
				case 1:
				{
					Transform transform = ((UnityEngine.Component)(uICamera)).transform;
					Transform transform2 = ((GameObject)(obj.volume)).transform;
					((Transform)(transform2)).position = (((Transform)(transform)).position);
					((Transform)(transform2)).parent = (Transform)(((Transform)(transform)).parent);
					goto IL_002f;
				}
				case 2:
					{
						obj.self.volumePrefabDic.Add(obj.volumeID, obj.volume);
						return obj.volumeID;
					}
					IL_009d:
					num = 2;
					break;
					IL_002f:
					num = 5;
					break;
				}
			}
		}

		public static GameObject GetVolumePrefab(this UIVolumeComponent self, int volumeId)
		{
			switch (0)
			{
			default:
			{
				if (!self.volumePrefabDic.TryGetValue(volumeId, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static void DelVolumePrefab(this UIVolumeComponent self, int volumeId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.volumePrefabDic.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 0:
					UIVolumeComponentSystem.DestroyObjectPrefab((UIVolumeComponent)(self), (volumeId), (GameObject)(null), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private static void DestroyObjectPrefab(this UIVolumeComponent self, int volumeId, GameObject volume = null, bool isClear = false)
		{
			int value = default;
						goto __obf_state_337_default;
			__obf_state_337_0:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((value));
				if (!isClear)
				{
					goto __obf_state_337_6;
				}
				return;
			__obf_state_337_3:
				if (!self.volumePrefabDic.TryGetValue(volumeId, out volume))
				{
					return;
				}
				goto IL_0035;
			__obf_state_337_2:
				self.volumePrefabDic.Remove(volumeId);
				goto IL_0090;
			__obf_state_337_5:
				((UnityEngine.Object)(volume)).SafeDestroySelf();
				if (!isClear)
				{
					goto __obf_state_337_2;
				}
				goto IL_0090;
			__obf_state_337_default:
				if ((UnityEngine.Object)(volume) == (UnityEngine.Object)(null))
				{
					goto __obf_state_337_3;
				}
				goto IL_0035;
			__obf_state_337_1:
				if (!self.volumeTimerDic.TryGetValue(volumeId, out value))
				{
					return;
				}
				goto __obf_state_337_0;
			__obf_state_337_6:
				{
					self.volumeTimerDic.Remove(volumeId);
					return;
				}
			IL_0035:
				goto __obf_state_337_5;
			IL_0090:
				goto __obf_state_337_1;


		}
	}
}
