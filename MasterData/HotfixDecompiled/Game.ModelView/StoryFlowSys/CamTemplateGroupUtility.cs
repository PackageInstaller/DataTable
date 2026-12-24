namespace StoryFlowSys
{
	public static class CamTemplateGroupUtility
	{
		private static object s_GroupTable;

		private static int[] s_SortedGroupIDs;

		private static ValueDropdownList<int> s_GroupDropdown;

		public static int ResolveGroupID(int id)
		{
			int num = 3;
			int num2 = default;
			int[] array = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ~num2 - (1);
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (id > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					return id;
				case 1:
					return array[num2];
				case 5:
					array = CamTemplateGroupUtility.GetSortedGroupIDs();
					if (array != null)
					{
						num = 4;
						continue;
					}
					goto IL_00eb;
				case 0:
					if (StorySceneToolsKit.CameraIsUnderStationTemplate((array[num2]), (id)))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 = Array.BinarySearch(array, id);
					if (num2 < 0)
					{
						num = 6;
						continue;
					}
					return id;
				case 4:
					{
						if (array.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00eb;
					}
					IL_00eb:
					return id;
				}
				break;
			}
			return id;
		}

		public static bool IsSameGroup(int configuredID, int currentID)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((configuredID == currentID) ? 3 : 0);
					break;
				default:
					if (configuredID > 0)
					{
						num = 4;
						break;
					}
					goto IL_004c;
				case 4:
					if (currentID <= 0)
					{
						goto IL_004c;
					}
					num = 1;
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return CamTemplateGroupUtility.ResolveGroupID((configuredID)) == CamTemplateGroupUtility.ResolveGroupID((currentID));
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_004c:
					num = 2;
					break;
				}
			}
		}

		public static string GetGroupSuffix(int id)
		{
			int num = 0;
			Tables tables = default;
			TbCEditorStationTemplate tbCEditorStationTemplate = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 5;
					}
					else
					{
						tables = tables2;
						num = 3;
					}
					break;
				}
				case 3:
					obj = ((Tables)(tables)).TbCEditorStationTemplate;
					goto IL_0109;
				case 6:
					tbCEditorStationTemplate = (TbCEditorStationTemplate)obj2;
					if (tbCEditorStationTemplate == null)
					{
						return string.Empty;
					}
					num = 4;
					break;
				case 5:
					obj = null;
					goto IL_0109;
				case 4:
					num2 = CamTemplateGroupUtility.ResolveGroupID((id));
					if (!((TbCEditorStationTemplate)(tbCEditorStationTemplate)).DataMap.ContainsKey(num2))
					{
						return "站位模板不存在";
					}
					num = 1;
					break;
				case 7:
					return ZString.Format((string)("归属站位模板 {0}"), (num2));
				case 1:
					if (num2 != id)
					{
						num = 7;
						break;
					}
					return "站位模板";
				default:
					{
						if (id > 0)
						{
							num = 2;
							break;
						}
						return string.Empty;
					}
					IL_0109:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		public static ValueDropdownList<int> GroupDropdown()
		{
			int num = 2;
			TbCEditorStationTemplate tbCEditorStationTemplate = default;
			object obj = default;
			Tables tables2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					tbCEditorStationTemplate = (TbCEditorStationTemplate)obj;
					if (tbCEditorStationTemplate != null)
					{
						num = 5;
						break;
					}
					return new ValueDropdownList<int>();
				case 5:
					if (s_GroupTable == tbCEditorStationTemplate && s_GroupDropdown != null)
					{
						return s_GroupDropdown;
					}
					num = 1;
					break;
				case 0:
					obj2 = null;
					goto IL_00a9;
				case 3:
					obj2 = ((Tables)(tables2)).TbCEditorStationTemplate;
					goto IL_00a9;
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 0;
					}
					else
					{
						tables2 = tables;
						num = 3;
					}
					break;
				}
				case 1:
					{
						ValueDropdownList<int> valueDropdownList = new ValueDropdownList<int>();
						List<CEditorStationTemplate>.Enumerator enumerator = ((TbCEditorStationTemplate)(tbCEditorStationTemplate)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f3:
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
										goto end_IL_00d7;
									}
									CEditorStationTemplate current = enumerator.Current;
									((ValueDropdownList<int>)(valueDropdownList)).Add((string)(ZString.Format((string)("[{0}] {1}"), (((CEditorStationTemplate)(current)).ID), (string)(((CEditorStationTemplate)(current)).Detail))), (((CEditorStationTemplate)(current)).ID));
									goto IL_00f3;
									continue;
									end_IL_00d7:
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
							CamTemplateGroupUtility.RefreshCache((TbCEditorStationTemplate)(tbCEditorStationTemplate));
							s_GroupDropdown = valueDropdownList;
							return valueDropdownList;
						}
					}
					IL_00a9:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		private static int[] GetSortedGroupIDs()
		{
			int num = 1;
			Tables tables = default;
			TbCEditorStationTemplate tbCEditorStationTemplate = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = ((Tables)(tables)).TbCEditorStationTemplate;
					goto IL_00a0;
				case 4:
					CamTemplateGroupUtility.RefreshCache((TbCEditorStationTemplate)(tbCEditorStationTemplate));
					break;
				case 2:
					tbCEditorStationTemplate = (TbCEditorStationTemplate)obj2;
					if (tbCEditorStationTemplate != null)
					{
						num = 3;
						continue;
					}
					return null;
				case 0:
					obj = null;
					goto IL_00a0;
				default:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 0;
					}
					else
					{
						tables = tables2;
						num = 5;
					}
					continue;
				}
				case 3:
					{
						if (s_GroupTable != tbCEditorStationTemplate || s_SortedGroupIDs == null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00a0:
					obj2 = obj;
					num = 2;
					continue;
				}
				break;
			}
			return s_SortedGroupIDs;
		}

		private static void RefreshCache(TbCEditorStationTemplate table)
		{
			int num = 1;
			int[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (s_GroupTable == table && s_SortedGroupIDs != null)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					array[num2] = ((CEditorStationTemplate)(((TbCEditorStationTemplate)(table)).DataList[num2])).ID;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_007d;
				case 0:
					array = new int[((TbCEditorStationTemplate)(table)).DataList.Count];
					num2 = 0;
					goto IL_007d;
				case 3:
					num = ((num2 < array.Length) ? 4 : 2);
					break;
				case 2:
					{
						Array.Sort(array);
						s_GroupTable = table;
						s_SortedGroupIDs = array;
						s_GroupDropdown = null;
						return;
					}
					IL_007d:
					num = 3;
					break;
				}
			}
		}
	}
}
