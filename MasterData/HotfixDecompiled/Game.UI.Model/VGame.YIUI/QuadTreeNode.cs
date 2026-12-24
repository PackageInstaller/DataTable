namespace VGame.YIUI
{
	public class QuadTreeNode
	{
		public DetectingOverlapRect bounds;

		public List<DetectingOverlapRect> objects;

		public QuadTreeNode[] children;

		public int maxObjects = ExprUtility.Add((2018297415), (-2018297411));

		public int maxLevels = 5;

		public int level;

		public QuadTreeNode(int level, DetectingOverlapRect bounds)
		{
			this.level = level;
			this.bounds = bounds;
			objects = new List<DetectingOverlapRect>();
			children = new QuadTreeNode[4];
		}

		public void Split()
		{
			float num = ExprUtility.Divide((bounds.width), (-1492999995));
			float num2 = bounds.height / -1492999995;
			float x = bounds.x;
			float y = bounds.y;
			children[0] = new QuadTreeNode(level + ExprUtility.Xor((-2097817526), (-2097817525)), new DetectingOverlapRect(x + num, y, num, num2));
			children[ExprUtility.Xor((-2097817526), (-2097817525))] = new QuadTreeNode(ExprUtility.Add((level), (ExprUtility.Xor((-2097817526), (-2097817525)))), new DetectingOverlapRect(x, y, num, num2));
			children[2] = new QuadTreeNode(level + ExprUtility.Xor((-2097817526), (-2097817525)), new DetectingOverlapRect(x, y + num2, num, num2));
			children[3] = new QuadTreeNode(ExprUtility.Add((level), (1)), new DetectingOverlapRect(x + num, ExprUtility.Add((y), (num2)), num, num2));
		}

		public void GetIndexes(in DetectingOverlapRect rect, ref List<int> indexes)
		{
			int num = 9;
			float num4 = default;
			bool flag = default;
			bool flag2 = default;
			int num5 = default;
			float num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					indexes.Add(2);
					return;
				case 4:
					indexes.Add(1);
					return;
				case 0:
					if (!(rect.x > num4))
					{
						return;
					}
					if (!flag)
					{
						if (!flag2)
						{
							return;
						}
						num = 7;
					}
					else
					{
						num = 6;
					}
					break;
				case 2:
					num2 = 0;
					goto IL_01df;
				case 7:
					indexes.Add(3);
					return;
				case 8:
					flag = (byte)num5 != 0;
					flag2 = rect.y > num3;
					if (rect.x < num4)
					{
						num = 5;
						break;
					}
					goto IL_0064;
				case 6:
					indexes.Add(ExprUtility.Multiply((-1691519837), (0)));
					return;
				default:
					num4 = ExprUtility.Add((bounds.x), (ExprUtility.Divide((bounds.width), (-1492999995))));
					num3 = ExprUtility.Add((bounds.y), (bounds.height / -1492999995));
					num = ((!(rect.y < num3)) ? 2 : 1);
					break;
				case 5:
					if (ExprUtility.Add((rect.x), (rect.width)) < num4)
					{
						if (!flag)
						{
							if (!flag2)
							{
								return;
							}
							num = 3;
						}
						else
						{
							num = 4;
						}
						break;
					}
					goto IL_0064;
				case 1:
					{
						num2 = ((rect.y + rect.height < num3) ? 1 : 0);
						goto IL_01df;
					}
					IL_0064:
					num = 0;
					break;
					IL_01df:
					num5 = num2;
					num = 8;
					break;
				}
			}
		}

		public unsafe void Insert(in DetectingOverlapRect rect)
		{
			int num = 0;
			int num2 = default;
			List<int> list2 = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (children[0] != null)
					{
						break;
					}
					num = 3;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (level < maxLevels)
							{
								num = 2;
								break;
							}
							return;
						case 2:
							if (children[0] == null)
							{
								num = 5;
								break;
							}
							goto IL_01d4;
						default:
							objects.Add(rect);
							if (objects.Count > maxObjects)
							{
								num = 4;
								break;
							}
							return;
						case 1:
							num2 = 0;
							goto IL_03a7;
						case 5:
							((QuadTreeNode)(this)).Split();
							goto IL_01d4;
						case 0:
							{
								UnityEngine.Pool.PooledObject<List<int>> pooledObject2 = CollectionPool<List<int>, int>.Get(out *(List<int>*)((UIntPtr)(&list2)));
								try
								{
									num = 0;
									while (true)
									{
										DetectingOverlapRect detectingOverlapRect;
										switch (num)
										{
										default:
											detectingOverlapRect = objects[num2];
											((QuadTreeNode)(this)).GetIndexes(in *(DetectingOverlapRect*)((UIntPtr)(&detectingOverlapRect)), ref *(List<int>*)((UIntPtr)(&list2)));
											if (list2.Count > 0)
											{
												goto IL_0237;
											}
											num = 0;
											break;
										case 1:
										{
											List<int>.Enumerator enumerator = list2.GetEnumerator();
											try
											{
												while (true)
												{
													IL_02b6:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (enumerator.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_0291;
														}
														int current2 = enumerator.Current;
														QuadTreeNode obj = children[current2];
														detectingOverlapRect = objects[num2];
														((QuadTreeNode)(obj)).Insert(in *(DetectingOverlapRect*)((UIntPtr)(&detectingOverlapRect)));
														goto IL_02b6;
														continue;
														end_IL_0291:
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
											num = 1;
											break;
										}
										}
										break;
										IL_0237:
										num = 1;
									}
									switch (num)
									{
									default:
										objects.RemoveAt(num2);
										break;
									case 0:
										num2 += 1;
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								goto IL_03a7;
							}
							IL_03a7:
							switch (0)
							{
							default:
								if (num2 < objects.Count)
								{
									num = 0;
									break;
								}
								return;
							}
							break;
							IL_01d4:
							num = 1;
							break;
						}
					}
				case 1:
				{
					UnityEngine.Pool.PooledObject<List<int>> pooledObject = CollectionPool<List<int>, int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							((QuadTreeNode)(this)).GetIndexes(in *(DetectingOverlapRect*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rect)), ref *(List<int>*)((UIntPtr)(&list)));
							List<int>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											return;
										}
										break;
									}
									int current = enumerator.Current;
									((QuadTreeNode)(children[current])).Insert(in *(DetectingOverlapRect*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rect)));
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
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		public unsafe bool Remove(in DetectingOverlapRect rect)
		{
			int num = 1;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (children[0] != null)
					{
						break;
					}
					return 0 switch
					{
						_ => objects.Remove(rect), 
					};
				case 0:
				{
					UnityEngine.Pool.PooledObject<List<int>> pooledObject = CollectionPool<List<int>, int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							((QuadTreeNode)(this)).GetIndexes(in *(DetectingOverlapRect*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rect)), ref *(List<int>*)((UIntPtr)(&list)));
							bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							List<int>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00c7:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (enumerator.MoveNext())
											{
												goto IL_00b3;
											}
											goto end_IL_00a0;
										default:
										{
											int current = enumerator.Current;
											flag = ((QuadTreeNode)(children[current])).Remove(in *(DetectingOverlapRect*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rect)));
											if (!flag)
											{
												break;
											}
											goto end_IL_00a0;
										}
										}
										goto IL_00c7;
										IL_00b3:
										num = 1;
										continue;
										end_IL_00a0:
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
								_ => flag, 
							};
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public unsafe List<DetectingOverlapRect> Retrieve(List<DetectingOverlapRect> returnObjects, in DetectingOverlapRect rect)
		{
			switch (0)
			{
			default:
			{
				List<int> list = default;
				UnityEngine.Pool.PooledObject<List<int>> pooledObject = CollectionPool<List<int>, int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					int num = 5;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 4:
							num = ((num2 >= list.Count) ? 1 : 0);
							break;
						case 0:
							if (children[0] != null)
							{
								num = 3;
								break;
							}
							goto IL_006f;
						default:
							((QuadTreeNode)(this)).GetIndexes(in *(DetectingOverlapRect*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rect)), ref *(List<int>*)((UIntPtr)(&list)));
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0066;
						case 2:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0066;
						case 3:
							((QuadTreeNode)(children[list[num2]])).Retrieve((List<DetectingOverlapRect>)(returnObjects), in *(DetectingOverlapRect*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rect)));
							goto IL_006f;
						case 1:
							{
								returnObjects.AddRange(objects);
								return returnObjects;
							}
							IL_0066:
							num = 4;
							break;
							IL_006f:
							num = 2;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
