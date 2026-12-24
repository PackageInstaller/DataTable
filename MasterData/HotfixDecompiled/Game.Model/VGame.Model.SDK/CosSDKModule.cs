namespace VGame.Model.SDK
{
	public class CosSDKModule : SDKModuleBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static OnProgressCallback <>9__9_0;

			internal void <PutObjectAsync>b__9_0(long completed, long total)
			{
				int num = 0;
				object obj3 = default;
				object obj = default;
				double num2 = default;
				while (true)
				{
					object obj2;
					double num3;
					switch (num)
					{
					case 1:
						obj2 = obj3;
						num3 = 1124146265;
						goto IL_006d;
					case 3:
						obj2 = obj3;
						num3 = (double)completed * 2074002104 / (double)total;
						goto IL_006d;
					case 2:
						{
							Log.LogInfo((string)(ZString.Format((string)(obj), (num2))));
							return;
						}
						IL_006d:
						num2 = num3;
						obj = obj2;
						num = 2;
						continue;
					}
					if (total <= ExprUtility.Multiply((-1691519837), (0)))
					{
						obj3 = "[Cos] progress={0:F1}%";
						num = 1;
					}
					else
					{
						obj3 = "[Cos] progress={0:F1}%";
						num = 3;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PutObjectAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public CosTmpKey key;

			public string objectKey;

			public string srcPath;

			private TaskAwaiter<COSXMLUploadTask.UploadTaskResult> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				int num4;
				try
				{
					TransferManager transferManager = default;
					COSXMLUploadTask cOSXMLUploadTask3 = default;
					if (num != 0)
					{
						int num2 = 1;
						OnProgressCallback progressCallback = default;
						COSXMLUploadTask cOSXMLUploadTask2 = default;
						while (true)
						{
							COSXMLUploadTask cOSXMLUploadTask;
							OnProgressCallback onProgressCallback;
							switch (num2)
							{
							case 2:
								break;
							default:
							{
								CosXmlConfig config = ((CosXmlConfig.Builder)(((CosXmlConfig.Builder)(((CosXmlConfig.Builder)(((CosXmlConfig.Builder)(new CosXmlConfig.Builder())).IsHttps((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).SetRegion((string)(key.Region)))).SetDebugLog((((byte)(1))) != 0))).Build();
								long num3 = ServerTimeUtil.GetCurrentUnixSeconds();
								QCloudCredentialProvider qcloudCredentailProvider = new DefaultSessionQCloudCredentialProvider(tmpExpiredTime: Math.Min(key.ExpiredTime, ExprUtility.Add((num3), (600))), tmpSecretId: key.TmpSecretId, tmpSecretKey: key.TmpSecretKey, keyStartTimeSecond: num3, sessionToken: key.Token);
								CosXmlServer cosXmlServer = new CosXmlServer(config, qcloudCredentailProvider);
								TransferConfig transferConfig = new TransferConfig();
								((TransferConfig)(transferConfig)).DivisionForUpload = (-1);
								TransferConfig transferConfig2 = transferConfig;
								transferManager = new TransferManager(cosXmlServer, transferConfig2);
								cOSXMLUploadTask3 = new COSXMLUploadTask(key.Bucket, objectKey);
								((COSXMLUploadTask)(cOSXMLUploadTask3)).SetSrcPath((string)(srcPath));
								cOSXMLUploadTask = cOSXMLUploadTask3;
								onProgressCallback = <>c.<>9__9_0;
								if (onProgressCallback == null)
								{
									progressCallback = onProgressCallback;
									cOSXMLUploadTask2 = cOSXMLUploadTask;
									num2 = 0;
									continue;
								}
								goto IL_01a5;
							}
							case 0:
								{
									cOSXMLUploadTask = cOSXMLUploadTask2;
									onProgressCallback = (<>c.<>9__9_0 = (long completed, long total) =>
									{
										int num5 = 0;
										object obj3 = default;
										object obj = default;
										double num6 = default;
										while (true)
										{
											object obj2;
											double num7;
											switch (num5)
											{
											default:
												if (total <= ExprUtility.Multiply((-1691519837), (0)))
												{
													obj3 = "[Cos] progress={0:F1}%";
													num5 = 1;
												}
												else
												{
													obj3 = "[Cos] progress={0:F1}%";
													num5 = 3;
												}
												break;
											case 1:
												obj2 = obj3;
												num7 = 1124146265;
												goto IL_006d;
											case 3:
												obj2 = obj3;
												num7 = (double)completed * 2074002104 / (double)total;
												goto IL_006d;
											case 2:
												{
													Log.LogInfo((string)(ZString.Format((string)(obj), (num6))));
													return;
												}
												IL_006d:
												num6 = num7;
												obj = obj2;
												num5 = 2;
												break;
											}
										}
									});
									goto IL_01a5;
								}
								IL_01a5:
								progressCallback = onProgressCallback;
								cOSXMLUploadTask2 = cOSXMLUploadTask;
								num2 = 2;
								continue;
							}
							break;
						}
						cOSXMLUploadTask2.progressCallback = progressCallback;
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 4);
						TaskAwaiter<COSXMLUploadTask.UploadTaskResult> taskAwaiter = default;
						COSXMLUploadTask.UploadTaskResult result = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<COSXMLUploadTask.UploadTaskResult>*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							default:
								taskAwaiter = ((TransferManager)(transferManager)).UploadAsync((COSXMLUploadTask)(cOSXMLUploadTask3)).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0233;
							case 2:
								result = taskAwaiter.GetResult();
								if (!CosSDKModule.IsHttp2xx((result.httpCode)))
								{
									num2 = 1;
									continue;
								}
								goto IL_01e9;
							case 1:
								Log.LogWarning((string)(ZString.Format((string)("[Cos] 上传 httpCode={0} requestId={1}"), (result.httpCode), (string)(CosSDKModule.GetRequestId((Dictionary<string, List<string>>)(result.responseHeaders))))));
								goto IL_01e9;
							case 3:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_0233;
							case 0:
								{
									num4 = result.httpCode;
									break;
								}
								IL_0233:
								num2 = 2;
								continue;
								IL_01e9:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					catch (CosServerException ex)
					{
						switch (0)
						{
						default:
						{
							CosServerException ex2 = ex;
							Log.LogWarning((string)(ZString.Format((string)("[Cos] CosServerException status={0} code={1} requestId={2} msg={3}"), (ex2.statusCode), (string)(ex2.errorCode), (string)(ex2.requestId), (string)(ex2.errorMessage))));
							num4 = ex2.statusCode;
							break;
						}
						}
					}
					catch (Exception ex3)
					{
						switch (0)
						{
						default:
						{
							Exception ex4 = ex3;
							Log.LogError((string)(ZString.Format((string)("[Cos] 上传异常: {0}"), (Exception)(ex4))));
							num4 = -1;
							break;
						}
						}
					}
				}
				catch (Exception ex5)
				{
					switch (0)
					{
					}
					Exception ex6 = ex5;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex6));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num4));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UploadWithTmpKeyAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public string srcPath;

			public EnumZoneCosTmpKeyType type;

			public string cosStem;

			private int <attempt>5__2;

			private CosTmpKey <key>5__3;

			private string <objectKey>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				string text;
				try
				{
					int num2 = ((num == 0) ? 23 : 2);
					ETTask<CosTmpKey> eTTask2 = default;
					ETTask<int> eTTask = default;
					int num5 = default;
					object obj4 = default;
					int num6 = default;
					object obj3 = default;
					object obj2 = default;
					int num4 = default;
					while (true)
					{
						object obj;
						int num3;
						string text2;
						switch (num2)
						{
						case 23:
							eTTask2 = (ETTask<CosTmpKey>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_047d;
						case 21:
						{
							CosTmpKey cosTmpKey = ((ETTask<CosTmpKey>)(eTTask2)).GetResult();
							<key>5__3 = cosTmpKey;
							num2 = ((<key>5__3 == null) ? 8 : 14);
							continue;
						}
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<int>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							Log.LogError((string)(ZString.Format((string)("[Cos] 文件不存在: {0}"), (string)(srcPath))));
							text = null;
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CosTmpKey>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 20:
							Log.LogInfo((string)(ZString.Format((string)("[Cos] 上传成功: {0}/{1}"), (string)(<key>5__3.Bucket), (string)(<objectKey>5__4))));
							text = <objectKey>5__4;
							break;
						case 6:
							if (File.Exists(srcPath))
							{
								num2 = 18;
								continue;
							}
							goto IL_0265;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 19);
							continue;
						case 22:
							if (<attempt>5__2 < 2)
							{
								num2 = 9;
								continue;
							}
							goto IL_0259;
						case 10:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 3:
							num5 = ((ETTask<int>)(eTTask)).GetResult();
							num2 = ((!CosSDKModule.IsHttp2xx((num5))) ? 5 : 20);
							continue;
						case 0:
							Log.LogError((string)(ZString.Format((string)("[Cos] 非法文件名: {0}"), (string)(srcPath))));
							text = null;
							break;
						case 11:
						{
							Log.LogWarning((string)(ZString.Format((string)(obj4), (EnumZoneCosTmpKeyType)(num6), (string)(obj3))));
							<key>5__3 = null;
							<objectKey>5__4 = null;
							int num7 = <attempt>5__2;
							<attempt>5__2 = num7 + (1);
							goto IL_02a9;
						}
						case 17:
							obj = obj2;
							num3 = num4;
							text2 = "后重试";
							goto IL_0513;
						case 19:
							if (!string.IsNullOrEmpty(srcPath))
							{
								num2 = 6;
								continue;
							}
							goto IL_0265;
						case 9:
							eTTask2 = ((ETTask<CosTmpKey>)(CosTmpKeyService.GetAsync((EnumZoneCosTmpKeyType)((int)type), (((<attempt>5__2 > 0) ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<CosTmpKey>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_047d;
						case 15:
							eTTask = ((ETTask<int>)(CosSDKModule.PutObjectAsync((CosTmpKey)(<key>5__3), (string)(<objectKey>5__4), (string)(srcPath)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0137;
						case 13:
						{
							EnumZoneCosTmpKeyType enumZoneCosTmpKeyType = type;
							if (<attempt>5__2 != 0)
							{
								num4 = (int)enumZoneCosTmpKeyType;
								obj2 = "[Cos] type={0} 上传返回 403，强制换新临时密钥{1}";
								num2 = 12;
							}
							else
							{
								num4 = (int)enumZoneCosTmpKeyType;
								obj2 = "[Cos] type={0} 上传返回 403，强制换新临时密钥{1}";
								num2 = 17;
							}
							continue;
						}
						case 5:
							if (num5 == (403))
							{
								num2 = 13;
								continue;
							}
							goto IL_0259;
						case 18:
							<attempt>5__2 = 0;
							goto IL_02a9;
						case 8:
							Log.LogError((string)(ZString.Format((string)("[Cos] type={0} 获取临时密钥失败，放弃上传 {1}"), (EnumZoneCosTmpKeyType)((int)type), (string)(srcPath))));
							text = null;
							break;
						case 14:
							<objectKey>5__4 = CosTmpKeyService.BuildObjectKey((CosTmpKey)(<key>5__3), (string)(srcPath), (string)(cosStem));
							num2 = ((<objectKey>5__4 != null) ? 15 : 0);
							continue;
						case 12:
							obj = obj2;
							num3 = num4;
							text2 = "后仍失败";
							goto IL_0513;
						case 16:
							{
								Log.LogError((string)(ZString.Format((string)("[Cos] type={0} 上传失败: {1}"), (EnumZoneCosTmpKeyType)((int)type), (string)(srcPath))));
								text = null;
								break;
							}
							IL_0265:
							num2 = 7;
							continue;
							IL_047d:
							num2 = 21;
							continue;
							IL_0513:
							obj3 = text2;
							num6 = num3;
							obj4 = obj;
							num2 = 11;
							continue;
							IL_02a9:
							num2 = 22;
							continue;
							IL_0137:
							num2 = 3;
							continue;
							IL_0259:
							num2 = 16;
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
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((string)(text));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int HttpForbidden = 403;

		private const long SignDurationSeconds = 600L;

		public override string ModuleName => "CosXml";

		private static bool IsHttp2xx(int code)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return code < 300;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((code < ExprUtility.Multiply((-1222258517), (-646131112))) ? 1 : 0);
			}
		}

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
		}

		public override void Dispose()
		{
			((SDKModuleBase)(this)).Dispose();
		}

		public ETTask<string> UploadBattleLogAsync(string srcPath, string cosStem)
		{
			return ((CosSDKModule)(this)).UploadWithTmpKeyAsync((EnumZoneCosTmpKeyType)(1), (string)(srcPath), (string)(cosStem));
		}

		[AsyncStateMachine(typeof(<UploadWithTmpKeyAsync>d__8))]
		public unsafe ETTask<string> UploadWithTmpKeyAsync(EnumZoneCosTmpKeyType type, string srcPath, string cosStem)
		{
			<UploadWithTmpKeyAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			obj.type = type;
			obj.srcPath = srcPath;
			obj.cosStem = cosStem;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Start(ref *(CosSDKModule.<UploadWithTmpKeyAsync>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PutObjectAsync>d__9))]
		private unsafe static ETTask<int> PutObjectAsync(CosTmpKey key, string objectKey, string srcPath)
		{
			<PutObjectAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.key = key;
			obj.objectKey = objectKey;
			obj.srcPath = srcPath;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref *(CosSDKModule.<PutObjectAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string GetRequestId(Dictionary<string, List<string>> headers)
		{
			if (headers != null)
			{
				int num = 1;
				List<string> value = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (headers.TryGetValue("x-cos-request-id", out value) && value != null)
						{
							num = 2;
							continue;
						}
						break;
					case 0:
						return value[ExprUtility.Multiply((-1691519837), (0))];
					case 2:
						if (value.Count > 0)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			return string.Empty;
		}
	}
}
