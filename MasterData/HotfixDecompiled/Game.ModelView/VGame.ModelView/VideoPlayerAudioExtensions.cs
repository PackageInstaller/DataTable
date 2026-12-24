namespace VGame.ModelView
{
	public static class VideoPlayerAudioExtensions
	{
		public static void Play(this VideoPlayer videoPlayer, int soundId, HashSet<ulong> sndInstances = null)
		{
			((VideoPlayer)(videoPlayer)).Play();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((soundId), (HashSet<ulong>)(sndInstances), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		public unsafe static void Resume(this VideoPlayer videoPlayer, HashSet<ulong> sndInstances = null)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VideoPlayer)(videoPlayer)).Play();
					if (sndInstances == null)
					{
						return;
					}
					break;
				case 0:
				{
					HashSet<ulong>.Enumerator enumerator = sndInstances.GetEnumerator();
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
									if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							ulong num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
							((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((num2), (((byte)(1))) != 0);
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
				num = 0;
			}
		}

		public unsafe static void Pause(this VideoPlayer videoPlayer, HashSet<ulong> sndInstances = null, bool clearWwise = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VideoPlayer)(videoPlayer)).Pause();
					goto IL_0057;
				default:
					if (((Behaviour)(videoPlayer)).isActiveAndEnabled)
					{
						num = 0;
						break;
					}
					goto IL_0057;
				case 1:
					{
						HashSet<ulong>.Enumerator enumerator = sndInstances.GetEnumerator();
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
										if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								ulong num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
								((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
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
					IL_0057:
					if (sndInstances != null && !clearWwise)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		public unsafe static void Stop(this VideoPlayer videoPlayer, HashSet<ulong> sndInstances = null)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VideoPlayer)(videoPlayer)).Pause();
					((VideoPlayer)(videoPlayer)).Stop();
					goto IL_0043;
				default:
					if (((Behaviour)(videoPlayer)).isActiveAndEnabled)
					{
						num = 0;
						break;
					}
					goto IL_0043;
				case 1:
					{
						HashSet<ulong>.Enumerator enumerator = sndInstances.GetEnumerator();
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
										if (!((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								ulong num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
								((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((num2), (((byte)(1))) != 0);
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
					IL_0043:
					if (sndInstances == null)
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}
	}
}
