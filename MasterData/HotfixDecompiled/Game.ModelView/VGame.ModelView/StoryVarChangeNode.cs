namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("数值变化", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StoryVarChangeNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<StoryVarChangeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StoryVarChangeNodeFormatter : MemoryPackFormatter<StoryVarChangeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryVarChangeNode value)
			{
				StoryVarChangeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryVarChangeNode value)
			{
				StoryVarChangeNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("VarChangeID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("VarChangeID", 0)]
		[MemoryPackOrder(1)]
		public int VarChangeID;

		private const int CmdID = 10;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 10)
			{
				args = { (object)VarChangeID }
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			int num = 0;
			CStoryVar cStoryVar = default;
			StoryVarCmd current = default;
			ChangePressure changePressure = default;
			AddOrRemoveStatus addOrRemoveStatus = default;
			cfg.StoryReward.RewardBase rewardBase = default;
			ChangeRelation changeRelation = default;
			ChangeFans changeFans = default;
			ChangePT changePT = default;
			while (true)
			{
				switch (num)
				{
				default:
					cStoryVar = ((TbStoryVar)(((Tables)(CfgManager.tables)).TbStoryVar)).GetOrDefault((VarChangeID));
					if (cStoryVar == null)
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int characterIP = 0;
					List<StoryVarCmd>.Enumerator enumerator = ((CStoryVar)(cStoryVar)).ChangeList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((StoryVarCmd)(current)).ShowTips)
									{
										num = 11;
										continue;
									}
									break;
								case 8:
									num2 = NodeUtils.GetActuallyIP_ShowOrder((((ChangePressure)(changePressure)).ShowOrder), (IPCharacterEnum)((int)((ChangePressure)(changePressure)).IpId));
									if (num2 != -2)
									{
										num = 6;
										continue;
									}
									break;
								case 1:
									addOrRemoveStatus = rewardBase as AddOrRemoveStatus;
									if (addOrRemoveStatus == null)
									{
										break;
									}
									num = 7;
									continue;
								case 11:
									rewardBase = ((StoryVarCmd)(current)).StoryRewardInfo;
									changePressure = rewardBase as ChangePressure;
									num = ((changePressure != null) ? 8 : 3);
									continue;
								case 14:
									num2 = NodeUtils.GetActuallyIP_ShowOrder((((ChangeRelation)(changeRelation)).FirstShowOrder), (IPCharacterEnum)((int)((ChangeRelation)(changeRelation)).FirstIpId));
									characterIP = NodeUtils.GetActuallyIP_ShowOrder((((ChangeRelation)(changeRelation)).SecondShowOrder), (IPCharacterEnum)((int)((ChangeRelation)(changeRelation)).SecondIpId));
									if (num2 != -2)
									{
										num = 12;
										continue;
									}
									break;
								case 5:
									tipsDatas.Add(new StateChangeTips
									{
										CharacterIP = (IPCharacterEnum)num2,
										StateID = ((AddOrRemoveStatus)(addOrRemoveStatus)).StatusID,
										IsAdd = ((AddOrRemoveStatus)(addOrRemoveStatus)).AddOrRemove
									});
									break;
								case 6:
									tipsDatas.Add(new PressureChangeTips
									{
										CharacterIP = (IPCharacterEnum)num2,
										Change = ((ChangePressure)(changePressure)).ChangeValue
									});
									break;
								case 13:
									tipsDatas.Add(new FansChangeTips
									{
										Change = ((ChangeFans)(changeFans)).ChangeValue
									});
									break;
								case 7:
									num2 = NodeUtils.GetActuallyIP_ShowOrder((((AddOrRemoveStatus)(addOrRemoveStatus)).ShowOrder), (IPCharacterEnum)((int)((AddOrRemoveStatus)(addOrRemoveStatus)).IpId));
									if (num2 != -2)
									{
										num = 5;
										continue;
									}
									break;
								case 9:
									changeFans = rewardBase as ChangeFans;
									num = ((changeFans == null) ? 1 : 13);
									continue;
								case 3:
									changeRelation = rewardBase as ChangeRelation;
									num = ((changeRelation == null) ? 2 : 14);
									continue;
								case 12:
									tipsDatas.Add(new FavoChangeTips
									{
										CharacterIP1 = (IPCharacterEnum)num2,
										CharacterIP2 = characterIP,
										Change = ((ChangeRelation)(changeRelation)).ChangeValue
									});
									break;
								case 2:
									changePT = rewardBase as ChangePT;
									num = ((changePT != null) ? 4 : 9);
									continue;
								case 4:
									tipsDatas.Add(new TPChangeTips
									{
										Change = ((ChangePT)(changePT)).ChangeValue
									});
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 10;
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
				num = 1;
			}
		}

		static StoryVarChangeNode()
		{
			StoryVarChangeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1022_default;
			__obf_state_1022_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryVarChangeNode[]>)(new ArrayFormatter<StoryVarChangeNode>()));
				goto IL_004d;
			__obf_state_1022_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1022_4;
				}
				return;
			__obf_state_1022_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryVarChangeNode>())
				{
					goto __obf_state_1022_2;
				}
				goto IL_005d;
			__obf_state_1022_3:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryVarChangeNode[]>())
				{
					goto __obf_state_1022_5;
				}
				goto IL_004d;
			__obf_state_1022_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryVarChangeNode>)(new StoryVarChangeNodeFormatter()));
				goto IL_005d;
			__obf_state_1022_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_1022_0;
			IL_005d:
				goto __obf_state_1022_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryVarChangeNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.VarChangeID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryVarChangeNode? value)
		{
			int num = 68;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int exclusionGroup = default;
			int varChangeID = default;
			int cmdNodeID = default;
			byte b2 = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 50:
					value._grouptag = grouptag;
					goto IL_022a;
				case 49:
					num2 = 10;
					goto IL_0ca7;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_01d3;
				case 54:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02cd;
				case 21:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04dc;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0c71;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 70;
						break;
					}
					goto IL_01d3;
				case 15:
					if (2 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0598;
				case 28:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_022a;
				case 0:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_098d;
				case 5:
					num = ((value == null) ? 60 : 27);
					break;
				case 42:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0888;
				case 66:
					value.VarChangeID = varChangeID;
					goto IL_03c8;
				case 53:
					value.CmdNodeID = cmdNodeID;
					goto IL_0574;
				case 75:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0574;
				case 38:
					if (10 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StoryVarChangeNode)), ((b2)), ((b)));
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&varChangeID)));
					if (b != 9)
					{
						num = 19;
						break;
					}
					goto IL_01d3;
				case 69:
					value._name = text;
					goto IL_0598;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_01d3;
				case 3:
					if (10 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 11:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0c34;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_01d3;
				case 64:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(int*)((UIntPtr)(&varChangeID)), out *(int*)((UIntPtr)(&num3)));
					goto IL_021e;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_01d3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 73 : 49);
					}
					else
					{
						num = 67;
					}
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_01d3;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_01d3;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 10;
					goto IL_01d3;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_01d3;
				case 57:
					if (value == null)
					{
						goto IL_021e;
					}
					goto IL_0894;
				case 67:
					value = null;
					return;
				case 26:
					value._tag = text2;
					goto IL_02cd;
				case 74:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0328;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_0328;
				case 61:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0c40;
				case 1:
					value.nodeIndex = num3;
					return;
				case 72:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_01d3;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					varChangeID = value.VarChangeID;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&varChangeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0894;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_01d3;
				case 17:
					num = ((b > b2) ? 22 : 5);
					break;
				case 7:
					value.VarChangeID = varChangeID;
					goto IL_0a9a;
				case 9:
					value._UID = uID;
					goto IL_03f6;
				case 39:
					if (9 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0a9a;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					varChangeID = value.VarChangeID;
					num3 = value.nodeIndex;
					goto IL_05b4;
				case 30:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0780;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&varChangeID)));
					if (b != 9)
					{
						num = 6;
						break;
					}
					goto IL_01d3;
				case 33:
					value.CmdNodeID = cmdNodeID;
					goto IL_0c58;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_01d3;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 58;
						break;
					}
					goto IL_01d3;
				case 70:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 72;
						break;
					}
					goto IL_01d3;
				case 65:
					value._ID = iD;
					goto IL_0382;
				case 52:
					num = ((value != null) ? 18 : 64);
					break;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_01d3;
				case 24:
					value._UID = uID;
					goto IL_0c40;
				case 45:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0382;
				case 4:
					if (9 <= b)
					{
						num = 66;
						break;
					}
					goto IL_03c8;
				case 71:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_03f6;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 63;
						break;
					}
					goto IL_01d3;
				case 46:
					value._name = text;
					goto IL_0780;
				case 40:
					value._tag = text2;
					goto IL_098d;
				case 60:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = 0;
					exclusionGroup = ExprUtility.Multiply((-1691519837), (0));
					varChangeID = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05b4;
				case 44:
					value = new StoryVarChangeNode();
					num = (MemoryPackSerializer.release ? 71 : 61);
					break;
				case 8:
					value._grouptag = grouptag;
					goto IL_04dc;
				case 31:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0c71;
				case 36:
					value._ID = iD;
					goto IL_0c34;
				case 51:
					value.nodeIndex = num3;
					return;
				case 14:
					if (8 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0888;
				case 16:
					value.ExclusionGroup = exclusionGroup;
					goto IL_05a4;
				case 43:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					goto IL_05a4;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.VarChangeID = varChangeID;
					value.nodeIndex = num3;
					return;
				case 41:
					b2 = (byte)num4;
					num = ((b == b2) ? 52 : 17);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 10)
					{
					}
					goto IL_01d3;
				case 10:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0c58;
				case 73:
					num2 = 10;
					goto IL_0ca7;
				case 25:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
						if (b != 7)
						{
							num = 59;
							break;
						}
						goto IL_01d3;
					}
					IL_021e:
					num = 44;
					break;
					IL_05a4:
					num = 4;
					break;
					IL_0c34:
					num = 74;
					break;
					IL_0c71:
					num = 75;
					break;
					IL_0ca7:
					num4 = num2;
					num = 41;
					break;
					IL_0382:
					num = 31;
					break;
					IL_04dc:
					num = 0;
					break;
					IL_0c58:
					num = 14;
					break;
					IL_0780:
					num = 28;
					break;
					IL_05b4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 12);
						break;
					}
					goto IL_01d3;
					IL_0574:
					num = 43;
					break;
					IL_03c8:
					num = 3;
					break;
					IL_03f6:
					num = 30;
					break;
					IL_0a9a:
					num = 38;
					break;
					IL_0888:
					num = 39;
					break;
					IL_02cd:
					num = 45;
					break;
					IL_0c40:
					num = 15;
					break;
					IL_0328:
					num = 10;
					break;
					IL_0894:
					num = 47;
					break;
					IL_098d:
					num = 11;
					break;
					IL_022a:
					num = 54;
					break;
					IL_01d3:
					num = 57;
					break;
					IL_0598:
					num = 21;
					break;
				}
			}
		}
	}
}
