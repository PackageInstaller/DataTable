namespace VGame.ModelView
{
	public sealed class StageAudioPlayer
	{
		private readonly List<ulong> _instances = new List<ulong>();

		private readonly HashSet<string> _setStateGroups = new HashSet<string>();

		private readonly List<ulong> _leaveInstances = new List<ulong>();

		private readonly List<string> _leaveStateGroups = new List<string>();

		private ulong _lastVoice;

		private IPCharacterEnum _ip;

		private string _cam;

		private static VGameAudioManager Audio => VGameAudioManager.Instance;

		public string Cam => _cam;

		public IPCharacterEnum Ip => _ip;

		public bool HasState => ((HashSet<string>)(_setStateGroups)).Count > 0;

		public void Enter(IPCharacterEnum ip, string cam)
		{
			int num = 1;
			StageAudioPlayer stageAudioPlayer3 = default;
			int num4 = default;
			object obj4 = default;
			CCharacterDetailAudio cCharacterDetailAudio = default;
			StageAudioPlayer stageAudioPlayer = default;
			int num2 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				StageAudioPlayer stageAudioPlayer2;
				int num3;
				object obj3;
				object obj5;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(cam))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (cam == _cam)
					{
						num = 3;
						break;
					}
					goto IL_0092;
				case 5:
					stageAudioPlayer2 = stageAudioPlayer3;
					num3 = num4;
					obj3 = obj4;
					obj5 = null;
					goto IL_00c8;
				case 4:
				{
					CCharacterDetailAudio cCharacterDetailAudio2 = StageAudioTable.Find((IPCharacterEnum)((int)ip), (string)(cam));
					if (cCharacterDetailAudio2 == null)
					{
						cCharacterDetailAudio = cCharacterDetailAudio2;
						obj4 = cam;
						num4 = (int)ip;
						stageAudioPlayer3 = this;
						num = 5;
					}
					else
					{
						cCharacterDetailAudio = cCharacterDetailAudio2;
						obj4 = cam;
						num4 = (int)ip;
						stageAudioPlayer3 = this;
						num = 0;
					}
					break;
				}
				case 0:
					stageAudioPlayer2 = stageAudioPlayer3;
					num3 = num4;
					obj3 = obj4;
					obj5 = ((CCharacterDetailAudio)(cCharacterDetailAudio)).AudioList;
					goto IL_00c8;
				case 3:
					if (ip == _ip)
					{
						return;
					}
					goto IL_0092;
				case 6:
					{
						((StageAudioPlayer)(stageAudioPlayer)).SwitchTo((IPCharacterEnum)(num2), (string)(obj), (IReadOnlyList<CStageAudioAction>)(obj2));
						return;
					}
					IL_0092:
					num = 4;
					break;
					IL_00c8:
					obj2 = obj5;
					obj = obj3;
					num2 = num3;
					stageAudioPlayer = stageAudioPlayer2;
					num = 6;
					break;
				}
			}
		}

		public void Enter(StageAudioRowView row)
		{
			((StageAudioPlayer)(this)).Enter((StageAudioRowView)(row), (0));
		}

		public void Enter(StageAudioRowView row, int offsetMs)
		{
			object obj = row?.Cam;
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (text == _cam)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((StageAudioPlayer)(this)).SwitchTo((IPCharacterEnum)((int)_ip), (string)(text), (List<StageAudioActionView>)(row.Actions), (offsetMs));
					return;
				}
				text = (string)obj;
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				num = 1;
			}
		}

		public void Reenter(IPCharacterEnum ip)
		{
			int num = 3;
			StageAudioPlayer stageAudioPlayer3 = default;
			int num4 = default;
			object obj4 = default;
			CCharacterDetailAudio cCharacterDetailAudio = default;
			StageAudioPlayer stageAudioPlayer = default;
			int num2 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				StageAudioPlayer stageAudioPlayer2;
				int num3;
				object obj3;
				object obj5;
				switch (num)
				{
				case 4:
					stageAudioPlayer2 = stageAudioPlayer3;
					num3 = num4;
					obj3 = obj4;
					obj5 = null;
					goto IL_00e4;
				case 2:
					((StageAudioPlayer)(this)).ForgetAll();
					_leaveStateGroups.Clear();
					_ip = ip;
					return;
				case 0:
					num = ((!string.IsNullOrEmpty(_cam)) ? 1 : 2);
					break;
				case 1:
				{
					string cam = _cam;
					CCharacterDetailAudio cCharacterDetailAudio2 = StageAudioTable.Find((IPCharacterEnum)((int)ip), (string)(_cam));
					if (cCharacterDetailAudio2 == null)
					{
						cCharacterDetailAudio = cCharacterDetailAudio2;
						obj4 = cam;
						num4 = (int)ip;
						stageAudioPlayer3 = this;
						num = 4;
					}
					else
					{
						cCharacterDetailAudio = cCharacterDetailAudio2;
						obj4 = cam;
						num4 = (int)ip;
						stageAudioPlayer3 = this;
						num = 5;
					}
					break;
				}
				default:
					if (ip == _ip)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					stageAudioPlayer2 = stageAudioPlayer3;
					num3 = num4;
					obj3 = obj4;
					obj5 = ((CCharacterDetailAudio)(cCharacterDetailAudio)).AudioList;
					goto IL_00e4;
				case 6:
					{
						((StageAudioPlayer)(stageAudioPlayer)).SwitchTo((IPCharacterEnum)(num2), (string)(obj), (IReadOnlyList<CStageAudioAction>)(obj2));
						return;
					}
					IL_00e4:
					obj2 = obj5;
					obj = obj3;
					num2 = num3;
					stageAudioPlayer = stageAudioPlayer2;
					num = 6;
					break;
				}
			}
		}

		public void Leave()
		{
			((StageAudioPlayer)(this)).ApplyLeaveStops((List<string>)(null));
			_cam = null;
		}

		public unsafe void StopAll(string preserveStateGroup = null)
		{
			switch (0)
			{
			}
			_cam = null;
			((StageAudioPlayer)(this)).ForgetAll();
			_leaveStateGroups.Clear();
			HashSet<string>.Enumerator enumerator = _setStateGroups.GetEnumerator();
			try
			{
				string text = default;
				while (true)
				{
					IL_006f:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								goto end_IL_004b;
							}
							num = 2;
							continue;
						case 1:
							StageAudioPlayer.SetState((string)(text), (string)("None"));
							break;
						default:
							text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
							if (!string.Equals(text, preserveStateGroup, (StringComparison)5))
							{
								num = 1;
								continue;
							}
							break;
						}
						goto IL_006f;
						continue;
						end_IL_004b:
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
			((HashSet<string>)(_setStateGroups)).Clear();
			_ip = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
		}

		private void SwitchTo(IPCharacterEnum ip, string cam, IReadOnlyList<CStageAudioAction> actions)
		{
			int num = 1;
			StageAudioPlayer stageAudioPlayer14 = default;
			object obj35 = default;
			object obj36 = default;
			CStageAudioAction current = default;
			StageAudioPlayer stageAudioPlayer8 = default;
			StageAudioPlayer stageAudioPlayer16 = default;
			object obj39 = default;
			object obj9 = default;
			StageAudioPlayer stageAudioPlayer4 = default;
			StageAudioPlayer stageAudioPlayer11 = default;
			object obj30 = default;
			object obj28 = default;
			object obj26 = default;
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			StageAudioPlayer stageAudioPlayer2 = default;
			StageAudioPlayer stageAudioPlayer6 = default;
			object obj16 = default;
			object obj15 = default;
			object obj14 = default;
			object obj13 = default;
			object obj25 = default;
			object obj23 = default;
			object obj21 = default;
			object obj19 = default;
			StageAudioPlayer stageAudioPlayer10 = default;
			StageAudioPlayer stageAudioPlayer5 = default;
			object obj12 = default;
			object obj11 = default;
			int num3 = default;
			object obj45 = default;
			object obj46 = default;
			object obj47 = default;
			object obj48 = default;
			StageAudioPlayer stageAudioPlayer19 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((StageAudioPlayer)(this)).ApplyIpChange((IPCharacterEnum)((int)ip));
					List<string> list = StageAudioPlayer.CollectStateGroups((IReadOnlyList<CStageAudioAction>)(actions));
					((StageAudioPlayer)(this)).ApplyLeaveStops((List<string>)(list));
					((StageAudioPlayer)(this)).PruneFinished();
					_cam = cam;
					if (actions != null)
					{
						break;
					}
					return;
				}
				case 0:
				{
					using IEnumerator<CStageAudioAction> enumerator = actions.GetEnumerator();
					while (true)
					{
						num = 9;
						while (true)
						{
							StageAudioPlayer stageAudioPlayer12;
							object obj31;
							object obj29;
							object obj27;
							StageAudioPlayer stageAudioPlayer7;
							object obj17;
							StageAudioPlayer stageAudioPlayer9;
							object obj18;
							object obj20;
							object obj22;
							object obj24;
							int num2;
							StageAudioPlayer stageAudioPlayer;
							object obj;
							object obj3;
							object obj5;
							object obj7;
							StageAudioPlayer stageAudioPlayer3;
							object obj8;
							object obj10;
							switch (num)
							{
							case 8:
								stageAudioPlayer12 = stageAudioPlayer14;
								obj31 = obj35;
								obj29 = obj36;
								obj27 = ((CStageAudioAction)(current)).StateGroup;
								goto IL_02a8;
							case 10:
								stageAudioPlayer7 = stageAudioPlayer8;
								obj17 = null;
								goto IL_0248;
							case 16:
							{
								StageAudioPlayer stageAudioPlayer18 = stageAudioPlayer16;
								object obj44 = obj39;
								if (current == null)
								{
									obj9 = obj44;
									stageAudioPlayer4 = stageAudioPlayer18;
									num = 15;
								}
								else
								{
									obj9 = obj44;
									stageAudioPlayer4 = stageAudioPlayer18;
									num = 11;
								}
								continue;
							}
							case 3:
							{
								StageAudioPlayer stageAudioPlayer13 = stageAudioPlayer11;
								object obj32 = obj30;
								object obj33 = obj28;
								object obj34 = obj26;
								if (current == null)
								{
									obj6 = obj34;
									obj4 = obj33;
									obj2 = obj32;
									stageAudioPlayer2 = stageAudioPlayer13;
									num = 5;
								}
								else
								{
									obj6 = obj34;
									obj4 = obj33;
									obj2 = obj32;
									stageAudioPlayer2 = stageAudioPlayer13;
									num = 2;
								}
								continue;
							}
							case 9:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
							{
								StageAudioPlayer stageAudioPlayer17 = stageAudioPlayer6;
								object obj40 = obj16;
								object obj41 = obj15;
								object obj42 = obj14;
								object obj43 = obj13;
								if (current == null)
								{
									obj25 = obj43;
									obj23 = obj42;
									obj21 = obj41;
									obj19 = obj40;
									stageAudioPlayer10 = stageAudioPlayer17;
									num = 7;
								}
								else
								{
									obj25 = obj43;
									obj23 = obj42;
									obj21 = obj41;
									obj19 = obj40;
									stageAudioPlayer10 = stageAudioPlayer17;
									num = 6;
								}
								continue;
							}
							case 4:
							{
								StageAudioPlayer stageAudioPlayer15 = stageAudioPlayer5;
								object obj37 = obj12;
								object obj38 = obj11;
								if (current == null)
								{
									obj36 = obj38;
									obj35 = obj37;
									stageAudioPlayer14 = stageAudioPlayer15;
									num = 12;
								}
								else
								{
									obj36 = obj38;
									obj35 = obj37;
									stageAudioPlayer14 = stageAudioPlayer15;
									num = 8;
								}
								continue;
							}
							case 12:
								stageAudioPlayer12 = stageAudioPlayer14;
								obj31 = obj35;
								obj29 = obj36;
								obj27 = null;
								goto IL_02a8;
							case 7:
								stageAudioPlayer9 = stageAudioPlayer10;
								obj18 = obj19;
								obj20 = obj21;
								obj22 = obj23;
								obj24 = obj25;
								num2 = ExprUtility.Multiply((-1691519837), (0));
								break;
							default:
								current = enumerator.Current;
								if (current == null)
								{
									stageAudioPlayer8 = this;
									num = 10;
								}
								else
								{
									stageAudioPlayer8 = this;
									num = 13;
								}
								continue;
							case 6:
								stageAudioPlayer9 = stageAudioPlayer10;
								obj18 = obj19;
								obj20 = obj21;
								obj22 = obj23;
								obj24 = obj25;
								num2 = (((CStageAudioAction)(current)).StopOnLeave ? 1 : 0);
								break;
							case 13:
								stageAudioPlayer7 = stageAudioPlayer8;
								obj17 = ((CStageAudioAction)(current)).Type;
								goto IL_0248;
							case 5:
								stageAudioPlayer = stageAudioPlayer2;
								obj = obj2;
								obj3 = obj4;
								obj5 = obj6;
								obj7 = null;
								goto IL_02e1;
							case 11:
								stageAudioPlayer3 = stageAudioPlayer4;
								obj8 = obj9;
								obj10 = ((CStageAudioAction)(current)).EventName;
								goto IL_0275;
							case 15:
								stageAudioPlayer3 = stageAudioPlayer4;
								obj8 = obj9;
								obj10 = null;
								goto IL_0275;
							case 14:
								goto end_IL_0076;
							case 2:
								{
									stageAudioPlayer = stageAudioPlayer2;
									obj = obj2;
									obj3 = obj4;
									obj5 = obj6;
									obj7 = ((CStageAudioAction)(current)).StateName;
									goto IL_02e1;
								}
								IL_0275:
								obj11 = obj10;
								obj12 = obj8;
								stageAudioPlayer5 = stageAudioPlayer3;
								num = 4;
								continue;
								IL_02e1:
								obj13 = obj7;
								obj14 = obj5;
								obj15 = obj3;
								obj16 = obj;
								stageAudioPlayer6 = stageAudioPlayer;
								num = 0;
								continue;
								IL_02a8:
								obj26 = obj27;
								obj28 = obj29;
								obj30 = obj31;
								stageAudioPlayer11 = stageAudioPlayer12;
								num = 3;
								continue;
								IL_0248:
								obj39 = obj17;
								stageAudioPlayer16 = stageAudioPlayer7;
								num = 16;
								continue;
							}
							num3 = num2;
							obj45 = obj24;
							obj46 = obj22;
							obj47 = obj20;
							obj48 = obj18;
							stageAudioPlayer19 = stageAudioPlayer9;
							num = 14;
							continue;
							end_IL_0076:
							break;
						}
						((StageAudioPlayer)(stageAudioPlayer19)).Execute((string)(obj48), (string)(obj47), (string)(obj46), (string)(obj45), (((byte)num3)) != 0, (ExprUtility.Multiply((-1691519837), (0))));
					}
				}
				}
				num = 0;
			}
		}

		private void SwitchTo(IPCharacterEnum ip, string cam, List<StageAudioActionView> actions, int offsetMs)
		{
			int num = 1;
			StageAudioPlayer stageAudioPlayer17 = default;
			object obj41 = default;
			StageAudioActionView current = default;
			object obj22 = default;
			StageAudioPlayer stageAudioPlayer11 = default;
			StageAudioPlayer stageAudioPlayer14 = default;
			object obj35 = default;
			object obj34 = default;
			object obj33 = default;
			object obj32 = default;
			StageAudioPlayer stageAudioPlayer3 = default;
			object obj6 = default;
			object obj5 = default;
			StageAudioPlayer stageAudioPlayer6 = default;
			StageAudioPlayer stageAudioPlayer8 = default;
			object obj14 = default;
			object obj16 = default;
			object obj18 = default;
			StageAudioPlayer stageAudioPlayer4 = default;
			object obj11 = default;
			object obj9 = default;
			object obj7 = default;
			StageAudioPlayer stageAudioPlayer13 = default;
			object obj25 = default;
			object obj27 = default;
			object obj29 = default;
			object obj31 = default;
			StageAudioPlayer stageAudioPlayer2 = default;
			object obj2 = default;
			object obj4 = default;
			int num3 = default;
			object obj45 = default;
			object obj46 = default;
			object obj47 = default;
			object obj48 = default;
			StageAudioPlayer stageAudioPlayer19 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((StageAudioPlayer)(this)).ApplyIpChange((IPCharacterEnum)((int)ip));
					List<string> list = StageAudioPlayer.CollectStateGroups((List<StageAudioActionView>)(actions));
					((StageAudioPlayer)(this)).ApplyLeaveStops((List<string>)(list));
					((StageAudioPlayer)(this)).PruneFinished();
					_cam = cam;
					if (actions != null)
					{
						break;
					}
					return;
				}
				case 0:
				{
					List<StageAudioActionView>.Enumerator enumerator = actions.GetEnumerator();
					try
					{
						while (true)
						{
							num = 8;
							while (true)
							{
								StageAudioPlayer stageAudioPlayer15;
								object obj36;
								object obj37;
								object obj38;
								object obj39;
								int num2;
								StageAudioPlayer stageAudioPlayer5;
								object obj12;
								object obj10;
								object obj8;
								StageAudioPlayer stageAudioPlayer7;
								object obj13;
								object obj15;
								object obj17;
								object obj19;
								StageAudioPlayer stageAudioPlayer9;
								object obj20;
								StageAudioPlayer stageAudioPlayer10;
								object obj21;
								object obj23;
								switch (num)
								{
								case 3:
								{
									StageAudioPlayer stageAudioPlayer16 = stageAudioPlayer17;
									object obj40 = obj41;
									if (current == null)
									{
										obj22 = obj40;
										stageAudioPlayer11 = stageAudioPlayer16;
										num = 15;
									}
									else
									{
										obj22 = obj40;
										stageAudioPlayer11 = stageAudioPlayer16;
										num = 11;
									}
									continue;
								}
								case 5:
									stageAudioPlayer15 = stageAudioPlayer14;
									obj36 = obj35;
									obj37 = obj34;
									obj38 = obj33;
									obj39 = obj32;
									num2 = (current.StopOnLeave ? 1 : 0);
									break;
								case 13:
									stageAudioPlayer5 = stageAudioPlayer3;
									obj12 = obj6;
									obj10 = obj5;
									obj8 = current.StateGroup;
									goto IL_026a;
								case 2:
									stageAudioPlayer15 = stageAudioPlayer14;
									obj36 = obj35;
									obj37 = obj34;
									obj38 = obj33;
									obj39 = obj32;
									num2 = 0;
									break;
								default:
									current = enumerator.Current;
									if (current == null)
									{
										stageAudioPlayer6 = this;
										num = 14;
									}
									else
									{
										stageAudioPlayer6 = this;
										num = 7;
									}
									continue;
								case 8:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 16;
									continue;
								case 6:
									stageAudioPlayer7 = stageAudioPlayer8;
									obj13 = obj14;
									obj15 = obj16;
									obj17 = obj18;
									obj19 = null;
									goto IL_02a3;
								case 0:
								{
									StageAudioPlayer stageAudioPlayer18 = stageAudioPlayer4;
									object obj42 = obj11;
									object obj43 = obj9;
									object obj44 = obj7;
									if (current == null)
									{
										obj18 = obj44;
										obj16 = obj43;
										obj14 = obj42;
										stageAudioPlayer8 = stageAudioPlayer18;
										num = 6;
									}
									else
									{
										obj18 = obj44;
										obj16 = obj43;
										obj14 = obj42;
										stageAudioPlayer8 = stageAudioPlayer18;
										num = 12;
									}
									continue;
								}
								case 4:
									goto end_IL_0076;
								case 7:
									stageAudioPlayer9 = stageAudioPlayer6;
									obj20 = current.Type;
									goto IL_020a;
								case 15:
									stageAudioPlayer10 = stageAudioPlayer11;
									obj21 = obj22;
									obj23 = null;
									goto IL_0237;
								case 9:
								{
									StageAudioPlayer stageAudioPlayer12 = stageAudioPlayer13;
									object obj24 = obj25;
									object obj26 = obj27;
									object obj28 = obj29;
									object obj30 = obj31;
									if (current == null)
									{
										obj32 = obj30;
										obj33 = obj28;
										obj34 = obj26;
										obj35 = obj24;
										stageAudioPlayer14 = stageAudioPlayer12;
										num = 2;
									}
									else
									{
										obj32 = obj30;
										obj33 = obj28;
										obj34 = obj26;
										obj35 = obj24;
										stageAudioPlayer14 = stageAudioPlayer12;
										num = 5;
									}
									continue;
								}
								case 10:
									stageAudioPlayer5 = stageAudioPlayer3;
									obj12 = obj6;
									obj10 = obj5;
									obj8 = null;
									goto IL_026a;
								case 11:
									stageAudioPlayer10 = stageAudioPlayer11;
									obj21 = obj22;
									obj23 = current.EventName;
									goto IL_0237;
								case 14:
									stageAudioPlayer9 = stageAudioPlayer6;
									obj20 = null;
									goto IL_020a;
								case 12:
									stageAudioPlayer7 = stageAudioPlayer8;
									obj13 = obj14;
									obj15 = obj16;
									obj17 = obj18;
									obj19 = current.StateName;
									goto IL_02a3;
								case 1:
									{
										StageAudioPlayer stageAudioPlayer = stageAudioPlayer2;
										object obj = obj2;
										object obj3 = obj4;
										if (current == null)
										{
											obj5 = obj3;
											obj6 = obj;
											stageAudioPlayer3 = stageAudioPlayer;
											num = 10;
										}
										else
										{
											obj5 = obj3;
											obj6 = obj;
											stageAudioPlayer3 = stageAudioPlayer;
											num = 13;
										}
										continue;
									}
									IL_026a:
									obj7 = obj8;
									obj9 = obj10;
									obj11 = obj12;
									stageAudioPlayer4 = stageAudioPlayer5;
									num = 0;
									continue;
									IL_0237:
									obj4 = obj23;
									obj2 = obj21;
									stageAudioPlayer2 = stageAudioPlayer10;
									num = 1;
									continue;
									IL_020a:
									obj41 = obj20;
									stageAudioPlayer17 = stageAudioPlayer9;
									num = 3;
									continue;
									IL_02a3:
									obj31 = obj19;
									obj29 = obj17;
									obj27 = obj15;
									obj25 = obj13;
									stageAudioPlayer13 = stageAudioPlayer7;
									num = 9;
									continue;
								}
								num3 = num2;
								obj45 = obj39;
								obj46 = obj38;
								obj47 = obj37;
								obj48 = obj36;
								stageAudioPlayer19 = stageAudioPlayer15;
								num = 4;
								continue;
								end_IL_0076:
								break;
							}
							((StageAudioPlayer)(stageAudioPlayer19)).Execute((string)(obj48), (string)(obj47), (string)(obj46), (string)(obj45), (((byte)num3)) != 0, (offsetMs));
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

		private void ApplyIpChange(IPCharacterEnum ip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (ip == _ip)
					{
						return;
					}
					break;
				case 1:
					((StageAudioPlayer)(this)).ForgetAll();
					_leaveStateGroups.Clear();
					_ip = ip;
					return;
				}
				num = 1;
			}
		}

		private void PruneFinished()
		{
			int num2 = default;
			VGameAudioManager vGameAudioManager = default;
			ulong num3 = default;
						goto __obf_state_1008_default;
			__obf_state_1008_1:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00cf;
			__obf_state_1008_6:
				vGameAudioManager = StageAudioPlayer.Audio;
				if (vGameAudioManager == null)
				{
					return;
				}
				goto __obf_state_1008_0;
			__obf_state_1008_3:
				if (!((VGameAudioManager)(vGameAudioManager)).IsValid((num3)))
				{
					goto IL_0062;
				}
				goto IL_00c4;
			__obf_state_1008_2:
				num3 = _instances[num2];
				if (num3 != 0L)
				{
					goto __obf_state_1008_3;
				}
				goto IL_0062;
			__obf_state_1008_default:
				if (_instances.Count != 0)
				{
					goto __obf_state_1008_6;
				}
				return;
			__obf_state_1008_4:
				((StageAudioPlayer)(this)).Forget((num3));
				goto IL_00c4;
			__obf_state_1008_7:
				if (num2 >= 0)
				{
					goto __obf_state_1008_2;
				}
				return;
			__obf_state_1008_0:
				{
					num2 = ExprUtility.Subtract((_instances.Count), (1));
					goto IL_00cf;
				}
			IL_00cf:
				goto __obf_state_1008_7;
			IL_0062:
				goto __obf_state_1008_4;
			IL_00c4:
				goto __obf_state_1008_1;


		}

		private static List<string> CollectStateGroups(IReadOnlyList<CStageAudioAction> actions)
		{
			int num = 1;
			List<string> list = default;
			CStageAudioAction current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<string>();
					if (actions == null)
					{
						return list;
					}
					break;
				case 0:
				{
					using IEnumerator<CStageAudioAction> enumerator = actions.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (!list.Contains(((CStageAudioAction)(current)).StateGroup))
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!string.IsNullOrEmpty(((CStageAudioAction)(current)).StateGroup))
								{
									num = 4;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								list.Add(((CStageAudioAction)(current)).StateGroup);
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return list;
							}
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private static List<string> CollectStateGroups(List<StageAudioActionView> actions)
		{
			int num = 0;
			List<string> list = default;
			StageAudioActionView current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<string>();
					if (actions == null)
					{
						return list;
					}
					break;
				case 1:
				{
					List<StageAudioActionView>.Enumerator enumerator = actions.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return list;
								case 2:
									if (!string.IsNullOrEmpty(current.StateGroup))
									{
										num = 3;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									list.Add(current.StateGroup);
									break;
								case 3:
									if (!list.Contains(current.StateGroup))
									{
										num = 4;
										continue;
									}
									break;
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
				num = 1;
			}
		}

		private void ApplyLeaveStops(List<string> incoming)
		{
			string text = default;
			string[] array2 = default;
			int num3 = default;
			ulong[] array = default;
			int num2 = default;
						goto __obf_state_1009_default;
			__obf_state_1009_1:
				text = array2[num3];
				if (incoming != null)
				{
					goto __obf_state_1009_10;
				}
				goto IL_00b4;
			__obf_state_1009_6:
				array2 = _leaveStateGroups.ToArray();
				_leaveStateGroups.Clear();
				num3 = 0;
				goto IL_0080;
			__obf_state_1009_5:
				num3 += 1;
				goto IL_0080;
			__obf_state_1009_3:
				StageAudioPlayer.SetState((string)(text), (string)("None"));
				((HashSet<string>)(_setStateGroups)).Remove((string)(text));
				goto IL_01d5;
			__obf_state_1009_4:
				if (_leaveStateGroups.Count > 0)
				{
					goto __obf_state_1009_6;
				}
				return;
			__obf_state_1009_10:
				if (!incoming.Contains(text))
				{
					goto IL_00b4;
				}
				goto IL_01d5;
			__obf_state_1009_7:
				if (num3 >= array2.Length)
				{
					return;
				}
				goto __obf_state_1009_1;
			__obf_state_1009_0:
				StageAudioPlayer.Stop((array[num2]));
				((StageAudioPlayer)(this)).Forget((array[num2]));
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00a8;
			__obf_state_1009_2:
				array = _leaveInstances.ToArray();
				_leaveInstances.Clear();
				num2 = 0;
				goto IL_00a8;
			__obf_state_1009_default:
				if (_leaveInstances.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1009_2;
				}
				goto IL_0163;
			__obf_state_1009_9:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_1009_0;
					}
					goto IL_0163;
				}
			IL_0080:
				goto __obf_state_1009_7;
			IL_0163:
				goto __obf_state_1009_4;
			IL_00a8:
				goto __obf_state_1009_9;
			IL_00b4:
				goto __obf_state_1009_3;
			IL_01d5:
				goto __obf_state_1009_5;


		}

		private void Execute(string type, string eventName, string stateGroup, string stateName, bool stopOnLeave, int offsetMs = 0)
		{
			int num = 13;
			object obj3 = default;
			object obj4 = default;
			object obj2 = default;
			VGameAudioManager vGameAudioManager = default;
			ulong num2 = default;
			SoundType soundType = default;
			while (true)
			{
				object obj;
				string text;
				switch (num)
				{
				case 10:
					StageAudioPlayer.SetState((string)(obj3), (string)(obj4));
					((HashSet<string>)(_setStateGroups)).Add((string)(stateGroup));
					if (!stopOnLeave)
					{
						return;
					}
					num = 11;
					break;
				default:
					num = ((!string.IsNullOrEmpty(stateGroup)) ? 17 : 4);
					break;
				case 4:
					if (!string.IsNullOrEmpty(eventName))
					{
						num = 15;
						break;
					}
					return;
				case 1:
					obj = obj2;
					text = stateName;
					goto IL_02cb;
				case 17:
					if (!string.IsNullOrEmpty(stateName))
					{
						obj2 = stateGroup;
						num = 1;
					}
					else
					{
						obj2 = stateGroup;
						num = 7;
					}
					break;
				case 7:
					obj = obj2;
					text = "None";
					goto IL_02cb;
				case 6:
					((VGameAudioManager)(vGameAudioManager)).SeekToMs((num2), (offsetMs), (((byte)(0))) != 0);
					goto IL_0293;
				case 3:
					_lastVoice = num2;
					goto IL_0242;
				case 14:
					soundType = StageAudioPlayer.TypeOf((string)(type));
					if (soundType == (SoundType)2)
					{
						num = 12;
						break;
					}
					goto IL_00dd;
				case 5:
					_leaveStateGroups.Add(stateGroup);
					return;
				case 0:
					_instances.Add(num2);
					if (stopOnLeave)
					{
						num = 16;
						break;
					}
					return;
				case 8:
					if (soundType == (SoundType)2)
					{
						num = 3;
						break;
					}
					goto IL_0242;
				case 12:
					if (_lastVoice != 0L)
					{
						num = 18;
						break;
					}
					goto IL_00dd;
				case 18:
					StageAudioPlayer.Stop((_lastVoice));
					((StageAudioPlayer)(this)).Forget((_lastVoice));
					goto IL_00dd;
				case 2:
					if (offsetMs > 0)
					{
						num = 6;
						break;
					}
					goto IL_0293;
				case 9:
					num2 = ((VGameAudioManager)(vGameAudioManager)).Play((SoundType)((int)soundType), (string)(eventName), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					if (num2 == 0L)
					{
						return;
					}
					num = 2;
					break;
				case 11:
					if (_leaveStateGroups.Contains(stateGroup))
					{
						return;
					}
					num = 5;
					break;
				case 16:
					_leaveInstances.Add(num2);
					return;
				case 15:
					{
						vGameAudioManager = StageAudioPlayer.Audio;
						if (vGameAudioManager != null)
						{
							num = 14;
							break;
						}
						return;
					}
					IL_0293:
					num = 8;
					break;
					IL_02cb:
					obj4 = text;
					obj3 = obj;
					num = 10;
					break;
					IL_00dd:
					num = 9;
					break;
					IL_0242:
					num = 0;
					break;
				}
			}
		}

		private void Forget(ulong id)
		{
			if (id == 0L)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_lastVoice = (ulong)(0);
					return;
				}
				_instances.Remove(id);
				_leaveInstances.Remove(id);
				if (_lastVoice == id)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ForgetAll()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= _instances.Count) ? 0 : 2);
					break;
				case 2:
					StageAudioPlayer.Stop((_instances[num2]));
					num2 += 1;
					goto IL_001e;
				default:
					num2 = 0;
					goto IL_001e;
				case 0:
					{
						_instances.Clear();
						_leaveInstances.Clear();
						_lastVoice = (ulong)ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_001e:
					num = 1;
					break;
				}
			}
		}

		public static SoundType TypeOf(string type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.Equals(type, "Voice", (StringComparison)5))
					{
						return (SoundType)2;
					}
					break;
				case 1:
					return (SoundType)ExprUtility.Multiply((-1691519837), (0));
				}
				num = 1;
			}
		}

		private static void SetState(string group, string state)
		{
			int num = 0;
			VGameAudioManager vGameAudioManager = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (string.IsNullOrEmpty(group))
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					VGameAudioManager vGameAudioManager2 = StageAudioPlayer.Audio;
					if (vGameAudioManager2 == null)
					{
						vGameAudioManager = vGameAudioManager2;
						num = 1;
					}
					else
					{
						vGameAudioManager = vGameAudioManager2;
						num = 3;
					}
					break;
				}
				case 3:
					((VGameAudioManager)(vGameAudioManager)).SetState((string)(group), (string)(state));
					return;
				}
			}
		}

		private static void Stop(ulong id)
		{
			int num = 2;
			VGameAudioManager vGameAudioManager = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameAudioManager)(vGameAudioManager)).StopSEF((id), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 1:
					if (((VGameAudioManager)(vGameAudioManager)).IsValid((id)))
					{
						num = 0;
						continue;
					}
					return;
				}
				vGameAudioManager = StageAudioPlayer.Audio;
				if (vGameAudioManager != null && id != 0L)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
