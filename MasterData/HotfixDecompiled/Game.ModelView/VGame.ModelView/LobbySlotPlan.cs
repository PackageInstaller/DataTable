namespace VGame.ModelView
{
	public class LobbySlotPlan
	{
		public struct SlotData
		{
			public int PerformID;

			public float CameraIdleLength;

			public LobbySlotFlow Flow;

			public bool IsLobbyLive;

			public int LogicCharacterID;

			public int AvatarStoryID
			{
				get
				{
					int num = 2;
					LobbyPersonalStoryAvatarFlow lobbyPersonalStoryAvatarFlow = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							return 0;
						case 0:
							return ((LobbyPersonalStoryAvatarFlow)(lobbyPersonalStoryAvatarFlow)).StoryID;
						}
						lobbyPersonalStoryAvatarFlow = Flow as LobbyPersonalStoryAvatarFlow;
						num = ((lobbyPersonalStoryAvatarFlow != null) ? 0 : 1);
					}
				}
			}

			public bool IsStoryAvatar
			{
				get
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							return ((LobbySlotFlow)(Flow)).IsAvatar;
						case 0:
							return (byte)(0) != 0;
						}
						num = ((Flow != null) ? 2 : 0);
					}
				}
			}

			public bool HasClickStory
			{
				get
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							return ((LobbySlotFlow)(Flow)).HasClickStory;
						case 1:
							return (byte)(0) != 0;
						}
						num = ((Flow == null) ? 1 : 2);
					}
				}
			}
		}

		private readonly Dictionary<int, SlotData> _slots = new Dictionary<int, SlotData>();

		public bool AvatarTransitionRunning;

		public int CharacterCount;

		public float Show0CameraSwitchTime;

		public float? Show0CameraIdlePhase;

		public void SetSlot(int slotIndex, int performID, LobbySlotFlow flow = null, float cameraIdleLength = 0f, bool isLobbyLive = false, int logicCharacterID = 0)
		{
			_slots[slotIndex] = new SlotData
			{
				PerformID = performID,
				Flow = flow,
				CameraIdleLength = cameraIdleLength,
				IsLobbyLive = isLobbyLive,
				LogicCharacterID = logicCharacterID
			};
		}

		public bool TryGetSlot(int slotIndex, out SlotData data)
		{
			return _slots.TryGetValue(slotIndex, out data);
		}

		public unsafe bool TryGetStoryAvatarSlot(out int slotIndex)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, SlotData>.Enumerator enumerator = _slots.GetEnumerator();
				try
				{
					KeyValuePair<int, SlotData> current = default;
					while (true)
					{
						IL_0067:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0035;
								}
								num = 0;
								continue;
							case 2:
								slotIndex = current.Key;
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							current = enumerator.Current;
							SlotData value = current.Value;
							if (((LobbySlotPlan.SlotData*)((nint)(&value)))->IsStoryAvatar)
							{
								num = 2;
								continue;
							}
							goto IL_0067;
							continue;
							end_IL_0035:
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
					slotIndex = -1;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
			}
		}

		public bool TryGetSlotByFlow<TFlow>(out int slotIndex) where TFlow : LobbySlotFlow
		{
			foreach (KeyValuePair<int, SlotData> slot in _slots)
			{
				if (slot.Value.Flow is TFlow)
				{
					slotIndex = slot.Key;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			slotIndex = -1;
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public unsafe bool ContainsStoryAvatar(List<int> slotIndices)
		{
			switch ((slotIndices == null) ? 0 : 1)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
			{
				List<int>.Enumerator enumerator = slotIndices.GetEnumerator();
				try
				{
					SlotData slotData = default;
					while (true)
					{
						IL_0072:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								int current = enumerator.Current;
								if (((LobbySlotPlan)(this)).TryGetSlot((current), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 0:
								if (((LobbySlotPlan.SlotData*)((nint)(&slotData)))->IsStoryAvatar)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0059;
							case 3:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							goto IL_0072;
							continue;
							end_IL_0059:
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
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}
	}
}
