namespace StoryFlowSequencer
{
	internal static class StoryFlowProjectCharacterConfigAdapter
	{
		[CompilerGenerated]
		private sealed class <GetAnchorNames>d__4 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			private List<CEditorHangingBoneName>.Enumerator <>7__wrap1;

			string IEnumerator<string>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetAnchorNames>d__4(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 0:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((StoryFlowProjectCharacterConfigAdapter.<GetAnchorNames>d__4)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 2;
					int num2 = default;
					CEditorHangingBoneName current = default;
					List<CEditorHangingBoneName> list = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						default:
							num2 = <>1__state;
							num = ((num2 != 0) ? 5 : 6);
							break;
						case 0:
							obj = ((TbCEditorHangingBoneName)(((Tables)(CfgManager.tables)).TbCEditorHangingBoneName)).DataList;
							goto IL_0242;
						case 9:
							if (((Tables)(CfgManager.tables)).TbCEditorHangingBoneName == null)
							{
								goto IL_012a;
							}
							num = 0;
							break;
						case 4:
							if (!string.IsNullOrEmpty(((CEditorHangingBoneName)(current)).HangingName))
							{
								num = 12;
								break;
							}
							goto IL_0067;
						case 5:
							num = ((num2 != (1)) ? 14 : 1);
							break;
						case 3:
							current = <>7__wrap1.Current;
							if (current != null)
							{
								num = 4;
								break;
							}
							goto IL_0067;
						case 14:
							return (byte)(0) != 0;
						case 6:
							<>1__state = -1;
							if (CfgManager.tables != null)
							{
								num = 9;
								break;
							}
							goto IL_012a;
						case 7:
							<>7__wrap1 = list.GetEnumerator();
							<>1__state = -3;
							goto IL_0067;
						case 12:
							<>2__current = ((CEditorHangingBoneName)(current)).HangingName;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						case 10:
							list = (List<CEditorHangingBoneName>)obj2;
							num = ((list == null) ? 11 : 7);
							break;
						case 1:
							<>1__state = -3;
							goto IL_0067;
						case 8:
							num = ((!<>7__wrap1.MoveNext()) ? 13 : 3);
							break;
						case 11:
							return (byte)(0) != 0;
						case 13:
							{
								((StoryFlowProjectCharacterConfigAdapter.<GetAnchorNames>d__4)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0242:
							obj2 = obj;
							num = 10;
							break;
							IL_0067:
							num = 8;
							break;
							IL_012a:
							obj = null;
							goto IL_0242;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
						{
							num = 2;
							continue;
						}
						break;
					case 1:
						<>1__state = 0;
						return this;
					case 2:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 1;
							continue;
						}
						break;
					case 3:
						return new <GetAnchorNames>d__4(ExprUtility.Multiply((-1691519837), (0)));
					}
					num = 3;
				}
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<string>)(this)).GetEnumerator();
			}
		}

		private static readonly StoryFlowPlacementSlotOption[] PlacementSlotOptions;

		private const string PrefabSuffix = ".prefab";

		internal static StoryFlowActorPolymorphicIdentity ResolveActorPolymorphicIdentity(Transform clipTransform)
		{
			int num = 4;
			CharacterHostActorGroup characterHostActorGroup = default;
			StoryComponent storyComponent = default;
			StoryFlowActorPolymorphicIdentity result = default;
			CCharacter cCharacter = default;
			int num2 = default;
			CharacterTeamSlot characterTeamSlot = default;
			object obj2 = default;
			object obj4 = default;
			CIPCharacter cIPCharacter = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 12:
					if (((CharacterHostActorGroup)(characterHostActorGroup)).SlotId > 0)
					{
						num = 2;
						continue;
					}
					goto IL_020d;
				case 10:
					if (((StoryComponent)(storyComponent)).PreloadCharacterSlots != null)
					{
						num = 6;
						continue;
					}
					goto IL_020d;
				case 20:
					return default;
				case 11:
					result.ipCharacter = ((CCharacter)(cCharacter)).IpId;
					result.bodyType = ((CCharacter)(cCharacter)).BodyType;
					result.hasActorIdentity = (byte)(1) != 0;
					if (((Tables)(CfgManager.tables)).TbIPCharacter != null)
					{
						num = 7;
						continue;
					}
					break;
				case 21:
					num2 = ((CharacterHostActorGroup)(characterHostActorGroup)).CharacterId;
					if (num2 == 0)
					{
						num = 12;
						continue;
					}
					goto IL_020d;
				case 17:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 13 : 20);
					continue;
				case 1:
					characterTeamSlot = ((StoryComponent)(storyComponent)).PreloadCharacterSlots[ExprUtility.Subtract((((CharacterHostActorGroup)(characterHostActorGroup)).SlotId), (1))];
					if (characterTeamSlot != null)
					{
						num = 9;
						continue;
					}
					goto IL_020d;
				case 14:
					if (!(UnityEngine.Object)(((Transform)(clipTransform)).parent) != (UnityEngine.Object)(null))
					{
						goto IL_0088;
					}
					num = 16;
					continue;
				case 5:
					characterHostActorGroup = (CharacterHostActorGroup)obj2;
					num = ((!(UnityEngine.Object)(characterHostActorGroup) == (UnityEngine.Object)(null)) ? 21 : 15);
					continue;
				case 16:
					obj = ((UnityEngine.Component)(((Transform)(clipTransform)).parent)).GetComponent<CharacterHostActorGroup>();
					goto IL_0401;
				case 19:
					cCharacter = (CCharacter)obj4;
					if (cCharacter != null)
					{
						num = 11;
						continue;
					}
					return result;
				case 9:
					num2 = ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
					goto IL_020d;
				default:
					if ((UnityEngine.Object)(clipTransform) != (UnityEngine.Object)(null))
					{
						num = 14;
						continue;
					}
					goto IL_0088;
				case 18:
					if (((Tables)(CfgManager.tables)).TbCharacter != null)
					{
						num = 0;
						continue;
					}
					goto IL_00ba;
				case 15:
					return default;
				case 0:
					obj3 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					goto IL_040f;
				case 6:
					if (((CharacterHostActorGroup)(characterHostActorGroup)).SlotId <= ((StoryComponent)(storyComponent)).PreloadCharacterSlots.Count)
					{
						num = 1;
						continue;
					}
					goto IL_020d;
				case 13:
					result = new StoryFlowActorPolymorphicIdentity
					{
						characterId = num2
					};
					if (CfgManager.tables != null)
					{
						num = 18;
						continue;
					}
					goto IL_00ba;
				case 8:
					result.nature = ((CIPCharacter)(cIPCharacter)).CharacterNature;
					break;
				case 7:
					cIPCharacter = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)((int)((CCharacter)(cCharacter)).IpId));
					if (cIPCharacter != null)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 10;
						continue;
					}
					goto IL_020d;
				case 2:
					{
						if (Application.isPlaying)
						{
							num = 3;
							continue;
						}
						goto IL_020d;
					}
					IL_0088:
					obj = null;
					goto IL_0401;
					IL_0401:
					obj2 = obj;
					num = 5;
					continue;
					IL_00ba:
					obj3 = null;
					goto IL_040f;
					IL_040f:
					obj4 = obj3;
					num = 19;
					continue;
					IL_020d:
					num = 17;
					continue;
				}
				break;
			}
			return result;
		}

		internal static IReadOnlyList<StoryFlowPlacementSlotOption> GetPlacementSlotOptions()
		{
			return PlacementSlotOptions;
		}

		[IteratorStateMachine(typeof(<GetAnchorNames>d__4))]
		internal static IEnumerable<string> GetAnchorNames()
		{
			return new <GetAnchorNames>d__4(ExprUtility.Multiply((-996003215), (1729716958)));
		}

		internal static string GetAnchorBoneNameMapping(string anchorName)
		{
			CEditorHangingBoneName cEditorHangingBoneName = default;
						goto __obf_state_46_default;
			__obf_state_46_default:
				if (!string.IsNullOrEmpty(anchorName))
				{
					goto __obf_state_46_2;
				}
				goto IL_004a;
			__obf_state_46_2:
				if (CfgManager.tables != null)
				{
					goto __obf_state_46_4;
				}
				goto IL_004a;
			__obf_state_46_3:
				cEditorHangingBoneName = ((TbCEditorHangingBoneName)(((Tables)(CfgManager.tables)).TbCEditorHangingBoneName)).GetOrDefault((string)(anchorName));
				if (cEditorHangingBoneName == null)
				{
					return null;
				}
				goto __obf_state_46_0;
			__obf_state_46_4:
				if (((Tables)(CfgManager.tables)).TbCEditorHangingBoneName != null)
				{
					goto __obf_state_46_3;
				}
				goto IL_004a;
			__obf_state_46_0:
				{
					return ((CEditorHangingBoneName)(cEditorHangingBoneName)).BoneName;
				}
			IL_004a:
				return null;


		}

		internal static string GetCharacterPrefabPath(int characterId)
		{
			CAnimationPrefix cAnimationPrefix = default;
						goto __obf_state_47_default;
			__obf_state_47_1:
				if (string.IsNullOrEmpty(((CAnimationPrefix)(cAnimationPrefix)).AddrPrefix))
				{
					goto IL_00d0;
				}
				goto __obf_state_47_3;
			__obf_state_47_default:
				if (characterId > 0)
				{
					goto __obf_state_47_5;
				}
				goto IL_00ce;
			__obf_state_47_4:
				if (((Tables)(CfgManager.tables)).TbAnimationPrefix != null)
				{
					goto __obf_state_47_2;
				}
				goto IL_00ce;
			__obf_state_47_5:
				if (CfgManager.tables != null)
				{
					goto __obf_state_47_4;
				}
				goto IL_00ce;
			__obf_state_47_2:
				cAnimationPrefix = ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((characterId));
				if (cAnimationPrefix != null)
				{
					goto __obf_state_47_1;
				}
				goto IL_00d0;
			__obf_state_47_3:
				{
					return StoryFlowSequencer.StoryFlowStringUtility.Format((string)("Characters/{0}.prefab"), (string)(((CAnimationPrefix)(cAnimationPrefix)).AddrPrefix));
				}
			IL_00d0:
				return null;
			IL_00ce:
				return null;


		}

		internal static string GetCharacterAssetName(int characterId)
		{
			int num = 0;
			string text3 = default;
			object obj3 = default;
			CUnit cUnit = default;
			string text = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				string text2;
				switch (num)
				{
				default:
					if (characterId > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0090;
				case 8:
					text3 = (string)obj3;
					if (text3.EndsWith(".prefab", (StringComparison)5))
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					obj2 = ((CUnit)(cUnit)).Prefab;
					goto IL_01d5;
				case 1:
					text = (string)obj;
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					num = 6;
					continue;
				case 2:
					text3 = text3.Substring(ExprUtility.Multiply((-1691519837), (0)), text3.Length - ".prefab".Length);
					break;
				case 5:
					if (((Tables)(CfgManager.tables)).TbCharacter != null)
					{
						num = 9;
						continue;
					}
					goto IL_0090;
				case 3:
					text2 = text.Substring(ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_01e3;
				case 4:
					if (CfgManager.tables != null)
					{
						num = 5;
						continue;
					}
					goto IL_0090;
				case 9:
					cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterId));
					if (cUnit != null)
					{
						num = 7;
						continue;
					}
					obj2 = null;
					goto IL_01d5;
				case 6:
					{
						num2 = Mathf.Max((text.LastIndexOf((char)47)), (text.LastIndexOf((char)(92))));
						if (num2 >= 0)
						{
							num = 3;
							continue;
						}
						text2 = text;
						goto IL_01e3;
					}
					IL_0090:
					return null;
					IL_01d5:
					obj = obj2;
					num = 1;
					continue;
					IL_01e3:
					obj3 = text2;
					num = 8;
					continue;
				}
				break;
			}
			return text3;
		}

		static StoryFlowProjectCharacterConfigAdapter()
		{
			StoryFlowPlacementSlotOption[] array = new StoryFlowPlacementSlotOption[10];
			array[ExprUtility.Multiply((-1691519837), (0))] = new StoryFlowPlacementSlotOption(1, "1号位");
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new StoryFlowPlacementSlotOption(2, "2号位");
			array[2] = new StoryFlowPlacementSlotOption(3, "3号位");
			array[3] = new StoryFlowPlacementSlotOption(4, "4号位");
			array[4] = new StoryFlowPlacementSlotOption(13, "NPC1号位");
			array[5] = new StoryFlowPlacementSlotOption(ExprUtility.Add((1343776737), (-1343776723)), "NPC2号位");
			array[6] = new StoryFlowPlacementSlotOption(0x7FE0CA88 ^ 2145438343, "NPC3号位");
			array[7] = new StoryFlowPlacementSlotOption(16, "NPC4号位");
			array[8] = new StoryFlowPlacementSlotOption(17, "NPC5号位");
			array[9] = new StoryFlowPlacementSlotOption(18, "NPC6号位");
			PlacementSlotOptions = array;
		}
	}
}
