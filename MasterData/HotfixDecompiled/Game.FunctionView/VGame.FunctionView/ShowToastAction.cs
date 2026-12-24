namespace VGame.FunctionView
{
	[FriendOf(typeof(StoryComponent))]
	public class ShowToastAction : DirectorActionClip
	{
		public enum EToastDataType
		{
			CHARACTER_PRESSURE
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<int, ValueDropdownItem> <>9__8_0;

			public static Func<IPCharacterEnum, bool> <>9__9_0;

			internal ValueDropdownItem <get_TargetCharacterIndexConfig>b__8_0(int i)
			{
				return new ValueDropdownItem($"{i}号位", i - (1));
			}

			internal bool <TargetCharacterIDConfig>b__9_0(IPCharacterEnum x)
			{
				return (((int)x < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
		}

		public EToastDataType DataType;

		public int TargetCharacterIndex = -1;

		public IPCharacterEnum TargetCharacterID;

		public int Op;

		public float OpV;

		public int TextID;

		private IEnumerable<ValueDropdownItem> TargetCharacterIndexConfig
		{
			get
			{
				int num = 1;
				Func<int, ValueDropdownItem> func = default;
				IEnumerable<int> enumerable = default;
				ValueDropdownItem[] array = default;
				while (true)
				{
					ValueDropdownItem[] array2;
					IEnumerable<int> enumerable2;
					Func<int, ValueDropdownItem> func2;
					switch (num)
					{
					default:
						array2 = new ValueDropdownItem[1];
						array2[0] = new ValueDropdownItem("NULL", -1);
						enumerable2 = Enumerable.Range((ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Add((2018297415), (-2018297411))));
						func2 = <>c.<>9__8_0;
						if (func2 == null)
						{
							func = func2;
							enumerable = enumerable2;
							array = array2;
							num = 2;
							break;
						}
						goto IL_00c0;
					case 2:
						array2 = array;
						enumerable2 = enumerable;
						func2 = (<>c.<>9__8_0 = (int i) => new ValueDropdownItem($"{i}号位", i - (1)));
						goto IL_00c0;
					case 0:
						{
							return ((IEnumerable<ValueDropdownItem>)(array)).Concat((IEnumerable<ValueDropdownItem>)(((IEnumerable<int>)(enumerable)).Select((Func<int, ValueDropdownItem>)(func))));
						}
						IL_00c0:
						func = func2;
						enumerable = enumerable2;
						array = array2;
						num = 0;
						break;
					}
				}
			}
		}

		private IEnumerable TargetCharacterIDConfig()
		{
			int num = 2;
			Func<IPCharacterEnum, bool> func = default;
			IEnumerable<IPCharacterEnum> enumerable = default;
			while (true)
			{
				IEnumerable<IPCharacterEnum> enumerable2;
				Func<IPCharacterEnum, bool> func2;
				switch (num)
				{
				default:
					enumerable2 = ((IEnumerable)(Enum.GetValues(typeof(IPCharacterEnum)))).Cast<IPCharacterEnum>();
					func2 = <>c.<>9__9_0;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_006a;
				case 0:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__9_0 = (IPCharacterEnum x) => (((int)x < 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
					goto IL_006a;
				case 1:
					{
						return ((IEnumerable<IPCharacterEnum>)(((IEnumerable<IPCharacterEnum>)(enumerable)).Where((Func<IPCharacterEnum, bool>)(func)))).Select((Func<IPCharacterEnum, ValueDropdownItem>)((Func<IPCharacterEnum, ValueDropdownItem>)((IPCharacterEnum x) => new ValueDropdownItem($"{x}|{((ShowToastAction)(this)).GetIPName((IPCharacterEnum)((int)x))}", x))));
					}
					IL_006a:
					func = func2;
					enumerable = enumerable2;
					num = 1;
					break;
				}
			}
		}

		private string GetIPName(IPCharacterEnum ipCharacterEnum)
		{
			int num = 0;
			CIPCharacter value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataMap.TryGetValue(ipCharacterEnum, out value))
					{
						return "";
					}
					break;
				case 1:
					return ((CIPCharacter)(value)).Name;
				}
				num = 1;
			}
		}

		private IEnumerable<ValueDropdownItem> DataTypeConfig()
		{
			ValueDropdownItem[] array = new ValueDropdownItem[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = new ValueDropdownItem("压力值", (EToastDataType)(0));
			return array;
		}

		private IEnumerable<ValueDropdownItem> OpConfig()
		{
			ValueDropdownItem[] array = new ValueDropdownItem[3];
			array[0] = new ValueDropdownItem("小于", -1);
			array[1] = new ValueDropdownItem("等于", 0);
			array[2] = new ValueDropdownItem("大于", ExprUtility.Xor((-2097817526), (-2097817525)));
			return array;
		}

		private float GetPressureValue(int characterID)
		{
			int num = 0;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationCharacterData cultivationCharacterData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0082;
				case 1:
					obj2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByStoryID((characterID));
					goto IL_0082;
				case 4:
					cultivationCharacterData = (CultivationCharacterData)obj;
					if (cultivationCharacterData != null)
					{
						num = 3;
						continue;
					}
					return 943836882;
				case 3:
					{
						return cultivationCharacterData.Pressure;
					}
					IL_0082:
					obj = obj2;
					num = 4;
					continue;
				}
				CultivationScriptComponent cultivationScriptComponent2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
				if (cultivationScriptComponent2 == null)
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
				}
				else
				{
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
				}
			}
		}

		protected override void OnEnter()
		{
			int num = 0;
			StoryComponent storyComponent = default;
			CharacterTeamSlot characterTeamSlot = default;
			CharacterTeamSlot current = default;
			float num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					num = 3;
					break;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					if (YIUIComponent.ClientScene == null)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					characterTeamSlot = null;
					if ((int)TargetCharacterID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					num = 4;
					goto IL_014e;
				case 2:
					{
						List<CharacterTeamSlot>.Enumerator enumerator = ((StoryComponent)(storyComponent)).CharacterSlots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e7:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										characterTeamSlot = current;
										goto end_IL_00b3;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b3;
										}
										num = 2;
										continue;
									}
									current = enumerator.Current;
									if (((CharacterTeamSlot)(current)).GetCharacterEnum() == TargetCharacterID)
									{
										num = 0;
										continue;
									}
									goto IL_00e7;
									continue;
									end_IL_00b3:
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
						goto IL_0347;
					}
					IL_014e:
					while (true)
					{
						switch (num)
						{
						case 2:
							num2 = ((ShowToastAction)(this)).GetPressureValue((((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID()));
							num = 12;
							continue;
						case 0:
							num2 = 1913848805;
							if (DataType != EToastDataType.CHARACTER_PRESSURE)
							{
								return;
							}
							num = 2;
							continue;
						case 5:
							num = ((Op == 0) ? 8 : 9);
							continue;
						case 1:
							UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((TextID), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(0), 3000, 0, 0, 0, 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
							return;
						case 8:
							flag = Mathf.Approximately((num2), (OpV));
							goto IL_027f;
						case 10:
							characterTeamSlot = ((StoryComponent)(storyComponent)).GetCharacterByPosition((TargetCharacterIndex));
							break;
						case 6:
							Log.LogWarning((string)("targetCharacterSlot is not found, targetCharacterID={0} TargetCharacterIndex={1}"), (IPCharacterEnum)((int)TargetCharacterID), (TargetCharacterIndex));
							return;
						default:
							if (TargetCharacterIndex >= 0)
							{
								num = 7;
								continue;
							}
							break;
						case 7:
							if (TargetCharacterIndex < ((StoryComponent)(storyComponent)).CharacterSlots.Count)
							{
								num = 10;
								continue;
							}
							break;
						case 3:
							Log.LogInfo((string)("show toast action dataBBValue={0} condition={1} textID={2}"), (num2), ((flag ? ((byte)1) : ((byte)0))) != 0, (TextID));
							if (flag)
							{
								num = 1;
								continue;
							}
							return;
						case 12:
							flag = (byte)(0) != 0;
							num = ((Op >= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 11);
							continue;
						case 11:
							flag = num2 < OpV;
							goto IL_027f;
						case 9:
							{
								flag = num2 > OpV;
								goto IL_027f;
							}
							IL_027f:
							num = 3;
							continue;
						}
						break;
					}
					goto IL_0347;
					IL_0347:
					num = ((characterTeamSlot == null) ? 6 : 0);
					goto IL_014e;
				}
			}
		}
	}
}
