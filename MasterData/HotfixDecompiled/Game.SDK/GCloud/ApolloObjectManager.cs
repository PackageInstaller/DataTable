namespace GCloud
{
	internal sealed class ApolloObjectManager : MonoBehaviour
	{
		private Dictionary<ulong, ApolloObject> dictObjectCollection = new Dictionary<ulong, ApolloObject>();

		private static GameObject container;

		private static ApolloObjectManager instance;

		private static bool init;

		private List<ApolloObject> removedUpdatableList = new List<ApolloObject>();

		private List<ApolloObject> removedReflectibleList = new List<ApolloObject>();

		private List<ApolloObject> acceptUpdatedObjectList = new List<ApolloObject>();

		public static ApolloObjectManager Instance
		{
			get
			{
				if (!init)
				{
					init = true;
					if (container == null)
					{
						container = new GameObject("ApolloObjectManager");
						UnityEngine.Object.DontDestroyOnLoad(container);
					}
					instance = container.AddComponent(typeof(ApolloObjectManager)) as ApolloObjectManager;
				}
				return instance;
			}
		}

		private ApolloObjectManager()
		{
			gcloud_set_SendMessageCallback(onSendMessage);
			gcloud_set_SendStructCallback(onSendStruct);
			gcloud_set_SendResultCallback(onSendResult);
			gcloud_set_SendResultStructCallback(onSendResultStruct);
			gcloud_set_SendBufferCallback(onSendBuffer);
			gcloud_set_SendResultBufferCallback(onSendResultBuffer);
			gcloud_set_SendResultStructBufferCallback(onSendResultStructBuffer);
			gcloud_set_SendVoidMethodCallback(onSendVoidMethod);
			gcloud_set_SendVoidMethodParamCallback(onSendVoidMethodParam);
			gcloud_set_SendVoidMethodBufferCallback(onSendVoidMethodBuffer);
		}

		public void AddObject(ApolloObject obj)
		{
			if (obj != null && !dictObjectCollection.ContainsKey(obj.ObjectId))
			{
				dictObjectCollection.Add(obj.ObjectId, obj);
				gcloud_add_PlatformObject(obj.ObjectId, obj.GetType().FullName);
			}
		}

		public void RemoveObject(ApolloObject obj)
		{
			if (obj != null && dictObjectCollection.ContainsKey(obj.ObjectId))
			{
				dictObjectCollection.Remove(obj.ObjectId);
				gcloud_remove_PlatformObject(obj.ObjectId);
			}
		}

		public void ClearObjects()
		{
			foreach (ulong key in dictObjectCollection.Keys)
			{
				gcloud_remove_PlatformObject(dictObjectCollection[key].ObjectId);
			}
			dictObjectCollection.Clear();
		}

		[MonoPInvokeCallback(typeof(GCloudSendMessageDelegate))]
		private static void onSendMessage(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, [MarshalAs(UnmanagedType.LPStr)] string param)
		{
			if (!Instance.dictObjectCollection.ContainsKey(objectId))
			{
				return;
			}
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject != null && function != null)
			{
				MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[1] { typeof(string) }, null);
				if (method != null)
				{
					method.Invoke(apolloObject, new object[1] { param });
				}
			}
		}

		[MonoPInvokeCallback(typeof(GCloudSendResultDelegate))]
		private static void onSendResult(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, int result)
		{
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject != null && function != null)
			{
				MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[1] { typeof(int) }, null);
				if (method != null)
				{
					method.Invoke(apolloObject, new object[1] { result });
				}
			}
		}

		[MonoPInvokeCallback(typeof(GCloudSendResultStructDelegate))]
		private static void onSendResultStruct(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr resultBuffer, int resultLen)
		{
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject == null || function == null)
			{
				return;
			}
			MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[1] { typeof(Result) }, null);
			if (!(method != null))
			{
				return;
			}
			Result unknown = Result.Unknown;
			byte[] array = new byte[resultLen];
			if (resultBuffer != IntPtr.Zero && resultLen > 0)
			{
				Marshal.Copy(resultBuffer, array, 0, resultLen);
				if (!unknown.Decode(array))
				{
					return;
				}
			}
			method.Invoke(apolloObject, new object[1] { unknown });
		}

		[MonoPInvokeCallback(typeof(GCloudSendStructDelegate))]
		private static void onSendStruct(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr param)
		{
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject != null && function != null)
			{
				MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[1] { typeof(IntPtr) }, null);
				if (method != null)
				{
					method.Invoke(apolloObject, new object[1] { param });
				}
			}
		}

		[MonoPInvokeCallback(typeof(GCloudSendBufferDelegate))]
		private static void onSendBuffer(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr buffer, int len)
		{
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject != null && function != null)
			{
				MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[1] { typeof(byte[]) }, null);
				if (method != null)
				{
					byte[] array = new byte[len];
					Marshal.Copy(buffer, array, 0, len);
					method.Invoke(apolloObject, new object[1] { array });
				}
			}
		}

		[MonoPInvokeCallback(typeof(GCloudSendResultBufferDelegate))]
		private static void onSendResultBuffer(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, int result, IntPtr buffer, int len)
		{
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject == null || function == null)
			{
				return;
			}
			MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[2]
			{
				typeof(int),
				typeof(byte[])
			}, null);
			if (method != null)
			{
				byte[] array = new byte[len];
				if (buffer != IntPtr.Zero && len > 0)
				{
					Marshal.Copy(buffer, array, 0, len);
				}
				method.Invoke(apolloObject, new object[2] { result, array });
			}
		}

		[MonoPInvokeCallback(typeof(GCloudSendResultStructBufferDelegate))]
		private static void onSendResultStructBuffer(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr resultBuffer, int resultLen, IntPtr buffer, int len)
		{
			ApolloObject apolloObject = Instance.dictObjectCollection[objectId];
			if (apolloObject == null || function == null)
			{
				return;
			}
			MethodInfo method = apolloObject.GetType().GetMethod(function, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn, null, new Type[2]
			{
				typeof(Result),
				typeof(byte[])
			}, null);
			if (!(method != null))
			{
				return;
			}
			Result unknown = Result.Unknown;
			if (!(resultBuffer != IntPtr.Zero) || resultLen <= 0)
			{
				return;
			}
			byte[] array = new byte[resultLen];
			Marshal.Copy(resultBuffer, array, 0, resultLen);
			if (unknown.Decode(array))
			{
				byte[] array2 = new byte[len];
				if (buffer != IntPtr.Zero && len > 0)
				{
					Marshal.Copy(buffer, array2, 0, len);
				}
				method.Invoke(apolloObject, new object[2] { unknown, array2 });
			}
		}

		[MonoPInvokeCallback(typeof(GCloudSendVoidMethodDelegate))]
		private static void onSendVoidMethod(ulong objectId, int methodId)
		{
			Instance.dictObjectCollection[objectId]?.PerformVoidMethodWithId(methodId);
		}

		[MonoPInvokeCallback(typeof(GCloudSendVoidMethodParamDelegate))]
		private static void onSendVoidMethodParam(ulong objectId, int methodId, [MarshalAs(UnmanagedType.LPStr)] string param)
		{
			Instance.dictObjectCollection[objectId]?.PerformVoidMethodWithParam(methodId, param);
		}

		[MonoPInvokeCallback(typeof(GCloudSendVoidMethodBufferDelegate))]
		private static void onSendVoidMethodBuffer(ulong objectId, int methodId, IntPtr buff, int buffLen)
		{
			Instance.dictObjectCollection[objectId]?.PerformVoidMethodWithBuffer(methodId, buff, buffLen);
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_add_PlatformObject(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string objName);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_remove_PlatformObject(ulong objectId);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendMessageCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendMessageDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendStructCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendStructDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendResultCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendResultDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendResultStructCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendResultStructDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendBufferCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendBufferDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendResultBufferCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendResultBufferDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendResultStructBufferCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendResultStructBufferDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendVoidMethodCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendVoidMethodDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendVoidMethodParamCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendVoidMethodParamDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_SendVoidMethodBufferCallback([MarshalAs(UnmanagedType.FunctionPtr)] GCloudSendVoidMethodBufferDelegate callback);

		private void Awake()
		{
		}

		public void Update()
		{
			for (int i = 0; i < acceptUpdatedObjectList.Count; i++)
			{
				ApolloObject apolloObject = acceptUpdatedObjectList[i];
				if (apolloObject.Removable)
				{
					removedUpdatableList.Add(apolloObject);
				}
				else
				{
					apolloObject.Update();
				}
			}
			for (int j = 0; j < removedUpdatableList.Count; j++)
			{
				ApolloObject apolloObject2 = removedUpdatableList[j];
				if (apolloObject2 != null)
				{
					RemoveAcceptUpdatedObject(apolloObject2);
				}
			}
			removedUpdatableList.Clear();
			Dictionary<ulong, ApolloObject>.Enumerator enumerator = dictObjectCollection.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ApolloObject value = enumerator.Current.Value;
				if (value != null && value.Removable)
				{
					removedReflectibleList.Add(value);
				}
			}
			for (int k = 0; k < removedReflectibleList.Count; k++)
			{
				ApolloObject apolloObject3 = removedReflectibleList[k];
				if (apolloObject3 != null)
				{
					RemoveObject(apolloObject3);
				}
			}
			removedReflectibleList.Clear();
		}

		public void AddAcceptUpdatedObject(ApolloObject obj)
		{
			if (obj != null && !acceptUpdatedObjectList.Contains(obj))
			{
				acceptUpdatedObjectList.Add(obj);
			}
		}

		public void RemoveAcceptUpdatedObject(ApolloObject obj)
		{
			if (obj != null && acceptUpdatedObjectList.Contains(obj))
			{
				acceptUpdatedObjectList.Remove(obj);
			}
		}

		public void OnApplicationQuit()
		{
			for (int i = 0; i < acceptUpdatedObjectList.Count; i++)
			{
				acceptUpdatedObjectList[i].OnApplicationQuit();
			}
			acceptUpdatedObjectList.Clear();
			ClearObjects();
			gcloud_quit();
		}

		public void OnApplicationPause(bool pauseStatus)
		{
			for (int i = 0; i < acceptUpdatedObjectList.Count; i++)
			{
				acceptUpdatedObjectList[i].OnApplicationPause(pauseStatus);
			}
		}

		public void OnDisable()
		{
			for (int i = 0; i < acceptUpdatedObjectList.Count; i++)
			{
				acceptUpdatedObjectList[i].OnDisable();
			}
			acceptUpdatedObjectList.Clear();
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_quit();
	}
}
