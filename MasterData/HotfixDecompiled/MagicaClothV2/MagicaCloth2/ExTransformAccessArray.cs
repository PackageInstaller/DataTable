namespace MagicaCloth2
{
	public class ExTransformAccessArray : IDisposable
	{
		private TransformAccessArray transformArray;

		private int nativeLength;

		private Queue<int> emptyStack;

		private Dictionary<int, int> useIndexDict;

		private Dictionary<int, int> indexDict;

		private Dictionary<int, int> referenceDict;

		public int Count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(39))
				{
					return WrappersManagerImpl.GetPatch(39).__Gen_Wrap_13(this);
				}
				return useIndexDict.Count;
			}
		}

		public int Length
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(40))
				{
					return WrappersManagerImpl.GetPatch(40).__Gen_Wrap_13(this);
				}
				return nativeLength;
			}
		}

		public Transform this[int index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(41))
				{
					return WrappersManagerImpl.GetPatch(41).__Gen_Wrap_24(this, index);
				}
				return transformArray[index];
			}
		}

		public ExTransformAccessArray(int capacity, int desiredJobCount = -1)
		{
			transformArray = new TransformAccessArray(capacity, desiredJobCount);
			nativeLength = transformArray.length;
			emptyStack = new Queue<int>(capacity);
			useIndexDict = new Dictionary<int, int>(capacity);
			indexDict = new Dictionary<int, int>(capacity);
			referenceDict = new Dictionary<int, int>(capacity);
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(33))
			{
				WrappersManagerImpl.GetPatch(33).__Gen_Wrap_1(this);
				return;
			}
			if (transformArray.isCreated)
			{
				transformArray.Dispose();
			}
			emptyStack.Clear();
			useIndexDict.Clear();
			indexDict.Clear();
			referenceDict.Clear();
			nativeLength = 0;
		}

		public TransformAccessArray GetTransformAccessArray()
		{
			if (WrappersManagerImpl.IsPatched(34))
			{
				return WrappersManagerImpl.GetPatch(34).__Gen_Wrap_19(this);
			}
			return transformArray;
		}

		public int Add(Transform element)
		{
			if (WrappersManagerImpl.IsPatched(35))
			{
				return WrappersManagerImpl.GetPatch(35).__Gen_Wrap_20(this, element);
			}
			int num = 0;
			int instanceID = element.GetInstanceID();
			if (referenceDict.ContainsKey(instanceID))
			{
				referenceDict[instanceID] += 1;
				return indexDict[instanceID];
			}
			if (emptyStack.Count > 0)
			{
				num = emptyStack.Dequeue();
				transformArray[num] = element;
			}
			else
			{
				num = transformArray.length;
				transformArray.Add(element);
			}
			useIndexDict.Add(num, instanceID);
			indexDict.Add(instanceID, num);
			referenceDict.Add(instanceID, 1);
			nativeLength = transformArray.length;
			return num;
		}

		public void Remove(int index)
		{
			if (WrappersManagerImpl.IsPatched(36))
			{
				WrappersManagerImpl.GetPatch(36).__Gen_Wrap_21(this, index);
			}
			else if (useIndexDict.ContainsKey(index))
			{
				int key = useIndexDict[index];
				int num = referenceDict[key] - 1;
				if (num > 0)
				{
					referenceDict[key] = num;
					return;
				}
				transformArray[index] = null;
				emptyStack.Enqueue(index);
				useIndexDict.Remove(index);
				indexDict.Remove(key);
				referenceDict.Remove(key);
				nativeLength = transformArray.length;
			}
		}

		[IDTag(0)]
		public bool Exist(int index)
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				return WrappersManagerImpl.GetPatch(37).__Gen_Wrap_22(this, index);
			}
			return useIndexDict.ContainsKey(index);
		}

		[IDTag(1)]
		public bool Exist(Transform element)
		{
			if (WrappersManagerImpl.IsPatched(38))
			{
				return WrappersManagerImpl.GetPatch(38).__Gen_Wrap_23(this, element);
			}
			if (element == null)
			{
				return false;
			}
			return indexDict.ContainsKey(element.GetInstanceID());
		}

		public int GetIndex(Transform element)
		{
			if (WrappersManagerImpl.IsPatched(42))
			{
				return WrappersManagerImpl.GetPatch(42).__Gen_Wrap_20(this, element);
			}
			if (element == null)
			{
				return -1;
			}
			int instanceID = element.GetInstanceID();
			if (indexDict.ContainsKey(instanceID))
			{
				return indexDict[instanceID];
			}
			return -1;
		}

		public void Clear()
		{
			if (WrappersManagerImpl.IsPatched(43))
			{
				WrappersManagerImpl.GetPatch(43).__Gen_Wrap_1(this);
				return;
			}
			foreach (int key in useIndexDict.Keys)
			{
				emptyStack.Enqueue(key);
			}
			useIndexDict.Clear();
			int i = 0;
			for (int length = Length; i < length; i++)
			{
				transformArray[i] = null;
			}
			indexDict.Clear();
			referenceDict.Clear();
			nativeLength = 0;
		}
	}
}
