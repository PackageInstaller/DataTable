namespace VGame.Mono.Graphics
{
	public static class TunnelBendLighting
	{
		public static void FinalizeProbes(TunnelBendLightingRecord record)
		{
			if (record == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (record.probeGroups.Count == 0)
					{
						return;
					}
					break;
				case 1:
					LightProbes.TetrahedralizeAsync();
					return;
				}
				num = 1;
			}
		}

		public static string RelativePath(Transform root, Transform node)
		{
			List<string> list = default;
			Transform transform = default;
						goto __obf_state_329_default;
			__obf_state_329_1:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					goto IL_0056;
				}
				goto __obf_state_329_2;
			__obf_state_329_2:
				list = new List<string>();
				transform = node;
				goto IL_006a;
			__obf_state_329_6:
				if (!(UnityEngine.Object)(node) == (UnityEngine.Object)(null))
				{
					goto __obf_state_329_1;
				}
				goto IL_0056;
			__obf_state_329_8:
				if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					goto __obf_state_329_7;
				}
				return null;
			__obf_state_329_default:
				if ((UnityEngine.Object)(node) == (UnityEngine.Object)(root))
				{
					return string.Empty;
				}
				goto __obf_state_329_6;
			__obf_state_329_0:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_329_4;
				}
				goto IL_0072;
			__obf_state_329_4:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
				{
					goto __obf_state_329_5;
				}
				goto IL_0072;
			__obf_state_329_5:
				list.Add(((UnityEngine.Object)(transform)).name);
				transform = ((Transform)(transform)).parent;
				goto IL_006a;
			__obf_state_329_7:
				{
					list.Reverse();
					return string.Join("/", list);
				}
			IL_0072:
				goto __obf_state_329_8;
			IL_0056:
				return null;
			IL_006a:
				goto __obf_state_329_0;


		}

		public static Transform Find(Transform root, string path)
		{
			Transform transform2 = default;
			Transform transform = default;
			int num4 = default;
			int num3 = default;
			int num6 = default;
			int length = default;
			int num5 = default;
			Transform transform3 = default;
			string text = default;
			int num2 = default;
						goto __obf_state_330_default;
			__obf_state_330_2:
				transform2 = transform;
				num4 = num3 + (1);
				goto IL_01b9;
			__obf_state_330_6:
				num3 += 1;
				goto IL_017e;
			__obf_state_330_12:
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_330_2;
			__obf_state_330_4:
				num6 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00b9;
			__obf_state_330_5:
				if (num3 <= length)
				{
					goto __obf_state_330_14;
				}
				return transform2;
			__obf_state_330_default:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_330_11;
			__obf_state_330_3:
				if (num6 < num5)
				{
					goto __obf_state_330_0;
				}
				goto IL_00f1;
			__obf_state_330_9:
				transform = transform3;
				goto IL_00f1;
			__obf_state_330_0:
				transform3 = ((Transform)(transform2)).GetChild((num6));
				text = ((UnityEngine.Object)(transform3)).name;
				if (text.Length == num2)
				{
					goto __obf_state_330_13;
				}
				goto IL_006e;
			__obf_state_330_7:
				if (path[num3] != 47)
				{
					goto IL_01b9;
				}
				goto IL_023c;
			__obf_state_330_8:
				transform2 = root;
				num4 = 0;
				length = path.Length;
				num3 = 0;
				goto IL_017e;
			__obf_state_330_13:
				if (string.CompareOrdinal(text, 0, path, num4, num2) == 0)
				{
					goto __obf_state_330_9;
				}
				goto IL_006e;
			__obf_state_330_14:
				if (num3 != length)
				{
					goto __obf_state_330_7;
				}
				goto IL_023c;
			__obf_state_330_11:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_330_8;
				}
				return root;
			__obf_state_330_10:
				{
					num2 = num3 - num4;
					transform = null;
					num5 = ((Transform)(transform2)).childCount;
					num6 = 0;
					goto IL_00b9;
				}
			IL_017e:
				goto __obf_state_330_5;
			IL_023c:
				goto __obf_state_330_10;
			IL_00b9:
				goto __obf_state_330_3;
			IL_006e:
				goto __obf_state_330_4;
			IL_00f1:
				goto __obf_state_330_12;
			IL_01b9:
				goto __obf_state_330_6;


		}
	}
}
