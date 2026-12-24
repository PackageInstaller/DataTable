namespace VGame.Battle.Model.EventDef
{
	[MemoryPackable(GenerateType.Object)]
	public struct Evt_TriggerAddPerform : IEventDispatcherArg, IScriptEventArg, IScriptNeedCheckEvent, IMemoryPackable<Evt_TriggerAddPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class Evt_TriggerAddPerformFormatter : MemoryPackFormatter<Evt_TriggerAddPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Evt_TriggerAddPerform value)
			{
				Evt_TriggerAddPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Evt_TriggerAddPerform value)
			{
				Evt_TriggerAddPerform.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public cfg.Perform.EPerformType Type;

		public bool check(IScriptNeedCheckEvent other)
		{
			int num = 1;
			Evt_TriggerAddPerform evt_TriggerAddPerform2 = default;
			while (true)
			{
				Evt_TriggerAddPerform evt_TriggerAddPerform;
				switch (num)
				{
				case 2:
					evt_TriggerAddPerform = default;
					goto IL_0078;
				default:
					num = ((other is Evt_TriggerAddPerform) ? 0 : 3);
					break;
				case 4:
					return evt_TriggerAddPerform2.Type == Type;
				case 0:
					if (other is Evt_TriggerAddPerform)
					{
						evt_TriggerAddPerform = (Evt_TriggerAddPerform)(object)other;
						goto IL_0078;
					}
					num = 2;
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0078:
					evt_TriggerAddPerform2 = evt_TriggerAddPerform;
					num = 4;
					break;
				}
			}
		}

		static Evt_TriggerAddPerform()
		{
			Evt_TriggerAddPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2525_default;
			__obf_state_2525_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Evt_TriggerAddPerform[]>())
				{
					goto __obf_state_2525_1;
				}
				goto IL_0044;
			__obf_state_2525_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Evt_TriggerAddPerform>)(new Evt_TriggerAddPerformFormatter()));
				goto IL_007e;
			__obf_state_2525_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				return;
			__obf_state_2525_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Evt_TriggerAddPerform[]>)(new ArrayFormatter<Evt_TriggerAddPerform>()));
				goto IL_0044;
			__obf_state_2525_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Evt_TriggerAddPerform>())
				{
					goto __obf_state_2525_5;
				}
				goto IL_007e;
			__obf_state_2525_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
					{
						goto __obf_state_2525_0;
					}
					return;
				}
			IL_0044:
				goto __obf_state_2525_3;
			IL_007e:
				goto __obf_state_2525_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Evt_TriggerAddPerform value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Evt_TriggerAddPerform value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Evt_TriggerAddPerform>(out value);
		}
	}
}
