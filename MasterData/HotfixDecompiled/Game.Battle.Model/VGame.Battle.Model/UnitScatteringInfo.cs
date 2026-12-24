namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class UnitScatteringInfo : IMemoryPackable<UnitScatteringInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class UnitScatteringInfoFormatter : MemoryPackFormatter<UnitScatteringInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UnitScatteringInfo value)
			{
				UnitScatteringInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UnitScatteringInfo value)
			{
				UnitScatteringInfo.Deserialize(ref reader, ref value);
			}
		}

		[CompilerGenerated]
		private sealed class <allInfos>d__3 : IEnumerable<ScatteringInfo>, IEnumerable, IEnumerator<ScatteringInfo>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ScatteringInfo <>2__current;

			private int <>l__initialThreadId;

			public UnitScatteringInfo <>4__this;

			private List<PlayerScatteringInfo>.Enumerator <>7__wrap1;

			private List<NpcScatteringInfo>.Enumerator <>7__wrap2;

			private List<SiteScatteringInfo>.Enumerator <>7__wrap3;

			ScatteringInfo IEnumerator<ScatteringInfo>.Current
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
			public <allInfos>d__3(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				switch (num - ExprUtility.Xor((256574580), (-256574577)))
				{
				case 2:
				case 6:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((UnitScatteringInfo.<allInfos>d__3)(this)).<>m__Finally1();
							break;
						}
					}
				case 1:
				case 7:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((UnitScatteringInfo.<allInfos>d__3)(this)).<>m__Finally2();
							break;
						}
					}
				case 0:
				case 8:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((UnitScatteringInfo.<allInfos>d__3)(this)).<>m__Finally3();
							break;
						}
					}
				case 3:
				case 4:
				case 5:
					break;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 1;
					UnitScatteringInfo unitScatteringInfo = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							<>1__state = -4;
							goto IL_027b;
						case 14:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 3:
							num = ((!<>7__wrap1.MoveNext()) ? 0 : 5);
							break;
						case 13:
							<>1__state = ExprUtility.Xor((256574580), (-256574577));
							goto IL_016b;
						case 0:
							((UnitScatteringInfo.<allInfos>d__3)(this)).<>m__Finally1();
							<>7__wrap1 = default;
							<>7__wrap2 = unitScatteringInfo.npcScatteringInfos.GetEnumerator();
							<>1__state = -4;
							goto IL_027b;
						default:
						{
							int num2 = <>1__state;
							unitScatteringInfo = <>4__this;
							num = num2 switch
							{
								1 => 12, 
								0 => 7, 
								2 => 9, 
								3 => 13, 
								_ => 14, 
							};
							break;
						}
						case 6:
							num = (<>7__wrap2.MoveNext() ? 11 : 4);
							break;
						case 7:
							<>1__state = -1;
							<>7__wrap1 = unitScatteringInfo.playerScatteringInfos.GetEnumerator();
							<>1__state = -3;
							goto IL_0228;
						case 8:
							num = (<>7__wrap3.MoveNext() ? 10 : 2);
							break;
						case 10:
						{
							SiteScatteringInfo current3 = <>7__wrap3.Current;
							<>2__current = current3;
							<>1__state = 3;
							return (byte)(1) != 0;
						}
						case 11:
						{
							NpcScatteringInfo current2 = <>7__wrap2.Current;
							<>2__current = current2;
							<>1__state = 2;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						case 12:
							<>1__state = -3;
							goto IL_0228;
						case 5:
						{
							PlayerScatteringInfo current = <>7__wrap1.Current;
							<>2__current = current;
							<>1__state = 1;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						case 4:
							((UnitScatteringInfo.<allInfos>d__3)(this)).<>m__Finally2();
							<>7__wrap2 = default;
							<>7__wrap3 = unitScatteringInfo.siteScatteringInfos.GetEnumerator();
							<>1__state = 0xF4B0474 ^ -256574577;
							goto IL_016b;
						case 2:
							{
								((UnitScatteringInfo.<allInfos>d__3)(this)).<>m__Finally3();
								<>7__wrap3 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0228:
							num = 3;
							break;
							IL_027b:
							num = 6;
							break;
							IL_016b:
							num = 8;
							break;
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

			private void <>m__Finally2()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ScatteringInfo> IEnumerable<ScatteringInfo>.GetEnumerator()
			{
				int num = 0;
				<allInfos>d__3 result;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 2;
							continue;
						}
						goto IL_0069;
					case 2:
						<>1__state = 0;
						result = this;
						break;
					case 1:
						result = new <allInfos>d__3(0)
						{
							<>4__this = <>4__this
						};
						break;
					default:
						{
							if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
							{
								num = 3;
								continue;
							}
							goto IL_0069;
						}
						IL_0069:
						num = 1;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ScatteringInfo>)(this)).GetEnumerator();
			}
		}

		[fsSerializeAs("psi")]
		[MemoryPackOrder(0)]
		public List<PlayerScatteringInfo> playerScatteringInfos = new List<PlayerScatteringInfo>();

		[fsSerializeAs("nsi")]
		[MemoryPackOrder(1)]
		public List<NpcScatteringInfo> npcScatteringInfos = new List<NpcScatteringInfo>();

		[fsSerializeAs("sitesi")]
		[MemoryPackOrder(2)]
		public List<SiteScatteringInfo> siteScatteringInfos = new List<SiteScatteringInfo>();

		[IteratorStateMachine(typeof(<allInfos>d__3))]
		public IEnumerable<ScatteringInfo> allInfos()
		{
			return new <allInfos>d__3(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>4__this = this
			};
		}

		static UnitScatteringInfo()
		{
			UnitScatteringInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2495_default;
			__obf_state_2495_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<SiteScatteringInfo>>)(new ListFormatter<SiteScatteringInfo>()));
				return;
			__obf_state_2495_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<NpcScatteringInfo>>())
				{
					goto __obf_state_2495_7;
				}
				goto IL_008a;
			__obf_state_2495_6:
				if (!MemoryPackFormatterProvider.IsRegistered<UnitScatteringInfo[]>())
				{
					goto __obf_state_2495_4;
				}
				goto IL_005b;
			__obf_state_2495_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UnitScatteringInfo>)(new UnitScatteringInfoFormatter()));
				goto IL_00a3;
			__obf_state_2495_default:
				if (!MemoryPackFormatterProvider.IsRegistered<UnitScatteringInfo>())
				{
					goto __obf_state_2495_9;
				}
				goto IL_00a3;
			__obf_state_2495_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<PlayerScatteringInfo>>())
				{
					goto __obf_state_2495_3;
				}
				goto IL_0124;
			__obf_state_2495_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<PlayerScatteringInfo>>)(new ListFormatter<PlayerScatteringInfo>()));
				goto IL_0124;
			__obf_state_2495_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UnitScatteringInfo[]>)(new ArrayFormatter<UnitScatteringInfo>()));
				goto IL_005b;
			__obf_state_2495_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<NpcScatteringInfo>>)(new ListFormatter<NpcScatteringInfo>()));
				goto IL_008a;
			__obf_state_2495_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<SiteScatteringInfo>>())
					{
						goto __obf_state_2495_1;
					}
					return;
				}
			IL_005b:
				goto __obf_state_2495_8;
			IL_0124:
				goto __obf_state_2495_5;
			IL_00a3:
				goto __obf_state_2495_6;
			IL_008a:
				goto __obf_state_2495_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UnitScatteringInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.playerScatteringInfos);
			ListFormatter.SerializePackable(ref writer, value.npcScatteringInfos);
			ListFormatter.SerializePackable(ref writer, value.siteScatteringInfos);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UnitScatteringInfo? value)
		{
			int num = 16;
			List<SiteScatteringInfo> list3 = default;
			byte b = default;
			int num2 = default;
			List<PlayerScatteringInfo> list2 = default;
			List<NpcScatteringInfo> list = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num = ((value == null) ? 17 : 26);
					break;
				case 28:
					value.siteScatteringInfos = list3;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 0;
					break;
				case 24:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_02cd;
				case 14:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 3)
					{
					}
					goto IL_03b8;
				case 18:
					value.playerScatteringInfos = list2;
					value.npcScatteringInfos = list;
					value.siteScatteringInfos = list3;
					return;
				case 27:
					num = ((b <= b2) ? 21 : 7);
					break;
				case 0:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 2);
					break;
				case 29:
					value.playerScatteringInfos = list2;
					goto IL_02cd;
				case 19:
					value.npcScatteringInfos = list;
					goto IL_03a0;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(UnitScatteringInfo)), ((b2)), ((b)));
					return;
				case 25:
					value.npcScatteringInfos = list;
					goto IL_0355;
				case 20:
					list2 = value.playerScatteringInfos;
					list = value.npcScatteringInfos;
					list3 = value.siteScatteringInfos;
					ListFormatter.DeserializePackable(ref reader, ref list2);
					ListFormatter.DeserializePackable(ref reader, ref list);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					goto IL_0410;
				case 15:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_03b8;
				case 11:
					if (value == null)
					{
						goto IL_03ac;
					}
					goto IL_0410;
				case 4:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 9:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_03b8;
				case 2:
					num = ((value != null) ? 20 : 30);
					break;
				case 3:
					value = new UnitScatteringInfo();
					num = (MemoryPackSerializer.release ? 24 : 31);
					break;
				case 30:
					list2 = ListFormatter.DeserializePackable<PlayerScatteringInfo>(ref reader);
					list = ListFormatter.DeserializePackable<NpcScatteringInfo>(ref reader);
					list3 = ListFormatter.DeserializePackable<SiteScatteringInfo>(ref reader);
					goto IL_03ac;
				case 23:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 5:
					value = null;
					return;
				case 6:
					value.siteScatteringInfos = list3;
					return;
				case 10:
					value.playerScatteringInfos = list2;
					goto IL_0249;
				case 22:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_03a0;
				case 26:
					list2 = value.playerScatteringInfos;
					list = value.npcScatteringInfos;
					list3 = value.siteScatteringInfos;
					goto IL_0127;
				case 12:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					_ = 3;
					goto IL_03b8;
				case 8:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_03b8;
				case 13:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_03b8;
				case 17:
					list2 = null;
					list = null;
					list3 = null;
					goto IL_0127;
				case 1:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0355;
				case 31:
					{
						if ((1) <= b)
						{
							num = 10;
							break;
						}
						goto IL_0249;
					}
					IL_0355:
					num = 23;
					break;
					IL_0127:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 13);
						break;
					}
					goto IL_03b8;
					IL_03a0:
					num = 4;
					break;
					IL_0249:
					num = 22;
					break;
					IL_02cd:
					num = 1;
					break;
					IL_03b8:
					num = 11;
					break;
					IL_03ac:
					num = 3;
					break;
					IL_0410:
					num = 18;
					break;
				}
			}
		}
	}
}
