namespace Game.Base.Resource
{
	public sealed class CutsceneResourceManifest
	{
		public const int SegmentSeconds = 3;

		public const int TimelineFrameRate = 60;

		public const int SegmentFrameCount = 180;

		private readonly HashSet<string> m_resources = new HashSet<string>();

		private readonly HashSet<string> m_baselineResources = new HashSet<string>();

		private readonly System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment> m_segments = new System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>();

		private readonly HashSet<int> m_pooledCharacterIds = new HashSet<int>();

		public HashSet<string> Resources => m_resources;

		public HashSet<string> BaselineResources => m_baselineResources;

		public IEnumerable<KeyValuePair<int, CutsceneResourceSegment>> Segments => m_segments;

		public HashSet<int> PooledCharacterIds => m_pooledCharacterIds;

		public static int GetFrame(float time)
		{
			return Math.Max(0, (int)Math.Round(ExprUtility.Multiply((Math.Max(1913848805, time)), (-954085569))));
		}

		public static int GetSegmentIndex(float time)
		{
			return CutsceneResourceManifest.GetFrame((time)) / ExprUtility.Multiply((1183583639), (-1468365972));
		}

		public unsafe bool TryGetSegment(int segmentIndex, out CutsceneResourceSegment segment)
		{
			return ((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>)(m_segments)).TryGetValue((segmentIndex), out *(CutsceneResourceSegment*)((UIntPtr)Unsafe.AsPointer(ref segment)));
		}

		public void AddBaseline(IList<string> resources)
		{
			((CutsceneResourceManifest)(this)).AddBaselineResources((IList<string>)(resources));
		}

		public unsafe void AddBaselineResource(string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((HashSet<string>)(m_resources)).Add((string)(path));
					if (((HashSet<string>)(m_baselineResources)).Add((string)(path)))
					{
						num = 1;
						break;
					}
					return;
				default:
					if (!string.IsNullOrEmpty(path))
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>.ValueCollection.Enumerator enumerator = ((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>)(m_segments)).Values.GetEnumerator();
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
									if (!((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>.ValueCollection.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							((CutsceneResourceSegment)(((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>.ValueCollection.Enumerator*)((nint)(&enumerator)))->Current)).RemoveResource((string)(path));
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

		public void AddSegment(int segmentIndex, IList<string> resources)
		{
			if (resources == null)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < resources.Count)
					{
						num = 2;
						continue;
					}
					return;
				default:
					num2 = 0;
					break;
				case 2:
					((CutsceneResourceManifest)(this)).AddSegmentResource((segmentIndex), (string)(resources[num2]));
					num2 += 1;
					break;
				}
				num = 0;
			}
		}

		public void AddResourceAtTime(float time, string path)
		{
			((CutsceneResourceManifest)(this)).AddSegmentResource((CutsceneResourceManifest.GetSegmentIndex((time))), (string)(path));
		}

		public void AddResourceRange(float startTime, float endTime, string path)
		{
			CutsceneResourceManifest.AddRange((startTime), (endTime), (Action<int>)((Action<int>)((int segmentIndex) =>
			{
				((CutsceneResourceManifest)(this)).AddSegmentResource((segmentIndex), (string)(path));
			})));
		}

		public void AddRange(float startTime, float endTime, IList<string> resources)
		{
			CutsceneResourceManifest.AddRange((startTime), (endTime), (Action<int>)((Action<int>)((int segmentIndex) =>
			{
				((CutsceneResourceManifest)(this)).AddSegment((segmentIndex), (IList<string>)(resources));
			})));
		}

		public void AddPooledCharacterId(int characterId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (characterId > 0)
					{
						break;
					}
					return;
				case 1:
					((HashSet<int>)(m_pooledCharacterIds)).Add((characterId));
					return;
				}
				num = 1;
			}
		}

