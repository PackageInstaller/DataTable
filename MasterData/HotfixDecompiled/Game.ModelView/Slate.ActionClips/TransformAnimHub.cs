namespace Slate.ActionClips
{
	public static class TransformAnimHub
	{
		public struct Info
		{
			public Transform target;

			public bool controlsPosition;

			public bool controlsRotation;

			public Vector3 position;

			public Quaternion rotation;
		}

		private sealed class Entry
		{
			public TransformAnim clip;

			public Transform target;

			public bool controlsPosition;

			public bool controlsRotation;

			public Vector3 position;

			public Quaternion rotation = Quaternion.identity;

			public bool IsValid
			{
				get
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							return (UnityEngine.Object)(target) != (UnityEngine.Object)(null);
						case 2:
							return (byte)(0) != 0;
						}
						num = ((!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null)) ? 2 : 0);
					}
				}
			}
		}

		private static readonly Dictionary<TransformAnim, Entry> EntriesByClip = new Dictionary<TransformAnim, Entry>();

		private static readonly Dictionary<Transform, List<Entry>> EntriesByTarget = new Dictionary<Transform, List<Entry>>();

		public static void Publish(TransformAnim clip, Transform target, bool controlsPosition, bool controlsRotation, Vector3 position, Quaternion rotation)
		{
			Entry value = default;
			List<Entry> value2 = default;
						goto __obf_state_509_default;
			__obf_state_509_5:
				value = new Entry
				{
					clip = clip,
					target = target
				};
				EntriesByClip[clip] = value;
				if (!EntriesByTarget.TryGetValue(target, out value2))
				{
					goto __obf_state_509_8;
				}
				goto IL_009e;
			__obf_state_509_8:
				value2 = new List<Entry>(2);
				EntriesByTarget[target] = value2;
				goto IL_009e;
			__obf_state_509_3:
				TransformAnimHub.Remove((TransformAnimHub.Entry)(value));
				goto IL_014b;
			__obf_state_509_default:
				if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_509_2;
			__obf_state_509_7:
				value2.Add(value);
				goto IL_0093;
			__obf_state_509_2:
				if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_509_4;
			__obf_state_509_0:
				if ((UnityEngine.Object)(value.target) != (UnityEngine.Object)(target))
				{
					goto IL_007f;
				}
				goto IL_0093;
			__obf_state_509_4:
				if (EntriesByClip.TryGetValue(clip, out value))
				{
					goto __obf_state_509_0;
				}
				goto IL_007f;
			__obf_state_509_1:
				{
					value.controlsPosition = controlsPosition;
					value.controlsRotation = controlsRotation;
					value.position = position;
					value.rotation = rotation;
					return;
				}
			IL_014b:
				goto __obf_state_509_5;
			IL_007f:
				if (value != null)
				{
					goto __obf_state_509_3;
				}
				goto IL_014b;
			IL_0093:
				goto __obf_state_509_1;
			IL_009e:
				goto __obf_state_509_7;


		}

		public static void Exit(TransformAnim clip)
		{
			Entry value = default;
						goto __obf_state_510_default;
			__obf_state_510_default:
				if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_510_1;
			__obf_state_510_1:
				if (EntriesByClip.TryGetValue(clip, out value))
				{
					goto __obf_state_510_2;
				}
				return;
			__obf_state_510_2:
				TransformAnimHub.Remove((TransformAnimHub.Entry)(value));
				return;


		}

		public static bool TryGetLatest(Transform target, out Info info)
		{
			int num = 1;
			int num2 = default;
			List<Entry> value = default;
			Entry entry = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Subtract((value.Count), (1));
					goto IL_01d6;
				case 4:
					entry = value[num2];
					num = (((TransformAnimHub.Entry)(entry)).IsValid ? 11 : 7);
					break;
				case 12:
					num2 -= 1;
					goto IL_01d6;
				case 3:
					num = (EntriesByTarget.TryGetValue(target, out value) ? 9 : 10);
					break;
				case 0:
					return (byte)(0) != 0;
				case 8:
					if (!entry.controlsRotation)
					{
						goto IL_0045;
					}
					goto IL_0101;
				case 11:
					if (!entry.controlsPosition)
					{
						num = 8;
						break;
					}
					goto IL_0101;
				case 7:
					TransformAnimHub.Remove((TransformAnimHub.Entry)(entry));
					goto IL_0045;
				default:
					info = default;
					num = ((!(UnityEngine.Object)(target) == (UnityEngine.Object)(null)) ? 3 : 0);
					break;
				case 10:
					return (byte)(0) != 0;
				case 2:
					info.target = entry.target;
					info.controlsPosition = entry.controlsPosition;
					info.controlsRotation = entry.controlsRotation;
					info.position = entry.position;
					info.rotation = entry.rotation;
					return (byte)(1) != 0;
				case 6:
					num = ((num2 >= 0) ? 4 : 5);
					break;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01d6:
					num = 6;
					break;
					IL_0101:
					num = 2;
					break;
					IL_0045:
					num = 12;
					break;
				}
			}
		}

		private static void Remove(Entry entry)
		{
			List<Transform> list = default;
			KeyValuePair<Transform, List<Entry>> current = default;
			List<Entry> value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					EntriesByClip.Remove(entry.clip);
					goto IL_003c;
				case 0:
					if ((UnityEngine.Object)(entry.target) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					num = 0;
					goto IL_0183;
				default:
					if ((UnityEngine.Object)(entry.clip) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_003c;
				case 2:
					{
						list = null;
						Dictionary<Transform, List<Entry>>.Enumerator enumerator = EntriesByTarget.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0112:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										list.Add(current.Key);
										break;
									case 4:
										if (current.Value.Count != 0)
										{
											break;
										}
										if (list == null)
										{
											num = 1;
											continue;
										}
										goto IL_00c9;
									default:
										current = enumerator.Current;
										if (current.Value.Remove(entry))
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_009d;
									case 1:
										{
											list = new List<Transform>(1);
											goto IL_00c9;
										}
										IL_00c9:
										num = 0;
										continue;
									}
									goto IL_0112;
									continue;
									end_IL_009d:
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
						if (list == null)
						{
							return;
						}
						num = 3;
						goto IL_0183;
					}
					IL_003c:
					num = 0;
					break;
					IL_0183:
										goto __obf_state_511_1;
					__obf_state_511_5:
						value.Remove(entry);
						if (value.Count == 0)
						{
							goto __obf_state_511_2;
						}
						return;
					__obf_state_511_2:
						EntriesByTarget.Remove(entry.target);
						return;
					__obf_state_511_default:
						num2 = 0;
						goto IL_01ae;
					__obf_state_511_0:
						if (EntriesByTarget.TryGetValue(entry.target, out value))
						{
							goto __obf_state_511_5;
						}
						return;
					__obf_state_511_1:
						if (num2 >= list.Count)
						{
							return;
						}
						goto __obf_state_511_4;
					__obf_state_511_4:
						{
							EntriesByTarget.Remove(list[num2]);
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_01ae;
						}
					IL_01ae:
						goto __obf_state_511_1;


				}
			}
		}
	}
}
