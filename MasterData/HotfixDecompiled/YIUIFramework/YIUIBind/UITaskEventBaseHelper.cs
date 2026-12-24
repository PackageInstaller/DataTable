namespace YIUIBind
{
	public static class UITaskEventBaseHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InvokeAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIEventBase self;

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
						goto IL_006c;
					}
					if (self is IUITaskEventInvoke iUITaskEventInvoke)
					{
						awaiter = iUITaskEventInvoke.Invoke().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_006c;
					}
					YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
					goto end_IL_0007;
					IL_006c:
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

		public static UIEventBase CreatorUITaskEventBase(string name, List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1130))
			{
				return WrappersManagerImpl.GetPatch(1130).__Gen_Wrap_251(name, paramList);
			}
			UIEventBase uIEventBase = null;
			switch (paramList.Count)
			{
			case 0:
				uIEventBase = CreatorUITaskEventP0();
				break;
			case 1:
				uIEventBase = CreatorUITaskEventP1(paramList);
				break;
			case 2:
				uIEventBase = CreatorUITaskEventP2(paramList);
				break;
			case 3:
				uIEventBase = CreatorUITaskEventP3(paramList);
				break;
			case 4:
				uIEventBase = CreatorUITaskEventP4(paramList);
				break;
			case 5:
				uIEventBase = CreatorUITaskEventP5(paramList);
				break;
			default:
				YIUIFramework.Logger.LogError($"最高支持5个参数 如果还想支持就自己扩展 {paramList.Count}");
				break;
			}
			if (uIEventBase == null)
			{
				YIUIFramework.Logger.LogError(name + " 动态创建泛型事件 失败 请检查原因");
				return null;
			}
			uIEventBase.SetName(name);
			uIEventBase.RefreshAllEventParamType(paramList);
			return uIEventBase;
		}

		private static UIEventBase CreatorUITaskEventP0()
		{
			if (WrappersManagerImpl.IsPatched(1131))
			{
				return WrappersManagerImpl.GetPatch(1131).__Gen_Wrap_259();
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UITaskEventP0));
		}

		private static UIEventBase CreatorUITaskEventP1(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1132))
			{
				return WrappersManagerImpl.GetPatch(1132).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UITaskEventP1<>).MakeGenericType(paramList[0].GetParamType()));
		}

		private static UIEventBase CreatorUITaskEventP2(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1133))
			{
				return WrappersManagerImpl.GetPatch(1133).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UITaskEventP2<, >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType()));
		}

		private static UIEventBase CreatorUITaskEventP3(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1134))
			{
				return WrappersManagerImpl.GetPatch(1134).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UITaskEventP3<, , >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType(), paramList[2].GetParamType()));
		}

		private static UIEventBase CreatorUITaskEventP4(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1135))
			{
				return WrappersManagerImpl.GetPatch(1135).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UITaskEventP4<, , , >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType(), paramList[2].GetParamType(), paramList[3].GetParamType()));
		}

		private static UIEventBase CreatorUITaskEventP5(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1136))
			{
				return WrappersManagerImpl.GetPatch(1136).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UITaskEventP5<, , , , >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType(), paramList[2].GetParamType(), paramList[3].GetParamType(), paramList[4].GetParamType()));
		}

		[AsyncStateMachine(typeof(<InvokeAsync>d__7))]
		public static ETTask InvokeAsync(this UIEventBase self)
		{
			if (WrappersManagerImpl.IsPatched(1137))
			{
				return WrappersManagerImpl.GetPatch(1137).__Gen_Wrap_265(self);
			}
			<InvokeAsync>d__7 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.self = self;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static async ETTask InvokeAsync<P1>(this UIEventBase self, P1 p1)
		{
			if (self is IUITaskEventInvoke<P1> iUITaskEventInvoke)
			{
				await iUITaskEventInvoke.Invoke(p1);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static async ETTask InvokeAsync<P1, P2>(this UIEventBase self, P1 p1, P2 p2)
		{
			if (self is IUITaskEventInvoke<P1, P2> iUITaskEventInvoke)
			{
				await iUITaskEventInvoke.Invoke(p1, p2);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static async ETTask InvokeAsync<P1, P2, P3>(this UIEventBase self, P1 p1, P2 p2, P3 p3)
		{
			if (self is IUITaskEventInvoke<P1, P2, P3> iUITaskEventInvoke)
			{
				await iUITaskEventInvoke.Invoke(p1, p2, p3);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static async ETTask InvokeAsync<P1, P2, P3, P4>(this UIEventBase self, P1 p1, P2 p2, P3 p3, P4 p4)
		{
			if (self is IUITaskEventInvoke<P1, P2, P3, P4> iUITaskEventInvoke)
			{
				await iUITaskEventInvoke.Invoke(p1, p2, p3, p4);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static async ETTask InvokeAsync<P1, P2, P3, P4, P5>(this UIEventBase self, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			if (self is IUITaskEventInvoke<P1, P2, P3, P4, P5> iUITaskEventInvoke)
			{
				await iUITaskEventInvoke.Invoke(p1, p2, p3, p4, p5);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " " + typeof(P5).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static UITaskEventHandleP0 AddTaskEvent(this UIEventBase self, UITaskEventDelegate callback)
		{
			if (WrappersManagerImpl.IsPatched(1140))
			{
				return WrappersManagerImpl.GetPatch(1140).__Gen_Wrap_267(self, callback);
			}
			if (self is UITaskEventP0 uITaskEventP)
			{
				return uITaskEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UITaskEventHandleP1<P1> AddTaskEvent<P1>(this UIEventBase self, UITaskEventDelegate<P1> callback)
		{
			if (self is UITaskEventP1<P1> uITaskEventP)
			{
				return uITaskEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UITaskEventHandleP2<P1, P2> AddTaskEvent<P1, P2>(this UIEventBase self, UITaskEventDelegate<P1, P2> callback)
		{
			if (self is UITaskEventP2<P1, P2> uITaskEventP)
			{
				return uITaskEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UITaskEventHandleP3<P1, P2, P3> AddTaskEvent<P1, P2, P3>(this UIEventBase self, UITaskEventDelegate<P1, P2, P3> callback)
		{
			if (self is UITaskEventP3<P1, P2, P3> uITaskEventP)
			{
				return uITaskEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UITaskEventHandleP4<P1, P2, P3, P4> AddTaskEvent<P1, P2, P3, P4>(this UIEventBase self, UITaskEventDelegate<P1, P2, P3, P4> callback)
		{
			if (self is UITaskEventP4<P1, P2, P3, P4> uITaskEventP)
			{
				return uITaskEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UITaskEventHandleP5<P1, P2, P3, P4, P5> AddTaskEvent<P1, P2, P3, P4, P5>(this UIEventBase self, UITaskEventDelegate<P1, P2, P3, P4, P5> callback)
		{
			if (self is UITaskEventP5<P1, P2, P3, P4, P5> uITaskEventP)
			{
				return uITaskEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " " + typeof(P5).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static bool RemoveTaskEvent(this UIEventBase self, UITaskEventHandleP0 handle)
		{
			if (WrappersManagerImpl.IsPatched(1141))
			{
				return WrappersManagerImpl.GetPatch(1141).__Gen_Wrap_226(self, handle);
			}
			if (self is UITaskEventP0 uITaskEventP)
			{
				return uITaskEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveTaskEvent<P1>(this UIEventBase self, UITaskEventHandleP1<P1> handle)
		{
			if (self is UITaskEventP1<P1> uITaskEventP)
			{
				return uITaskEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveTaskEvent<P1, P2>(this UIEventBase self, UITaskEventHandleP2<P1, P2> handle)
		{
			if (self is UITaskEventP2<P1, P2> uITaskEventP)
			{
				return uITaskEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveTaskEvent<P1, P2, P3>(this UIEventBase self, UITaskEventHandleP3<P1, P2, P3> handle)
		{
			if (self is UITaskEventP3<P1, P2, P3> uITaskEventP)
			{
				return uITaskEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveTaskEvent<P1, P2, P3, P4>(this UIEventBase self, UITaskEventHandleP4<P1, P2, P3, P4> handle)
		{
			if (self is UITaskEventP4<P1, P2, P3, P4> uITaskEventP)
			{
				return uITaskEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveTaskEvent<P1, P2, P3, P4, P5>(this UIEventBase self, UITaskEventHandleP5<P1, P2, P3, P4, P5> handle)
		{
			if (self is UITaskEventP5<P1, P2, P3, P4, P5> uITaskEventP)
			{
				return uITaskEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " " + typeof(P5).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}
	}
}
