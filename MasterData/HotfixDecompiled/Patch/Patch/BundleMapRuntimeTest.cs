namespace Patch
{
	public class BundleMapRuntimeTest : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <AutoRunAll>d__43 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public BundleMapRuntimeTest <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <AutoRunAll>d__43(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				BundleMapRuntimeTest bundleMapRuntimeTest = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = bundleMapRuntimeTest.StartCoroutine(bundleMapRuntimeTest.Step1_LoadBaseAssets());
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if (!bundleMapRuntimeTest.step1Pass)
					{
						return false;
					}
					<>2__current = new WaitForSeconds(bundleMapRuntimeTest.autoRunInterval);
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					<>2__current = bundleMapRuntimeTest.StartCoroutine(bundleMapRuntimeTest.Step2_LoadPatchAndMapping());
					<>1__state = 3;
					return true;
				case 3:
					<>1__state = -1;
					if (!bundleMapRuntimeTest.step2Pass)
					{
						return false;
					}
					<>2__current = new WaitForSeconds(bundleMapRuntimeTest.autoRunInterval);
					<>1__state = 4;
					return true;
				case 4:
					<>1__state = -1;
					<>2__current = bundleMapRuntimeTest.StartCoroutine(bundleMapRuntimeTest.Step3_ReloadWithMapping());
					<>1__state = 5;
					return true;
				case 5:
					<>1__state = -1;
					<>2__current = new WaitForSeconds(bundleMapRuntimeTest.autoRunInterval);
					<>1__state = 6;
					return true;
				case 6:
					<>1__state = -1;
					bundleMapRuntimeTest.Step4_VerifyMapping();
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <InitAndReady>d__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public BundleMapRuntimeTest <>4__this;

			private AsyncOperationHandle<IResourceLocator> <initHandle>5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <InitAndReady>d__29(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				BundleMapRuntimeTest bundleMapRuntimeTest = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					bundleMapRuntimeTest.Log("正在初始化 Addressables...");
					<initHandle>5__2 = Addressables.InitializeAsync();
					<>2__current = <initHandle>5__2;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if (<initHandle>5__2.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.Log($"初始化成功, locators: {Addressables.ResourceLocators.Count()}");
						foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
						{
							bundleMapRuntimeTest.Log("  Locator: " + resourceLocator.LocatorId);
						}
						if (Directory.Exists(bundleMapRuntimeTest.hotUpdateDir))
						{
							bundleMapRuntimeTest.Log("热更目录存在: " + bundleMapRuntimeTest.hotUpdateDir);
							string path = Path.Combine(bundleMapRuntimeTest.hotUpdateDir, "catalog.json");
							bundleMapRuntimeTest.Log("  patch catalog: " + (File.Exists(path) ? "存在" : "不存在"));
							string path2 = Path.Combine(bundleMapRuntimeTest.hotUpdateDir, "filelist_catalog.json");
							bundleMapRuntimeTest.Log("  filelist catalog: " + (File.Exists(path2) ? "存在" : "不存在"));
							string[] files = Directory.GetFiles(bundleMapRuntimeTest.hotUpdateDir, "*.bundle", SearchOption.AllDirectories);
							bundleMapRuntimeTest.Log($"  bundle 文件数: {files.Length}");
							foreach (string item in files.Take(10))
							{
								bundleMapRuntimeTest.Log("    " + Path.GetFileName(item));
							}
							if (files.Length > 10)
							{
								bundleMapRuntimeTest.Log($"    ... 共 {files.Length} 个");
							}
						}
						else
						{
							bundleMapRuntimeTest.Log("热更目录不存在: " + bundleMapRuntimeTest.hotUpdateDir + "（Step2 时会从底包加载）");
						}
					}
					else
					{
						bundleMapRuntimeTest.Log("初始化失败: " + <initHandle>5__2.OperationException?.Message);
					}
					bundleMapRuntimeTest.Log("就绪，点击 Step1 开始测试。");
					if (bundleMapRuntimeTest.autoRun)
					{
						bundleMapRuntimeTest.StartCoroutine(bundleMapRuntimeTest.AutoRunAll());
					}
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <Step1_LoadBaseAssets>d__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public BundleMapRuntimeTest <>4__this;

			private AsyncOperationHandle<GameObject> <handleA>5__2;

			private AsyncOperationHandle<GameObject> <handleB>5__3;

			private AsyncOperationHandle<Material> <handleC>5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <Step1_LoadBaseAssets>d__34(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				BundleMapRuntimeTest bundleMapRuntimeTest = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					bundleMapRuntimeTest.Log("========== Step1: 加载底包 ==========");
					<handleA>5__2 = Addressables.LoadAssetAsync<GameObject>(bundleMapRuntimeTest.assetKeyA);
					<>2__current = <handleA>5__2;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if (<handleA>5__2.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.handles.Add(<handleA>5__2);
						bundleMapRuntimeTest.loadedAssets["A_base"] = <handleA>5__2.Result;
						bundleMapRuntimeTest.Log("[A] Cube 加载成功: " + <handleA>5__2.Result.name);
						bundleMapRuntimeTest.CollectDependencies("A", bundleMapRuntimeTest.assetKeyA, bundleMapRuntimeTest.step1DependencyInfo);
						<handleB>5__3 = Addressables.LoadAssetAsync<GameObject>(bundleMapRuntimeTest.assetKeyB);
						<>2__current = <handleB>5__3;
						<>1__state = 2;
						return true;
					}
					bundleMapRuntimeTest.Log("[A] Cube 加载失败: " + <handleA>5__2.OperationException?.Message);
					bundleMapRuntimeTest.step1Done = true;
					bundleMapRuntimeTest.step1Pass = false;
					return false;
				case 2:
					<>1__state = -1;
					if (<handleB>5__3.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.handles.Add(<handleB>5__3);
						bundleMapRuntimeTest.loadedAssets["B_base"] = <handleB>5__3.Result;
						bundleMapRuntimeTest.Log("[B] Sphere 加载成功: " + <handleB>5__3.Result.name);
						bundleMapRuntimeTest.CollectDependencies("B", bundleMapRuntimeTest.assetKeyB, bundleMapRuntimeTest.step1DependencyInfo);
					}
					else
					{
						bundleMapRuntimeTest.Log("[B] Sphere 加载失败: " + <handleB>5__3.OperationException?.Message);
					}
					if (!string.IsNullOrEmpty(bundleMapRuntimeTest.assetKeyC))
					{
						<handleC>5__4 = Addressables.LoadAssetAsync<Material>(bundleMapRuntimeTest.assetKeyC);
						<>2__current = <handleC>5__4;
						<>1__state = 3;
						return true;
					}
					break;
				case 3:
					<>1__state = -1;
					if (<handleC>5__4.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.handles.Add(<handleC>5__4);
						bundleMapRuntimeTest.loadedAssets["C_base"] = <handleC>5__4.Result;
						bundleMapRuntimeTest.Log("[C] Material 加载成功: " + <handleC>5__4.Result.name);
					}
					else
					{
						bundleMapRuntimeTest.Log("[C] Material 独立加载失败（正常，C 可能只是依赖bundle）");
					}
					<handleC>5__4 = default;
					break;
				}
				bundleMapRuntimeTest.FindCBundleName();
				bundleMapRuntimeTest.step1Done = true;
				bundleMapRuntimeTest.step1Pass = bundleMapRuntimeTest.loadedAssets.ContainsKey("A_base") && bundleMapRuntimeTest.loadedAssets.ContainsKey("B_base");
				bundleMapRuntimeTest.Log(string.Format("Step1 完成: A={0}, B={1}, C底包bundle={2}", bundleMapRuntimeTest.loadedAssets.ContainsKey("A_base"), bundleMapRuntimeTest.loadedAssets.ContainsKey("B_base"), bundleMapRuntimeTest.baseCBundleName));
				if (bundleMapRuntimeTest.step1Pass)
				{
					bundleMapRuntimeTest.Log("");
					bundleMapRuntimeTest.Log(">>> 接下来请执行以下操作：");
					bundleMapRuntimeTest.Log(">>> 1. 停止运行");
					bundleMapRuntimeTest.Log(">>> 2. 修改 C 材质（改颜色/属性）");
					bundleMapRuntimeTest.Log(">>> 3. 执行 PatchWithFileList 构建 patch");
					bundleMapRuntimeTest.Log(">>> 4. 将 patch 文件拷贝到热更目录");
					bundleMapRuntimeTest.Log(">>> 5. 重新运行，点击 Step2");
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <Step2_LoadPatchAndMapping>d__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public BundleMapRuntimeTest <>4__this;

			private bool <catalogUpdated>5__2;

			private AsyncOperationHandle<IResourceLocator> <catalogHandle>5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <Step2_LoadPatchAndMapping>d__36(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				BundleMapRuntimeTest bundleMapRuntimeTest = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					<>1__state = -1;
					bundleMapRuntimeTest.Log("========== Step2: 加载 Patch + 设置映射 ==========");
					<catalogUpdated>5__2 = false;
					string text = Path.Combine(bundleMapRuntimeTest.hotUpdateDir, "catalog.json");
					string text2 = Path.Combine(bundleMapRuntimeTest.hotUpdateDir, "filelist_catalog.json");
					string text3 = null;
					if (File.Exists(text))
					{
						text3 = text;
					}
					else if (File.Exists(text2))
					{
						text3 = text2;
					}
					if (text3 != null)
					{
						bundleMapRuntimeTest.Log("加载 patch catalog: " + text3);
						<catalogHandle>5__3 = Addressables.LoadContentCatalogAsync(text3);
						<>2__current = <catalogHandle>5__3;
						<>1__state = 1;
						return true;
					}
					bundleMapRuntimeTest.Log("未找到 patch catalog（catalog.json / filelist_catalog.json）");
					break;
				}
				case 1:
					<>1__state = -1;
					if (<catalogHandle>5__3.Status == AsyncOperationStatus.Succeeded)
					{
						IResourceLocator result = <catalogHandle>5__3.Result;
						VersionManager.ChangeFirstResourceLocators(result);
						bundleMapRuntimeTest.Log("Patch catalog 加载成功, LocatorId: " + result.LocatorId);
						bundleMapRuntimeTest.hotUpdatePathMap.Clear();
						bundleMapRuntimeTest.aaPrefix = Addressables.RuntimePath + "/";
						<catalogUpdated>5__2 = true;
					}
					else
					{
						bundleMapRuntimeTest.Log("Patch catalog 加载失败: " + <catalogHandle>5__3.OperationException?.Message);
					}
					<catalogHandle>5__3 = default;
					break;
				}
				if (<catalogUpdated>5__2)
				{
					bundleMapRuntimeTest.LoadBundleNameMapFromCatalog(bundleMapRuntimeTest.hotUpdateDir);
				}
				else
				{
					bundleMapRuntimeTest.bundleNameMap.Clear();
					if (!string.IsNullOrEmpty(bundleMapRuntimeTest.oldBundleC) && !string.IsNullOrEmpty(bundleMapRuntimeTest.newBundleC))
					{
						bundleMapRuntimeTest.bundleNameMap[bundleMapRuntimeTest.oldBundleC] = bundleMapRuntimeTest.newBundleC;
						bundleMapRuntimeTest.Log("手动映射: " + bundleMapRuntimeTest.oldBundleC + " → " + bundleMapRuntimeTest.newBundleC);
					}
					else if (!string.IsNullOrEmpty(bundleMapRuntimeTest.baseCBundleName))
					{
						bundleMapRuntimeTest.Log("提示: 底包C bundle名为 " + bundleMapRuntimeTest.baseCBundleName + "，请在 Inspector 填写 oldBundleC 和 newBundleC");
					}
				}
				if (bundleMapRuntimeTest.bundleNameMap.Count > 0)
				{
					bundleMapRuntimeTest.Log($"bundleNameMap ({bundleMapRuntimeTest.bundleNameMap.Count} 条):");
					foreach (KeyValuePair<string, string> item in bundleMapRuntimeTest.bundleNameMap)
					{
						bundleMapRuntimeTest.Log("  " + item.Key + " → " + item.Value);
					}
				}
				else
				{
					bundleMapRuntimeTest.Log("警告: bundleNameMap 为空！映射不会生效。");
				}
				Addressables.InternalIdTransformFunc = (Func<IResourceLocation, string>)Delegate.Remove(Addressables.InternalIdTransformFunc, new Func<IResourceLocation, string>(bundleMapRuntimeTest.TestTransformResourcePath));
				Addressables.InternalIdTransformFunc = (Func<IResourceLocation, string>)Delegate.Combine(Addressables.InternalIdTransformFunc, new Func<IResourceLocation, string>(bundleMapRuntimeTest.TestTransformResourcePath));
				bundleMapRuntimeTest.Log("已注册路径转换函数 TestTransformResourcePath");
				if (Directory.Exists(bundleMapRuntimeTest.hotUpdateDir))
				{
					string[] files = Directory.GetFiles(bundleMapRuntimeTest.hotUpdateDir, "*.bundle", SearchOption.AllDirectories);
					bundleMapRuntimeTest.Log($"热更目录 bundle 文件: {files.Length} 个");
					string[] array = files;
					for (int i = 0; i < array.Length; i++)
					{
						string fileName = Path.GetFileName(array[i]);
						bool flag = bundleMapRuntimeTest.bundleNameMap.Values.Contains(fileName);
						bundleMapRuntimeTest.Log("  " + fileName + (flag ? "  <-- 映射目标" : ""));
					}
				}
				bundleMapRuntimeTest.step2Done = true;
				bundleMapRuntimeTest.step2Pass = (bundleMapRuntimeTest.bundleNameMap.Count > 0) | <catalogUpdated>5__2;
				bundleMapRuntimeTest.Log($"Step2 完成。映射条数: {bundleMapRuntimeTest.bundleNameMap.Count}");
				bundleMapRuntimeTest.Log("点击 Step3 重新加载 A/B 验证映射。");
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <Step3_ReloadWithMapping>d__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public BundleMapRuntimeTest <>4__this;

			private AsyncOperationHandle<GameObject> <handleA>5__2;

			private AsyncOperationHandle<GameObject> <handleB>5__3;

			private AsyncOperationHandle<Material> <handleC>5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <Step3_ReloadWithMapping>d__37(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				BundleMapRuntimeTest bundleMapRuntimeTest = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					bundleMapRuntimeTest.Log("========== Step3: 重新加载 A/B（验证映射）==========");
					foreach (AsyncOperationHandle handle in bundleMapRuntimeTest.handles)
					{
						if (handle.IsValid())
						{
							Addressables.Release(handle);
						}
					}
					bundleMapRuntimeTest.handles.Clear();
					bundleMapRuntimeTest.loadedAssets.Clear();
					bundleMapRuntimeTest.hotUpdatePathMap.Clear();
					bundleMapRuntimeTest.Log("旧资源已释放，路径缓存已清除");
					<handleA>5__2 = Addressables.LoadAssetAsync<GameObject>(bundleMapRuntimeTest.assetKeyA);
					<>2__current = <handleA>5__2;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					if (<handleA>5__2.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.handles.Add(<handleA>5__2);
						bundleMapRuntimeTest.loadedAssets["A_new"] = <handleA>5__2.Result;
						bundleMapRuntimeTest.Log("[A] Cube 重新加载成功: " + <handleA>5__2.Result.name);
						bundleMapRuntimeTest.CollectDependencies("A", bundleMapRuntimeTest.assetKeyA, bundleMapRuntimeTest.step3DependencyInfo);
					}
					else
					{
						bundleMapRuntimeTest.Log("[A] Cube 重新加载失败: " + <handleA>5__2.OperationException?.Message);
					}
					<handleB>5__3 = Addressables.LoadAssetAsync<GameObject>(bundleMapRuntimeTest.assetKeyB);
					<>2__current = <handleB>5__3;
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					if (<handleB>5__3.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.handles.Add(<handleB>5__3);
						bundleMapRuntimeTest.loadedAssets["B_new"] = <handleB>5__3.Result;
						bundleMapRuntimeTest.Log("[B] Sphere 重新加载成功: " + <handleB>5__3.Result.name);
						bundleMapRuntimeTest.CollectDependencies("B", bundleMapRuntimeTest.assetKeyB, bundleMapRuntimeTest.step3DependencyInfo);
					}
					else
					{
						bundleMapRuntimeTest.Log("[B] Sphere 重新加载失败: " + <handleB>5__3.OperationException?.Message);
					}
					if (!string.IsNullOrEmpty(bundleMapRuntimeTest.assetKeyC))
					{
						<handleC>5__4 = Addressables.LoadAssetAsync<Material>(bundleMapRuntimeTest.assetKeyC);
						<>2__current = <handleC>5__4;
						<>1__state = 3;
						return true;
					}
					break;
				case 3:
					<>1__state = -1;
					if (<handleC>5__4.Status == AsyncOperationStatus.Succeeded)
					{
						bundleMapRuntimeTest.handles.Add(<handleC>5__4);
						bundleMapRuntimeTest.loadedAssets["C_new"] = <handleC>5__4.Result;
						bundleMapRuntimeTest.Log("[C] Material 重新加载成功: " + <handleC>5__4.Result.name);
					}
					else
					{
						bundleMapRuntimeTest.Log("[C] Material 重新加载失败（可能是依赖bundle，非独立地址）");
					}
					<handleC>5__4 = default;
					break;
				}
				bool flag = bundleMapRuntimeTest.loadedAssets.ContainsKey("A_new");
				bool flag2 = bundleMapRuntimeTest.loadedAssets.ContainsKey("B_new");
				bundleMapRuntimeTest.step3Done = true;
				bundleMapRuntimeTest.step3Pass = flag & flag2;
				bundleMapRuntimeTest.Log($"Step3 结果: A={flag}, B={flag2}");
				bundleMapRuntimeTest.Log("点击 Step4 查看完整验证报告。");
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[Header("=== 资源地址（Addressable Key，在 Groups 窗口中看到的地址）===")]
		[Tooltip("A 分组 Cube 的地址")]
		public string assetKeyA = "BundleMapTest/Cube";

		[Tooltip("B 分组 Sphere 的地址")]
		public string assetKeyB = "BundleMapTest/Sphere";

		[Tooltip("C 分组材质的地址（可不填，从 A/B 依赖中自动发现）")]
		public string assetKeyC = "BundleMapTest/Material";

		[Header("=== Patch Catalog 路径（自动检测，一般不需要改）===")]
		[Tooltip("热更目录根路径")]
		public string hotUpdateDir = "";

		[Header("=== 手动映射（仅在无 patch catalog 时用于测试）===")]
		[Tooltip("旧 C bundle 名（底包中），如 material_abc123.bundle")]
		public string oldBundleC = "";

		[Tooltip("新 C bundle 名（patch 后），如 material_def456.bundle")]
		public string newBundleC = "";

		[Header("=== 显示选项 ===")]
		[Tooltip("是否在屏幕上显示 log")]
		public bool showLogOnScreen = true;

		[Tooltip("是否自动执行所有步骤")]
		public bool autoRun;

		[Tooltip("自动执行间隔秒数")]
		public float autoRunInterval = 2f;

		private Dictionary<string, string> bundleNameMap = new Dictionary<string, string>();

		private string aaPrefix = "";

		private Dictionary<string, string> hotUpdatePathMap = new Dictionary<string, string>();

		private string logText = "";

		private const int MaxLogLines = 60;

		private List<string> logLines = new List<string>();

		private bool step1Done;

		private bool step2Done;

		private bool step3Done;

		private bool step4Done;

		private bool step1Pass;

		private bool step2Pass;

		private bool step3Pass;

		private bool step4Pass;

		private string baseCBundleName = "";

		private Dictionary<string, UnityEngine.Object> loadedAssets = new Dictionary<string, UnityEngine.Object>();

		private List<AsyncOperationHandle> handles = new List<AsyncOperationHandle>();

		private List<string> step1DependencyInfo = new List<string>();

		private List<string> step3DependencyInfo = new List<string>();

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(55))
			{
				WrappersManagerImpl.GetPatch(55).__Gen_Wrap_4(this);
				return;
			}
			aaPrefix = Addressables.RuntimePath + "/";
			if (string.IsNullOrEmpty(hotUpdateDir))
			{
				hotUpdateDir = PatchPathLayout.Root;
			}
			Log("===== BundleMap Runtime Test =====");
			Log("A(Cube): " + assetKeyA);
			Log("B(Sphere): " + assetKeyB);
			Log("C(Material): " + assetKeyC);
			Log("热更目录: " + hotUpdateDir);
			StartCoroutine(InitAndReady());
		}

		[IteratorStateMachine(typeof(<InitAndReady>d__29))]
		private IEnumerator InitAndReady()
		{
			if (WrappersManagerImpl.IsPatched(58))
			{
				return WrappersManagerImpl.GetPatch(58).__Gen_Wrap_22(this);
			}
			return new <InitAndReady>d__29(0)
			{
				<>4__this = this
			};
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(100))
			{
				WrappersManagerImpl.GetPatch(100).__Gen_Wrap_4(this);
				return;
			}
			foreach (AsyncOperationHandle handle in handles)
			{
				if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
			}
		}

		private void OnGUI()
		{
			if (WrappersManagerImpl.IsPatched(101))
			{
				WrappersManagerImpl.GetPatch(101).__Gen_Wrap_4(this);
			}
			else
			{
				if (!showLogOnScreen)
				{
					return;
				}
				float num = 10f;
				float width = 240f;
				float height = 36f;
				if (!step1Done && GUI.Button(new Rect(10f, num, width, height), "Step1: 加载底包 A/B"))
				{
					StartCoroutine(Step1_LoadBaseAssets());
				}
				num += 40f;
				if (step1Done && !step2Done && GUI.Button(new Rect(10f, num, width, height), "Step2: 加载Patch+设置映射"))
				{
					StartCoroutine(Step2_LoadPatchAndMapping());
				}
				num += 40f;
				if (step2Done && !step3Done && GUI.Button(new Rect(10f, num, width, height), "Step3: 重新加载A/B验证映射"))
				{
					StartCoroutine(Step3_ReloadWithMapping());
				}
				num += 40f;
				if (step3Done && !step4Done && GUI.Button(new Rect(10f, num, width, height), "Step4: 输出验证报告"))
				{
					Step4_VerifyMapping();
				}
				num += 40f;
				if (GUI.Button(new Rect(10f, num, width, height), "重置测试"))
				{
					ResetTest();
				}
				num += 45f;
				DrawStatus(270f, 10f, "Step1 底包加载", step1Done, step1Pass);
				DrawStatus(270f, 32f, "Step2 Patch映射", step2Done, step2Pass);
				DrawStatus(270f, 54f, "Step3 映射后加载", step3Done, step3Pass);
				DrawStatus(270f, 76f, "Step4 验证结果", step4Done, step4Pass);
				if (!string.IsNullOrEmpty(baseCBundleName))
				{
					GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
					gUIStyle.fontSize = 12;
					gUIStyle.normal.textColor = Color.cyan;
					GUI.Label(new Rect(270f, 98f, 500f, 20f), "底包C bundle: " + baseCBundleName, gUIStyle);
				}
				float num2 = 125f;
				float num3 = (float)Screen.height - num2 - 10f;
				GUI.Box(new Rect(5f, num2, Screen.width - 10, num3), "");
				GUIStyle gUIStyle2 = new GUIStyle(GUI.skin.label);
				gUIStyle2.fontSize = 11;
				gUIStyle2.wordWrap = true;
				gUIStyle2.normal.textColor = Color.white;
				float num4 = num2 + 5f;
				for (int i = 0; i < logLines.Count; i++)
				{
					float num5 = 16f;
					if (!(num4 + num5 > num2 + num3))
					{
						GUI.Label(new Rect(10f, num4, Screen.width - 20, num5), logLines[i], gUIStyle2);
						num4 += num5;
						continue;
					}
					break;
				}
			}
		}

		private void DrawStatus(float x, float y, string label, bool done, bool pass)
		{
			if (WrappersManagerImpl.IsPatched(103))
			{
				WrappersManagerImpl.GetPatch(103).__Gen_Wrap_23(this, x, y, label, done, pass);
				return;
			}
			string text;
			if (done)
			{
				text = (pass ? "PASS" : "FAIL");
			}
			else
			{
				text = "----";
			}
			Color textColor;
			if (done)
			{
				textColor = (pass ? Color.green : Color.red);
			}
			else
			{
				textColor = Color.gray;
			}
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.fontSize = 13;
			gUIStyle.normal.textColor = textColor;
			GUI.Label(new Rect(x, y, 300f, 22f), "[" + text + "] " + label, gUIStyle);
		}

		private void ResetTest()
		{
			if (WrappersManagerImpl.IsPatched(102))
			{
				WrappersManagerImpl.GetPatch(102).__Gen_Wrap_4(this);
				return;
			}
			foreach (AsyncOperationHandle handle in handles)
			{
				if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
			}
			handles.Clear();
			loadedAssets.Clear();
			hotUpdatePathMap.Clear();
			bundleNameMap.Clear();
			step1DependencyInfo.Clear();
			step3DependencyInfo.Clear();
			baseCBundleName = "";
			step1Done = (step2Done = (step3Done = (step4Done = false)));
			step1Pass = (step2Pass = (step3Pass = (step4Pass = false)));
			Log("测试已重置");
		}

		[IteratorStateMachine(typeof(<Step1_LoadBaseAssets>d__34))]
		private IEnumerator Step1_LoadBaseAssets()
		{
			if (WrappersManagerImpl.IsPatched(66))
			{
				return WrappersManagerImpl.GetPatch(66).__Gen_Wrap_22(this);
			}
			return new <Step1_LoadBaseAssets>d__34(0)
			{
				<>4__this = this
			};
		}

		private void FindCBundleName()
		{
			if (WrappersManagerImpl.IsPatched(72))
			{
				WrappersManagerImpl.GetPatch(72).__Gen_Wrap_4(this);
				return;
			}
			string[] array = new string[2] { assetKeyA, assetKeyB };
			foreach (string key in array)
			{
				IList<IResourceLocation> resourceLocations = GetResourceLocations(key);
				if (resourceLocations == null)
				{
					continue;
				}
				foreach (IResourceLocation item in resourceLocations)
				{
					if (!item.HasDependencies)
					{
						continue;
					}
					foreach (IResourceLocation dependency in item.Dependencies)
					{
						if (dependency.ProviderId.Contains("AssetBundleProvider"))
						{
							string fileName = Path.GetFileName(dependency.InternalId);
							if ((string.IsNullOrEmpty(baseCBundleName) || !(baseCBundleName != fileName)) && string.IsNullOrEmpty(baseCBundleName))
							{
								baseCBundleName = fileName;
							}
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(baseCBundleName))
			{
				Log("[发现] 底包 C bundle 名: " + baseCBundleName);
			}
			else
			{
				Log("[警告] 未找到 C bundle 名，A/B 可能没有 bundle 依赖");
			}
		}

		[IteratorStateMachine(typeof(<Step2_LoadPatchAndMapping>d__36))]
		private IEnumerator Step2_LoadPatchAndMapping()
		{
			if (WrappersManagerImpl.IsPatched(76))
			{
				return WrappersManagerImpl.GetPatch(76).__Gen_Wrap_22(this);
			}
			return new <Step2_LoadPatchAndMapping>d__36(0)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(<Step3_ReloadWithMapping>d__37))]
		private IEnumerator Step3_ReloadWithMapping()
		{
			if (WrappersManagerImpl.IsPatched(86))
			{
				return WrappersManagerImpl.GetPatch(86).__Gen_Wrap_22(this);
			}
			return new <Step3_ReloadWithMapping>d__37(0)
			{
				<>4__this = this
			};
		}

		private void Step4_VerifyMapping()
		{
			if (WrappersManagerImpl.IsPatched(93))
			{
				WrappersManagerImpl.GetPatch(93).__Gen_Wrap_4(this);
				return;
			}
			Log("========== Step4: 验证报告 ==========");
			bool flag = false;
			Log("--- 依赖对比 ---");
			if (step1DependencyInfo.Count > 0)
			{
				Log("底包依赖 (Step1):");
				foreach (string item in step1DependencyInfo)
				{
					Log("  " + item);
				}
			}
			if (step3DependencyInfo.Count > 0)
			{
				Log("映射后依赖 (Step3):");
				foreach (string item2 in step3DependencyInfo)
				{
					Log("  " + item2);
				}
			}
			string[] array = new string[2] { assetKeyA, assetKeyB };
			foreach (string text in array)
			{
				string text2 = ((text == assetKeyA) ? "A" : "B");
				IList<IResourceLocation> resourceLocations = GetResourceLocations(text);
				if (resourceLocations == null)
				{
					continue;
				}
				foreach (IResourceLocation item3 in resourceLocations)
				{
					if (!item3.HasDependencies)
					{
						continue;
					}
					foreach (IResourceLocation dependency in item3.Dependencies)
					{
						if (!dependency.ProviderId.Contains("AssetBundleProvider"))
						{
							continue;
						}
						string fileName = Path.GetFileName(dependency.InternalId);
						foreach (KeyValuePair<string, string> item4 in bundleNameMap)
						{
							if (fileName == item4.Key)
							{
								Log("[" + text2 + "] 发现旧 bundle 依赖: " + item4.Key + " → 映射到: " + item4.Value);
								string text3 = TestTransformResourcePath(dependency);
								if (text3.Contains(item4.Value))
								{
									Log("[" + text2 + "] ✓ 路径转换成功: 指向 " + item4.Value);
									flag = true;
									continue;
								}
								Log("[" + text2 + "] ✗ 路径转换未指向新 bundle");
								Log("  转换结果: " + text3);
								if (text3.StartsWith("file:///"))
								{
									string path = text3.Substring(8).Replace("/", "\\");
									Log($"  文件存在: {File.Exists(path)}");
								}
							}
							else if (fileName == item4.Value)
							{
								Log("[" + text2 + "] ✓ 依赖已直接指向新 bundle: " + item4.Value);
								flag = true;
							}
						}
					}
				}
			}
			bool flag2 = loadedAssets.ContainsKey("A_new");
			bool flag3 = loadedAssets.ContainsKey("B_new");
			step4Done = true;
			step4Pass = flag2 & flag3 & flag;
			Log("");
			Log("========== 最终结果 ==========");
			Log("Step1 底包加载: " + (step1Pass ? "PASS" : "FAIL"));
			Log("Step2 Patch映射: " + (step2Pass ? "PASS" : "FAIL"));
			Log("Step3 映射后加载: " + (step3Pass ? "PASS" : "FAIL"));
			Log("Step4 映射验证: " + (step4Pass ? "PASS" : "FAIL"));
			Log($"  - A(Cube) 加载: {flag2}");
			Log($"  - B(Sphere) 加载: {flag3}");
			Log($"  - bundleNameMap 映射生效: {flag}");
			Log("===============================");
			if (step4Pass)
			{
				Log("✓ 测试通过: C 变化后，A/B 通过 bundleNameMap 能正确加载到新的 C bundle！");
				return;
			}
			Log("✗ 测试未通过，排查方向：");
			Log("  1. patch catalog 是否包含 C 的新 bundle？");
			Log("  2. bundleNameMap 映射是否正确？（旧名→新名）");
			Log("  3. TransformResourcePath 是否被调用？（看日志中 [TransformPath]）");
			Log("  4. 热更目录中是否存在新 bundle 文件？");
			Log("  5. C 旧 bundle 名是否匹配？（底包中记录的 vs bundleNameMap 中的 key）");
		}

		private string TestTransformResourcePath(IResourceLocation location)
		{
			if (WrappersManagerImpl.IsPatched(82))
			{
				return WrappersManagerImpl.GetPatch(82).__Gen_Wrap_2(this, location);
			}
			string internalId = location.InternalId;
			if (internalId.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || internalId.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				if (!hotUpdatePathMap.TryGetValue(internalId, out var value))
				{
					string path = new Uri(internalId).AbsolutePath.TrimStart('/');
					value = Path.Combine(hotUpdateDir, path);
					hotUpdatePathMap[internalId] = value;
				}
				if (File.Exists(value))
				{
					if (location.ProviderId == typeof(AssetBundleProvider).Name)
					{
						return "file:///" + value.Replace("\\", "/");
					}
					return value;
				}
				if (bundleNameMap.Count > 0)
				{
					string fileName = Path.GetFileName(internalId);
					if (bundleNameMap.TryGetValue(fileName, out var value2))
					{
						string path2 = new Uri(internalId.Replace(fileName, value2)).AbsolutePath.TrimStart('/');
						string text = Path.Combine(hotUpdateDir, path2);
						if (File.Exists(text))
						{
							Log("[TransformPath] 远程映射: " + fileName + " → " + value2);
							if (location.ProviderId == typeof(AssetBundleProvider).Name)
							{
								return "file:///" + text.Replace("\\", "/");
							}
							return text;
						}
						Log("[TransformPath] 远程映射文件不存在: " + text);
					}
				}
				return internalId;
			}
			if (!hotUpdatePathMap.TryGetValue(internalId, out var value3))
			{
				string text2 = internalId.Replace(aaPrefix, "");
				value3 = Path.Combine(hotUpdateDir, text2);
				if (!File.Exists(value3) && bundleNameMap.Count > 0)
				{
					string fileName2 = Path.GetFileName(text2);
					if (bundleNameMap.TryGetValue(fileName2, out var value4))
					{
						string directoryName = Path.GetDirectoryName(text2);
						string path3 = (string.IsNullOrEmpty(directoryName) ? value4 : Path.Combine(directoryName, value4));
						string text3 = Path.Combine(hotUpdateDir, path3);
						if (File.Exists(text3))
						{
							Log("[TransformPath] 本地映射: " + fileName2 + " → " + value4);
							value3 = text3;
						}
						else
						{
							Log("[TransformPath] 本地映射文件不存在: " + text3);
						}
					}
				}
				hotUpdatePathMap[internalId] = value3;
			}
			if (File.Exists(value3))
			{
				if (location.ProviderId == typeof(AssetBundleProvider).Name)
				{
					return "file:///" + value3.Replace("\\", "/");
				}
				return value3;
			}
			return internalId;
		}

		private void CollectDependencies(string label, string key, List<string> infoList)
		{
			if (WrappersManagerImpl.IsPatched(70))
			{
				WrappersManagerImpl.GetPatch(70).__Gen_Wrap_21(this, label, key, infoList);
				return;
			}
			IList<IResourceLocation> resourceLocations = GetResourceLocations(key);
			if (resourceLocations == null || resourceLocations.Count == 0)
			{
				infoList.Add("[" + label + "] 无法获取资源定位");
				return;
			}
			foreach (IResourceLocation item in resourceLocations)
			{
				infoList.Add("[" + label + "] InternalId: " + item.InternalId);
				if (item.HasDependencies)
				{
					for (int i = 0; i < item.Dependencies.Count; i++)
					{
						IResourceLocation resourceLocation = item.Dependencies[i];
						string fileName = Path.GetFileName(resourceLocation.InternalId);
						bool flag = resourceLocation.ProviderId.Contains("AssetBundleProvider");
						infoList.Add(string.Format("[{0}] 依赖[{1}]: {2} ({3})", label, i, fileName, flag ? "bundle" : "asset"));
						Log(string.Format("[{0}] 依赖[{1}]: {2} ({3})", label, i, fileName, flag ? "bundle" : "asset"));
					}
				}
			}
		}

		private void LoadBundleNameMapFromCatalog(string catalogDir)
		{
			if (WrappersManagerImpl.IsPatched(81))
			{
				WrappersManagerImpl.GetPatch(81).__Gen_Wrap_3(this, catalogDir);
				return;
			}
			bundleNameMap.Clear();
			string path = Path.Combine(catalogDir, "catalog.json");
			if (File.Exists(path))
			{
				try
				{
					if (JObject.Parse(File.ReadAllText(path))["m_bundleMap"] is JObject jObject)
					{
						foreach (KeyValuePair<string, JToken> item in jObject)
						{
							bundleNameMap[item.Key] = item.Value.ToString();
						}
						Log($"catalog.json 加载 {jObject.Count} 条映射");
					}
					else
					{
						Log("catalog.json 中无 m_bundleMap 字段");
					}
				}
				catch (Exception ex)
				{
					Log("catalog.json 读取失败: " + ex.Message);
				}
			}
			string path2 = Path.Combine(catalogDir, "filelist_catalog.json");
			if (File.Exists(path2))
			{
				try
				{
					if (JObject.Parse(File.ReadAllText(path2))["m_bundleMap"] is JObject jObject2)
					{
						int num = 0;
						foreach (KeyValuePair<string, JToken> item2 in jObject2)
						{
							bundleNameMap[item2.Key] = item2.Value.ToString();
							num++;
						}
						Log($"filelist_catalog.json 加载 {num} 条映射（覆盖/补充）");
					}
				}
				catch (Exception ex2)
				{
					Log("filelist_catalog.json 读取失败: " + ex2.Message);
				}
			}
			Log($"bundleNameMap 合计 {bundleNameMap.Count} 条");
		}

		private IList<IResourceLocation> GetResourceLocations(string key)
		{
			if (WrappersManagerImpl.IsPatched(71))
			{
				return WrappersManagerImpl.GetPatch(71).__Gen_Wrap_20(this, key);
			}
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				if (resourceLocator.Locate(key, typeof(UnityEngine.Object), out var locations))
				{
					return locations;
				}
			}
			return null;
		}

		[IteratorStateMachine(typeof(<AutoRunAll>d__43))]
		private IEnumerator AutoRunAll()
		{
			if (WrappersManagerImpl.IsPatched(62))
			{
				return WrappersManagerImpl.GetPatch(62).__Gen_Wrap_22(this);
			}
			return new <AutoRunAll>d__43(0)
			{
				<>4__this = this
			};
		}

		private void Log(string msg)
		{
			if (WrappersManagerImpl.IsPatched(57))
			{
				WrappersManagerImpl.GetPatch(57).__Gen_Wrap_3(this, msg);
				return;
			}
			string item = $"[{DateTime.Now:HH:mm:ss}] {msg}";
			UnityEngine.Debug.Log("[BundleMapTest] " + msg);
			logLines.Add(item);
			if (logLines.Count > 60)
			{
				logLines.RemoveAt(0);
			}
			logText = string.Join("\n", logLines.ToArray());
		}
	}
}
