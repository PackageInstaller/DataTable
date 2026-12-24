namespace Index
{
	public static class ResDownloadWsClient
	{
		[Serializable]
		private class TriggerResponse
		{
			public string cmd;

			public bool ok;

			public string error;

			public string file_name;

			public long file_size;
		}

		[Serializable]
		private class DownloadZipRequest
		{
			public string cmd;

			public string res_version;
		}

		private class WsMessage
		{
			public WebSocketMessageType messageType;

			public string text;

			public byte[] binary;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public string zipFilePath;

			public string dstDir;

			public int cancelFlag;

			public bool success;

			public string failReason;

			public bool finished;

			public Func<bool> <>9__1;

			internal void <UnzipDownloadedResourcesAsync>b__0()
			{
				try
				{
					UnzipToDirectory(zipFilePath, dstDir, () => Interlocked.CompareExchange(ref cancelFlag, 0, 0) == 1);
					success = true;
				}
				catch (Exception ex)
				{
					failReason = ex.Message;
				}
				finally
				{
					finished = true;
				}
			}

			internal bool <UnzipDownloadedResourcesAsync>b__1()
			{
				return Interlocked.CompareExchange(ref cancelFlag, 0, 0) == 1;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseWebSocketAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					if (num == 0 || webSocket != null)
					{
						try
						{
							TaskAwaiter awaiter;
							if (num == 0)
							{
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_009b;
							}
							if (webSocket.State == WebSocketState.Open || webSocket.State == WebSocketState.CloseReceived)
							{
								awaiter = webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "done", CancellationToken.None).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_009b;
							}
							goto end_IL_0017;
							IL_009b:
							awaiter.GetResult();
							end_IL_0017:;
						}
						catch (Exception ex)
						{
							Log.Info(ZString.Format("[ResDownloadWsClient] ws关闭异常: {0}", ex.Message));
						}
						finally
						{
							if (num < 0)
							{
								webSocket.Dispose();
								webSocket = null;
							}
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConnectWebSocketAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private void MoveNext()
			{
				int num = <>1__state;
				bool result = default;
				try
				{
					object obj;
					ETTask awaiter;
					int num2;
					switch (num)
					{
					default:
						if (webSocket == null || webSocket.State != WebSocketState.Open)
						{
							awaiter = CloseWebSocketAsync().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0086;
						}
						result = true;
						goto end_IL_0007;
					case 0:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0086;
					case 1:
						try
						{
							TaskAwaiter awaiter2;
							if (num != 1)
							{
								awaiter2 = webSocket.ConnectAsync(new Uri(wsUrl), CancellationToken.None).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__2 = awaiter2;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							else
							{
								awaiter2 = <>u__2;
								<>u__2 = default;
								num = (<>1__state = -1);
							}
							awaiter2.GetResult();
							Log.Info(ZString.Format("[ResDownloadWsClient] ws已连接: {0}", wsUrl));
							result = webSocket.State == WebSocketState.Open;
						}
						catch (Exception ex)
						{
							obj = ex;
							num2 = 1;
							goto IL_013c;
						}
						goto end_IL_0007;
					case 2:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						IL_0086:
						awaiter.GetResult();
						webSocket = new ClientWebSocket();
						num2 = 0;
						goto case 1;
						IL_013c:
						if (num2 == 1)
						{
							Exception ex2 = (Exception)obj;
							Log.Info(ZString.Format("[ResDownloadWsClient] ws连接失败: {0}, url={1}", ex2.Message, wsUrl));
							awaiter = CloseWebSocketAsync().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 2);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							break;
						}
						goto end_IL_0007;
					}
					awaiter.GetResult();
					result = false;
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DownloadResources>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			private bool <beginReceived>5__2;

			private bool <endReceived>5__3;

			private string <fullPath>5__4;

			private FileStream <writer>5__5;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				string result;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_00c2;
						}
						Directory.CreateDirectory(localSavePath);
						awaiter = SendWsTextAsync(JsonUtility.ToJson(new DownloadZipRequest
						{
							cmd = "download_exclude_zip",
							res_version = version
						})).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					if (awaiter.GetResult())
					{
						<beginReceived>5__2 = false;
						<endReceived>5__3 = false;
						<fullPath>5__4 = string.Empty;
						<writer>5__5 = null;
						goto IL_00c2;
					}
					result = string.Empty;
					goto end_IL_0007;
					IL_00c2:
					try
					{
						if (num != 1)
						{
							goto IL_029f;
						}
						ETTask<WsMessage> awaiter2 = (ETTask<WsMessage>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0121;
						IL_0121:
						WsMessage result2 = awaiter2.GetResult();
						if (result2 == null)
						{
							Log.Info("[ResDownloadWsClient] 下载资源失败: ws连接中断");
							result = string.Empty;
						}
						else
						{
							if (result2.messageType == WebSocketMessageType.Binary)
							{
								if (<beginReceived>5__2 && <writer>5__5 != null && result2.binary != null && result2.binary.Length != 0)
								{
									<writer>5__5.Write(result2.binary, 0, result2.binary.Length);
								}
								goto IL_029f;
							}
							if (result2.messageType != WebSocketMessageType.Text || string.IsNullOrEmpty(result2.text))
							{
								goto IL_029f;
							}
							TriggerResponse triggerResponse = JsonUtility.FromJson<TriggerResponse>(result2.text);
							if (triggerResponse == null || string.IsNullOrEmpty(triggerResponse.cmd))
							{
								goto IL_029f;
							}
							if (triggerResponse.cmd == "download_exclude_zip_begin")
							{
								if (triggerResponse.ok)
								{
									string file_name = triggerResponse.file_name;
									<fullPath>5__4 = Path.Combine(localSavePath, file_name);
									<writer>5__5?.Dispose();
									<writer>5__5 = File.Create(<fullPath>5__4);
									<beginReceived>5__2 = true;
									goto IL_029f;
								}
								Log.Info(ZString.Format("[ResDownloadWsClient] 下载资源失败: {0}", triggerResponse.error));
								result = string.Empty;
							}
							else
							{
								if (!(triggerResponse.cmd == "download_exclude_zip_end"))
								{
									goto IL_029f;
								}
								<endReceived>5__3 = triggerResponse.ok;
								if (<endReceived>5__3)
								{
									goto IL_029f;
								}
								Log.Info(ZString.Format("[ResDownloadWsClient] 下载资源失败: {0}", triggerResponse.error));
								result = string.Empty;
							}
						}
						goto end_IL_0007;
						IL_029f:
						if (!<endReceived>5__3)
						{
							awaiter2 = ReceiveNextMessageAsync().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (<>1__state = 1);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0121;
						}
					}
					finally
					{
						if (num < 0)
						{
							<writer>5__5?.Dispose();
						}
					}
					if (string.IsNullOrEmpty(<fullPath>5__4) || !File.Exists(<fullPath>5__4))
					{
						Log.Info("[ResDownloadWsClient] 下载资源失败: 未生成zip文件");
						result = string.Empty;
					}
					else
					{
						result = <fullPath>5__4;
					}
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<fullPath>5__4 = null;
					<writer>5__5 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<fullPath>5__4 = null;
				<writer>5__5 = null;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ProcessResources>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private object <>7__wrap1;

			private int <>7__wrap2;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask<bool> awaiter2;
					ETTask awaiter;
					switch (num)
					{
					default:
						Ready();
						Log.Info("[ResDownloadWsClient] ConnectWebSocketAsync");
						awaiter2 = ConnectWebSocketAsync().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_007e;
					case 0:
						awaiter2 = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_007e;
					case 1:
					case 2:
						try
						{
							ETTask<string> awaiter3;
							if (num != 1)
							{
								if (num == 2)
								{
									awaiter3 = (ETTask<string>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0177;
								}
								awaiter3 = DownloadResources().GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (<>1__state = 1);
									<>u__1 = awaiter3;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
							}
							else
							{
								awaiter3 = (ETTask<string>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
							}
							string result = awaiter3.GetResult();
							if (!string.IsNullOrEmpty(result))
							{
								Log.Info("[ResDownloadWsClient] Unzip!");
								awaiter3 = UnzipDownloadedResourcesAsync(result).GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (<>1__state = 2);
									<>u__1 = awaiter3;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
								goto IL_0177;
							}
							goto IL_018f;
							IL_0177:
							string result2 = awaiter3.GetResult();
							if (!string.IsNullOrEmpty(result2))
							{
								CopySupplementResources(result2);
							}
							goto IL_018f;
							IL_018f:
							Log.Info("[ResDownloadWsClient] DownloadResources finish!");
						}
						catch (object obj)
						{
							<>7__wrap1 = obj;
						}
						awaiter = CloseWebSocketAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						break;
					case 3:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						IL_007e:
						if (awaiter2.GetResult())
						{
							Log.Info("[ResDownloadWsClient] ConnectWebSocketAsync finish!");
							<>7__wrap1 = null;
							<>7__wrap2 = 0;
							goto case 1;
						}
						Log.Info("[ResDownloadWsClient] Connect failed!");
						goto end_IL_0007;
					}
					awaiter.GetResult();
					object obj2 = <>7__wrap1;
					if (obj2 != null)
					{
						ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
					}
					<>7__wrap1 = null;
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReceiveNextMessageAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<WsMessage> <>t__builder;

			private byte[] <buffer>5__2;

			private List<byte> <allBytes>5__3;

			private TaskAwaiter<WebSocketReceiveResult> <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				WsMessage result;
				try
				{
					if (num == 0)
					{
						goto IL_0046;
					}
					if (webSocket != null && webSocket.State == WebSocketState.Open)
					{
						<buffer>5__2 = new byte[8192];
						<allBytes>5__3 = new List<byte>(8192);
						goto IL_0046;
					}
					result = null;
					goto end_IL_0007;
					IL_0046:
					try
					{
						if (num != 0)
						{
							goto IL_0049;
						}
						TaskAwaiter<WebSocketReceiveResult> awaiter = <>u__1;
						<>u__1 = default;
						num = (<>1__state = -1);
						goto IL_00b1;
						IL_00b1:
						WebSocketReceiveResult result2 = awaiter.GetResult();
						if (result2.MessageType == WebSocketMessageType.Close)
						{
							result = null;
						}
						else
						{
							if (result2.Count > 0)
							{
								for (int i = 0; i < result2.Count; i++)
								{
									<allBytes>5__3.Add(<buffer>5__2[i]);
								}
							}
							if (!result2.EndOfMessage)
							{
								goto IL_0049;
							}
							result = new WsMessage
							{
								messageType = result2.MessageType,
								binary = <allBytes>5__3.ToArray(),
								text = ((result2.MessageType == WebSocketMessageType.Text) ? Encoding.UTF8.GetString(<allBytes>5__3.ToArray()) : null)
							};
						}
						goto end_IL_0046;
						IL_0049:
						awaiter = webSocket.ReceiveAsync(new ArraySegment<byte>(<buffer>5__2), CancellationToken.None).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b1;
						end_IL_0046:;
					}
					catch (Exception ex)
					{
						Log.Info(ZString.Format("[ResDownloadWsClient] ws接收失败: {0}", ex.Message));
						result = null;
					}
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<buffer>5__2 = null;
					<allBytes>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<buffer>5__2 = null;
				<allBytes>5__3 = null;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendWsTextAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string text;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				bool result;
				try
				{
					if (num != 0 && (webSocket == null || webSocket.State != WebSocketState.Open))
					{
						Log.Info("[ResDownloadWsClient] ws发送失败: 未连接");
						result = false;
					}
					else
					{
						try
						{
							TaskAwaiter awaiter;
							if (num != 0)
							{
								byte[] bytes = Encoding.UTF8.GetBytes(text);
								awaiter = webSocket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							else
							{
								awaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
							}
							awaiter.GetResult();
							result = true;
						}
						catch (Exception ex)
						{
							Log.Info(ZString.Format("[ResDownloadWsClient] ws发送失败: {0}", ex.Message));
							result = false;
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryCreateAfterPatchAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0095;
					}
					version = VersionManager.AppVersion;
					localSavePath = Path.Combine(Application.persistentDataPath, "exclude_temp", version);
					bool flag = IsNeedDownloadExcludeRes();
					Log.Info(ZString.Format("[ResDownloadWsClient] 需要补下资源: {0}", flag));
					if (flag)
					{
						awaiter = ProcessResources().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0095;
					}
					goto end_IL_0007;
					IL_0095:
					awaiter.GetResult();
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UnzipDownloadedResourcesAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public string zipFilePath;

			private <>c__DisplayClass15_0 <>8__1;

			private float <startTime>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				string result;
				try
				{
					if (num != 0)
					{
						<>8__1 = new <>c__DisplayClass15_0();
						<>8__1.zipFilePath = zipFilePath;
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(<>8__1.zipFilePath);
						string directoryName = Path.GetDirectoryName(<>8__1.zipFilePath);
						<>8__1.dstDir = Path.Combine(directoryName, fileNameWithoutExtension);
						<>8__1.finished = false;
						<>8__1.success = false;
						<>8__1.failReason = string.Empty;
						<>8__1.cancelFlag = 0;
						Thread thread = new Thread(() =>
						{
							try
							{
								UnzipToDirectory(<>8__1.zipFilePath, <>8__1.dstDir, () => Interlocked.CompareExchange(ref <>8__1.cancelFlag, 0, 0) == 1);
								<>8__1.success = true;
							}
							catch (Exception ex)
							{
								<>8__1.failReason = ex.Message;
							}
							finally
							{
								<>8__1.finished = true;
							}
						});
						thread.IsBackground = true;
						thread.Start();
						<startTime>5__2 = Time.realtimeSinceStartup;
						goto IL_017b;
					}
					ETTask awaiter = (ETTask)<>u__1;
					<>u__1 = null;
					num = (<>1__state = -1);
					goto IL_0174;
					IL_0174:
					awaiter.GetResult();
					goto IL_017b;
					IL_017b:
					if (!<>8__1.finished)
					{
						if (!(Time.realtimeSinceStartup - <startTime>5__2 > 120f))
						{
							awaiter = ET.Singleton<TimerComponent>.Instance.WaitAsync(16L).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0174;
						}
						Interlocked.Exchange(ref <>8__1.cancelFlag, 1);
						Log.Info(ZString.Format("[ResDownloadWsClient] 解压超时，zip={0}, dst={1}", <>8__1.zipFilePath, <>8__1.dstDir));
						result = null;
					}
					else if (!<>8__1.success)
					{
						Log.Info(ZString.Format("[ResDownloadWsClient] 解压失败: {0}", <>8__1.failReason));
						result = null;
					}
					else
					{
						result = <>8__1.dstDir;
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>8__1 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>8__1 = null;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string SERVER_IP = "21.91.218.52";

		private const int SERVER_PORT = 8084;

		private const string LOCAL_SAVE_FOLDER = "exclude_temp";

		private const string DOWNLOAD_RES_PROTO_NAME = "download_exclude_zip";

		private const float UNZIP_TIMEOUT_SECONDS = 120f;

		private static string localSavePath;

		private static string wsUrl;

		private static string version;

		private static ClientWebSocket webSocket;

		[AsyncStateMachine(typeof(<TryCreateAfterPatchAsync>d__9))]
		public static ETTask TryCreateAfterPatchAsync()
		{
			if (WrappersManagerImpl.IsPatched(126))
			{
				return WrappersManagerImpl.GetPatch(126).__Gen_Wrap_30();
			}
			<TryCreateAfterPatchAsync>d__9 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static bool IsNeedDownloadExcludeRes()
		{
			if (WrappersManagerImpl.IsPatched(128))
			{
				return WrappersManagerImpl.GetPatch(128).__Gen_Wrap_3();
			}
			if (GameOptions.EnableDebug && !GameOptions.EnableAutoConnectHotupdateDebugServer && !Directory.Exists(localSavePath))
			{
				return true;
			}
			return false;
		}

		[AsyncStateMachine(typeof(<ProcessResources>d__11))]
		private static ETTask ProcessResources()
		{
			if (WrappersManagerImpl.IsPatched(129))
			{
				return WrappersManagerImpl.GetPatch(129).__Gen_Wrap_30();
			}
			<ProcessResources>d__11 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static void Ready()
		{
			if (WrappersManagerImpl.IsPatched(131))
			{
				WrappersManagerImpl.GetPatch(131).__Gen_Wrap_1();
				return;
			}
			wsUrl = ZString.Concat("ws://", "21.91.218.52", ":", 8084);
			string path = Path.Combine(Application.persistentDataPath, "exclude_temp");
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}

		[AsyncStateMachine(typeof(<ConnectWebSocketAsync>d__13))]
		private static ETTask<bool> ConnectWebSocketAsync()
		{
			if (WrappersManagerImpl.IsPatched(132))
			{
				return WrappersManagerImpl.GetPatch(132).__Gen_Wrap_31();
			}
			<ConnectWebSocketAsync>d__13 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<DownloadResources>d__14))]
		private static ETTask<string> DownloadResources()
		{
			if (WrappersManagerImpl.IsPatched(138))
			{
				return WrappersManagerImpl.GetPatch(138).__Gen_Wrap_34();
			}
			<DownloadResources>d__14 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<UnzipDownloadedResourcesAsync>d__15))]
		private static ETTask<string> UnzipDownloadedResourcesAsync(string zipFilePath)
		{
			if (WrappersManagerImpl.IsPatched(147))
			{
				return WrappersManagerImpl.GetPatch(147).__Gen_Wrap_36(zipFilePath);
			}
			<UnzipDownloadedResourcesAsync>d__15 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			stateMachine.zipFilePath = zipFilePath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static void UnzipToDirectory(string zipFilePath, string dstDir, Func<bool> shouldCancel)
		{
			if (WrappersManagerImpl.IsPatched(152))
			{
				WrappersManagerImpl.GetPatch(152).__Gen_Wrap_35(zipFilePath, dstDir, shouldCancel);
				return;
			}
			using FileStream stream = File.Open(zipFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				if (shouldCancel != null && shouldCancel())
				{
					throw new TimeoutException("Unzip timeout");
				}
				string fullName = entry.FullName;
				if (string.IsNullOrEmpty(fullName))
				{
					continue;
				}
				string path = Path.Combine(dstDir, fullName);
				if (entry.FullName.EndsWith("/", StringComparison.Ordinal) || entry.FullName.EndsWith("\\", StringComparison.Ordinal))
				{
					Directory.CreateDirectory(path);
					continue;
				}
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				using FileStream fileStream = File.Create(path);
				using Stream stream2 = entry.Open();
				byte[] array = new byte[8192];
				int count;
				while ((count = stream2.Read(array, 0, array.Length)) > 0)
				{
					if (shouldCancel != null && shouldCancel())
					{
						throw new TimeoutException("Unzip timeout");
					}
					fileStream.Write(array, 0, count);
				}
			}
		}

		private static void CopySupplementResources(string unzipPath)
		{
			if (WrappersManagerImpl.IsPatched(154))
			{
				WrappersManagerImpl.GetPatch(154).__Gen_Wrap_0(unzipPath);
				return;
			}
			string hotUpdateDllPath = ClientBridge.GetHotUpdateDllPath();
			if (!Directory.Exists(hotUpdateDllPath))
			{
				Directory.CreateDirectory(hotUpdateDllPath);
			}
			string path = Path.Combine(Application.persistentDataPath, "ResUpdate", ClientBridge.platformDir);
			string[] directories = Directory.GetDirectories(unzipPath);
			foreach (string text in directories)
			{
				if (!Directory.Exists(text))
				{
					Log.Info(ZString.Format("[ResDownloadWsClient] 补充资源目录不存在: {0}", text));
					continue;
				}
				string[] files = Directory.GetFiles(text, "*", SearchOption.AllDirectories);
				foreach (string text2 in files)
				{
					if (text2.EndsWith(".dll.bytes", StringComparison.OrdinalIgnoreCase))
					{
						string fileName = Path.GetFileName(text2);
						string text3 = Path.Combine(hotUpdateDllPath, fileName);
						File.Copy(text2, text3, overwrite: true);
						Log.Info(ZString.Format("[ResDownloadWsClient] dll.bytes复制成功: {0} -> {1}", text2, text3));
					}
					else if (text2.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
					{
						string path2 = text2.Substring(text.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
						string text4 = Path.Combine(path, path2);
						Directory.CreateDirectory(Path.GetDirectoryName(text4));
						File.Copy(text2, text4, overwrite: true);
						Log.Info(ZString.Format("[ResDownloadWsClient] bundle复制成功: {0} -> {1}", text2, text4));
					}
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseWebSocketAsync>d__18))]
		private static ETTask CloseWebSocketAsync()
		{
			if (WrappersManagerImpl.IsPatched(134))
			{
				return WrappersManagerImpl.GetPatch(134).__Gen_Wrap_30();
			}
			<CloseWebSocketAsync>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<SendWsTextAsync>d__19))]
		private static ETTask<bool> SendWsTextAsync(string text)
		{
			if (WrappersManagerImpl.IsPatched(140))
			{
				return WrappersManagerImpl.GetPatch(140).__Gen_Wrap_32(text);
			}
			<SendWsTextAsync>d__19 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.text = text;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<ReceiveNextMessageAsync>d__20))]
		private static ETTask<WsMessage> ReceiveNextMessageAsync()
		{
			if (WrappersManagerImpl.IsPatched(143))
			{
				return WrappersManagerImpl.GetPatch(143).__Gen_Wrap_33();
			}
			<ReceiveNextMessageAsync>d__20 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<WsMessage>.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