		public unsafe void AppendInitialResources(List<string> resources)
		{
			int num = 0;
			CutsceneResourceSegment cutsceneResourceSegment = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					CutsceneResourceManifest.AppendUnique((List<string>)(resources), (HashSet<string>)(((CutsceneResourceSegment)(cutsceneResourceSegment)).Resources));
					return;
				}
				CutsceneResourceManifest.AppendUnique((List<string>)(resources), (HashSet<string>)(m_baselineResources));
				if (((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>)(m_segments)).TryGetValue((0), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment))))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe void MergeFrom(CutsceneResourceManifest other)
		{
			if (other == null)
			{
				return;
			}
			switch (0)
			{
			}
			HashSet<string>.Enumerator enumerator = ((CutsceneResourceManifest)(other)).BaselineResources.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0074:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_003f;
						}
						string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
						((CutsceneResourceManifest)(this)).AddBaselineResource((string)(text));
						goto IL_0074;
						continue;
						end_IL_003f:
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
			using (IEnumerator<KeyValuePair<int, CutsceneResourceSegment>> enumerator2 = ((CutsceneResourceManifest)(other)).Segments.GetEnumerator())
			{
				while (true)
				{
					switch (0)
					{
					default:
					{
						if (!enumerator2.MoveNext())
						{
							break;
						}
						switch (0)
						{
						}
						KeyValuePair<int, CutsceneResourceSegment> current = enumerator2.Current;
						enumerator = ((CutsceneResourceSegment)(current.Value)).Resources.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0146:
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0135;
									}
									string text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									((CutsceneResourceManifest)(this)).AddSegmentResource((current.Key), (string)(text2));
									goto IL_0146;
									continue;
									end_IL_0135:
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
						continue;
					}
					}
					break;
				}
			}
			switch (0)
			{
			}
			((HashSet<int>)(m_pooledCharacterIds)).UnionWith((IEnumerable<int>)(((CutsceneResourceManifest)(other)).PooledCharacterIds));
		}

		private void AddBaselineResources(IList<string> paths)
		{
			if (paths == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_274_default;
			__obf_state_274_default:
				num2 = 0;
				goto IL_003f;
			__obf_state_274_1:
				((CutsceneResourceManifest)(this)).AddBaselineResource((string)(paths[num2]));
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_003f;
			__obf_state_274_0:
				{
					if (num2 < paths.Count)
					{
						goto __obf_state_274_1;
					}
					return;
				}
			IL_003f:
				goto __obf_state_274_0;


		}

		private void AddSegmentResource(int segmentIndex, string path)
		{
						goto __obf_state_275_default;
			__obf_state_275_default:
				if (string.IsNullOrEmpty(path))
				{
					return;
				}
				goto __obf_state_275_2;
			__obf_state_275_2:
				if (((HashSet<string>)(m_baselineResources)).Contains((string)(path)))
				{
					return;
				}
				goto __obf_state_275_0;
			__obf_state_275_0:
				segmentIndex = Math.Max(0, segmentIndex);
				((HashSet<string>)(m_resources)).Add((string)(path));
				((CutsceneResourceSegment)(((CutsceneResourceManifest)(this)).GetOrCreateSegment((segmentIndex)))).AddResource((string)(path));
				return;


		}

		private static void AddRange(float startTime, float endTime, Action<int> addSegment)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_276_default;
			__obf_state_276_default:
				{
					int num4 = CutsceneResourceManifest.GetSegmentIndex((startTime));
					num3 = Math.Max(num4, CutsceneResourceManifest.GetSegmentIndex((endTime)));
					num2 = num4;
					goto IL_0022;
				}
			__obf_state_276_0:
				if (num2 > num3)
				{
					return;
				}
				goto __obf_state_276_1;
			__obf_state_276_1:
				{
					addSegment(num2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_276_0;


		}

		private unsafe CutsceneResourceSegment GetOrCreateSegment(int segmentIndex)
		{
			int num = 1;
			CutsceneResourceSegment cutsceneResourceSegment = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>)(m_segments)).TryGetValue((segmentIndex), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment))))
					{
						goto IL_002d;
					}
					break;
				case 0:
					cutsceneResourceSegment = new CutsceneResourceSegment();
					((System.Collections.Generic.SortedDictionary<int, CutsceneResourceSegment>)(m_segments)).Add((segmentIndex), (CutsceneResourceSegment)(cutsceneResourceSegment));
					break;
				}
				break;
				IL_002d:
				num = 0;
			}
			return cutsceneResourceSegment;
		}

		private unsafe static void AppendUnique(List<string> target, HashSet<string> source)
		{
			if (target == null || source == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = source.GetEnumerator();
				try
				{
					string text = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!target.Contains(text))
								{
									num = 2;
									continue;
								}
								break;
							default:
								text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!string.IsNullOrEmpty(text))
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								target.Add(text);
								break;
							case 0:
								if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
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
}
