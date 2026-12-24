namespace YIUIBind
{
	public static class UIEventBaseHelper
	{
		public static UIEventBase CreatorUIEventBase(string name, List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1093))
			{
				return WrappersManagerImpl.GetPatch(1093).__Gen_Wrap_251(name, paramList);
			}
			UIEventBase uIEventBase = null;
			switch (paramList.Count)
			{
			case 0:
				uIEventBase = CreatorUIEventP0();
				break;
			case 1:
				uIEventBase = CreatorUIEventP1(paramList);
				break;
			case 2:
				uIEventBase = CreatorUIEventP2(paramList);
				break;
			case 3:
				uIEventBase = CreatorUIEventP3(paramList);
				break;
			case 4:
				uIEventBase = CreatorUIEventP4(paramList);
				break;
			case 5:
				uIEventBase = CreatorUIEventP5(paramList);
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

		private static UIEventBase CreatorUIEventP0()
		{
			if (WrappersManagerImpl.IsPatched(1094))
			{
				return WrappersManagerImpl.GetPatch(1094).__Gen_Wrap_259();
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UIEventP0));
		}

		private static UIEventBase CreatorUIEventP1(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1095))
			{
				return WrappersManagerImpl.GetPatch(1095).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UIEventP1<>).MakeGenericType(paramList[0].GetParamType()));
		}

		private static UIEventBase CreatorUIEventP2(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1096))
			{
				return WrappersManagerImpl.GetPatch(1096).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UIEventP2<, >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType()));
		}

		private static UIEventBase CreatorUIEventP3(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1097))
			{
				return WrappersManagerImpl.GetPatch(1097).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UIEventP3<, , >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType(), paramList[2].GetParamType()));
		}

		private static UIEventBase CreatorUIEventP4(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1098))
			{
				return WrappersManagerImpl.GetPatch(1098).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UIEventP4<, , , >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType(), paramList[2].GetParamType(), paramList[3].GetParamType()));
		}

		private static UIEventBase CreatorUIEventP5(List<EUIEventParamType> paramList)
		{
			if (WrappersManagerImpl.IsPatched(1099))
			{
				return WrappersManagerImpl.GetPatch(1099).__Gen_Wrap_260(paramList);
			}
			return (UIEventBase)Activator.CreateInstance(typeof(UIEventP5<, , , , >).MakeGenericType(paramList[0].GetParamType(), paramList[1].GetParamType(), paramList[2].GetParamType(), paramList[3].GetParamType(), paramList[4].GetParamType()));
		}

		public static void Invoke(this UIEventBase self)
		{
			if (WrappersManagerImpl.IsPatched(1102))
			{
				WrappersManagerImpl.GetPatch(1102).__Gen_Wrap_11(self);
			}
			else if (self is IUIEventInvoke iUIEventInvoke)
			{
				iUIEventInvoke.Invoke();
			}
			else
			{
				YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			}
		}

		public static void Invoke<P1>(this UIEventBase self, P1 p1)
		{
			if (self is IUIEventInvoke<P1> iUIEventInvoke)
			{
				iUIEventInvoke.Invoke(p1);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static void Invoke<P1, P2>(this UIEventBase self, P1 p1, P2 p2)
		{
			if (self is IUIEventInvoke<P1, P2> iUIEventInvoke)
			{
				iUIEventInvoke.Invoke(p1, p2);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static void Invoke<P1, P2, P3>(this UIEventBase self, P1 p1, P2 p2, P3 p3)
		{
			if (self is IUIEventInvoke<P1, P2, P3> iUIEventInvoke)
			{
				iUIEventInvoke.Invoke(p1, p2, p3);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static void Invoke<P1, P2, P3, P4>(this UIEventBase self, P1 p1, P2 p2, P3 p3, P4 p4)
		{
			if (self is IUIEventInvoke<P1, P2, P3, P4> iUIEventInvoke)
			{
				iUIEventInvoke.Invoke(p1, p2, p3, p4);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static void Invoke<P1, P2, P3, P4, P5>(this UIEventBase self, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			if (self is IUIEventInvoke<P1, P2, P3, P4, P5> iUIEventInvoke)
			{
				iUIEventInvoke.Invoke(p1, p2, p3, p4, p5);
				return;
			}
			YIUIFramework.Logger.LogError("调用 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " " + typeof(P5).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
		}

		public static UIEventHandleP0 AddEvent(this UIEventBase self, UIEventDelegate callback)
		{
			if (WrappersManagerImpl.IsPatched(1104))
			{
				return WrappersManagerImpl.GetPatch(1104).__Gen_Wrap_255(self, callback);
			}
			if (self is UIEventP0 uIEventP)
			{
				return uIEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UIEventHandleP1<P1> AddEvent<P1>(this UIEventBase self, UIEventDelegate<P1> callback)
		{
			if (self is UIEventP1<P1> uIEventP)
			{
				return uIEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UIEventHandleP2<P1, P2> AddEvent<P1, P2>(this UIEventBase self, UIEventDelegate<P1, P2> callback)
		{
			if (self is UIEventP2<P1, P2> uIEventP)
			{
				return uIEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UIEventHandleP3<P1, P2, P3> AddEvent<P1, P2, P3>(this UIEventBase self, UIEventDelegate<P1, P2, P3> callback)
		{
			if (self is UIEventP3<P1, P2, P3> uIEventP)
			{
				return uIEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UIEventHandleP4<P1, P2, P3, P4> AddEvent<P1, P2, P3, P4>(this UIEventBase self, UIEventDelegate<P1, P2, P3, P4> callback)
		{
			if (self is UIEventP4<P1, P2, P3, P4> uIEventP)
			{
				return uIEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static UIEventHandleP5<P1, P2, P3, P4, P5> AddEvent<P1, P2, P3, P4, P5>(this UIEventBase self, UIEventDelegate<P1, P2, P3, P4, P5> callback)
		{
			if (self is UIEventP5<P1, P2, P3, P4, P5> uIEventP)
			{
				return uIEventP.Add(callback);
			}
			YIUIFramework.Logger.LogError("添加 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " " + typeof(P5).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return null;
		}

		public static bool RemoveEvent(this UIEventBase self, UIEventHandleP0 handle)
		{
			if (WrappersManagerImpl.IsPatched(1105))
			{
				return WrappersManagerImpl.GetPatch(1105).__Gen_Wrap_226(self, handle);
			}
			if (self is UIEventP0 uIEventP)
			{
				return uIEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveEvent<P1>(this UIEventBase self, UIEventHandleP1<P1> handle)
		{
			if (self is UIEventP1<P1> uIEventP)
			{
				return uIEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveEvent<P1, P2>(this UIEventBase self, UIEventHandleP2<P1, P2> handle)
		{
			if (self is UIEventP2<P1, P2> uIEventP)
			{
				return uIEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveEvent<P1, P2, P3>(this UIEventBase self, UIEventHandleP3<P1, P2, P3> handle)
		{
			if (self is UIEventP3<P1, P2, P3> uIEventP)
			{
				return uIEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveEvent<P1, P2, P3, P4>(this UIEventBase self, UIEventHandleP4<P1, P2, P3, P4> handle)
		{
			if (self is UIEventP4<P1, P2, P3, P4> uIEventP)
			{
				return uIEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		public static bool RemoveEvent<P1, P2, P3, P4, P5>(this UIEventBase self, UIEventHandleP5<P1, P2, P3, P4, P5> handle)
		{
			if (self is UIEventP5<P1, P2, P3, P4, P5> uIEventP)
			{
				return uIEventP.Remove(handle);
			}
			YIUIFramework.Logger.LogError("移除 当前事件 " + self.EventName + " 参数不一致 -- 当前使用参数: " + typeof(P1).Name + " " + typeof(P2).Name + " " + typeof(P3).Name + " " + typeof(P4).Name + " " + typeof(P5).Name + " 请使用: " + self.AllEventParamType.GetAllParamTypeTips());
			return false;
		}

		[IDTag(1)]
		public static bool ParamEquals(this UIEventBase self, List<EUIEventParamType> targetParamList)
		{
			if (WrappersManagerImpl.IsPatched(1106))
			{
				return WrappersManagerImpl.GetPatch(1106).__Gen_Wrap_226(self, targetParamList);
			}
			return self.AllEventParamType.ParamEquals(targetParamList);
		}

		[IDTag(0)]
		public static bool ParamEquals(this List<EUIEventParamType> self, List<EUIEventParamType> target)
		{
			if (WrappersManagerImpl.IsPatched(1107))
			{
				return WrappersManagerImpl.GetPatch(1107).__Gen_Wrap_226(self, target);
			}
			if (self == null || target == null)
			{
				return false;
			}
			if (self.Count == 0 && target.Count == 0)
			{
				return true;
			}
			if (self.Count != target.Count)
			{
				return false;
			}
			for (int i = 0; i < self.Count; i++)
			{
				EUIEventParamType eUIEventParamType = self[i];
				EUIEventParamType eUIEventParamType2 = target[i];
				if (eUIEventParamType != eUIEventParamType2)
				{
					return false;
				}
			}
			return true;
		}

		public static List<string> GetAllParamTypeToListString(this List<EUIEventParamType> self)
		{
			if (WrappersManagerImpl.IsPatched(1108))
			{
				return WrappersManagerImpl.GetPatch(1108).__Gen_Wrap_261(self);
			}
			List<string> list = new List<string>();
			foreach (EUIEventParamType item in self)
			{
				list.Add(item.ToString());
			}
			return list;
		}

		public static string GetAllParamTypeToString(this List<EUIEventParamType> self)
		{
			if (WrappersManagerImpl.IsPatched(1109))
			{
				return WrappersManagerImpl.GetPatch(1109).__Gen_Wrap_229(self);
			}
			string text = "";
			foreach (EUIEventParamType item in self)
			{
				text += $" {item}";
			}
			return text;
		}

		public static string GetAllParamTypeTips(this List<EUIEventParamType> self)
		{
			if (WrappersManagerImpl.IsPatched(1103))
			{
				return WrappersManagerImpl.GetPatch(1103).__Gen_Wrap_229(self);
			}
			if (self == null)
			{
				return "";
			}
			string text = $"参数个数:{self.Count}";
			foreach (EUIEventParamType item in self)
			{
				text += $" , {item}";
			}
			return text;
		}
	}
}
