namespace StoryFlowSys
{
	[ExecuteAlways]
	public class DebugShowScript : MonoBehaviour
	{
		public GameObject cubesGroup;

		private List<GameObject> cubes = new List<GameObject>();

		private GameObject[,,] voxels = new GameObject[11, 13, 9];

		public Material material;

		private void Start()
		{
			((DebugShowScript)(this)).FindAllChildCube((GameObject)(cubesGroup));
			((DebugShowScript)(this)).RemapVoxelPosition();
			((DebugShowScript)(this)).InitMat();
		}

		private void Update()
		{
		}

		private void FindAllChildCube(GameObject go)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 1;
					goto IL_0153;
				case 3:
					cubes.Add(((UnityEngine.Component)(((Transform)(((GameObject)(go)).transform)).GetChild((num2)))).gameObject);
					goto IL_00e1;
				case 2:
					num2 = 0;
					goto IL_0153;
				case 4:
					((DebugShowScript)(this)).FindAllChildCube((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(go)).transform)).GetChild((num2)))).gameObject));
					goto IL_00e1;
				default:
					if ((UnityEngine.Object)(go) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					if (num2 < ((Transform)(((GameObject)(go)).transform)).childCount)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					{
						num = ((!(UnityEngine.Object)(((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(go)).transform)).GetChild((num2)))).gameObject)).GetComponent<MeshFilter>()) != (UnityEngine.Object)(null)) ? 4 : 3);
						break;
					}
					IL_00e1:
					num = 5;
					break;
					IL_0153:
					num = 1;
					break;
				}
			}
		}

		private void RemapVoxelPosition()
		{
			switch (0)
			{
			default:
			{
				_ = new Vector3[11, 13, 9];
				List<float> list = new List<float>();
				List<float> list2 = new List<float>();
				List<float> list3 = new List<float>();
				List<GameObject>.Enumerator enumerator = cubes.GetEnumerator();
				try
				{
					GameObject current = default;
					while (true)
					{
						IL_0400:
						int num = 1;
						while (true)
						{
							bool flag;
							List<float>.Enumerator enumerator2;
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_03b5;
								}
								switch (0)
								{
								}
								current = enumerator.Current;
								flag = (byte)(0) != 0;
								enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00ed:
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
												goto end_IL_00a1;
											case 2:
												flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
												break;
											default:
												if (Mathf.Abs((enumerator2.Current - ((Transform)(((GameObject)(current)).transform)).position.x)) < 755033775)
												{
													num = 2;
													continue;
												}
												break;
											}
											goto IL_00ed;
											continue;
											end_IL_00a1:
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
								if (!flag)
								{
									num = 1;
									goto IL_0162;
								}
								goto IL_019f;
							default:
								{
									list3.Add(((Transform)(((GameObject)(current)).transform)).position.z);
									break;
								}
								IL_01ae:
								flag = (byte)(0) != 0;
								enumerator2 = list2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0205:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												flag = (byte)(1) != 0;
												break;
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_01cf;
											default:
												if (Mathf.Abs((enumerator2.Current - ((Transform)(((GameObject)(current)).transform)).position.y)) < 755033775)
												{
													num = 0;
													continue;
												}
												break;
											}
											goto IL_0205;
											continue;
											end_IL_01cf:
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
								if (!flag)
								{
									num = 0;
									goto IL_0287;
								}
								goto IL_029e;
								IL_02d3:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								enumerator2 = list3.GetEnumerator();
								try
								{
									while (true)
									{
										IL_030f:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_02fa;
												}
												num = 0;
												continue;
											case 2:
												flag = (byte)(1) != 0;
												break;
											default:
												if (Mathf.Abs((enumerator2.Current - ((Transform)(((GameObject)(current)).transform)).position.z)) < 755033775)
												{
													num = 2;
													continue;
												}
												break;
											}
											goto IL_030f;
											continue;
											end_IL_02fa:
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
								if (!flag)
								{
									goto IL_03d4;
								}
								break;
								IL_0287:
								switch (num)
								{
								case 1:
									goto IL_02d3;
								}
								list2.Add(((Transform)(((GameObject)(current)).transform)).position.y);
								goto IL_029e;
								IL_029e:
								num = 1;
								goto IL_0287;
								IL_019f:
								num = 0;
								goto IL_0162;
								IL_0162:
								switch (num)
								{
								case 0:
									goto IL_01ae;
								}
								list.Add(((Transform)(((GameObject)(current)).transform)).position.x);
								goto IL_019f;
							}
							goto IL_0400;
							IL_03d4:
							num = 0;
							continue;
							end_IL_03b5:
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
					list.Sort();
					list2.Sort();
					list3.Sort();
					enumerator = cubes.GetEnumerator();
					try
					{
						GameObject current2 = default;
						int num2 = default;
						int num3 = default;
						int num4 = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										return;
									}
									switch (0)
									{
									}
									current2 = enumerator.Current;
									num2 = 0;
									num3 = 0;
									num4 = ExprUtility.Multiply((-1691519837), (0));
									List<float>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0546:
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													if (Mathf.Abs((enumerator2.Current - ((Transform)(((GameObject)(current2)).transform)).position.x)) > 755033775)
													{
														num = 0;
														continue;
													}
													goto end_IL_04e5;
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_04e5;
												case 0:
													break;
												}
												num2 += 1;
												goto IL_0546;
												continue;
												end_IL_04e5:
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
									enumerator2 = list2.GetEnumerator();
									try
									{
										while (true)
										{
											IL_05dd:
											num = 0;
											while (true)
											{
												switch (num)
												{
												default:
													if (Mathf.Abs((enumerator2.Current - ((Transform)(((GameObject)(current2)).transform)).position.y)) > 755033775)
													{
														num = 2;
														continue;
													}
													goto end_IL_05c8;
												case 0:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_05c8;
													}
													num = 1;
													continue;
												case 2:
													break;
												}
												num3 += ExprUtility.Xor((-2097817526), (-2097817525));
												goto IL_05dd;
												continue;
												end_IL_05c8:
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
									enumerator2 = list3.GetEnumerator();
									try
									{
										while (true)
										{
											IL_071c:
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 0:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_06b4;
													}
													num = 2;
													continue;
												default:
													if (Mathf.Abs((enumerator2.Current - ((Transform)(((GameObject)(current2)).transform)).position.z)) > 755033775)
													{
														num = 1;
														continue;
													}
													goto end_IL_06b4;
												case 1:
													break;
												}
												num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
												goto IL_071c;
												continue;
												end_IL_06b4:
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
									num = 1;
									continue;
								}
								}
								break;
							}
							voxels[num4, num3, num2] = current2;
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
		}

		private void InitMat()
		{
			int num = 5;
			int num4 = default;
			int num2 = default;
			GameObject[,,] array = default;
			int upperBound3 = default;
			int upperBound = default;
			int upperBound2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_01c7;
				case 3:
					num2 = array.GetLowerBound(1);
					goto IL_01ae;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01ae;
				case 4:
					if (num4 > upperBound3)
					{
						return;
					}
					num = 3;
					break;
				default:
					array = voxels;
					upperBound3 = array.GetUpperBound(0);
					upperBound = array.GetUpperBound(1);
					upperBound2 = array.GetUpperBound(2);
					num4 = array.GetLowerBound(0);
					goto IL_01c7;
				case 8:
				{
					GameObject gameObject = array[num4, num2, num3];
					Material material = UnityEngine.Object.Instantiate((Material)(this.material));
					((Material)(material)).SetColor((string)("_TintColor"), (Color.black));
					((Renderer)(((GameObject)(gameObject)).GetComponent<MeshRenderer>())).material = (Material)(material);
					num3 += 1;
					goto IL_0187;
				}
				case 0:
					num3 = array.GetLowerBound(2);
					goto IL_0187;
				case 1:
					num = ((num3 > upperBound2) ? 6 : 8);
					break;
				case 2:
					{
						num = ((num2 <= upperBound) ? 0 : 7);
						break;
					}
					IL_01ae:
					num = 2;
					break;
					IL_0187:
					num = 1;
					break;
					IL_01c7:
					num = 4;
					break;
				}
			}
		}

		public void SetVoxelColor(Vector3 index, Color color)
		{
			((Material)(((Renderer)(((GameObject)(voxels[10 - ExprUtility.Add(((int)index.z), (2)), (int)index.y + 6, 8 - ((int)index.x + (4))])).GetComponent<MeshRenderer>())).material)).SetColor((string)("_TintColor"), (color));
		}

		public void BlackAllVoxel()
		{
			int num = 2;
			int num4 = default;
			GameObject[,,] array = default;
			int num3 = default;
			int num2 = default;
			int upperBound3 = default;
			int upperBound2 = default;
			int upperBound = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num4 = array.GetLowerBound(2);
					goto IL_00ec;
				case 7:
					num3 += 1;
					goto IL_0037;
				case 4:
					((Material)(((Renderer)(((GameObject)(array[num2, num3, num4])).GetComponent<MeshRenderer>())).material)).SetColor((string)("_TintColor"), (Color.black));
					num4 += 1;
					goto IL_00ec;
				case 8:
					num = ((num4 > upperBound3) ? 7 : 4);
					break;
				case 3:
					num = ((num3 > upperBound2) ? 6 : 0);
					break;
				default:
					array = voxels;
					upperBound = array.GetUpperBound(0);
					upperBound2 = array.GetUpperBound(1);
					upperBound3 = array.GetUpperBound(2);
					num2 = array.GetLowerBound(0);
					goto IL_006d;
				case 1:
					num3 = array.GetLowerBound(1);
					goto IL_0037;
				case 6:
					num2 += 1;
					goto IL_006d;
				case 5:
					{
						if (num2 <= upperBound)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_006d:
					num = 5;
					break;
					IL_0037:
					num = 3;
					break;
					IL_00ec:
					num = 8;
					break;
				}
			}
		}

		private void OnDrawGizmos()
		{
		}
	}
}
