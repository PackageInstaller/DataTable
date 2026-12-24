namespace StoryFlowSys
{
	public class RefCounterManager
	{
		public class RefCountID
		{
			public int slotID;

			public GameObject objRef;

			public string hangingBoneName;
		}

		public class RefCounter
		{
			private int _counter;

			public int Counter
			{
				get
				{
					return _counter;
				}
				set
				{
					_counter = Mathf.Clamp((value), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((1818923289), (1456587991))));
				}
			}
		}

		public Dictionary<RefCountID, RefCounter> RefCounterDict = new Dictionary<RefCountID, RefCounter>();

		public void AddRefCounter(int slotID, GameObject gameObject, string hangingBoneName)
		{
			int num = 0;
			KeyValuePair<RefCountID, RefCounter> current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (string.IsNullOrEmpty(hangingBoneName))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (slotID < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					break;
				case 1:
				{
					Dictionary<RefCountID, RefCounter>.Enumerator enumerator = RefCounterDict.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ad:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 4:
									if ((object)current.Key.objRef == gameObject)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current.Key.slotID == slotID)
									{
										num = 4;
										continue;
									}
									break;
								case 0:
									if (string.Equals(current.Key.hangingBoneName, hangingBoneName))
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0090;
								case 2:
								{
									RefCounter value = current.Value;
									int num2 = ((RefCounterManager.RefCounter)(value)).Counter;
									((RefCounterManager.RefCounter)(value)).Counter = (ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))));
									StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("HandheldManager RefCounter Add: slotID: "), (slotID), (string)(", gameObject: "), (string)(((UnityEngine.Object)(gameObject)).name), (string)(", hangingBoneName: "), (string)(hangingBoneName), (string)(" [Count: "), (((RefCounterManager.RefCounter)(current.Value)).Counter), (string)("]"))), (((byte)(0))) != 0);
									return;
								}
								}
								goto IL_00ad;
								continue;
								end_IL_0090:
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
					RefCountID refCountID = new RefCountID();
					refCountID.objRef = gameObject;
					refCountID.slotID = slotID;
					refCountID.hangingBoneName = hangingBoneName;
					RefCounter refCounter = new RefCounter();
					((RefCounterManager.RefCounter)(refCounter)).Counter = (1);
					RefCounterDict.Add(refCountID, refCounter);
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("HandheldManager RefCounter Add: slotID: "), (slotID), (string)(", gameObject: "), (string)(((UnityEngine.Object)(gameObject)).name), (string)(", hangingBoneName: "), (string)(hangingBoneName), (string)(" [Count: 1]"))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				}
			}
		}

		public int GetRefCounter(int slotID, GameObject gameObject, string hangingBoneName)
		{
			int num = 2;
			KeyValuePair<RefCountID, RefCounter> current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (string.IsNullOrEmpty(hangingBoneName))
					{
						goto IL_0081;
					}
					num = 3;
					break;
				case 1:
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0081;
				case 0:
					return 0;
				default:
					if (slotID >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0081;
				case 3:
					{
						Dictionary<RefCountID, RefCounter>.Enumerator enumerator = RefCounterDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0143:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										return ((RefCounterManager.RefCounter)(current.Value)).Counter;
									case 1:
										if ((object)current.Key.objRef == gameObject)
										{
											num = 4;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00a3;
									default:
										current = enumerator.Current;
										if (current.Key.slotID == slotID)
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										if (string.Equals(current.Key.hangingBoneName, hangingBoneName))
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0143;
									continue;
									end_IL_00a3:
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
						return 0 switch
						{
							_ => 0, 
						};
					}
					IL_0081:
					num = 0;
					break;
				}
			}
		}

		public void SubRefCounter(int slotID, GameObject gameObject, string hangingBoneName)
		{
			int num = 3;
			KeyValuePair<RefCountID, RefCounter> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (string.IsNullOrEmpty(hangingBoneName))
					{
						return;
					}
					num = 1;
					break;
				default:
					if (slotID < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 1:
				{
					List<RefCountID> list = new List<RefCountID>();
					Dictionary<RefCountID, RefCounter>.Enumerator enumerator = RefCounterDict.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01ac:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 5:
									if ((object)current.Key.objRef == gameObject)
									{
										num = 4;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0093;
								case 1:
								{
									RefCounter value = current.Value;
									int num2 = ((RefCounterManager.RefCounter)(value)).Counter;
									((RefCounterManager.RefCounter)(value)).Counter = (num2 - ExprUtility.Xor((-2097817526), (-2097817525)));
									StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("HandheldManager RefCounter Sub: slotID: "), (slotID), (string)(", gameObject: "), (string)(((UnityEngine.Object)(gameObject)).name), (string)(", hangingBoneName: "), (string)(hangingBoneName), (string)(" [Count: "), (((RefCounterManager.RefCounter)(current.Value)).Counter), (string)("]"))), (((byte)(0))) != 0);
									if (((RefCounterManager.RefCounter)(current.Value)).Counter == 0)
									{
										num = 2;
										continue;
									}
									break;
								}
								case 2:
									list.Add(current.Key);
									break;
								case 4:
									if (string.Equals(current.Key.hangingBoneName, hangingBoneName))
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current.Key.slotID == slotID)
									{
										num = 5;
										continue;
									}
									break;
								}
								goto IL_01ac;
								continue;
								end_IL_0093:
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
					default:
					{
						List<RefCountID>.Enumerator enumerator2 = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								RefCountID current2 = enumerator2.Current;
								RefCounterDict.Remove(current2);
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
					}
					}
				}
				}
			}
		}

		public void RemoveIndexRefCounter(int slotID)
		{
			switch (0)
			{
			default:
			{
				List<RefCountID> list = new List<RefCountID>();
				Dictionary<RefCountID, RefCounter>.Enumerator enumerator = RefCounterDict.GetEnumerator();
				try
				{
					KeyValuePair<RefCountID, RefCounter> current = default;
					while (true)
					{
						IL_004d:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current.Key.slotID == slotID)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0038;
							case 2:
								StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("HandheldManager RefCounter Remove: slotID: "), (slotID), (string)(", gameObject: "), (string)(RefCounterManager.GetSafeName((GameObject)(current.Key.objRef))), (string)(", hangingBoneName: "), (string)(current.Key.hangingBoneName), (string)(" [Count: 0]"))), (((byte)(0))) != 0);
								list.Add(current.Key);
								break;
							}
							goto IL_004d;
							continue;
							end_IL_0038:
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
				default:
				{
					List<RefCountID>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							RefCountID current2 = enumerator2.Current;
							RefCounterDict.Remove(current2);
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
				}
				}
			}
			}
		}

		public void RemoveGameObjectRefCounter(int slotID, GameObject gameObject, string hangingBoneName)
		{
			switch (0)
			{
			default:
			{
				List<RefCountID> list = new List<RefCountID>();
				Dictionary<RefCountID, RefCounter>.Enumerator enumerator = RefCounterDict.GetEnumerator();
				try
				{
					KeyValuePair<RefCountID, RefCounter> current = default;
					while (true)
					{
						IL_00a6:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (string.Equals(current.Key.hangingBoneName, hangingBoneName))
								{
									num = 2;
									continue;
								}
								break;
							case 4:
								if ((object)current.Key.objRef == gameObject)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_003b;
							case 2:
								StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("HandheldManager RefCounter Remove: slotID: "), (slotID), (string)(", gameObject: "), (string)(RefCounterManager.GetSafeName((GameObject)(current.Key.objRef))), (string)(", hangingBoneName: "), (string)(current.Key.hangingBoneName), (string)(" [Count: 0]"))), (((byte)(0))) != 0);
								list.Add(current.Key);
								break;
							default:
								current = enumerator.Current;
								if (current.Key.slotID == slotID)
								{
									num = 4;
									continue;
								}
								break;
							}
							goto IL_00a6;
							continue;
							end_IL_003b:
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
				default:
				{
					List<RefCountID>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							RefCountID current2 = enumerator2.Current;
							RefCounterDict.Remove(current2);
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
				}
				}
			}
			}
		}

		public void RemoveExceptGameObjectRefCounter(int slotID, GameObject gameObject, string hangingBoneName)
		{
			switch (0)
			{
			default:
			{
				List<RefCountID> list = new List<RefCountID>();
				Dictionary<RefCountID, RefCounter>.Enumerator enumerator = RefCounterDict.GetEnumerator();
				try
				{
					KeyValuePair<RefCountID, RefCounter> current = default;
					while (true)
					{
						IL_0063:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("HandheldManager RefCounter Remove: slotID: "), (slotID), (string)(", gameObject: "), (string)(RefCounterManager.GetSafeName((GameObject)(current.Key.objRef))), (string)(", hangingBoneName: "), (string)(current.Key.hangingBoneName), (string)(" [Count: 0]"))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								list.Add(current.Key);
								break;
							case 4:
								if ((object)current.Key.objRef == gameObject)
								{
									num = 2;
									continue;
								}
								goto IL_00da;
							case 2:
								if (string.Equals(current.Key.hangingBoneName, hangingBoneName))
								{
									break;
								}
								goto IL_00da;
							default:
								current = enumerator.Current;
								if (current.Key.slotID == slotID)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								{
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0038;
								}
								IL_00da:
								num = 3;
								continue;
							}
							goto IL_0063;
							continue;
							end_IL_0038:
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
				default:
				{
					List<RefCountID>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							RefCountID current2 = enumerator2.Current;
							RefCounterDict.Remove(current2);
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
				}
				}
			}
			}
		}

		private static string GetSafeName(GameObject go)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(go) != (UnityEngine.Object)(null))
					{
						return "null";
					}
					break;
				case 1:
					return ((UnityEngine.Object)(go)).name;
				}
				num = 1;
			}
		}
	}
}
