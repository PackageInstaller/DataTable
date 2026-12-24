namespace VGame.ModelView
{
	public static class StageNodeVisibility
	{
		public unsafe static List<string> Apply(GameObject root, IList<string> showPaths, IList<string> hidePaths, List<KeyValuePair<GameObject, bool>> record)
		{
			List<string> result = null;
			StageNodeVisibility.ApplyList((GameObject)(root), (IList<string>)(hidePaths), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (List<KeyValuePair<GameObject, bool>>)(record), ref *(List<string>*)((UIntPtr)(&result)));
			StageNodeVisibility.ApplyList((GameObject)(root), (IList<string>)(showPaths), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (List<KeyValuePair<GameObject, bool>>)(record), ref *(List<string>*)((UIntPtr)(&result)));
			return result;
		}

		public static void Restore(List<KeyValuePair<GameObject, bool>> record)
		{
			if (record == null)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			GameObject key = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= 0) ? 5 : 1);
					break;
				case 3:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a3;
				case 5:
					key = record[num2].Key;
					if ((UnityEngine.Object)(key) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00d8;
				case 4:
					((GameObject)(key)).SetActive(((record[num2].Value ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00d8;
				default:
					num2 = record.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a3;
				case 1:
					{
						record.Clear();
						return;
					}
					IL_00d8:
					num = 3;
					break;
					IL_00a3:
					num = 0;
					break;
				}
			}
		}

		public static bool SameList(IList<string> a, IList<string> b)
		{
			int num;
			if (a != null)
			{
				num = a.Count;
				goto IL_0156;
			}
			int num2 = 2;
			goto IL_000b;
			IL_0156:
			int num3 = num;
			num2 = 0;
			goto IL_000b;
			IL_000b:
			int num5 = default;
			int num7 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				switch (num2)
				{
				case 8:
					return (byte)(0) != 0;
				case 6:
				{
					int num8 = num5;
					num2 = ((num7 == num8) ? 9 : 4);
					continue;
				}
				case 4:
					return (byte)(0) != 0;
				case 9:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cb;
				case 3:
					num6 = 0;
					goto IL_0163;
				case 7:
					num2 = ((num4 < num7) ? 5 : 1);
					continue;
				case 10:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00cb;
				case 0:
					num7 = num3;
					if (b == null)
					{
						num2 = 3;
						continue;
					}
					num6 = b.Count;
					goto IL_0163;
				case 5:
					num2 = ((a[num4] != b[num4]) ? 8 : 10);
					continue;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0163:
					num5 = num6;
					num2 = 6;
					continue;
					IL_00cb:
					num2 = 7;
					continue;
				}
				break;
			}
			num = 0;
			goto IL_0156;
		}

		private static void ApplyList(GameObject root, IList<string> paths, bool active, List<KeyValuePair<GameObject, bool>> record, ref List<string> missing)
		{
			if (paths == null)
			{
				return;
			}
			int num = 1;
			GameObject gameObject = default;
			int num2 = default;
			string text = default;
			List<string> list = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					goto IL_003e;
				case 8:
					obj = (missing = new List<string>());
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0050;
				case 0:
					if (num2 >= paths.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					text = paths[num2];
					if (!string.IsNullOrEmpty(text))
					{
						num = 10;
						continue;
					}
					goto IL_003e;
				case 7:
					if (((GameObject)(gameObject)).activeSelf == active)
					{
						goto IL_003e;
					}
					if (record != null)
					{
						num = 4;
						continue;
					}
					goto IL_0121;
				case 3:
					obj = missing;
					if (obj == null)
					{
						list = (List<string>)obj;
						num = 8;
						continue;
					}
					break;
				case 2:
					num2 += 1;
					goto IL_0050;
				case 6:
					list.Add(text);
					goto IL_003e;
				case 4:
					record.Add(new KeyValuePair<GameObject, bool>(gameObject, ((GameObject)(gameObject)).activeSelf));
					goto IL_0121;
				case 10:
					{
						gameObject = StageNodeVisibility.Find((Transform)(((GameObject)(root)).transform), (string)(text));
						num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 7 : 3);
						continue;
					}
					IL_003e:
					num = 2;
					continue;
					IL_0050:
					num = 0;
					continue;
					IL_0121:
					num = 9;
					continue;
				}
				list = (List<string>)obj;
				num = 6;
			}
		}

		private static GameObject Find(Transform root, string path)
		{
			string text = default;
			Transform transform = default;
						goto __obf_state_1010_default;
			__obf_state_1010_5:
				if (path.StartsWith(text, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_1010_3;
				}
				goto IL_00eb;
			__obf_state_1010_1:
				if (path[text.Length] == 47)
				{
					goto __obf_state_1010_5;
				}
				goto IL_00eb;
			__obf_state_1010_3:
				path = path.Substring(text.Length + (1));
				goto IL_00eb;
			__obf_state_1010_default:
				text = ((UnityEngine.Object)(root)).name;
				if (path.Length > text.Length)
				{
					goto __obf_state_1010_1;
				}
				goto IL_00eb;
			__obf_state_1010_4:
				transform = ((Transform)(root)).Find((string)(path));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1010_2;
				}
				return null;
			__obf_state_1010_2:
				{
					return ((UnityEngine.Component)(transform)).gameObject;
				}
			IL_00eb:
				goto __obf_state_1010_4;


		}
	}
}
